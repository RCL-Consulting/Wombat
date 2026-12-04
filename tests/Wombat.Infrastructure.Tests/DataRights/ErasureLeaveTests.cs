using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Wombat.Domain.Identity;
using Wombat.Infrastructure.DataRights;
using Wombat.Infrastructure.Persistence;

namespace Wombat.Infrastructure.Tests.DataRights;

/// <summary>
/// T139 review: an erasure deletes the erased person's recorded leave (dated maternity and long sick leave), directly as
/// rows, never through <see cref="TraineeProfile.RemoveLeave" />, which refuses on an ended profile; the stored expected
/// completion stays as it was, and another trainee's leave is kept. The whole erasure runs on Postgres in
/// <c>ErasureEndsOpenRecordsPostgresTests</c>; its raw UPDATEs and transaction cannot run on InMemory.
/// </summary>
public sealed class ErasureLeaveTests
{
    private static TraineeProfile Profile(string userId, DateOnly start) => new()
    {
        UserId = userId,
        InstitutionId = 1,
        CurriculumId = 1,
        ProgrammeStartDate = start,
        ExpectedCompletionDate = TraineeProfile.ExpectedFor(start),
        IsActive = true
    };

    [Fact]
    public async Task ForgetLeave_DeletesTheErasedPersonsLeave_EvenOnAnEndedProfile_AndKeepsTheCompletionAndOthersLeave()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        await using (var arrange = new ApplicationDbContext(options))
        {
            var current = Profile("erased", new DateOnly(2025, 1, 15));
            current.RecordLeave(new DateOnly(2025, 6, 1), new DateOnly(2025, 8, 31), TraineeLeaveKind.Maternity);
            var earlier = Profile("erased", new DateOnly(2020, 1, 15));
            earlier.RecordLeave(new DateOnly(2021, 3, 1), new DateOnly(2021, 3, 31), TraineeLeaveKind.LongSick);
            earlier.Complete(new DateOnly(2024, 2, 14), new DateOnly(2026, 9, 25));
            var other = Profile("other", new DateOnly(2025, 1, 15));
            other.RecordLeave(new DateOnly(2025, 6, 1), new DateOnly(2025, 6, 30), TraineeLeaveKind.LongSick);
            arrange.TraineeProfiles.AddRange(current, earlier, other);
            await arrange.SaveChangesAsync();
        }

        await using (var act = new ApplicationDbContext(options))
        {
            var profiles = await act.TraineeProfiles.Include(profile => profile.Leave)
                .Where(profile => profile.UserId == "erased").ToListAsync();

            ErasureExecutor.ForgetLeave(act, profiles);
            await act.SaveChangesAsync();
        }

        await using var verify = new ApplicationDbContext(options);
        var leave = await verify.Set<TraineeLeave>().ToListAsync();
        var otherId = await verify.TraineeProfiles.Where(profile => profile.UserId == "other").Select(profile => profile.Id).SingleAsync();
        leave.Should().ContainSingle().Which.TraineeProfileId.Should().Be(otherId);
        var erased = await verify.TraineeProfiles.Where(profile => profile.UserId == "erased").OrderBy(profile => profile.ProgrammeStartDate).ToListAsync();
        erased[0].ExpectedCompletionDate.Should().Be(new DateOnly(2024, 1, 14).AddDays(31), "the stored completion stays as it was");
        erased[1].ExpectedCompletionDate.Should().Be(new DateOnly(2029, 1, 14).AddDays(92));
    }

    [Fact]
    public void TheErasure_LoadsTheLeave_AndDeletesIt()
    {
        var source = File.ReadAllText(Path.Combine(SolutionRoot(), "src", "Wombat.Infrastructure", "DataRights", "ErasureExecutor.cs"));

        source.Should().Contain(".Include(p => p.Leave)").And.Contain("ForgetLeave(_dbContext, traineeProfiles);");
    }

    private static string SolutionRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null && directory.GetFiles("Wombat.sln").Length == 0)
        {
            directory = directory.Parent;
        }

        return directory?.FullName ?? throw new InvalidOperationException("Could not find Wombat.sln.");
    }
}
