using FluentAssertions;
using Wombat.Application.Features.Activities;
using Wombat.Domain.Activities;
using Wombat.Domain.Institutions;
using Wombat.Infrastructure.Persistence;
using Wombat.Infrastructure.Reporting;

namespace Wombat.Infrastructure.Tests.Reporting;

/// <summary>
/// T423 (CR-3 of flow 20): <see cref="PortfolioPdfService" /> groups section 4 by activity type, never by its name. Two
/// types sharing a name print as two headings, each saying whose it is in the activity-type list's Set by words; one
/// type's activities pinned to two versions print under one heading; a file whose names are unique prints them plain.
/// </summary>
public sealed partial class PortfolioEpaProgressTests
{
    [Fact]
    public async Task TwoTypesSharingAName_PrintAsTwoHeadings_EachNamedWithItsOwner()
    {
        // An institution's Mini-CEX and the College's: the builder's name rule (T18) cannot see across the two.
        await using var db = SeededDb();
        db.Colleges.Add(new College { Id = 1, Name = "Colleges of Medicine of South Africa", ShortCode = "CPSA" });
        var institutions = SharedNameType(db, 30, "host_mini_cex", ActivityScope.Institution, scopeId: 1);
        var colleges = SharedNameType(db, 31, "college_mini_cex", ActivityScope.Speciality, scopeId: 1);
        AddActivity(db, 301, institutions, "done");
        AddActivity(db, 302, institutions, "open", observedOn: new DateOnly(2026, 5, 1));
        AddActivity(db, 303, colleges, "done", observedOn: new DateOnly(2026, 3, 1));
        db.Activities.Local.Single(activity => activity.Id == 303).Transitions.Add(new ActivityTransition
        {
            ActivityId = 303, FromState = "open", ToState = "done", TransitionKey = "finish", ActorUserId = Trainee,
            OccurredOn = new DateTime(2026, 3, 1, 9, 0, 0, DateTimeKind.Utc)
        });
        Save(db);

        var data = await LoadAsync(db);

        data.Activities.Groups.Select(group => (group.ActivityTypeId, group.Heading)).Should().Contain(
            [(31, "Mini-CEX, set by CPSA"), (30, "Mini-CEX, set by Host Academic Hospital")]);
        data.Activities.Groups.Single(group => group.ActivityTypeId == 30).Activities.Select(activity => activity.Id)
            .Should().Equal([302, 301], "a group holds only its own type's activities, newest encounter first");
        data.Activities.TypeSummaries.Should().ContainInOrder(
            new PortfolioTypeSummary("Mini-CEX, set by CPSA", Total: 1, Complete: 1),
            new PortfolioTypeSummary("Mini-CEX, set by Host Academic Hospital", Total: 2, Complete: 1));

        var text = Flat(PdfTextLayer.Pages((await Service(db).GenerateAsync(Request(), CancellationToken.None)).PdfBytes));
        text.Should().Contain("Mini-CEX, set by CPSA · 1").And.Contain("Mini-CEX, set by Host Academic Hospital · 2");
        text.Should().NotContain("Mini-CEX · 3", "the two types no longer merge under one heading");
        text.Should().Contain("mini_cex_cpsa · 4", "a name no other type of the file has prints plain");
        data.Activities.Groups.Should().Contain(group => group.ActivityTypeId == 11 && group.Heading == "mini_cex_cpsa");
        data.Audit.Entries.Single(entry => entry.ActivityId == 303).ActivityTypeName
            .Should().Be("Mini-CEX, set by CPSA", "the audit appendix names a type as its group does");
    }

    [Fact]
    public async Task OneTypesActivities_PinnedToTwoVersions_PrintUnderOneHeading()
    {
        await using var db = SeededDb();
        var republished = AddType(db, 20, "ward_review", Schema("ward_review"), FinishesInSignedOff, version: 2);
        AddVersion(db, republished, 1, FinishesInDone);
        AddVersion(db, republished, 2, FinishesInSignedOff);
        AddActivity(db, 201, republished, "done", schemaVersion: 1);
        AddActivity(db, 202, republished, "done", schemaVersion: 2);
        Save(db);

        var data = await LoadAsync(db);

        data.Activities.Groups.Where(group => group.ActivityTypeId == 20).Should().ContainSingle()
            .Which.Should().Match<PortfolioTypeGroup>(group => group.Heading == "ward_review" && group.Activities.Count == 2);
        var text = Flat(PdfTextLayer.Pages((await Service(db).GenerateAsync(Request(), CancellationToken.None)).PdfBytes));
        text.Should().Contain("ward_review · 2");
    }

    [Fact]
    public void Headings_AddTheDiscipline_ThenNumber_OnlyWhereTheOwnerDoesNotTellThemApart()
    {
        var neonatal = Typed(1, "Logbook", ActivityScope.SubSpeciality);
        var cardiac = Typed(2, "Logbook", ActivityScope.SubSpeciality);
        var first = Typed(3, "Journal club", ActivityScope.Institution);
        var second = Typed(4, "Journal Club", ActivityScope.Institution);
        var plain = Typed(5, "Audit", ActivityScope.Global);
        var owners = new Dictionary<int, ActivityTypeOwnerWords>
        {
            [1] = new("CPSA", "Paediatrics / Neonatology"),
            [2] = new("CPSA", "Paediatrics / Cardiology"),
            [3] = new("Host Academic Hospital", null),
            [4] = new("Host Academic Hospital", null),
        };

        var groups = PortfolioTypeGroups.Build([neonatal, cardiac, first, second, plain], owners);

        groups.Select(group => group.Heading).Should().Equal(
            "Audit",
            "Journal club (1 of 2)",
            "Journal Club (2 of 2)",
            "Logbook, set by CPSA for Paediatrics / Cardiology",
            "Logbook, set by CPSA for Paediatrics / Neonatology");
    }

    [Fact]
    public void Headings_ThreeWayPartialTie_NumberOnlyTheTwoTheOwnerAndDisciplineLeaveAlike()
    {
        var owners = new Dictionary<int, ActivityTypeOwnerWords>
        {
            [1] = new("CPSA", "Paediatrics / Neonatology"),
            [2] = new("CPSA", "Paediatrics / Neonatology"),
            [3] = new("Host Academic Hospital", null),
        };

        var groups = PortfolioTypeGroups.Build(
            [Typed(1, "Logbook", ActivityScope.SubSpeciality), Typed(2, "Logbook", ActivityScope.SubSpeciality), Typed(3, "Logbook", ActivityScope.Institution)],
            owners);

        groups.Select(group => group.Heading).Should().Equal(
            "Logbook, set by CPSA for Paediatrics / Neonatology (1 of 2)",
            "Logbook, set by CPSA for Paediatrics / Neonatology (2 of 2)",
            "Logbook, set by Host Academic Hospital");
    }

    private static ActivityType SharedNameType(ApplicationDbContext db, int id, string key, ActivityScope scope, int scopeId)
    {
        var type = AddType(db, id, key, Schema(key), FinishesInDone, version: 1);
        type.Name = "Mini-CEX";
        type.Scope = scope;
        type.ScopeId = scopeId;
        AddVersion(db, type, 1, FinishesInDone);
        return type;
    }

    private static Activity Typed(int typeId, string name, ActivityScope scope)
        => new()
        {
            Id = 100 + typeId,
            ActivityTypeId = typeId,
            ActivityType = new ActivityType { Id = typeId, Key = $"type_{typeId}", Name = name, Scope = scope },
            ObservedOn = new DateOnly(2026, 4, 1)
        };
}
