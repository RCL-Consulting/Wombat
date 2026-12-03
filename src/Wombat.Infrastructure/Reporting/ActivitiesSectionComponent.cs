using System.Globalization;
using System.Text.Json;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;
using Wombat.Application.Common.Email;
using Wombat.Application.Features.Activities.Dtos;
using Wombat.Application.Features.Activities.Services;
using Wombat.Application.Features.Epas;
using Wombat.Application.Features.MultiSourceFeedback;
using Wombat.Domain.Activities;
using Wombat.Domain.Activities.Schema;
using Wombat.Domain.Activities.Workflow;

namespace Wombat.Infrastructure.Reporting;

/// <summary>
/// Section 4, the activities (T405, flow 20, lane B; R3-P06 to P09, D04, D05, U03, U04, X08, X09): every activity of the
/// file by instrument, each a card kept whole, "#n · ‹state› · encounter ‹date›" over its form's sections; a campaign's
/// evidence record as one line pointing to section 5; then one key per scale for the levels the cards print (T6, Q23).
/// </summary>
/// <remarks>
/// <para>
/// <b>Kept whole</b> (cdS9, build-plan B4): a card is <see cref="PdfParts.Card" />, so it moves to the next page when it does
/// not fit and splits only when taller than a page, its heading repeated with "(continued)". An instrument's heading moves
/// with its first card, and repeats with "(continued)" atop a page its cards run onto (R3-P07, X09).
/// </para>
/// <para>
/// <b>Order</b> (cdS5): the loader's (<see cref="PortfolioTypeGroups" />): a group per activity type, never per name
/// (T423), by heading with <see cref="ReportOrder" />, then the type's id; in each, newest encounter first, then id. Two
/// types sharing a name each say whose they are: "Mini-CEX, set by CPSA · 2".
/// </para>
/// </remarks>
internal static class ActivitiesSectionComponent
{
    public const int Number = 4;
    public const string Name = "activities";
    public const string Heading = "Activities";
    public const string ContentsTitle = "Activities";

    /// <summary>The empty line for a file with no period (csS14, T19).</summary>
    public const string NoneOnRecord = "No activity is on record.";

    /// <summary>The empty line for a file with a period (csS14, T19).</summary>
    public const string NoneInPeriod = "No activity has an encounter in this period.";

    /// <summary>The contents line's count: "6, in 5 instruments" (R3-X01), or "none".</summary>
    public static string ContentsCount(ActivitiesSectionData data, PortfolioFrameData frame)
    {
        ArgumentNullException.ThrowIfNull(data);
        _ = frame;
        var count = data.Activities.Count;
        return count == 0
            ? "none"
            : $"{count.ToString(CultureInfo.InvariantCulture)}, in {EmailWords.Count(data.Groups.Count, "instrument", "instruments")}";
    }

    /// <summary>
    /// The lead (A2): "Every activity with an encounter from ‹from› to ‹to›, by instrument, each in its state on ‹day›.", one
    /// end alone, or "Every activity on record, …" with no period (the summary's).
    /// </summary>
    internal static string Lead(PortfolioFrameData frame)
    {
        ArgumentNullException.ThrowIfNull(frame);
        var which = (frame.FromDate, frame.ToDate) switch
        {
            ({ } from, { } to) => $"Every activity with an encounter from {EmailWords.Day(from)} to {EmailWords.Day(to)}",
            ({ } from, null) => $"Every activity with an encounter from {EmailWords.Day(from)}",
            (null, { } to) => $"Every activity with an encounter up to {EmailWords.Day(to)}",
            _ => "Every activity on record"
        };
        return $"{which}, by instrument, each in its state on {EmailWords.Day(frame.RecordDay)}.";
    }

    /// <summary>The section's line when it holds no activity (T19): which depends on whether the file has a period.</summary>
    internal static string EmptyLine(PortfolioFrameData frame)
        => frame.FromDate is null && frame.ToDate is null ? NoneOnRecord : NoneInPeriod;

    public static void Compose(IContainer container, ActivitiesSectionData data, PortfolioFrameData frame)
    {
        ArgumentNullException.ThrowIfNull(data);
        ArgumentNullException.ThrowIfNull(frame);
        ArgumentNullException.ThrowIfNull(data.FieldReferences);

        if (data.Activities.Count == 0)
        {
            container.SectionHeading(Name, $"{Number} · {Heading}", null, content => content.Text(EmptyLine(frame)).Style(PdfType.Body));
            return;
        }

        container.SectionHeading(Name, $"{Number} · {Heading}", Lead(frame), content => content.Column(column =>
        {
            foreach (var group in data.Groups)
            {
                column.Item().Element(slot => ComposeGroup(slot, group.Heading, group.Activities, data));
            }

            foreach (var (scale, labels) in PrintedLevels(data))
            {
                column.Item().LevelKey(scale, labels);
            }
        }));
    }

    /// <summary>
    /// One instrument: "‹instrument› · ‹n›" (h3, 12 pt above), repeated as "… (continued)" atop each later page its cards
    /// run onto, then its cards, or for a campaign's evidence records their lines.
    /// </summary>
    private static void ComposeGroup(IContainer container, string typeName, List<Activity> activities, ActivitiesSectionData data)
    {
        var heading = $"{typeName} · {activities.Count.ToString(CultureInfo.InvariantCulture)}";
        container.Decoration(decoration =>
        {
            // "(continued)" atop every page after the first the group draws on. The heading itself is not here: it is
            // drawn with the first card, because a decoration draws its header on a page its content moves from, which
            // left the heading alone at a page's foot (measured).
            decoration.Before().SkipOnce().PaddingTop(PdfSpace.Md).SemanticIgnore().Text($"{heading} (continued)").Style(PdfType.H3);
            // The full width: a decoration draws its parts at its widest part's width, and a card of text alone measures
            // only as wide as its longest line, so without this every card and line on a page shrank to the widest of
            // them (T405 sweep).
            decoration.Content().ExtendHorizontal().Column(items =>
            {
                for (var i = 0; i < activities.Count; i++)
                {
                    var activity = activities[i];
                    if (i == 0)
                    {
                        items.Item().Element(block => FirstBlock(block, heading, activity, data)).Column(first =>
                        {
                            first.Item().PaddingTop(PdfSpace.Md).SemanticHeading3().Text(heading).Style(PdfType.H3);
                            first.Item().Element(item => ComposeItem(item, activity, data, first: true));
                        });
                    }
                    else
                    {
                        items.Item().Element(item => ComposeItem(item, activity, data, first: false));
                    }
                }
            });
        });
    }

    /// <summary>
    /// How the heading and the first card are held together. <c>ShowEntire</c> where the two surely fit on a page:
    /// unlike <see cref="PdfParts.KeptWhole" /> (<c>PreventPageBreak</c>, which reports an empty render on the page it
    /// leaves, so the group's decoration counted that page and printed "(continued)" over the first heading, measured), it
    /// moves the group whole, decoration and all. <c>ShowEntire</c> throws on content taller than a page (§ 0's spike), so
    /// a first card whose upper-bound height (<see cref="UpperBoundHeight" />) could exceed one is kept whole instead.
    /// </summary>
    private static IContainer FirstBlock(IContainer container, string heading, Activity activity, ActivitiesSectionData data)
        => UpperBoundHeight(heading, activity, data) <= FitsOnAPage ? container.ShowEntire() : container.KeptWhole();

    /// <summary>
    /// Below a page's body less the running header, the footer and two "(continued)" headings (about 640 pt of 756), with a
    /// margin: what a first block may need and still be sure to fit on a fresh page.
    /// </summary>
    internal const float FitsOnAPage = 540;

    /// <summary>
    /// An upper bound, in pt, of the group heading and an activity's card or line: every text at no more than 40 characters a
    /// line (Source Sans 3 at 9 pt sets 56 even of its widest letters in the card's 480 pt), each stored line break counted.
    /// </summary>
    internal static float UpperBoundHeight(string heading, Activity activity, ActivitiesSectionData data)
    {
        const int perLine = 40;
        static int Lines(string text, int perLine)
            => text.Split('\n').Sum(line => Math.Max(1, (int)Math.Ceiling(line.Length / (double)perLine)));

        float height = PdfSpace.Md + (14 * Lines(heading, perLine));
        if (IsEvidenceRecord(activity))
        {
            return height + PdfSpace.Sm + (2 * PdfSpace.Xs) + 1 + (12 * Lines(EvidenceLineStart(activity, data) + " · the campaign’s report is in section 5, page 99", perLine));
        }

        height += PdfSpace.Md + 2 + (2 * PdfSpace.BoxPadVertical) + (14 * Lines(CardHeading(activity, data), perLine));
        foreach (var (title, lines) in Sections(activity, data))
        {
            height += PdfSpace.Half + (14 * Lines(title ?? string.Empty, perLine)) + PdfSpace.Quarter;
            height += lines.Count == 0
                ? 14 * Lines(NothingRecorded(activity, data), perLine)
                : lines.Sum(line => (12 * Lines($"{line.Label}: {line.Value}", perLine)) + 2);
        }

        return height;
    }

    /// <summary>An activity's card, or for a campaign's evidence record its line (the first 6 pt under the heading, R3-P09).</summary>
    private static void ComposeItem(IContainer container, Activity activity, ActivitiesSectionData data, bool first)
    {
        if (IsEvidenceRecord(activity))
        {
            ComposeEvidenceLine(container.PaddingTop(first ? PdfSpace.Sm : 0), activity, data);
        }
        else
        {
            ComposeCard(container, activity, data);
        }
    }

    /// <summary>A campaign's evidence record (msf_cpsa, learner_feedback_cpsa): its report prints once, in section 5 (Q7).</summary>
    private static bool IsEvidenceRecord(Activity activity) => MsfEvidenceKinds.IsEvidenceType(activity.ActivityType?.Key);

    /// <summary>
    /// "#22 · Recorded · encounter 2026-11-29 · evidence for PAED-010 · the campaign’s report is in section 5, page 9"
    /// (R3-P09): one line, 3 pt above and below, over a 0.5 pt rule (Q15), kept whole.
    /// </summary>
    /// <remarks>
    /// The page is section 5's first, which lies later in the document. QuestPDF lays a document out twice and knows no
    /// later section's page on the first pass; its default placeholder there broke the layout (measured: sections 5 and 6
    /// lost their headings and the pages disagreed on the page count). <see cref="SectionPage" /> formats the unknown
    /// page as "0", one digit, which the second pass replaces.
    /// </remarks>
    private static void ComposeEvidenceLine(IContainer container, Activity activity, ActivitiesSectionData data)
        => container
            .KeptWhole()
            .BorderBottom(0.5f)
            .BorderColor(PdfPalette.InputBorder)
            .PaddingVertical(PdfSpace.Xs)
            .Text(text =>
            {
                text.DefaultTextStyle(PdfType.Small);
                text.Span($"{EvidenceLineStart(activity, data)} · the campaign’s report is in section " +
                          $"{MsfSectionComponent.Number.ToString(CultureInfo.InvariantCulture)}, page ");
                text.BeginPageNumberOfSection(MsfSectionComponent.Name).Format(SectionPage);
            });

    /// <summary>A section's page as printed: the number, or "0" on the layout's first pass, before the page is known.</summary>
    private static string SectionPage(int? page) => (page ?? 0).ToString(CultureInfo.InvariantCulture);

    /// <summary>The evidence line up to its pointer: "#22 · Recorded · encounter 2026-11-29 · evidence for PAED-010".</summary>
    internal static string EvidenceLineStart(Activity activity, ActivitiesSectionData data)
    {
        ArgumentNullException.ThrowIfNull(activity);
        ArgumentNullException.ThrowIfNull(data);
        var start = CardHeading(activity, data);
        return data.FieldReferences.EpaCode(activity.EpaId) is { } code ? $"{start} · evidence for {code}" : start;
    }

    /// <summary>
    /// The card's heading (T12 b, cdS11): "#16 · Completed · encounter 2026-11-24", or "… · encounter not recorded (created
    /// ‹date›)" where nobody stated the date (<see cref="EncounterDate.Label" />, T161, D28). The state by the pinned
    /// workflow's label (T220).
    /// </summary>
    internal static string CardHeading(Activity activity, ActivitiesSectionData data)
    {
        ArgumentNullException.ThrowIfNull(activity);
        ArgumentNullException.ThrowIfNull(data);
        return $"#{activity.Id.ToString(CultureInfo.InvariantCulture)} · {StateLabel(activity, data)} · encounter " +
               EncounterDate.Label(activity.ObservedOn, activity.ObservedOnSource == ObservationDateSource.Declared);
    }

    private static string StateLabel(Activity activity, ActivitiesSectionData data)
        => PinnedWorkflows.StateLabel(PinnedWorkflow(activity, data), activity.CurrentState);

    private static Workflow? PinnedWorkflow(Activity activity, ActivitiesSectionData data)
        => data.Workflows.GetValueOrDefault((activity.ActivityTypeId, activity.SchemaVersion));

    /// <summary>
    /// What a form section with nothing in it says (T12 a, csS4): "Nothing recorded: the activity is ‹state›." while the
    /// activity is not in a finished state of its pinned workflow (D44), "Nothing recorded." once it is.
    /// </summary>
    internal static string NothingRecorded(Activity activity, ActivitiesSectionData data)
    {
        ArgumentNullException.ThrowIfNull(activity);
        ArgumentNullException.ThrowIfNull(data);
        return ActivityCompletion.FinishedStates(PinnedWorkflow(activity, data)).Contains(activity.CurrentState)
            ? "Nothing recorded."
            : $"Nothing recorded: the activity is {StateLabel(activity, data)}.";
    }

    /// <summary>
    /// A card (R3-P06): its heading (h3), then each form section's title (h4, 4.5 pt above) and its fields as
    /// "Label: value", the label SemiBold. Kept whole; a card taller than a page moves, then splits, its heading repeated
    /// as "‹heading› (continued)" (cdS9).
    /// </summary>
    private static void ComposeCard(IContainer container, Activity activity, ActivitiesSectionData data)
    {
        var heading = CardHeading(activity, data);
        var parts = Sections(activity, data);
        container.Card().Decoration(decoration =>
        {
            decoration.Before().Column(head =>
            {
                // Tagged (T406) one level under its instrument's h3, though it is set as one: an H4, its form sections H5.
                head.Item().ShowOnce().SemanticHeading4().Text(heading).Style(PdfType.H3);
                head.Item().SkipOnce().SemanticIgnore().Text($"{heading} (continued)").Style(PdfType.H3);
            });
            decoration.Content().Column(column =>
            {
                column.Item().Height(0);
                foreach (var (title, lines) in parts)
                {
                    if (title is not null)
                    {
                        column.Item().PaddingTop(PdfSpace.Half).SemanticHeading5().Text(title).Style(PdfType.H4);
                    }

                    column.Item().PaddingTop(PdfSpace.Quarter).Column(fields =>
                    {
                        fields.Spacing(2);
                        if (lines.Count == 0)
                        {
                            fields.Item().Text(NothingRecorded(activity, data)).Style(PdfType.Small);
                        }

                        foreach (var (label, value) in lines)
                        {
                            fields.Item().Text(text =>
                            {
                                text.DefaultTextStyle(PdfType.Small);
                                text.Span($"{label}:").SemiBold();
                                text.Span($" {value}");
                            });
                        }
                    });
                }
            });
        });
    }

    /// <summary>
    /// The card's parts: each section of the pinned schema with its fields that hold a value, as the page prints them (a
    /// section with none says so, T12 a); or, where the pin has no schema that parses, one untitled part of the stored
    /// data as stored, and none when nothing is stored.
    /// </summary>
    internal static IReadOnlyList<(string? Title, IReadOnlyList<(string Label, string Value)> Lines)> Sections(
        Activity activity, ActivitiesSectionData data)
    {
        ArgumentNullException.ThrowIfNull(activity);
        ArgumentNullException.ThrowIfNull(data);
        var schema = Schema(activity, data);
        var element = Data(activity.DataJson);
        if (schema is null)
        {
            var raw = new List<(string Label, string Value)>();
            if (element is { ValueKind: JsonValueKind.Object } stored)
            {
                foreach (var property in stored.EnumerateObject())
                {
                    if (FormatJsonValue(property.Value) is { } value && !string.IsNullOrWhiteSpace(value))
                    {
                        raw.Add((property.Name, value));
                    }
                }
            }

            return raw.Count == 0 ? [] : [(null, raw)];
        }

        var parts = new List<(string? Title, IReadOnlyList<(string Label, string Value)> Lines)>();
        foreach (var section in schema.Sections)
        {
            var lines = new List<(string Label, string Value)>();
            if (element is { ValueKind: JsonValueKind.Object } values)
            {
                foreach (var field in section.Fields)
                {
                    var value = FieldValueText(field, values, data.RungLabels, data.FieldReferences, activity.ActivityType?.Key);
                    if (!string.IsNullOrWhiteSpace(value))
                    {
                        lines.Add((field.Label, value));
                    }
                }
            }

            parts.Add((section.Title, lines));
        }

        return parts;
    }

    /// <summary>
    /// The levels the cards print, by scale (T6, Q23, csS2): each scale field's stored ordinal that names a rung of the
    /// scale it resolves to. A campaign's evidence record prints none (its line carries no field). One key per scale,
    /// ordered by its name, then its id.
    /// </summary>
    internal static IReadOnlyList<(PortfolioLevelScale Scale, IReadOnlyCollection<string> Labels)> PrintedLevels(
        ActivitiesSectionData data)
    {
        ArgumentNullException.ThrowIfNull(data);
        if (data.Levels is not { } levels)
        {
            return [];
        }

        var printed = new Dictionary<int, HashSet<string>>();
        foreach (var activity in data.Activities.Where(activity => !IsEvidenceRecord(activity)))
        {
            if (Schema(activity, data) is not { } schema ||
                Data(activity.DataJson) is not { ValueKind: JsonValueKind.Object } values)
            {
                continue;
            }

            foreach (var field in schema.Sections.SelectMany(section => section.Fields).Where(field => field.Type == FieldType.Scale))
            {
                if (values.TryGetProperty(field.Key, out var element) &&
                    element.ValueKind is JsonValueKind.Number or JsonValueKind.String &&
                    int.TryParse(FormatJsonValue(element), NumberStyles.Integer, CultureInfo.InvariantCulture, out var order) &&
                    data.RungLabels.ResolveScaleKey(field.ScaleKey) is { } scaleId &&
                    data.RungLabels.Find(scaleId, order) is { } label)
                {
                    if (!printed.TryGetValue(scaleId, out var labels))
                    {
                        printed[scaleId] = labels = new HashSet<string>(StringComparer.Ordinal);
                    }

                    labels.Add(label);
                }
            }
        }

        var keys = new List<(PortfolioLevelScale Scale, IReadOnlyCollection<string> Labels)>();
        foreach (var (scaleId, labels) in printed)
        {
            if (levels.For(scaleId) is { } scale)
            {
                keys.Add((scale, labels));
            }
        }

        return keys
            .OrderBy(key => key.Scale.Name, ReportOrder.Text)
            .ThenBy(key => key.Scale.Id)
            .ToList();
    }

    private static FormSchema? Schema(Activity activity, ActivitiesSectionData data)
    {
        if (!data.SchemaVersions.TryGetValue((activity.ActivityTypeId, activity.SchemaVersion), out var version))
        {
            return null;
        }

        try
        {
            return FormSchemaParser.Parse(version.SchemaJson);
        }
        catch
        {
            return null;
        }
    }

    private static JsonElement? Data(string dataJson)
    {
        try
        {
            return JsonDocument.Parse(dataJson).RootElement;
        }
        catch
        {
            // Malformed JSON: nothing to print.
            return null;
        }
    }

    /// <summary>
    /// A field's stored value as the page prints it: a scale's ordinal as its rung, a chosen option by its label,
    /// several by theirs, anything else as stored (T100, T191).
    /// </summary>
    /// <remarks>
    /// <para>
    /// A Scale field holds the ordinal, which is the comparison key and not the rung, so the rung the College prints comes
    /// first (T100). It is read from the stored value, whatever JSON kind carries it: the form stores <c>"3"</c>, other
    /// writers <c>3</c>, and the two must print alike. Only when no rung resolves does the option's label, and then the
    /// ordinal itself, stand in, which is the pre-T100 rendering, not a blank.
    /// </para>
    /// <para>
    /// The form shows an option's label and the stored key never; printing the key here would make the export the one
    /// place a committee reads <c>admission_notes</c>. A value no option of the pinned version declares prints as stored.
    /// </para>
    /// <para>
    /// A field storing an id prints as what the id names: an EPA by its code and title, a person by name, a campaign's
    /// evidence record's campaign as the MSF section heads it (T199). There is no form without the references (T199
    /// review), so no caller can print those ids by leaving them out.
    /// </para>
    /// </remarks>
    internal static string? FieldValueText(
        FormField field,
        JsonElement data,
        EntrustmentRungLookup rungLabels,
        PortfolioFieldReferences references,
        string? activityTypeKey)
    {
        if (!data.TryGetProperty(field.Key, out var element))
        {
            return null;
        }

        if (PortfolioFieldReferences.IsReference(field, activityTypeKey))
        {
            return PortfolioFieldReferences.StoredText(element) is { } stored
                ? references.Label(field, activityTypeKey, stored)
                : null;
        }

        if (field.Type == FieldType.Scale &&
            element.ValueKind is JsonValueKind.Number or JsonValueKind.String &&
            int.TryParse(FormatJsonValue(element), NumberStyles.Integer, CultureInfo.InvariantCulture, out var order))
        {
            var ordinal = order.ToString(CultureInfo.InvariantCulture);
            return rungLabels.Find(rungLabels.ResolveScaleKey(field.ScaleKey), order) ?? field.LabelFor(ordinal);
        }

        if (field.Options.Count == 0)
        {
            return FormatJsonValue(element);
        }

        return element.ValueKind switch
        {
            JsonValueKind.String => field.LabelFor(element.GetString() ?? string.Empty),
            JsonValueKind.Array => string.Join(
                ", ",
                element.EnumerateArray().Select(item => item.ValueKind == JsonValueKind.String
                    ? field.LabelFor(item.GetString() ?? string.Empty)
                    : item.GetRawText())),
            _ => FormatJsonValue(element)
        };
    }

    private static string? FormatJsonValue(JsonElement element) => element.ValueKind switch
    {
        JsonValueKind.String => element.GetString(),
        JsonValueKind.Number => element.GetRawText(),
        JsonValueKind.True => "Yes",
        JsonValueKind.False => "No",
        JsonValueKind.Array => string.Join(", ", element.EnumerateArray().Select(e => e.GetString() ?? e.GetRawText())),
        JsonValueKind.Null => null,
        _ => element.GetRawText()
    };
}
