using System.IO.Compression;
using System.Text.Json;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Wombat.Application.Features.Reporting;
using Wombat.Infrastructure.DataRights;
using Wombat.Infrastructure.Identity;
using Wombat.Infrastructure.Persistence;
using Wombat.Infrastructure.Tests.Reporting;

namespace Wombat.Infrastructure.Tests.DataRights;

/// <summary>
/// T335, flow 01: the acting role is stored with the account (D1), so it is the person's data, and their access report
/// says what is stored. Erasure clears it (<c>ErasureTransactionPostgresTests</c>).
/// </summary>
public sealed class AccessReportProfileTests
{
    [Theory]
    [InlineData("Assessor")]
    [InlineData(null)]
    public async Task TheProfile_CarriesTheStoredActingRole(string? actingRole)
    {
        await using var db = new ApplicationDbContext(new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options);
        db.Users.Add(new WombatIdentityUser
        {
            Id = "t335-subject", UserName = "t.zulu@kgk.test", Email = "t.zulu@kgk.test", FirstName = "Thandi",
            LastName = "Zulu", ActingRole = actingRole
        });
        await db.SaveChangesAsync();

        var export = await new AccessReportBuilder(db, new NoPortfolio()).BuildAsync("t335-subject", PortfolioDataFixture.SummaryRequest, CancellationToken.None);

        using var zip = new ZipArchive(new MemoryStream(export.ZipBytes), ZipArchiveMode.Read);
        await using var json = zip.GetEntry("data-export.json")!.Open();
        using var document = await JsonDocument.ParseAsync(json);
        var profile = document.RootElement.GetProperty("profile");
        profile.GetProperty("firstName").GetString().Should().Be("Thandi", "guard: the profile is the subject's");
        if (actingRole is null)
        {
            // The report leaves every null out (WhenWritingNull), as it does an account's missing institution.
            profile.TryGetProperty("actingRole", out _).Should().BeFalse();
        }
        else
        {
            profile.GetProperty("actingRole").GetString().Should().Be(actingRole);
        }
    }

    /// <summary>
    /// T139 review: the person's programmes are their data too, with the leave recorded on them (dated maternity and long
    /// sick leave): each with its start, its expected completion, its end when it has ended, and each leave. Another
    /// person's programme is not in the report.
    /// </summary>
    [Fact]
    public async Task TheTraineeProfiles_CarryTheirDates_TheirEnd_AndEachLeave()
    {
        await using var db = new ApplicationDbContext(new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options);
        var running = new Wombat.Domain.Identity.TraineeProfile
        {
            UserId = "t139-subject", InstitutionId = 1, CurriculumId = 1, ProgrammeStartDate = new DateOnly(2025, 1, 15),
            ExpectedCompletionDate = Wombat.Domain.Identity.TraineeProfile.ExpectedFor(new DateOnly(2025, 1, 15)), IsActive = true
        };
        running.RecordLeave(new DateOnly(2026, 3, 1), new DateOnly(2026, 3, 31), Wombat.Domain.Identity.TraineeLeaveKind.LongSick);
        running.RecordLeave(new DateOnly(2025, 6, 1), new DateOnly(2025, 8, 31), Wombat.Domain.Identity.TraineeLeaveKind.Maternity);
        var ended = new Wombat.Domain.Identity.TraineeProfile
        {
            UserId = "t139-subject", InstitutionId = 1, CurriculumId = 1, ProgrammeStartDate = new DateOnly(2019, 1, 15),
            ExpectedCompletionDate = Wombat.Domain.Identity.TraineeProfile.ExpectedFor(new DateOnly(2019, 1, 15)), IsActive = true
        };
        ended.Complete(new DateOnly(2023, 1, 14), new DateOnly(2026, 12, 4));
        var someoneElse = new Wombat.Domain.Identity.TraineeProfile
        {
            UserId = "other", InstitutionId = 1, CurriculumId = 1, ProgrammeStartDate = new DateOnly(2025, 1, 15),
            ExpectedCompletionDate = Wombat.Domain.Identity.TraineeProfile.ExpectedFor(new DateOnly(2025, 1, 15)), IsActive = true
        };
        db.Set<Wombat.Domain.Identity.TraineeProfile>().AddRange(running, ended, someoneElse);
        await db.SaveChangesAsync();

        var export = await new AccessReportBuilder(db, new NoPortfolio()).BuildAsync("t139-subject", PortfolioDataFixture.SummaryRequest, CancellationToken.None);

        using var zip = new ZipArchive(new MemoryStream(export.ZipBytes), ZipArchiveMode.Read);
        await using var json = zip.GetEntry("data-export.json")!.Open();
        using var document = await JsonDocument.ParseAsync(json);
        var profiles = document.RootElement.GetProperty("traineeProfiles").EnumerateArray().ToList();
        profiles.Should().HaveCount(2, "the subject's two programmes, not another person's");

        profiles[0].GetProperty("programmeStartDate").GetString().Should().Be("2019-01-15", "oldest start first");
        profiles[0].GetProperty("isActive").GetBoolean().Should().BeFalse();
        profiles[0].GetProperty("completedOn").GetString().Should().Be("2023-01-14");
        profiles[0].GetProperty("leave").GetArrayLength().Should().Be(0);

        profiles[1].GetProperty("expectedCompletionDate").GetString().Should().Be("2029-05-17", "2029-01-14 plus 92 and 31 days");
        profiles[1].TryGetProperty("completedOn", out _).Should().BeFalse();
        var leave = profiles[1].GetProperty("leave").EnumerateArray()
            .Select(entry => (entry.GetProperty("fromDate").GetString(), entry.GetProperty("toDate").GetString(),
                entry.GetProperty("kind").GetString(), entry.GetProperty("days").GetInt32()))
            .ToList();
        leave.Should().Equal(("2025-06-01", "2025-08-31", "Maternity", 92), ("2026-03-01", "2026-03-31", "LongSick", 31));
    }

    /// <summary>The PDF is best-effort in the report, and not what this test reads.</summary>
    private sealed class NoPortfolio : IPortfolioPdfService
    {
        public Task<PortfolioExportResult> GenerateAsync(PortfolioExportRequest request, CancellationToken cancellationToken)
            => throw new NotSupportedException("The PDF is not part of this test.");
    }
}
