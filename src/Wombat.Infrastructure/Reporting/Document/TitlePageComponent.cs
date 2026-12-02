using System.Globalization;
using QuestPDF.Elements;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;
using Wombat.Application.Common.Email;
using Wombat.Application.Features.Curricula.Quota;
using Wombat.Domain.DataRights;
using Wombat.Domain.Identity;

namespace Wombat.Infrastructure.Reporting;

/// <summary>One line of the title page's contents: the section's number, anchor, title and count.</summary>
internal sealed record ContentsEntry(int Number, string SectionName, string Title, string Count);

/// <summary>
/// Page 1 of the portfolio and of the data-export summary (T405, flow 20, R3-P01, D01, U01, X01, X02, X07a, X07d; Spec-2
/// § 6, Spec-3 § 9): the issuer, the eyebrow, the name, the programme line and sentence, the summary's request box, the
/// facts from "Record as on", the contents with each section's page, and "Checking this file" at the body's foot. Replaces
/// the cover and the summary page.
/// </summary>
internal static class TitlePageComponent
{
    /// <summary>"Portfolio", or the summary's "Portfolio · data export" (T20).</summary>
    public static string DocumentName(PortfolioFrameData frame)
        => frame.IsSummary ? "Portfolio · data export" : "Portfolio";

    /// <summary>The PDF's metadata title (T21): "‹name› · Portfolio · ‹institution›".</summary>
    public static string MetadataTitle(PortfolioFrameData frame)
        => frame.InstitutionName is { } institution
            ? $"{frame.TraineeName} · {DocumentName(frame)} · {institution}"
            : $"{frame.TraineeName} · {DocumentName(frame)}";

    public static void Compose(IContainer container, PortfolioFrameData frame, IReadOnlyList<ContentsEntry> contents)
    {
        ArgumentNullException.ThrowIfNull(frame);
        ArgumentNullException.ThrowIfNull(contents);

        container.Column(column =>
        {
            var gap = 0f;
            if (frame.InstitutionName is { } institution)
            {
                column.Item().Text(institution).Style(PdfType.Issuer);
                gap = PdfSpace.Xxl;
            }

            // Upper-cased in code with the invariant culture, never by a style (dsS6).
            column.Item().PaddingTop(gap).Text(DocumentName(frame).ToUpperInvariant()).Style(PdfType.Eyebrow);
            column.Item().PaddingTop(PdfSpace.Sm).SemanticHeading1().Text(frame.TraineeName).Style(PdfType.TitleName);

            if (ProgrammeLine(frame) is { } programmeLine)
            {
                column.Item().PaddingTop(PdfSpace.Sm).Text(programmeLine).Style(PdfType.ProgrammeLine);
            }

            column.Item().PaddingTop(PdfSpace.Lg).Text(ProgrammeSentence(frame)).Style(PdfType.ProgrammeSentence);

            if (RequestSentence(frame) is { } request)
            {
                column.Item().PaddingTop(PdfSpace.Lg).Box().Text(request).Style(PdfType.Body);
            }

            column.Item().PaddingTop(PdfSpace.Lg).Element(facts => ComposeFacts(facts, frame));
            column.Item().PaddingTop(PdfSpace.Xl).Element(table => ComposeContents(table, contents));
            column.Item().Dynamic(new CheckingBoxPlacement(box => ComposeCheckingBox(box, frame)));
        });
    }

    /// <summary>"Paediatric EPA Curriculum (11.1) · Paediatrics / Paediatrics"; null with no programme (T27).</summary>
    internal static string? ProgrammeLine(PortfolioFrameData frame)
    {
        if (frame.ProgrammeName is not { } programme)
        {
            return null;
        }

        var field = string.Join(" / ", new[] { frame.SpecialityName, frame.SubSpecialityName }.OfType<string>());
        return field.Length == 0 ? programme : $"{programme} · {field}";
    }

    /// <summary>
    /// The programme sentence (T3, T27, M1): running, "On ‹long date›, ‹name› is in training year ‹n› of the programme,
    /// which started on ‹long date›."; completed, "‹name› completed the programme on ‹long date›, in training year ‹n›.";
    /// withdrawn, "‹name›’s programme was ended without being completed on ‹long date›, in training year ‹n›."; none, "No
    /// training programme is on record for ‹name›."
    /// </summary>
    internal static string ProgrammeSentence(PortfolioFrameData frame)
    {
        var name = frame.TraineeName;
        if (!frame.HasProgramme || frame.ProgrammeStartDate is not { } start)
        {
            return $"No training programme is on record for {name}.";
        }

        switch (frame.Programme.State)
        {
            case PortfolioProgrammeState.Active:
                return TraineeProfile.StageOn(start, frame.RecordDay) is { } year
                    ? $"On {QuotaText.LongDate(frame.RecordDay)}, {name} is in training year {Number(year)} of the programme, which started on {QuotaText.LongDate(start)}."
                    : $"On {QuotaText.LongDate(frame.RecordDay)}, {name}’s programme has not started; it starts on {QuotaText.LongDate(start)}.";
            case PortfolioProgrammeState.Completed when frame.Programme.EndedOn is { } completed:
                return $"{name} completed the programme on {QuotaText.LongDate(completed)}{YearOn(start, completed)}.";
            case PortfolioProgrammeState.Completed:
                return $"{name} completed the programme.";
            case PortfolioProgrammeState.Inactive when frame.Programme.EndedOn is { } ended:
                return $"{name}’s programme was ended without being completed on {QuotaText.LongDate(ended)}{YearOn(start, ended)}.";
            default:
                return $"{name}’s programme was ended without being completed.";
        }

        static string YearOn(DateOnly start, DateOnly day)
            => TraineeProfile.StageOn(start, day) is { } year ? $", in training year {Number(year)}" : string.Empty;
    }

    /// <summary>
    /// The summary's request box (cdS4, csN11): "Part of ‹name›’s data export: the ‹Access | Export› request made ‹date›
    /// ‹HH:mm› SAST. It is the data-export summary of the whole record, with no period, beside data-export.json in the
    /// same download." Null for a portfolio.
    /// </summary>
    internal static string? RequestSentence(PortfolioFrameData frame)
    {
        if (frame.DataExportRequest is not { } request)
        {
            return null;
        }

        var kind = request.Type == DataRightsRequestType.Access ? "Access" : "Export";
        var made = $"{EmailWords.Day(Domain.Curricula.ProgrammeCalendar.DateOf(Utc(request.RequestedOnUtc)))} {EmailWords.Time(request.RequestedOnUtc)}";
        return $"Part of {frame.TraineeName}’s data export: the {kind} request made {made}. It is the data-export summary of " +
               "the whole record, with no period, beside data-export.json in the same download.";
    }

    /// <summary>The facts, from "Record as on" (M1, A1, csN1, Q23), each label muted in a 132 pt column.</summary>
    internal static IReadOnlyList<(string Label, string Value)> Facts(PortfolioFrameData frame)
    {
        var facts = new List<(string, string)> { ("Record as on", EmailWords.Day(frame.RecordDay)) };

        if (frame.HasProgramme && frame.ProgrammeStartDate is { } start)
        {
            facts.Add(("Programme dates", ProgrammeDates(frame, start)));
        }
        else
        {
            facts.Add(("Programme", "None on record"));
        }

        facts.Add(("Activities in this file", ActivitiesInFile(frame)));
        facts.Add(("Not limited by the period", "STARs, committee decisions and Multi-Source Feedback"));

        if (frame.HasProgramme)
        {
            var scale = string.Join(" · ", new[] { frame.CollegeName, frame.DefaultScaleName }.OfType<string>());
            if (scale.Length > 0)
            {
                facts.Add(("EPAs and entrustment scale", scale));
            }

            if (frame.InstitutionName is { } institution)
            {
                facts.Add(("Issued by", institution));
            }
        }

        return facts;
    }

    private static string ProgrammeDates(PortfolioFrameData frame, DateOnly start)
    {
        var ended = frame.Programme.EndedOn;
        var (dates, state, yearDay) = frame.Programme.State switch
        {
            PortfolioProgrammeState.Active => ($"From {EmailWords.Day(start)}", "Running", (DateOnly?)frame.RecordDay),
            PortfolioProgrammeState.Completed => (Span(start, ended), "Completed", ended),
            _ => (Span(start, ended), "Ended without completion", ended)
        };

        var year = yearDay is { } day && TraineeProfile.StageOn(start, day) is { } stage
            ? $" · training year {Number(stage)}"
            : string.Empty;
        return $"{dates} · {state}{year}";

        static string Span(DateOnly start, DateOnly? end)
            => end is { } last ? $"{EmailWords.Day(start)} to {EmailWords.Day(last)}" : $"From {EmailWords.Day(start)}";
    }

    /// <summary>"Encounters from 2023-01-15 to 2026-11-29", one end alone, or "Every activity on record" (S1, csN1).</summary>
    internal static string ActivitiesInFile(PortfolioFrameData frame) => (frame.FromDate, frame.ToDate) switch
    {
        ({ } from, { } to) => $"Encounters from {EmailWords.Day(from)} to {EmailWords.Day(to)}",
        ({ } from, null) => $"Encounters from {EmailWords.Day(from)}",
        (null, { } to) => $"Encounters up to {EmailWords.Day(to)}",
        _ => "Every activity on record"
    };

    /// <summary>
    /// "Checking this file"'s first sentence (csN7, M1): the portfolio's "… check that Wombat produced it, …", the
    /// summary's "… produced this data-export summary, …".
    /// </summary>
    internal static string CheckingSentence(PortfolioFrameData frame)
        => $"Anyone holding this file can check that Wombat produced {(frame.IsSummary ? "this data-export summary" : "it")}, " +
           "without an account: compute the file’s SHA-256 on your computer and enter it at " +
           $"{PdfFooterComponent.VerifyAddress(frame.BaseUrl)}. One changed byte changes the whole hash, and no match is found. " +
           "A match shows the file is unchanged since Wombat produced it; it does not show that anything in it is still current.";

    /// <summary>The IdsNote (M3 a, c): names the institution that can say whose the ids are, or asks the sender.</summary>
    internal static string IdsNote(PortfolioFrameData frame)
        => frame.InstitutionName is { } institution
            ? $"Wombat’s Verify page names people by their user ids, not by name; {institution} can say whose they are."
            : "Wombat’s Verify page names people by their user ids, not by name. Ask the person who sent you this file whose they are.";

    /// <summary>The checking box's closing sentence (T16, M3).</summary>
    public const string EveryCopy = "Every copy of this file checks the same way. A later export may be a different file, and checks on its own.";

    private static void ComposeFacts(IContainer container, PortfolioFrameData frame)
        => container.SemanticTable().Table(table =>
        {
            table.ColumnsDefinition(columns =>
            {
                columns.ConstantColumn(PdfSpace.ColumnFact + PdfSpace.Md);
                columns.RelativeColumn();
            });

            var first = true;
            foreach (var (label, value) in Facts(frame))
            {
                var top = first ? 0 : PdfSpace.Xs;
                first = false;
                table.Cell().SemanticHorizontalHeader().PaddingTop(top).PaddingRight(PdfSpace.Md).Text(label).Style(PdfType.Body.FontColor(PdfPalette.Muted));
                table.Cell().PaddingTop(top).Text(value).Style(PdfType.Body);
            }
        });

    private static void ComposeContents(IContainer container, IReadOnlyList<ContentsEntry> contents)
        => container.Column(column =>
        {
            column.Item().PaddingBottom(PdfSpace.Xs).SemanticHeading2().Text("Contents").Style(PdfType.H2);
            column.Item().SemanticTableOfContents().Column(list =>
            {
                foreach (var entry in contents)
                {
                    // Tagged (T406): a TOCI holding a Link whose alternative text says where it goes.
                    list.Item().PaddingTop(PdfSpace.Xs).SemanticTableOfContentsItem()
                        .SemanticLink($"Go to section {Number(entry.Number)}, {entry.Title}").SectionLink(entry.SectionName).Row(row =>
                    {
                        row.ConstantItem(PdfSpace.ColumnNumber).Text(Number(entry.Number)).Style(PdfType.Body);
                        row.ConstantItem(PdfSpace.Sm);
                        row.RelativeItem().Text(text =>
                        {
                            text.DefaultTextStyle(PdfType.Body);
                            text.Span($"{entry.Title} · ");
                            text.Span(entry.Count).FontColor(PdfPalette.Muted);
                        });
                        row.ConstantItem(PdfSpace.Sm);
                        // Source Sans 3's default digits are tabular (every digit's advance is equal; measured, dsS6), so the
                        // right-aligned column lines up with no OpenType feature.
                        row.ConstantItem(PdfSpace.ColumnPage).AlignRight().Text(text =>
                        {
                            text.DefaultTextStyle(PdfType.Body);
                            text.BeginPageNumberOfSection(entry.SectionName);
                        });
                    });
                }
            });
        });

    private static void ComposeCheckingBox(IContainer container, PortfolioFrameData frame)
        => container.Box().Column(column =>
        {
            // An H2 to the tags (T406): a part of the title page beside the contents, not under them.
            column.Item().SemanticHeading2().Text("Checking this file").Style(PdfType.H3);
            column.Item().PaddingTop(PdfSpace.Sm).Text(CheckingSentence(frame)).Style(PdfType.Body);
            column.Item().PaddingTop(PdfSpace.Sm).Text(text =>
            {
                text.DefaultTextStyle(PdfType.Small);
                text.Span("Windows: ");
                text.Span("certutil -hashfile ‹file› SHA256").Style(PdfType.Mono);
                text.Span(", or in PowerShell ");
                text.Span("Get-FileHash ‹file›").Style(PdfType.Mono);
            });
            column.Item().Text(text =>
            {
                text.DefaultTextStyle(PdfType.Small);
                text.Span("macOS: ");
                text.Span("shasum -a 256 ‹file›").Style(PdfType.Mono);
                text.Span(" · Linux: ");
                text.Span("sha256sum ‹file›").Style(PdfType.Mono);
            });
            column.Item().PaddingTop(PdfSpace.Sm).Text(EveryCopy).Style(PdfType.Body);
            column.Item().PaddingTop(PdfSpace.Sm).Text(IdsNote(frame)).Style(PdfType.SmallMuted);
        });

    private static string Number(int value) => value.ToString(CultureInfo.InvariantCulture);

    private static DateTime Utc(DateTime value)
        => value.Kind == DateTimeKind.Utc ? value : DateTime.SpecifyKind(value, DateTimeKind.Utc);

    /// <summary>
    /// "Checking this file" at the body's foot of page 1, kept whole; when it cannot fit under the contents it moves, whole,
    /// to the top of page 2, never shrunk or cut (dsS1, R3-X07a, X07d). Either way page 1 ends here, so section 1 begins
    /// page 2 (under the box when it moved there).
    /// </summary>
    private sealed class CheckingBoxPlacement(Action<IContainer> box) : IDynamicComponent<int>
    {
        /// <summary>0 on page 1; 1 once the box has been sent on to page 2.</summary>
        public int State { get; set; }

        public DynamicComponentComposeResult Compose(DynamicContext context)
        {
            var available = context.AvailableSize;
            if (State == 0)
            {
                var measured = context.CreateElement(element => element.Width(available.Width).Element(box));
                if (measured.Size.Height + PdfSpace.Lg <= available.Height)
                {
                    return new DynamicComponentComposeResult
                    {
                        Content = context.CreateElement(element =>
                            element.Width(available.Width).Height(available.Height).AlignBottom().Element(box)),
                        HasMoreContent = false
                    };
                }

                State = 1;
                return new DynamicComponentComposeResult
                {
                    Content = context.CreateElement(element => element.Width(available.Width).Height(available.Height)),
                    HasMoreContent = true
                };
            }

            return new DynamicComponentComposeResult
            {
                Content = context.CreateElement(element =>
                    element.Width(available.Width).PaddingBottom(PdfSpace.Xl).Element(box)),
                HasMoreContent = false
            };
        }
    }
}
