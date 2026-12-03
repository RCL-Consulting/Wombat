using FluentAssertions;
using Wombat.Application.Features.CommitteeDecisions;
using Wombat.Domain.CommitteeDecisions;
using Wombat.Web.Components.Pages.CommitteeDecisions;

namespace Wombat.Web.Tests.CommitteeDecisions;

/// <summary>
/// Within an EPA, a line whose type declares an instrument is grouped by the instrument, and one whose type declares none
/// by its type, never by its name alone, which two types can share (T428).
/// </summary>
public sealed class EvidenceSnapshotGroupsTests
{
    [Fact]
    public void TwoSameNamedTypesWithNoInstrument_AreTwoGroups_HeadedByWhoseTheyAre()
    {
        var view = EvidenceSnapshotGroups.Build(
        [
            Line(1, 101, "Reflection", typeId: 40, heading: "Reflection, set by the platform", observedOn: 1),
            Line(2, 102, "Reflection", typeId: 41, heading: "Reflection, set by Kgosi Kgari Teaching Hospital", observedOn: 2),
            Line(3, 103, "Reflection", typeId: 40, heading: "Reflection, set by the platform", observedOn: 3),
        ]);

        var groups = view.ByEpa.Single().Instruments;
        groups.Select(group => group.InstrumentName).Should().Equal(
            "Reflection, set by Kgosi Kgari Teaching Hospital",
            "Reflection, set by the platform");
        groups[0].Lines.Select(line => line.ActivityId).Should().Equal(102);
        groups[1].Lines.Select(line => line.ActivityId).Should().Equal(101, 103);
    }

    [Fact]
    public void TwoTypesOfOneInstrument_AreStillOneGroup_ByTheInstrumentsName()
    {
        var view = EvidenceSnapshotGroups.Build(
        [
            Line(1, 101, "Mini-CEX", typeId: 40, instrumentKey: "mini_cex", observedOn: 2),
            Line(2, 102, "Mini-CEX", typeId: 41, instrumentKey: "mini_cex", observedOn: 1),
            Line(3, 103, "CCA", typeId: 42, instrumentKey: "cca", observedOn: 3),
        ]);

        var groups = view.ByEpa.Single().Instruments;
        groups.Select(group => group.InstrumentName).Should().Equal("CCA", "Mini-CEX");
        groups[1].Lines.Select(line => line.ActivityId).Should().Equal(102, 101);
    }

    [Fact]
    public void ATypeWithNoInstrument_IsNotMergedIntoTheInstrumentItIsNamedAfter()
    {
        var view = EvidenceSnapshotGroups.Build(
        [
            Line(1, 101, "CCA", typeId: 40, instrumentKey: "cca", observedOn: 1),
            Line(2, 102, "CCA", typeId: 41, heading: "CCA, set by the platform", observedOn: 2),
        ]);

        view.ByEpa.Single().Instruments.Select(group => group.InstrumentName)
            .Should().Equal("CCA", "CCA, set by the platform");
    }

    [Fact]
    public void LinesWhoseTypeIsUnknown_GroupByTheirNameAsBefore()
    {
        // A line frozen before T428 whose activity was gone when the migration filled the column.
        var view = EvidenceSnapshotGroups.Build(
        [
            Line(1, 101, "Reflection", typeId: null, observedOn: 1),
            Line(2, 102, "Reflection", typeId: null, observedOn: 2),
        ]);

        view.ByEpa.Single().Instruments.Should().ContainSingle()
            .Which.InstrumentName.Should().Be("Reflection");
    }

    [Fact]
    public void ATypeWithNoInstrumentAndNoHeading_IsHeadedByItsName()
    {
        // A command's detail carries no heading (its mapper reads no owner): the group still stands alone, by its name.
        var view = EvidenceSnapshotGroups.Build(
        [
            Line(1, 101, "Reflection", typeId: 40, observedOn: 1),
            Line(2, 102, "Reflection", typeId: 41, observedOn: 2),
        ]);

        view.ByEpa.Single().Instruments.Select(group => group.InstrumentName).Should().Equal("Reflection", "Reflection");
    }

    // ─── The self-assessment's slot (T170) ───────────────────────────────────────

    [Fact]
    public void TheSelfAssessmentSignedOff_TakesTheSlot_BeforeALaterDraft_AndTheOthersAreListedNewestFirst()
    {
        var view = EvidenceSnapshotGroups.Build(
        [
            Line(1, 101, "Mini-CEX", typeId: 40, instrumentKey: "mini_cex", observedOn: 2),
            SelfAssessment(2, 102, observedOn: 1, finished: true),
            SelfAssessment(3, 103, observedOn: 20, finished: false),
            SelfAssessment(4, 104, observedOn: 5, finished: true),
        ]);

        view.SelfAssessment!.ActivityId.Should().Be(104, "the latest signed off is read before a later draft");
        view.EarlierSelfAssessments!.Select(line => line.ActivityId).Should().Equal(103, 102);
        view.AcrossEpas.Should().BeEmpty("a self-assessment is in its slot, not among the lines about no single EPA");
        view.ByEpa.Single().Instruments.Single().InstrumentName.Should().Be("Mini-CEX");
    }

    [Fact]
    public void WithNoneSignedOff_TheNewestTakesTheSlot()
    {
        var view = EvidenceSnapshotGroups.Build(
        [
            SelfAssessment(2, 102, observedOn: 1, finished: false),
            SelfAssessment(3, 103, observedOn: 9, finished: false),
        ]);

        view.SelfAssessment!.ActivityId.Should().Be(103);
        view.IsEmpty.Should().BeFalse();
    }

    [Fact]
    public void AWindowWithNoSelfAssessment_HasAnEmptySlot()
    {
        var view = EvidenceSnapshotGroups.Build([Line(1, 101, "Mini-CEX", typeId: 40, instrumentKey: "mini_cex", observedOn: 2)]);

        view.SelfAssessment.Should().BeNull();
        view.EarlierSelfAssessments.Should().BeEmpty();
    }

    [Fact]
    public void ThePicker_KeepsTheSelfAssessmentAmongItsLines_SoADecisionMayRestOnIt()
    {
        var view = EvidenceSnapshotGroups.BuildPicker([SelfAssessment(2, 102, observedOn: 1, finished: true)], chosenEpaId: 7);

        view.SelfAssessment.Should().BeNull();
        view.AcrossEpas.Select(line => line.ActivityId).Should().Equal(102);
    }

    private static CommitteeEvidenceDto SelfAssessment(int id, int activityId, int observedOn, bool finished)
        => new(
            id,
            CommitteeEvidenceSourceType.Activity,
            activityId,
            null,
            null,
            $"Self-Assessment and Learning Plan (Paediatrics) #{activityId}",
            finished ? "Signed off" : "Draft",
            new DateTime(2026, 2, 10, 9, 0, 0, DateTimeKind.Utc),
            InstrumentKey: "self_assessment",
            InstrumentName: "Self-assessment and learning plan",
            IsRatedInstrument: false,
            ObservedOn: new DateOnly(2026, 2, observedOn),
            ObservedOnDeclared: true,
            SourceState: finished ? "signed_off" : "draft",
            SourceFinished: finished,
            SourceStateLabel: finished ? "Signed off" : "Draft",
            ActivityTypeId: 60);

    private static CommitteeEvidenceDto Line(
        int id,
        int activityId,
        string instrumentName,
        int? typeId,
        int observedOn,
        string? instrumentKey = null,
        string? heading = null)
        => new(
            id,
            CommitteeEvidenceSourceType.Activity,
            activityId,
            null,
            null,
            $"{instrumentName} #{activityId}",
            "Completed",
            new DateTime(2026, 2, 10, 9, 0, 0, DateTimeKind.Utc),
            EpaId: 7,
            EpaCode: "PAED-001",
            EpaTitle: "Acute admission",
            InstrumentKey: instrumentKey,
            InstrumentName: instrumentName,
            ObservedOn: new DateOnly(2026, 2, observedOn),
            ObservedOnDeclared: true,
            SourceState: "completed",
            SourceStateLabel: "Completed",
            ActivityTypeId: typeId)
        {
            TypeHeading = heading
        };
}
