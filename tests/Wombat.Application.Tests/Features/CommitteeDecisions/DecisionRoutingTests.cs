using FluentAssertions;
using Wombat.Application.Common.Security;
using Wombat.Application.Features.CommitteeDecisions;
using Wombat.Domain.CommitteeDecisions;

namespace Wombat.Application.Tests.Features.CommitteeDecisions;

/// <summary>
/// Who decides an EPA (T131 slice 3, Decision 3): every panel eligible for the trainee, whatever the EPA (T431: one
/// committee, the neonatal EPAs 4 and 5 included); never another institution's panel, nor a panel that covers another
/// speciality. The agenda's own tests show EPAs 4 and 5 planned for the institution's committee
/// (<c>CommitteeAgendaHandlerTests</c>).
/// </summary>
public sealed class DecisionRoutingTests
{
    private const int InstitutionA = 1;
    private const int InstitutionB = 2;
    private const int Paediatrics = 1;
    private const int Surgery = 2;
    private const int GeneralPaediatrics = 11;
    private const int GeneralSurgery = 21;

    private static readonly TraineeScope PaedsTraineeAtA = new(InstitutionA, Paediatrics, GeneralPaediatrics);
    private static readonly TraineeScope SurgeryTraineeAtA = new(InstitutionA, Surgery, GeneralSurgery);

    // ─── The predicate ───────────────────────────────────────────────────────

    [Fact]
    public void Eligibility_IsTheTraineesInstitution_AndInstitutionWideOrTheTraineesSpeciality()
    {
        DecisionRouting.IsEligible(General(1, InstitutionA), PaedsTraineeAtA).Should().BeTrue();
        DecisionRouting.IsEligible(General(2, InstitutionB), PaedsTraineeAtA).Should().BeFalse("another institution's");
        DecisionRouting.IsEligible(General(3, InstitutionA, Paediatrics), PaedsTraineeAtA).Should().BeTrue();
        DecisionRouting.IsEligible(General(4, InstitutionA, Surgery), PaedsTraineeAtA).Should().BeFalse("another speciality's");
        DecisionRouting.IsEligible(General(4, InstitutionA, Surgery), SurgeryTraineeAtA).Should().BeTrue();
        DecisionRouting.IsEligible(General(5, InstitutionB, Paediatrics), PaedsTraineeAtA)
            .Should().BeFalse("a speciality id is national: it counts only at the trainee's institution");
        DecisionRouting.IsEligible(General(6, InstitutionA), null).Should().BeFalse("a trainee with no profile");
        DecisionRouting.IsEligible(General(7, InstitutionA, Paediatrics), new TraineeScope(InstitutionA, null, null))
            .Should().BeFalse("a speciality panel cannot cover a trainee whose speciality is unknown");
    }

    // ─── Fixture ─────────────────────────────────────────────────────────────

    private static DecisionPanel General(int id, int institutionId, int? specialityId = null)
        => new()
        {
            Id = id,
            Name = $"Panel {id}",
            InstitutionId = institutionId,
            Scope = specialityId is null ? DecisionPanelScope.Institution : DecisionPanelScope.Speciality,
            SpecialityId = specialityId
        };
}
