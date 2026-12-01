using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Wombat.Application.Features.Reporting;
using Wombat.Domain.EntrustmentDecisions;
using Wombat.Domain.Reporting;
using Wombat.Infrastructure.Persistence;

namespace Wombat.Application.Tests.Features.Reporting;

/// <summary>
/// The export check (T379, flow 13, S10, T313): a hash is read as certutil and Get-FileHash print it, in either case, with
/// spaces and line breaks in it; what cannot be a SHA-256 hash is refused with its reason before anything is looked up;
/// and a hash exported more than once is answered with its first generation, its count and its last export.
/// </summary>
public sealed class VerifyExportQueryHandlerTests
{
    private const string Hash = "aba6ce7943c20681a22f7bbfd89a51b9e19ff005892e318806c28dd215a6c995";

    [Fact]
    public async Task AHashExportedOnce_IsVerified_AsThatExport()
    {
        await using var db = CreateDb();
        db.Set<PortfolioExport>().Add(Export(new DateTime(2026, 10, 26, 20, 56, 0, DateTimeKind.Utc), "trainee-1"));
        await db.SaveChangesAsync();

        var answer = await Check(db, Hash);

        answer.Refusal.Should().BeNull();
        var export = answer.Export!;
        export.Count.Should().Be(1);
        export.FirstExportedOn.Should().Be(new DateTime(2026, 10, 26, 20, 56, 0, DateTimeKind.Utc));
        export.LastExportedOn.Should().Be(export.FirstExportedOn);
        export.TraineeUserId.Should().Be("trainee-1");
        export.FirstExportedByUserId.Should().Be("trainee-1");
        export.FilterFromDate.Should().Be(new DateOnly(2023, 1, 15));
        export.FilterToDate.Should().Be(new DateOnly(2026, 10, 26));
        export.FileName.Should().Be("portfolio-aba6ce7943c2.pdf");
        export.ContentHash.Should().Be(Hash);
    }

    /// <summary>
    /// Step 5.13: three identical exports. The first is the generation and its exporter the first; the last is the latest
    /// by moment, then by id, whichever order the rows were written in.
    /// </summary>
    [Fact]
    public async Task ThreeIdenticalExports_AreOneAnswer_TheFirstGeneration_TheCount_AndTheLast()
    {
        await using var db = CreateDb();
        var first = new DateTime(2026, 10, 26, 20, 51, 0, DateTimeKind.Utc);
        var last = new DateTime(2026, 10, 26, 20, 52, 0, DateTimeKind.Utc);
        db.Set<PortfolioExport>().AddRange(
            Export(last, "smit"),
            Export(first, "trainee-1"),
            Export(first.AddSeconds(30), "admin"));
        await db.SaveChangesAsync();

        var export = (await Check(db, Hash)).Export!;

        export.Count.Should().Be(3);
        export.FirstExportedOn.Should().Be(first);
        export.FirstExportedByUserId.Should().Be("trainee-1", "the first exporter, not the last");
        export.LastExportedOn.Should().Be(last);
    }

    [Theory]
    [InlineData("ABA6CE7943C20681A22F7BBFD89A51B9E19FF005892E318806C28DD215A6C995")]
    [InlineData("  aba6ce7943c20681a22f7bbfd89a51b9e19ff005892e318806c28dd215a6c995 ")]
    [InlineData("ab a6 ce 79 43 c2 06 81 a2 2f 7b bf d8 9a 51 b9\ne1 9f f0 05 89 2e 31 88 06 c2 8d d2 15 a6 c9 95")]
    [InlineData("ABA6CE7943C20681A22F7BBFD89A51B9\r\n\tE19FF005892E318806C28DD215A6C995")]
    [InlineData("﻿aba6ce7943c20681a22f7bbfd89a51b9​e19ff005892e318806c28dd215a6c995​")]
    public async Task UpperCase_Spaces_AndLineBreaks_Verify(string typed)
    {
        await using var db = CreateDb();
        db.Set<PortfolioExport>().Add(Export(new DateTime(2026, 10, 26, 20, 51, 0, DateTimeKind.Utc), "trainee-1"));
        await db.SaveChangesAsync();

        var answer = await Check(db, typed);

        answer.Refusal.Should().BeNull();
        answer.Export.Should().NotBeNull("Get-FileHash prints upper case and certutil's older form spaces it (T313)");
    }

    [Fact]
    public async Task AWellFormedHashNoExportHas_IsNotFound_AndNotRefused()
    {
        await using var db = CreateDb();
        db.Set<PortfolioExport>().Add(Export(new DateTime(2026, 10, 26, 20, 51, 0, DateTimeKind.Utc), "trainee-1"));
        await db.SaveChangesAsync();

        var answer = await Check(db, "5c171ec5" + Hash[8..]);

        answer.Refusal.Should().BeNull();
        answer.Export.Should().BeNull();
    }

    /// <summary>T313: an export is never deleted by age, so a file exported long ago still verifies.</summary>
    [Fact]
    public async Task AnExportAYearOld_StillVerifies()
    {
        await using var db = CreateDb();
        db.Set<PortfolioExport>().Add(Export(new DateTime(2025, 10, 1, 8, 0, 0, DateTimeKind.Utc), "trainee-1"));
        await db.SaveChangesAsync();

        (await Check(db, Hash)).Export.Should().NotBeNull();
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(" \r\n ")]
    public async Task NothingButSpaces_IsRefusedAsBlank(string typed)
    {
        await using var db = CreateDb();

        var answer = await Check(db, typed);

        answer.Refusal.Should().Be(VerifyExportRefusal.Blank);
        answer.Export.Should().BeNull();
    }

    /// <summary>S10, V06: the 12 hexadecimal digits in a file's name are the start of its hash, not the hash.</summary>
    [Fact]
    public async Task AFileNamesTwelveDigits_AreRefusedAsTheFileNamesPrefix()
    {
        await using var db = CreateDb();
        db.Set<PortfolioExport>().Add(Export(new DateTime(2026, 10, 26, 20, 51, 0, DateTimeKind.Utc), "trainee-1"));
        await db.SaveChangesAsync();

        var answer = await Check(db, "ABA6CE7943C2");

        answer.Refusal.Should().Be(VerifyExportRefusal.FileNamePrefix);
        answer.Length.Should().Be(12);
        answer.Export.Should().BeNull("a prefix is refused, never matched against the stored hashes");
    }

    [Theory]
    [InlineData("aba6ce79", 8)]
    [InlineData(Hash + "0", 65)]
    [InlineData("ab a6 ce", 6)]
    public async Task AWrongLength_IsRefused_WithTheLengthAsCounted(string typed, int length)
    {
        await using var db = CreateDb();

        var answer = await Check(db, typed);

        answer.Refusal.Should().Be(VerifyExportRefusal.WrongLength);
        answer.Length.Should().Be(length, "counted without the spaces, which are accepted");
    }

    /// <summary>
    /// A character that is no hexadecimal digit is named, as typed, before any length is counted: a hash with a letter O
    /// for a zero has the right length and is still not a hash.
    /// </summary>
    [Theory]
    [InlineData("aba6ce7943c2O681a22f7bbfd89a51b9e19ff005892e318806c28dd215a6c995", "O")]
    [InlineData("SHA256 hash of portfolio.pdf:", "S")]
    [InlineData("abcg", "g")]
    public async Task ACharacterThatIsNoHexadecimalDigit_IsRefused_AndNamed(string typed, string character)
    {
        await using var db = CreateDb();

        var answer = await Check(db, typed);

        answer.Refusal.Should().Be(VerifyExportRefusal.NotHexadecimal);
        answer.Character.Should().Be(character);
    }

    // ─── T405 (flow 20, Q8, Q11, Q16, cdS7): every kind, and a certificate's status now ────────

    /// <summary>A portfolio's row answers as a portfolio, with no STAR and no request.</summary>
    [Fact]
    public async Task APortfolio_IsAnsweredAsAPortfolio()
    {
        await using var db = CreateDb();
        db.Set<PortfolioExport>().Add(Export(new DateTime(2026, 10, 26, 20, 56, 0, DateTimeKind.Utc), "trainee-1"));
        await db.SaveChangesAsync();

        var export = (await Check(db, Hash)).Export!;

        export.Kind.Should().Be(VerifiedDocumentKind.Portfolio);
        export.Star.Should().BeNull();
        export.DataRightsRequestId.Should().BeNull();
    }

    /// <summary>A certificate: its kind, its downloads counted, and its STAR in force today.</summary>
    [Fact]
    public async Task ACertificate_IsAnsweredWithItsStar_InForceToday()
    {
        await using var db = CreateDb();
        var decisionId = await AddStarAsync(db, expiresOn: new DateOnly(2026, 12, 19));
        db.Set<PortfolioExport>().Add(Certificate(decisionId, new DateTime(2026, 11, 29, 5, 40, 0, DateTimeKind.Utc), "trainee-1"));
        db.Set<PortfolioExport>().Add(Certificate(decisionId, new DateTime(2026, 11, 29, 6, 44, 0, DateTimeKind.Utc), "chair-1"));
        await db.SaveChangesAsync();

        var export = (await Check(db, Hash, Today(2026, 12, 19))).Export!;

        export.Kind.Should().Be(VerifiedDocumentKind.StarCertificate);
        export.Count.Should().Be(2);
        export.FirstExportedByUserId.Should().Be("trainee-1");
        export.LastExportedOn.Should().Be(new DateTime(2026, 11, 29, 6, 44, 0, DateTimeKind.Utc));
        export.Star.Should().Be(new StarStatusNowDto(decisionId, InForce: true, Why: null), "its last day is still in force");
    }

    /// <summary>cdS7: an Active STAR whose expiry date passed is no longer in force on the day, before the job marks it.</summary>
    [Fact]
    public async Task ACertificate_PastItsExpiry_IsNoLongerInForce_BeforeTheJob()
    {
        await using var db = CreateDb();
        var decisionId = await AddStarAsync(db, expiresOn: new DateOnly(2026, 12, 19));
        db.Set<PortfolioExport>().Add(Certificate(decisionId, new DateTime(2026, 11, 29, 5, 40, 0, DateTimeKind.Utc), "trainee-1"));
        await db.SaveChangesAsync();

        // 22:30 UTC on the 19th is already the 20th in South Africa.
        var star = (await Check(db, Hash, new DateTimeOffset(2026, 12, 19, 22, 30, 0, TimeSpan.Zero))).Export!.Star!;

        star.Should().Be(new StarStatusNowDto(decisionId, InForce: false, Why: "Its expiry date, 2026-12-19, passed."));
    }

    /// <summary>
    /// CR-1: a stored Expired STAR with no expiry date (unreachable through <c>MarkExpired</c>) still says why: "Expired.",
    /// never an empty answer.
    /// </summary>
    [Fact]
    public async Task ACertificate_ExpiredWithNoExpiryDate_SaysExpired()
    {
        await using var db = CreateDb();
        var decisionId = await AddStarAsync(db, expiresOn: null);
        var decision = await db.Set<EntrustmentDecision>().SingleAsync();
        db.Entry(decision).Property(d => d.Status).CurrentValue = EntrustmentDecisionStatus.Expired;
        db.Set<PortfolioExport>().Add(Certificate(decisionId, new DateTime(2026, 11, 29, 5, 30, 0, DateTimeKind.Utc), "trainee-1"));
        await db.SaveChangesAsync();

        var star = (await Check(db, Hash, Today(2026, 11, 29))).Export!.Star!;

        star.Should().Be(new StarStatusNowDto(decisionId, InForce: false, Why: "Expired."));
    }

    /// <summary>Q16: a revoked STAR says when, on the South African clock; never the reason, never a name.</summary>
    [Fact]
    public async Task ACertificate_Revoked_SaysWhen_NotWhyNorWho()
    {
        await using var db = CreateDb();
        var decisionId = await AddStarAsync(db, expiresOn: null);
        (await db.Set<EntrustmentDecision>().SingleAsync())
            .Revoke("Staged on the wrong EPA.", "admin-7", new DateTime(2026, 11, 29, 5, 39, 0, DateTimeKind.Utc));
        db.Set<PortfolioExport>().Add(Certificate(decisionId, new DateTime(2026, 11, 29, 5, 30, 0, DateTimeKind.Utc), "trainee-1"));
        await db.SaveChangesAsync();

        var star = (await Check(db, Hash, Today(2026, 11, 29))).Export!.Star!;

        star.Should().Be(new StarStatusNowDto(decisionId, InForce: false, Why: "Revoked on 2026-11-29 at 07:39 SAST."));
    }

    /// <summary>Q16: a superseded STAR names its successor and the day it was issued.</summary>
    [Fact]
    public async Task ACertificate_Superseded_NamesItsSuccessor()
    {
        await using var db = CreateDb();
        var decisionId = await AddStarAsync(db, expiresOn: new DateOnly(2026, 12, 19));
        var successor = EntrustmentDecision.Issue(
            "trainee-1", epaId: 10, authorisedLevelId: 9, issuedOn: new DateOnly(2026, 11, 29), expiresOn: null,
            committeeReviewId: 7, chairUserId: "chair-1", rationale: "Exit level.", evidenceLinks: [Line()]);
        (await db.Set<EntrustmentDecision>().SingleAsync()).SupersedeBy(successor);
        db.Set<EntrustmentDecision>().Add(successor);
        db.Set<PortfolioExport>().Add(Certificate(decisionId, new DateTime(2026, 11, 29, 5, 30, 0, DateTimeKind.Utc), "trainee-1"));
        await db.SaveChangesAsync();

        var star = (await Check(db, Hash, Today(2026, 11, 29))).Export!.Star!;

        star.Should().Be(new StarStatusNowDto(
            decisionId, InForce: false, Why: $"Superseded by STAR #{successor.Id}, issued 2026-11-29."));
    }

    /// <summary>A data-export summary (the rows lane D writes): its request and its zip, by id.</summary>
    [Fact]
    public async Task ADataExportSummary_IsAnsweredWithItsRequest()
    {
        await using var db = CreateDb();
        var request = Guid.Parse("01a2260b-d271-7f6c-bf65-c3fac7e704e8");
        db.Set<PortfolioExport>().Add(new PortfolioExport
        {
            TraineeUserId = "trainee-1",
            ExportedByUserId = "trainee-1",
            ExportedOn = new DateTime(2026, 11, 29, 6, 44, 0, DateTimeKind.Utc),
            ContentHash = Hash,
            FileName = "portfolio-summary.pdf",
            Kind = ProducedDocumentKind.DataExportSummary,
            DataRightsRequestId = request,
            ArchiveFileName = "data-export-20261129-084446.zip"
        });
        await db.SaveChangesAsync();

        var export = (await Check(db, Hash)).Export!;

        export.Kind.Should().Be(VerifiedDocumentKind.DataExportSummary);
        export.DataRightsRequestId.Should().Be(request);
        export.ArchiveFileName.Should().Be("data-export-20261129-084446.zip");
        export.TraineeUserId.Should().Be("trainee-1");
        export.Star.Should().BeNull();
    }

    private static DateTimeOffset Today(int year, int month, int day) => new(year, month, day, 10, 0, 0, TimeSpan.Zero);

    private static async Task<int> AddStarAsync(ApplicationDbContext db, DateOnly? expiresOn)
    {
        var decision = EntrustmentDecision.Issue(
            "trainee-1", epaId: 10, authorisedLevelId: 8, issuedOn: new DateOnly(2026, 11, 29), expiresOn: expiresOn,
            committeeReviewId: 1, chairUserId: "chair-1", rationale: "Leads the ward round.", evidenceLinks: [Line()]);
        db.Set<EntrustmentDecision>().Add(decision);
        await db.SaveChangesAsync();
        return decision.Id;
    }

    private static EntrustmentEvidenceLink Line() => EntrustmentEvidenceLink.FromSnapshot(new Wombat.Domain.CommitteeDecisions.CommitteeEvidence
    {
        Id = 1,
        SourceType = Wombat.Domain.CommitteeDecisions.CommitteeEvidenceSourceType.Activity,
        ActivityId = 17,
        SourceLabel = "Direct Observation (Paediatrics) #17",
        Summary = "Completed"
    });

    private static PortfolioExport Certificate(int decisionId, DateTime at, string by) => new()
    {
        TraineeUserId = "trainee-1",
        ExportedByUserId = by,
        ExportedOn = at,
        ContentHash = Hash,
        FileName = $"star-certificate-PAED-010-{decisionId}-aba6ce79.pdf",
        Kind = ProducedDocumentKind.StarCertificate,
        EntrustmentDecisionId = decisionId
    };

    private sealed class FixedClock(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;
    }

    private static Task<VerifyExportAnswer> Check(ApplicationDbContext db, string typed, DateTimeOffset? now = null)
        => new VerifyExportQueryHandler(db, now is { } at ? new FixedClock(at) : null)
            .Handle(new VerifyExportQuery(typed), CancellationToken.None);

    private static PortfolioExport Export(DateTime exportedOn, string exportedBy) => new()
    {
        TraineeUserId = "trainee-1",
        ExportedByUserId = exportedBy,
        ExportedOn = exportedOn,
        FilterFromDate = new DateOnly(2023, 1, 15),
        FilterToDate = new DateOnly(2026, 10, 26),
        ContentHash = Hash,
        FileName = "portfolio-aba6ce7943c2.pdf"
    };

    private static ApplicationDbContext CreateDb() =>
        new(new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options);
}
