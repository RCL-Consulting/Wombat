using FluentAssertions;
using Wombat.Domain.EntrustmentDecisions;
using Wombat.Domain.Epas;
using Wombat.Infrastructure.Reporting;
using static Wombat.Infrastructure.Tests.Reporting.RecordSectionsStory;

namespace Wombat.Infrastructure.Tests.Reporting;

/// <summary>
/// T405 (flow 20, lane A): section 1, the STARs (R3-P02, D02, U02, X05, X07b). Two tables by the status on the record day
/// (cdS7), each with a STAR column (T7, csS1) and a key per scale it prints (Q23); every status's words (T7, cdS10); the
/// contents line (M1); the empty line (csS14). Read by the portfolio's own loader from the story's record, rendered, and
/// read back from the PDF's text layer against the boards' text.
/// </summary>
[Collection(QuestPdfRenderingCollection.Name)]
public sealed class StarsSectionTests
{
    static StarsSectionTests()
    {
        QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;
    }

    [Fact]
    public async Task DrMolefesSection_PrintsR3P02_WordForWord()
    {
        await using var db = Db();
        MolefeStars(db);
        var data = await LoadAsync(db, Molefe);

        var pdf = await RenderAsync(PortfolioDataFixture.Frame, data.Stars);

        RecordSectionBoards.HasRun(
            RecordSectionBoards.Body(pdf, PortfolioDataFixture.Frame),
            RecordSectionBoards.Lines("R3-P02", "1 · Statements of Awarded Responsibility"),
            "2 · Committee decisions");
    }

    [Fact]
    public async Task TheContentsLine_CountsBothTables_TheInForceOneOnTheRecordDay()
    {
        await using var db = Db();
        MolefeStars(db);
        var data = await LoadAsync(db, Molefe);

        EntrustmentSummaryComponent.ContentsCount(data.Stars, PortfolioDataFixture.Frame)
            .Should().Be("15 in force on 2026-11-29, 1 no longer in force");
        var page = PdfFrameTests.Flat(PdfTextLayer.Pages(await RenderAsync(PortfolioDataFixture.Frame, data.Stars))[0]);
        RecordSectionBoards.Squeeze(page).Should().Contain(RecordSectionBoards.Squeeze(
            "1 Statements of Awarded Responsibility (STARs) · 15 in force on 2026-11-29, 1 no longer in force"));

        EntrustmentSummaryComponent.ContentsCount(new StarsSectionData([]), PortfolioDataFixture.Frame).Should().Be("none issued");
    }

    [Fact]
    public async Task ARevokedStar_IsInTheSecondTable_InTheRevokersWords_R3D02()
    {
        await using var db = Db();
        Star(db, 4, Dlamini, 1, "4", 2);
        var five = Star(db, 5, Dlamini, 2, "3b", 2);
        five.Revoke("Staged on evidence about PAED-001, not PAED-002; to be decided again.", Mokoena, Sast(7, 39));
        db.SaveChanges();
        var data = await LoadAsync(db, Dlamini);
        var frame = PortfolioDataFixture.Frame with
        {
            TraineeName = "Anele Dlamini",
            DataExportRequest = PortfolioDataFixture.SummaryRequest,
            FromDate = null,
            ToDate = null
        };

        var pdf = await RenderAsync(frame, data.Stars);

        RecordSectionBoards.HasRun(
            RecordSectionBoards.Body(pdf, frame),
            RecordSectionBoards.Lines("R3-D02", "1 · Statements of Awarded Responsibility", "2 · Committee decisions"),
            "2 · Committee decisions");
        EntrustmentSummaryComponent.ContentsCount(data.Stars, frame).Should().Be("1 in force on 2026-11-29, 1 no longer in force");
    }

    [Fact]
    public async Task ARecordWithNoStar_PrintsTheSectionWithItsLine_R3U02()
    {
        await using var db = Db();
        var data = await LoadAsync(db, DuPlessis);
        var frame = RecordSectionsStory.Frame("Pieter du Plessis");

        var pdf = await RenderAsync(frame, data.Stars);

        RecordSectionBoards.HasRun(
            RecordSectionBoards.Body(pdf, frame),
            RecordSectionBoards.Lines("R3-U02", "1 · Statements of Awarded Responsibility", "2 · Committee decisions"),
            "2 · Committee decisions");
    }

    /// <summary>
    /// Every status, each in one sentence form (T7, round 2's S5): superseded, revoked, expired by the job, and an Active
    /// STAR whose last day has passed though the job has not run, which reads Expired (cdS7). Since is the successor's issue
    /// day, the revocation's South African day, or the day after the expiry (csN10).
    /// </summary>
    [Fact]
    public async Task EveryStatus_ReadsOnTheRecordDay_WithItsSinceAndItsWords()
    {
        await using var db = Db();
        var superseded = Star(db, 2, Molefe, 10, "4", 1, expiresOn: new DateOnly(2026, 12, 19));
        var successor = Star(db, 18, Molefe, 10, "5", 7);
        superseded.SupersedeBy(successor);
        // Revoked at 23:30 SAST on the 28th: 21:30 UTC, the South African day is the 28th.
        Star(db, 5, Molefe, 2, "3b", 2).Revoke("Staged on the wrong EPA.", Mokoena, new DateTime(2026, 11, 28, 21, 30, 0, DateTimeKind.Utc));
        var expired = Star(db, 20, Molefe, 3, "4", 1, issuedOn: new DateOnly(2026, 1, 10), expiresOn: new DateOnly(2026, 11, 20));
        expired.MarkExpired(new DateTime(2026, 11, 22, 0, 0, 0, DateTimeKind.Utc));
        Star(db, 21, Molefe, 4, "4", 1, issuedOn: new DateOnly(2026, 1, 10), expiresOn: new DateOnly(2026, 11, 28));
        Star(db, 22, Molefe, 6, "4", 1, issuedOn: new DateOnly(2026, 1, 10), expiresOn: D);
        db.SaveChanges();

        var data = await LoadAsync(db, Molefe);

        data.Stars.InForce.Select(star => star.Id).Should().Equal(22, 18);
        data.Stars.NoLongerInForce.Select(star => (star.Id, star.EpaCode, star.Status, star.Since, star.WhatHappened)).Should().Equal(
            (5, "PAED-002", EntrustmentDecisionStatus.Revoked, new DateOnly(2026, 11, 28), "Revoked by Refilwe Mokoena: Staged on the wrong EPA."),
            (20, "PAED-003", EntrustmentDecisionStatus.Expired, new DateOnly(2026, 11, 21), "Its expiry date, 2026-11-20, passed."),
            (21, "PAED-004", EntrustmentDecisionStatus.Expired, D, "Its expiry date, 2026-11-28, passed."),
            (2, "PAED-010", EntrustmentDecisionStatus.Superseded, D,
                "Superseded by STAR #18, issued 2026-11-29, at level 5. Issued 2026-11-29 at review #1; it would have expired on 2026-12-19."));

        var body = RecordSectionBoards.Body(await RenderAsync(PortfolioDataFixture.Frame, data.Stars), PortfolioDataFixture.Frame);
        body.Should().Contain(RecordSectionBoards.Squeeze("No longer in force (4)"))
            .And.Contain(RecordSectionBoards.Squeeze("#21 PAED-004 4 Expired 2026-11-29 Its expiry date, 2026-11-28, passed."));
    }

    [Fact]
    public async Task AStarWhoseLastDayIsTheRecordDay_IsStillInForce_TheNextDayExpired()
    {
        await using var db = Db();
        Star(db, 9, Molefe, 1, "4", 1, issuedOn: new DateOnly(2026, 1, 10), expiresOn: D);
        db.SaveChanges();
        var decisions = db.Set<EntrustmentDecision>().ToList();
        foreach (var decision in decisions)
        {
            db.Entry(decision).Reference(d => d.Epa).Load();
            db.Entry(decision).Reference(d => d.AuthorisedLevel).Load();
        }

        var names = new Dictionary<string, string>();
        PortfolioPdfService.StarRows(decisions, names, D).Single().Status.Should().Be(EntrustmentDecisionStatus.Active);
        var next = PortfolioPdfService.StarRows(decisions, names, D.AddDays(1)).Single();
        next.Status.Should().Be(EntrustmentDecisionStatus.Expired);
        next.Since.Should().Be(D.AddDays(1));
    }

    /// <summary>
    /// Q23: when the STARs' levels are on two scales, each table prints one key per scale it uses, each titled by its scale
    /// and listing only the levels it prints, highest first (T6, Q14).
    /// </summary>
    [Fact]
    public async Task TwoScales_GiveOneKeyPerScale_EachWithOnlyItsPrintedLevels()
    {
        await using var db = Db();
        db.Set<EntrustmentScale>().Add(new EntrustmentScale { Id = 6, Name = "Neonatal ladder" });
        db.Set<EntrustmentLevel>().Add(new EntrustmentLevel { Id = 90, ScaleId = 6, Order = 1, Label = "N1", Description = "Observes." });
        db.Set<EntrustmentLevel>().Add(new EntrustmentLevel { Id = 91, ScaleId = 6, Order = 2, Label = "N2", Description = "Acts alone." });
        Star(db, 1, Molefe, 1, "5", 1);
        var neonatal = EntrustmentDecision.Issue(Molefe, 4, 91, D, null, 1, Zulu, "Entrusted.", Wombat.Tests.Shared.StarEvidence.One());
        typeof(EntrustmentDecision).GetProperty(nameof(EntrustmentDecision.Id))!.SetValue(neonatal, 2);
        db.Set<EntrustmentDecision>().Add(neonatal);
        db.SaveChanges();

        var data = await LoadAsync(db, Molefe);
        var body = RecordSectionBoards.Body(await RenderAsync(PortfolioDataFixture.Frame, data.Stars), PortfolioDataFixture.Frame);

        var keys = RecordSectionBoards.Squeeze(
            "Levels (CPSA Paediatric Entrustment Scale v11.1) 5 Supervises others. The trainee carries the responsibility and can supervise juniors in the activity. " +
            "Levels (Neonatal ladder) N2 Acts alone.");
        body.Should().Contain(keys);
        body.Should().NotContain("N1Observes.").And.NotContain(RecordSectionBoards.Squeeze("4 Unsupervised practice."));
    }

    [Fact]
    public async Task TheSection_IsTheSameBytesTwice_AndPrintsNoGuid()
    {
        await using var db = Db();
        MolefeStars(db);
        var data = await LoadAsync(db, Molefe);

        var pdf = await PdfAssert.SameBytes(() => RenderAsync(PortfolioDataFixture.Frame, data.Stars));
        PdfAssert.NoGuid(PdfTextLayer.Pages(pdf));
        PdfAssert.FontsAre(pdf);
    }
}
