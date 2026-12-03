using System.Diagnostics.CodeAnalysis;
using Wombat.Application.Common.Security;
using Wombat.Domain.CommitteeDecisions;

namespace Wombat.Application.Features.CommitteeDecisions;

/// <summary>
/// Which panels take an EPA's entrustment decision for a trainee: the one routing rule (T131, Decision 3).
/// </summary>
/// <remarks>
/// <para>
/// A panel may review a trainee when it runs at the trainee's institution and is either institution-wide or covers the
/// trainee's speciality. The institution half is T182's; the speciality half is T194 item 2, folded in here, because before
/// it a Paediatrics panel accepted a Surgery trainee at the same hospital. A speciality id is national (T091), so it counts
/// only together with the institution, which this checks first.
/// </para>
/// <para>
/// Every EPA on the trainee's curriculum goes to every panel eligible for them: each university sets up its own Clinical
/// Competency Committee, and the neonatal EPAs are evaluated by the same one (T431: the College's answer to Q13). Scheduling
/// asks it (<see cref="CommitteeTraineeScope.MayScheduleFor" />), and so do the agenda planner and the decisions-due page.
/// </para>
/// </remarks>
public static class DecisionRouting
{
    /// <summary>
    /// Whether <paramref name="panel" /> may review <paramref name="trainee" />, and so decides every EPA on their
    /// curriculum: at the trainee's institution, and institution-wide or covering the trainee's speciality. False for a
    /// trainee with no profile (null).
    /// </summary>
    public static bool IsEligible(DecisionPanel panel, [NotNullWhen(true)] TraineeScope? trainee)
    {
        ArgumentNullException.ThrowIfNull(panel);

        if (trainee is null || panel.InstitutionId != trainee.InstitutionId)
        {
            return false;
        }

        return panel.Scope switch
        {
            DecisionPanelScope.Institution => true,
            DecisionPanelScope.Speciality => panel.SpecialityId is int specialityId && trainee.SpecialityId == specialityId,
            _ => false
        };
    }
}
