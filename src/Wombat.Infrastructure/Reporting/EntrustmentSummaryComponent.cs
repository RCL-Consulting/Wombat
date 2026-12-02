using System.Globalization;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;
using Wombat.Application.Common.Email;
using Wombat.Application.Features.EntrustmentDecisions;
using Wombat.Domain.EntrustmentDecisions;

namespace Wombat.Infrastructure.Reporting;

/// <summary>
/// Section 1, the trainee's Statements of Awarded Responsibility (STARs): the entrustment decisions issued by committee
/// reviews, the headline outcome of a graduation portfolio (F-5-2 / T077). Lane A's (T405, flow 20; R3-P02, D02, U02, X05,
/// X07b): two tables, "In force on ‹day› (n)" and "No longer in force (n)", each with a STAR column (T7, csS1) and a level
/// key per scale (Q23), by the status on the record day (cdS7).
/// </summary>
internal static class EntrustmentSummaryComponent
{
    public const int Number = 1;
    public const string Name = "stars";
    public const string Heading = "Statements of Awarded Responsibility";
    public const string ContentsTitle = "Statements of Awarded Responsibility (STARs)";

    /// <summary>The section's lead, which defines the term (csS10).</summary>
    public const string Lead =
        "Statements of Awarded Responsibility (STARs) are the committee’s decisions about what the registrar is entrusted with. Each has its own certificate.";

    /// <summary>The lead of the second table (T7).</summary>
    public const string NoLongerInForceLead =
        "STARs that were superseded, revoked or passed their expiry stay on the record. None of them authorises anything.";

    /// <summary>
    /// The contents line's count (M1, T2): "15 in force on 2026-11-29, 1 no longer in force"; "none issued" for a record with
    /// no STAR. The in-force count carries the record day, a present-tense state; the other never returns, so it has none.
    /// </summary>
    public static string ContentsCount(StarsSectionData data, PortfolioFrameData frame)
    {
        ArgumentNullException.ThrowIfNull(data);
        ArgumentNullException.ThrowIfNull(frame);
        if (data.Stars.Count == 0)
        {
            return "none issued";
        }

        var inForce = $"{Count(data.InForce.Count)} in force on {EmailWords.Day(frame.RecordDay)}";
        var gone = data.NoLongerInForce.Count;
        return gone == 0 ? inForce : $"{inForce}, {Count(gone)} no longer in force";
    }

    /// <summary>"In force on 2026-11-29 (15)" (M1).</summary>
    public static string InForceHeading(int count, DateOnly recordDay)
        => $"In force on {EmailWords.Day(recordDay)} ({Count(count)})";

    /// <summary>"No longer in force (1)": no day, since a STAR no longer in force never returns.</summary>
    public static string NoLongerInForceHeading(int count) => $"No longer in force ({Count(count)})";

    /// <summary>The empty section's line (csS14, T19).</summary>
    public static string NoneIssued(string traineeName) => $"No Statement of Awarded Responsibility has been issued to {traineeName}.";

    /// <summary>
    /// A superseded STAR's "What happened" (T7, cdS10): StarWording's "Superseded by STAR #18, issued 2026-11-29, at level 5."
    /// then, since this table has no Issued or Decided at column, where it came from and how long it would have run:
    /// "Issued 2026-11-29 at review #1; it would have expired on 2026-12-19." The second clause only when the successor was
    /// issued on or before its last day (cdN12's rule); with no expiry, "Issued 2026-11-29 at review #1."
    /// </summary>
    public static string SupersededLine(
        int? successorId,
        DateOnly? successorIssuedOn,
        string? successorLevel,
        DateOnly issuedOn,
        int reviewId,
        DateOnly? expiresOn)
    {
        var superseded = successorId is { } id
            ? StarWording.Superseded(id, successorIssuedOn, successorLevel)
            : "Superseded.";
        var issued = string.Create(CultureInfo.InvariantCulture, $"Issued {EmailWords.Day(issuedOn)} at review #{reviewId}");
        var expiry = expiresOn is { } lastDay && (successorIssuedOn is null || successorIssuedOn <= lastDay)
            ? $"; it would have expired on {EmailWords.Day(lastDay)}."
            : ".";
        return $"{superseded} {issued}{expiry}";
    }

    public static void Compose(IContainer container, StarsSectionData data, PortfolioFrameData frame)
    {
        ArgumentNullException.ThrowIfNull(data);
        ArgumentNullException.ThrowIfNull(frame);

        container.SectionHeading(Name, $"{Number} · {Heading}", Lead, content => content.Column(column =>
        {
            if (data.Stars.Count == 0)
            {
                column.Item().PaddingTop(PdfSpace.Sm).Text(NoneIssued(frame.TraineeName)).Style(PdfType.Body);
                return;
            }

            var inForce = data.InForce;
            column.Item().PaddingTop(PdfSpace.Md).SemanticHeading3().Text(InForceHeading(inForce.Count, frame.RecordDay)).Style(PdfType.H3);
            if (inForce.Count > 0)
            {
                column.Item().PaddingTop(PdfSpace.Sm).Element(e => InForceTable(e, inForce));
                Keys(column, inForce, data.Levels);
            }

            var gone = data.NoLongerInForce;
            if (gone.Count > 0)
            {
                column.Item().PaddingTop(PdfSpace.Lg).SemanticHeading3().Text(NoLongerInForceHeading(gone.Count)).Style(PdfType.H3);
                column.Item().PaddingTop(PdfSpace.Sm).Text(NoLongerInForceLead).Style(PdfType.SmallMuted);
                column.Item().PaddingTop(PdfSpace.Sm).Element(e => NoLongerInForceTable(e, gone));
                Keys(column, gone, data.Levels);
            }
        }));
    }

    private static void InForceTable(IContainer container, IReadOnlyList<StarRow> stars)
        => container.SemanticTable().Table(table =>
        {
            InForceColumns(table);

            table.Header(header =>
            {
                foreach (var label in new[] { "STAR", "EPA", "Title", "Level", "Issued", "Expires", "Decided at" })
                {
                    header.Cell().TableHeaderCell().Text(label);
                }
            });

            // Each row kept whole: a title on two lines never leaves its STAR's other cells behind (T405 sweep).
            foreach (var star in stars)
            {
                table.KeptRow(7, InForceColumns, row =>
                {
                    row.Cell().TableCell().Text(StarNumber(star.Id));
                    row.Cell().TableCell().Text(star.EpaCode).Style(PdfType.Label);
                    row.Cell().TableCell().Text(star.EpaTitle);
                    row.Cell().TableCell().Text(star.Level);
                    row.Cell().TableCell().Text(EmailWords.Day(star.IssuedOn));
                    row.Cell().TableCell().Text(star.ExpiresOn is { } expires ? EmailWords.Day(expires) : "No expiry");
                    row.Cell().TableCell().Text(string.Create(CultureInfo.InvariantCulture, $"review #{star.ReviewId}"));
                });
            }
        });

    /// <summary>R3-P02's columns (T7: the STAR column 33 pt).</summary>
    private static void InForceColumns(TableDescriptor table)
        => table.ColumnsDefinition(columns =>
        {
            columns.ConstantColumn(PdfSpace.ColumnStar);
            columns.ConstantColumn(54);
            columns.RelativeColumn();
            columns.ConstantColumn(30);
            columns.ConstantColumn(54);
            columns.ConstantColumn(48);
            columns.ConstantColumn(54);
        });

    private static void NoLongerInForceTable(IContainer container, IReadOnlyList<StarRow> stars)
        => container.SemanticTable().Table(table =>
        {
            NoLongerInForceColumns(table);

            table.Header(header =>
            {
                foreach (var label in new[] { "STAR", "EPA", "Level", "Status", "Since", "What happened" })
                {
                    header.Cell().TableHeaderCell().Text(label);
                }
            });

            foreach (var star in stars)
            {
                table.KeptRow(6, NoLongerInForceColumns, row =>
                {
                    row.Cell().TableCell().Text(StarNumber(star.Id));
                    row.Cell().TableCell().Text(star.EpaCode).Style(PdfType.Label);
                    row.Cell().TableCell().Text(star.Level);
                    row.Cell().TableCell().Text(StatusWord(star.Status));
                    row.Cell().TableCell().Text(star.Since is { } since ? EmailWords.Day(since) : "—");
                    row.Cell().TableCell().Text(star.WhatHappened);
                });
            }
        });

    private static void NoLongerInForceColumns(TableDescriptor table)
        => table.ColumnsDefinition(columns =>
        {
            columns.ConstantColumn(PdfSpace.ColumnStar);
            columns.ConstantColumn(54);
            columns.ConstantColumn(30);
            columns.ConstantColumn(60);
            columns.ConstantColumn(54);
            columns.RelativeColumn();
        });

    /// <summary>One key per scale the table prints (Q23), each listing only the levels it prints, highest first (T6).</summary>
    private static void Keys(ColumnDescriptor column, IReadOnlyList<StarRow> stars, PortfolioLevelScales? levels)
    {
        if (levels is null)
        {
            return;
        }

        var scales = stars
            .Select(star => star.ScaleId)
            .Distinct()
            .Select(levels.For)
            .OfType<PortfolioLevelScale>()
            .OrderBy(scale => scale.Name, ReportOrder.Text)
            .ThenBy(scale => scale.Id);
        foreach (var scale in scales)
        {
            var printed = stars.Where(star => star.ScaleId == scale.Id).Select(star => star.Level).ToHashSet(StringComparer.Ordinal);
            column.Item().LevelKey(scale, printed);
        }
    }

    /// <summary>A status as the table names it: "Superseded", "Revoked", "Expired".</summary>
    private static string StatusWord(EntrustmentDecisionStatus status) => status switch
    {
        EntrustmentDecisionStatus.Active => "Active",
        EntrustmentDecisionStatus.Superseded => "Superseded",
        EntrustmentDecisionStatus.Revoked => "Revoked",
        EntrustmentDecisionStatus.Expired => "Expired",
        _ => status.ToString()
    };

    private static string StarNumber(int id) => string.Create(CultureInfo.InvariantCulture, $"#{id}");

    private static string Count(int n) => n.ToString(CultureInfo.InvariantCulture);
}
