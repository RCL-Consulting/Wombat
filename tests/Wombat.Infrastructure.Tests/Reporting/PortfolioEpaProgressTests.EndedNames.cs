using FluentAssertions;
using Wombat.Application.Features.Curricula;
using Wombat.Domain.EntrustmentDecisions;
using Wombat.Tests.Shared;

namespace Wombat.Infrastructure.Tests.Reporting;

/// <summary>
/// T436: a finished programme's portfolio names each EPA on the list it ended with as the programme left it. Dr Molefe's
/// graduate portfolio printed act 6's retitled PAED-006 ("... in children"): the record kept its items (T312) but read
/// the EPA's title live. The progress section, the STARs, the activities' EPA fields and the evidence lines all read the
/// ended-with name; a running programme's portfolio reads the live one.
/// </summary>
public sealed partial class PortfolioEpaProgressTests
{
    private const string Retitled = "Acute admission of a child";

    [Fact]
    public async Task AFinishedProgrammesPortfolio_NamesEachEpaAsTheProgrammeLeftIt_WhateverIsRetitledAfter()
    {
        await using var db = SeededDb();
        AddStar(db);
        await EndAsync(db, new DateOnly(2026, 9, 1));
        Retitle(db);

        var data = await LoadAsync(db);

        data.Progress.Rows.Single(row => row.EpaId == 1).EpaTitle.Should().Be("Acute admission");
        data.Stars.Stars.Single().EpaTitle.Should().Be("Acute admission");
        data.Activities.FieldReferences.EpaLabels[1].Should().Be("PAED-001 · Acute admission");
        // PAED-009 is on no list the programme ended with, so it is named as it stands.
        data.Activities.FieldReferences.EpaLabels[9].Should().Be("PAED-009 · Not in this curriculum");
        var text = string.Join(" ", RenderedText(data));
        text.Should().Contain("Acute admission").And.NotContain(Retitled);
    }

    [Fact]
    public async Task ARunningProgrammesPortfolio_ReadsTheEpasNameAsItStands()
    {
        await using var db = SeededDb();
        AddStar(db);
        Retitle(db);

        var data = await LoadAsync(db);

        data.Progress.Rows.Single(row => row.EpaId == 1).EpaTitle.Should().Be(Retitled);
        data.Stars.Stars.Single().EpaTitle.Should().Be(Retitled);
        data.Activities.FieldReferences.EpaLabels[1].Should().Be($"PAED-001 · {Retitled}");
    }

    /// <summary>Ends the programme on <paramref name="lastDay" /> as the end's commands do: with the list it ended with.</summary>
    private static async Task EndAsync(Wombat.Infrastructure.Persistence.ApplicationDbContext db, DateOnly lastDay)
    {
        var profile = db.TraineeProfiles.Single();
        profile.Complete(lastDay, Today);
        profile.RecordEndedCurriculum(
            await ProgrammeItems.ReadEndedWithAsync(db, profile, lastDay, Now.UtcDateTime, CancellationToken.None));
        Save(db);
    }

    private static void Retitle(Wombat.Infrastructure.Persistence.ApplicationDbContext db)
    {
        db.Epas.Single(epa => epa.Id == 1).Title = Retitled;
        Save(db);
    }

    /// <summary>A STAR on PAED-001 at rung 3a, issued at a review inside the programme.</summary>
    private static void AddStar(Wombat.Infrastructure.Persistence.ApplicationDbContext db)
    {
        db.Set<EntrustmentDecision>().Add(EntrustmentDecision.Issue(
            Trainee, epaId: 1, authorisedLevelId: 4203, issuedOn: new DateOnly(2026, 6, 18), expiresOn: null,
            committeeReviewId: 1, chairUserId: "chair-1", rationale: "Target met.", evidenceLinks: StarEvidence.One()));
        Save(db);
    }
}
