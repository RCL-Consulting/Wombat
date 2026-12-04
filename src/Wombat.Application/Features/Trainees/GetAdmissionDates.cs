using System.Security.Claims;
using MediatR;
using Wombat.Application.Features.Curricula.Quota;
using Wombat.Domain.Identity;

namespace Wombat.Application.Features.Trainees;

/// <summary>
/// What the Admit form says about the programme start it holds (T373, flow 11, S18, M03, M06, M07; T306's admission half):
/// the training year it gives today, and the expected completion it gives (T139: 48 months of training from the start,
/// <see cref="ProgrammeLength" />). Asked again each time the start changes, so the page calls neither
/// <see cref="TraineeProfile.StageOn" /> nor <see cref="ProgrammeLength" /> itself.
/// </summary>
/// <remarks>
/// Until T139 it took the registrar and the curriculum, because the completion was derived from the curriculum's longest
/// item window and only for a curriculum the registrar was offered (B12). The completion no longer depends on either.
/// </remarks>
public sealed record GetAdmissionDatesQuery(DateOnly ProgrammeStart, ClaimsPrincipal Principal) : IRequest<AdmissionDatesDto>;

/// <param name="Today">Today on the South African calendar: what the training year is counted to.</param>
/// <param name="TrainingYear">The training year on <paramref name="Today" />; null when the programme has not started (M06).</param>
/// <param name="ExpectedCompletion">
/// The last day of 48 months of training from the start, before any leave (T139); null for a start admission refuses
/// (outside <see cref="UpdateTraineeProfileCommandValidator.EarliestDate" /> to <see cref="UpdateTraineeProfileCommandValidator.LatestDate" />).
/// </param>
/// <param name="StartsMoreThanFourYearsAgo">The start is more than four years before today (M07): a warning, never a refusal.</param>
public sealed record AdmissionDatesDto(
    DateOnly Today,
    int? TrainingYear,
    DateOnly? ExpectedCompletion,
    bool StartsMoreThanFourYearsAgo);

public sealed class GetAdmissionDatesQueryHandler : IRequestHandler<GetAdmissionDatesQuery, AdmissionDatesDto>
{
    private readonly TimeProvider _clock;

    public GetAdmissionDatesQueryHandler(TimeProvider? clock = null)
    {
        _clock = clock ?? TimeProvider.System;
    }

    public Task<AdmissionDatesDto> Handle(GetAdmissionDatesQuery request, CancellationToken cancellationToken)
    {
        TraineeAdministrationRules.DemandTraineeAdministration(request.Principal);

        var today = QuotaCalendar.Today(_clock);
        var start = request.ProgrammeStart;
        return Task.FromResult(new AdmissionDatesDto(
            today,
            TraineeProfile.StageOn(start, today),
            start < UpdateTraineeProfileCommandValidator.EarliestDate || start > UpdateTraineeProfileCommandValidator.LatestDate
                ? null
                : TraineeProfile.ExpectedFor(start),
            start < today.AddYears(-4)));
    }
}
