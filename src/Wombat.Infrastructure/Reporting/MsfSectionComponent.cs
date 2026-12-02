using System.Globalization;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;
using Wombat.Application.Common.Email;
using Wombat.Application.Features.MultiSourceFeedback;
using Wombat.Domain.Curricula;
using Wombat.Domain.MultiSourceFeedback;

namespace Wombat.Infrastructure.Reporting;

/// <summary>
/// Section 5, the released Multi-Source and learner feedback reports, printed once (Q7): the activities' MSF lines point here.
/// Lane A's (T405, flow 20; R3-P09, P10, X06): M2's lead, each campaign's facts and releaser (cdS12), "Coordinator
/// narrative" (cdN2), and each rating's average on its scale (A3).
/// </summary>
internal static class MsfSectionComponent
{
    public const int Number = 5;
    public const string Name = "msf";
    public const string Heading = "Multi-Source Feedback";
    public const string ContentsTitle = "Multi-Source Feedback";

    /// <summary>The section's lead (M2): what is true of every report printed.</summary>
    public const string Lead =
        "This section holds aggregate reports only. No respondent is named; comments are listed without attribution.";

    /// <summary>The empty section's line (csS14, T19).</summary>
    public static string NoneReleased(string traineeName)
        => $"No Multi-Source Feedback report has been released about {traineeName}.";

    /// <summary>The top of the scale a rating is averaged on (A3): <see cref="MsfRatingScale.Default" />'s, 5.</summary>
    public static int ScaleTop { get; } = MsfRatingScale.Default.Max(point => point.Value);

    /// <summary>The contents line's count: "1 campaign, 8 responses", or "none released".</summary>
    public static string ContentsCount(MsfSectionData data, PortfolioFrameData frame)
    {
        ArgumentNullException.ThrowIfNull(data);
        _ = frame;
        if (data.Reports.Count == 0)
        {
            return "none released";
        }

        var responses = data.Reports.Sum(report => report.TotalResponses);
        return $"{Counted(data.Reports.Count, "campaign", "campaigns")}, {Counted(responses, "response", "responses")}";
    }

    public static void Compose(IContainer container, MsfSectionData data, PortfolioFrameData frame)
    {
        ArgumentNullException.ThrowIfNull(data);
        ArgumentNullException.ThrowIfNull(frame);
        var reports = data.Reports;

        // The heading and the lead never end a page alone: SectionHeading keeps them with the campaign's heading and facts.
        container.SectionHeading(
            Name,
            $"{Number} · {SectionTitle(reports)}",
            // The lead says what is true of every report printed (M2), so a section with none prints its line alone
            // (R3-D05, U04; T405 sweep).
            reports.Count > 0 ? Lead : null,
            content => content.Column(column =>
            {
                if (reports.Count == 0)
                {
                    column.Item().PaddingTop(PdfSpace.Sm).Text(NoneReleased(frame.TraineeName)).Style(PdfType.Body);
                    return;
                }

                foreach (var report in reports)
                {
                    ComposeReport(column, report);
                }
            }));
    }

    /// <summary>What the section holds: multi-source feedback, learner feedback (T164), or both.</summary>
    private static string SectionTitle(IReadOnlyCollection<MsfCampaignAggregateReportDto> reports)
    {
        var hasMsf = reports.Any(report => report.Kind == MsfTemplateKind.Msf);
        var hasLearnerFeedback = reports.Any(report => report.Kind == MsfTemplateKind.LearnerFeedback);

        return (hasMsf, hasLearnerFeedback) switch
        {
            (true, true) => "Multi-Source and Learner Feedback",
            (false, true) => "Learner Feedback",
            _ => "Multi-Source Feedback"
        };
    }

    /// <summary>
    /// An EPA code, saying so when the campaign declared it but recorded no evidence for it. It gives no
    /// reason: a missing evidence row does not show why it is missing (T186).
    /// </summary>
    private static string DescribeCoveredEpa(MsfCoveredEpaDto epa)
        => epa.Recorded ? epa.Code : $"{epa.Code} (not recorded)";

    /// <summary>
    /// One campaign (R3-P09, P10, X06): its heading and facts, its narrative, then each group that cleared the category
    /// threshold, each a block kept whole, so the section splits between blocks and never inside one.
    /// </summary>
    private static void ComposeReport(ColumnDescriptor column, MsfCampaignAggregateReportDto report)
    {
        column.Item().PaddingTop(PdfSpace.Md).KeptWhole().Column(head =>
        {
            head.Item().SemanticHeading3().Text(string.Create(CultureInfo.InvariantCulture, $"{report.TemplateName} · campaign #{report.CampaignId}"))
                .Style(PdfType.H3);

            // T164: learner feedback is run on the same aggregate but is another instrument, and the section prints both.
            if (report.Kind == MsfTemplateKind.LearnerFeedback)
            {
                head.Item().Text(MsfEvidenceKinds.Describe(report.Kind)).Style(PdfType.SmallMuted);
            }

            head.Item().Element(e => RecordFields.Compose(e, Facts(report)));
        });

        if (!string.IsNullOrWhiteSpace(report.CoordinatorNarrative))
        {
            // The built label (cdN2).
            column.Item().PaddingTop(PdfSpace.Half).KeptWhole().Column(narrative =>
            {
                narrative.Item().SemanticHeading4().Text("Coordinator narrative").Style(PdfType.H4);
                narrative.Item().Text(report.CoordinatorNarrative).Style(PdfType.Body);
            });
        }

        // T249: a group below the category threshold is left out, label and count, as the trainee's web copy
        // (/msf/my-reports) leaves it out: an exact count under a group's name is what the threshold hides. One line,
        // printed once, says why the groups printed add up to less than the total, and names none it left out. Unlike
        // the web copy, the PDF prints each printed group's count, so the total less those counts is still the hidden
        // groups' count together, and one hidden group's own. That says at most who took part, never what anyone
        // answered, and it is accepted (DESIGN.md, "The trainee's copies of a released report"; T249 review).
        foreach (var category in report.Categories.Where(category => !category.IsSuppressed))
        {
            column.Item().KeptWhole().CardPart().Element(e => ComposeCategory(e, category));
        }

        if (report.Categories.Any(category => category.IsSuppressed))
        {
            column.Item().PaddingTop(PdfSpace.Sm).Text(SuppressedGroupsLine(report.MinimumCategoryResponses)).Style(PdfType.SmallMuted);
        }
    }

    /// <summary>
    /// The campaign's facts (cdS12): its window, when it closed and was released and by whom, its responses, what it was
    /// evidence for, and, for learner feedback, how many teaching contexts responded.
    /// </summary>
    private static List<(string Label, string Value)> Facts(MsfCampaignAggregateReportDto report)
    {
        var facts = new List<(string Label, string Value)>
        {
            ("Window", $"{EmailWords.Day(report.OpensOn)} to {EmailWords.Day(report.ClosesOn)}")
        };

        if (report.ClosedOn is { } closedOn)
        {
            facts.Add(("Closed", Moment(closedOn)));
        }

        if (report.ReleasedOn is { } releasedOn)
        {
            facts.Add(("Released", report.ReleasedByName is { } by ? $"{Moment(releasedOn)} by {by}" : Moment(releasedOn)));
        }

        facts.Add(("Responses", report.TotalResponses.ToString(CultureInfo.InvariantCulture)));

        // T121: what the campaign was declared evidence for. Printed here as well as on the per-EPA activity records in
        // the activities section, which point here, since nothing else says they came from this campaign.
        if (report.CoveredEpas.Count > 0)
        {
            facts.Add(("Evidence for", string.Join(", ", report.CoveredEpas.Select(DescribeCoveredEpa))));
        }

        // T164: EPA 15's "at least two teaching contexts" is counted here, and reported rather than judged. The count only:
        // the portfolio is the trainee's, and a context's name beside a handful of answers can say which learner wrote which.
        if (report.TeachingContextCount is int contextCount)
        {
            facts.Add(("Teaching contexts", contextCount.ToString(CultureInfo.InvariantCulture)));
        }

        return facts;
    }

    /// <summary>A moment as the campaign's facts print it: "2026-11-29 07:16 SAST".</summary>
    private static string Moment(DateTime utc)
        => $"{EmailWords.Day(ProgrammeCalendar.DateOf(DateTime.SpecifyKind(utc, DateTimeKind.Utc)))} {EmailWords.Time(utc)}";

    /// <summary>
    /// Why a report's groups add up to less than its total: some were below the category threshold. Says how many a group
    /// needed, never which group or how many it had (T249).
    /// </summary>
    internal static string SuppressedGroupsLine(int minimumCategoryResponses)
        => $"Respondent groups with fewer than {Counted(minimumCategoryResponses, "response", "responses")} are not " +
           "shown, to protect the respondents’ anonymity.";

    /// <summary>A count with its noun, singular at one: "1 response", "2 responses" (T249).</summary>
    private static string Counted(int count, string one, string many)
        => $"{count.ToString(CultureInfo.InvariantCulture)} {(count == 1 ? one : many)}";

    /// <summary>A group that cleared the category threshold: "Consultant · 3 responses", then its answers.</summary>
    private static void ComposeCategory(IContainer container, MsfCategoryAggregateDto category)
    {
        container.Column(column =>
        {
            // By the group's label, never its key (T225): "Peer doctor", not "PeerDoctor".
            column.Item().SemanticHeading4().Text($"{MsfRespondentCategories.Describe(category.Category)} · {Counted(category.ResponseCount, "response", "responses")}")
                .Style(PdfType.H4);

            column.Item().PaddingTop(PdfSpace.Quarter).Column(lines =>
            {
                lines.Spacing(2);
                foreach (var question in category.Questions)
                {
                    ComposeQuestion(lines, question);
                }
            });
        });
    }

    /// <summary>
    /// A prompt as a label: a colon after it unless it already ends a sentence or a clause (T369, T270), so "Rates the trainee's
    /// overall professional performance." prints as written, never "performance.:", and "Judgement" as "Judgement:".
    /// </summary>
    internal static string Labelled(string prompt)
    {
        var trimmed = prompt.TrimEnd();
        return trimmed.Length > 0 && trimmed[^1] is '.' or '?' or '!' or ':' or ';' or '…'
            ? trimmed
            : $"{trimmed}:";
    }

    /// <summary>"Average 4.0 of 5" (A3): the mean to one place, invariant, so an export is the same bytes on any host (T078).</summary>
    internal static string Average(double mean)
        => $"Average {mean.ToString("F1", CultureInfo.InvariantCulture)} of {ScaleTop.ToString(CultureInfo.InvariantCulture)}";

    private static void ComposeQuestion(ColumnDescriptor lines, MsfQuestionAggregateDto question)
    {
        if (question.Scale is not null)
        {
            lines.Item().Text(text =>
            {
                text.DefaultTextStyle(PdfType.Small);
                text.Span($"{Labelled(question.Prompt)} ");
                text.Span(Average(question.Scale.Average)).SemiBold();
                text.Span($" ({Counted(question.Scale.ResponseCount, "rating", "ratings")})");
            });
        }
        else if (question.Comments.Count > 0)
        {
            lines.Item().Text(Labelled(question.Prompt)).Style(PdfType.Label);
            foreach (var comment in question.Comments)
            {
                lines.Item().Text($"— {comment}").Style(PdfType.Small);
            }
        }
    }
}
