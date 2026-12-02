using Wombat.Application.Features.CommitteeDecisions;
using Wombat.Domain.CommitteeDecisions;
using Wombat.Domain.Curricula;

namespace Wombat.Application.Tests.Features.CommitteeDecisions;

/// <summary>
/// How an agenda line still due reads (<see cref="CommitteeAgendaReader.StatusOf" />): an annual EPA the College
/// decides as opportunity allows reads "As opportunity allows" at both sittings of its year, as Decisions due reads it,
/// never "Due by year end" at semester 1 (T365).
/// </summary>
public sealed class AgendaLineStatusTests
{
    private static readonly DateOnly OnTime = new(2025, 1, 15);
    private static readonly AcademicPeriod Semester1 = new(2026, 1);
    private static readonly AcademicPeriod Semester2 = new(2026, 2);

    [Fact]
    public void AnOpportunisticAnnualLine_ReadsAsOpportunityAllows_AtTheSemester1Sitting()
        => Assert.Equal(CommitteeAgendaLineStatus.AsOpportunityAllows, StatusAt(Semester1, opportunistic: true));

    [Fact]
    public void AnOpportunisticAnnualLine_ReadsAsOpportunityAllows_AtTheSemester2Sitting()
        => Assert.Equal(CommitteeAgendaLineStatus.AsOpportunityAllows, StatusAt(Semester2, opportunistic: true));

    [Fact]
    public void AnAnnualLine_ReadsDueByYearEnd_AtTheSemester1Sitting_AndDueAtTheSemester2Sitting()
    {
        Assert.Equal(CommitteeAgendaLineStatus.DueByYearEnd, StatusAt(Semester1, opportunistic: false));
        Assert.Equal(CommitteeAgendaLineStatus.Due, StatusAt(Semester2, opportunistic: false));
    }

    [Fact]
    public void AStagedOpportunisticLine_StillReadsStaged()
    {
        var line = AnnualLine(Semester1, opportunistic: true);

        Assert.Equal(
            CommitteeAgendaLineStatus.Staged,
            CommitteeAgendaReader.StatusOf(line, Semester1, staged: true, decidedElsewhere: false));
    }

    private static CommitteeAgendaLineStatus StatusAt(AcademicPeriod sitting, bool opportunistic)
        => CommitteeAgendaReader.StatusOf(
            AnnualLine(sitting, opportunistic), sitting, staged: false, decidedElsewhere: false);

    private static CommitteeAgendaLine AnnualLine(AcademicPeriod sitting, bool opportunistic)
        => CommitteeAgendaLine.ForCadence(
            108,
            8,
            "PAED-008",
            "An annual EPA",
            opportunistic,
            QuotaWindow.For(QuotaPeriod.AcademicYear, sitting.End, OnTime),
            sitting);
}
