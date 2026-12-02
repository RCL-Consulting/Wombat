using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Wombat.Application.Features.CommitteeDecisions;
using Wombat.Application.Tests.TestHelpers;
using Wombat.Domain.CommitteeDecisions;
using Wombat.Domain.Institutions;
using Wombat.Infrastructure.Persistence;
using Wombat.Tests.Shared;

namespace Wombat.Application.Tests.Features.CommitteeDecisions;

/// <summary>
/// One order for a panel's people wherever they are listed (T370): the chair, then the members by display name, then the
/// externals by display name, whatever order the rows were stored in and whatever their user ids are. The panel pages'
/// readers are held in <see cref="DecisionPanelPagesReadTests" />.
/// </summary>
public sealed class PanelOrderTests
{
    private const int Institution = 1;

    // User ids chosen so that neither id order nor user-id order is name order.
    private static readonly FakeUserDirectory Names = new(
        ("u1-ext", "John van Rensburg"),
        ("u2-botha", "Sarah Botha"),
        ("u3-chair", "Thandi Zulu"),
        ("u0-naidoo", "David Naidoo"));

    [Fact]
    public async Task TheReviewPage_ListsItsPanel_AndADecisionsPresent_ChairFirst_ThenByName()
    {
        await using var db = SeededDb();
        var reviewId = await AddReviewWithDecisionAsync(db);

        var review = await new GetCommitteeReviewByIdQueryHandler(db, Names).Handle(
            new GetCommitteeReviewByIdQuery(reviewId, TestPrincipals.InstitutionalAdmin(Institution)), CancellationToken.None);

        review.PanelMembers.Select(member => member.Label).Should().Equal(
            "Thandi Zulu (chair)", "David Naidoo", "Sarah Botha", "John van Rensburg (external)");
        review.Decisions.Single().Attendees.Select(person => person.Label).Should().Equal(
            "Thandi Zulu (chair)", "David Naidoo", "Sarah Botha", "John van Rensburg (external)");
    }

    [Fact]
    public async Task ACommandsAnswer_NamedFromThePageItReplaced_KeepsTheSameOrder()
    {
        await using var db = SeededDb();
        var reviewId = await AddReviewWithDecisionAsync(db);
        var page = await new GetCommitteeReviewByIdQueryHandler(db, Names).Handle(
            new GetCommitteeReviewByIdQuery(reviewId, TestPrincipals.InstitutionalAdmin(Institution)), CancellationToken.None);
        var stored = await db.Set<CommitteeReview>()
            .Include(entity => entity.Panel).ThenInclude(panel => panel.Members)
            .Include(entity => entity.Decisions).ThenInclude(decision => decision.Attendees)
            .SingleAsync(entity => entity.Id == reviewId);

        // The lookup-free mapper orders by role then user id; naming it from the page orders it by name again.
        var answer = stored.ToDetailDto().WithNamesFrom(page);

        answer.PanelMembers.Select(member => member.Label).Should().Equal(page.PanelMembers.Select(member => member.Label));
        answer.Decisions.Single().Attendees.Select(person => person.Label).Should().Equal(
            "Thandi Zulu (chair)", "David Naidoo", "Sarah Botha", "John van Rensburg (external)");
    }

    [Fact]
    public void APersonWithNoName_ComesAfterTheNamedOnesOfTheirRole()
    {
        var people = new[]
        {
            new CommitteePersonDto("a-unnamed", DecisionPanelMemberRole.Member),
            new CommitteePersonDto("z-named", DecisionPanelMemberRole.Member) { Name = "zeta" },
            new CommitteePersonDto("b-named", DecisionPanelMemberRole.Member) { Name = "Alpha" },
            new CommitteePersonDto("chair", DecisionPanelMemberRole.Chair) { Name = "Zulu" }
        };

        PanelOrder.Sort(people).Select(person => person.UserId).Should().Equal("chair", "b-named", "z-named", "a-unnamed");
    }

    private static async Task<int> AddReviewWithDecisionAsync(ApplicationDbContext db)
    {
        // Stored in an order that is none of id, user id or name order.
        var members = new[]
        {
            new DecisionPanelMember { UserId = "u2-botha", Role = DecisionPanelMemberRole.Member },
            new DecisionPanelMember { UserId = "u1-ext", Role = DecisionPanelMemberRole.External },
            new DecisionPanelMember { UserId = "u3-chair", Role = DecisionPanelMemberRole.Chair },
            new DecisionPanelMember { UserId = "u0-naidoo", Role = DecisionPanelMemberRole.Member }
        };
        var panel = new DecisionPanel
        {
            Name = "Panel",
            Scope = DecisionPanelScope.Institution,
            InstitutionId = Institution,
            CreatedOn = DateTime.UtcNow,
            Members = members.ToList()
        };
        db.Set<DecisionPanel>().Add(panel);
        await db.SaveChangesAsync();

        var review = new CommitteeReview
        {
            AcademicYear = 2026,
            Semester = 2,
            TraineeUserId = "trainee",
            PanelId = panel.Id,
            ReviewPeriodFrom = new DateOnly(2026, 1, 1),
            ReviewPeriodTo = new DateOnly(2026, 12, 31),
            ScheduledOn = new DateOnly(2027, 1, 8)
        };
        review.Decisions.Add(CommitteeDecision.Create(
            CommitteeDecisionCategory.SatisfactoryProgress, "Rationale", null, "u3-chair", DateTime.UtcNow, members));
        db.Set<CommitteeReview>().Add(review);
        await db.SaveChangesAsync();
        db.ChangeTracker.Clear();
        return review.Id;
    }

    private static ApplicationDbContext SeededDb()
    {
        var db = new ApplicationDbContext(new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options);
        db.Set<Institution>().Add(
            new Institution { Id = Institution, Name = "A", ShortCode = "A", IsActive = true, CreatedOn = DateTime.UtcNow });
        db.SaveChanges();
        return db;
    }
}
