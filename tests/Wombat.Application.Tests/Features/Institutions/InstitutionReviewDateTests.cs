using FluentAssertions;
using FluentValidation.TestHelper;
using Microsoft.EntityFrameworkCore;
using Wombat.Application.Features.Institutions.Commands.SetInstitutionReviewDate;
using Wombat.Application.Features.Institutions.Commands.UpdateInstitution;
using Wombat.Application.Features.Institutions.Queries.GetInstitutionById;
using Wombat.Application.Tests.TestHelpers;
using Wombat.Domain.Institutions;
using Wombat.Infrastructure.Persistence;

namespace Wombat.Application.Tests.Features.Institutions;

/// <summary>
/// T438: an institution sets its own committee review date, six months apart; its own administrator or an Administrator,
/// nobody else (T056); and the record's other save never touches it.
/// </summary>
public sealed class InstitutionReviewDateTests
{
    private const int Demo = 1;
    private const int Kgk = 2;

    [Fact]
    public async Task ItsOwnAdministrator_SetsTheDate_AndTheRecordReadsItBack()
    {
        await using var db = CreateDb();

        var saved = await Set(db, Kgk, 5, 15, TestPrincipals.InstitutionalAdmin(Kgk));

        saved.Should().Be(new InstitutionReviewDateDto(Kgk, 5, 15, "15 May", "15 November"));
        var record = await new GetInstitutionByIdQueryHandler(db).Handle(
            new GetInstitutionByIdQuery(Kgk, TestPrincipals.InstitutionalAdmin(Kgk)), CancellationToken.None);
        record!.ReviewDate.Should().Be(saved);
    }

    [Fact]
    public async Task NotSetForBoth_ClearsIt()
    {
        await using var db = CreateDb();
        await Set(db, Kgk, 5, 15, TestPrincipals.Administrator());

        var cleared = await Set(db, Kgk, null, null, TestPrincipals.Administrator());

        cleared.Should().Be(new InstitutionReviewDateDto(Kgk, null, null, null, null));
        (await db.Institutions.AsNoTracking().SingleAsync(entity => entity.Id == Kgk)).ReviewDate.Should().BeNull();
    }

    [Fact]
    public async Task AnotherInstitutionsAdministrator_IsRefused_AndNothingChanges()
    {
        await using var db = CreateDb();

        var act = () => Set(db, Kgk, 5, 15, TestPrincipals.InstitutionalAdmin(Demo));

        await act.Should().ThrowAsync<UnauthorizedAccessException>();
        (await db.Institutions.AsNoTracking().SingleAsync(entity => entity.Id == Kgk)).ReviewDate.Should().BeNull();
    }

    [Fact]
    public async Task ACoordinator_IsRefused()
    {
        await using var db = CreateDb();

        var act = () => Set(db, Kgk, 5, 15, TestPrincipals.Coordinator(Kgk));

        await act.Should().ThrowAsync<UnauthorizedAccessException>();
    }

    [Fact]
    public async Task SavingTheRecord_LeavesTheReviewDateAsItWas()
    {
        await using var db = CreateDb();
        await Set(db, Kgk, 8, 31, TestPrincipals.InstitutionalAdmin(Kgk));

        await new UpdateInstitutionCommandHandler(db).Handle(
            new UpdateInstitutionCommand(Kgk, "Kgosi Kgari", "KGK", null, TestPrincipals.InstitutionalAdmin(Kgk)),
            CancellationToken.None);

        var stored = await db.Institutions.AsNoTracking().SingleAsync(entity => entity.Id == Kgk);
        (stored.SemesterOneReviewMonth, stored.SemesterOneReviewDay).Should().Be((8, 31));
    }

    [Theory]
    [InlineData(5, null, SetInstitutionReviewDateCommandValidator.BothOrNeither)]
    [InlineData(null, 15, SetInstitutionReviewDateCommandValidator.BothOrNeither)]
    [InlineData(3, 15, SetInstitutionReviewDateCommandValidator.NotADay)]
    [InlineData(10, 1, SetInstitutionReviewDateCommandValidator.NotADay)]
    [InlineData(6, 31, SetInstitutionReviewDateCommandValidator.NotADay)]
    public void TheValidator_RefusesHalfADate_AndADayOutsideAprilToSeptember(int? month, int? day, string message)
    {
        var result = new SetInstitutionReviewDateCommandValidator().TestValidate(
            new SetInstitutionReviewDateCommand(Kgk, month, day, TestPrincipals.Administrator()));

        result.Errors.Select(error => error.ErrorMessage).Should().Equal(message);
    }

    [Theory]
    [InlineData(null, null)]
    [InlineData(4, 1)]
    [InlineData(9, 30)]
    public void TheValidator_AcceptsNotSet_AndEveryDayFromAprilToSeptember(int? month, int? day)
        => new SetInstitutionReviewDateCommandValidator().TestValidate(
                new SetInstitutionReviewDateCommand(Kgk, month, day, TestPrincipals.Administrator()))
            .ShouldNotHaveAnyValidationErrors();

    private static Task<InstitutionReviewDateDto> Set(
        ApplicationDbContext db, int institutionId, int? month, int? day, System.Security.Claims.ClaimsPrincipal principal)
        => new SetInstitutionReviewDateCommandHandler(db).Handle(
            new SetInstitutionReviewDateCommand(institutionId, month, day, principal), CancellationToken.None);

    private static ApplicationDbContext CreateDb()
    {
        var db = new ApplicationDbContext(new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);
        db.Institutions.AddRange(
            new Institution { Id = Demo, Name = "Demo Institution", ShortCode = "DEMO" },
            new Institution { Id = Kgk, Name = "Kgosi Kgari Teaching Hospital", ShortCode = "KGK" });
        db.SaveChanges();
        return db;
    }
}
