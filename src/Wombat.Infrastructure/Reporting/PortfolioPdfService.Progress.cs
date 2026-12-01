using Microsoft.EntityFrameworkCore;
using Wombat.Application.Features.Activities.Queries.GetEpaTrajectoryForTrainee;
using Wombat.Application.Features.Curricula;
using Wombat.Application.Features.Curricula.Quota;
using Wombat.Application.Features.Reporting;
using Wombat.Domain.Curricula;
using Wombat.Domain.Identity;

namespace Wombat.Infrastructure.Reporting;

internal sealed partial class PortfolioPdfService
{
    /// <summary>
    /// The per-EPA section's data (T169), from the two reads behind the trainee's progress page: the quota reader for the
    /// targets and the trajectory for the rated observations. Neither is re-derived here.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>Which programme.</b> <paramref name="profile" />, the one the cover names: <c>TraineeScopeResolver</c>'s
    /// preferred profile, which the export was authorised against: the programme the trainee's progress page reads too,
    /// a completed or deactivated one included (T252). A graduation export is exactly the one that must show its targets,
    /// so the section reads the cover's profile whatever its state, and says what that state is.
    /// </para>
    /// <para>
    /// <b>Which day.</b> <see cref="PortfolioEpaProgress.ReadOn" />: the export's last day, or the record day (the request's,
    /// on the South African calendar, A1; T405 replaced the clock this read) when the export is open-ended or ends in the
    /// future (a future day would read a period that has not happened), and never after the day a completed or deactivated
    /// programme ended. Every window from that day's back to the one containing the export's first day is listed (the
    /// whole programme when there is none), so an annual export shows both of that year's semesters and a graduation
    /// export every one. The window the programme ended in holds no target unless it ended in that window's last month
    /// (D49, T209), which the quota reader applies.
    /// </para>
    /// <para>
    /// <b>Scope.</b> The export was authorised for this trainee before this runs (<c>ExportPortfolio</c>, or the data
    /// subject's own access request). The quota reader reads progress rows, never an activity, and every figure on it is
    /// about this trainee, as on the progress page and the committee's dashboards. The trajectory reads activities
    /// through the caller's read scope and the export's dates, the same cut as the activity list below it, so every
    /// rated observation counted here is one the PDF lists.
    /// </para>
    /// </remarks>
    private async Task<PortfolioEpaProgress> LoadEpaProgressAsync(
        PortfolioExportRequest request,
        TraineeProfile? profile,
        CancellationToken cancellationToken)
    {
        var today = request.RecordDay;
        var programme = PortfolioProgramme.Of(profile);
        var asOf = PortfolioEpaProgress.ReadOn(today, request.ToDate, programme);

        var targets = profile is null
            ? null
            : await TraineeQuotaProgressReader.ReadForProfileAsync(
                _dbContext,
                profile,
                asOf,
                periodsFrom: request.FromDate ?? DateOnly.MinValue,
                cancellationToken);

        // The handler itself, not a copy of it: the chart on the progress page and this section cannot disagree.
        var trajectories = await new GetEpaTrajectoryForTraineeQueryHandler(_dbContext).Handle(
            new GetEpaTrajectoryForTraineeQuery(request.TraineeUserId, request.Principal, request.FromDate, request.ToDate),
            cancellationToken);

        // Of the EPAs with rated evidence and no target, the ones this programme holds the trainee's item for whose EPA
        // is deactivated (T158). The reader's owner predicate: another institution's local item is not this trainee's.
        // An ended programme's targets are the list it ended with (T312), which holds every item in force on the last day,
        // an EPA paused since included: so an untargeted item of its curriculum was paused when the programme ended. One
        // paused then and reactivated since is not NotInForce now, so it prints as an EPA with evidence and no target, not
        // with the paused note (review B7): the catalogue keeps only an EPA's current pause, and neither says anything false.
        var targeted = targets?.Items.Select(item => item.EpaId).ToHashSet() ?? [];
        var untargeted = trajectories
            .Select(trajectory => trajectory.EpaId)
            .Where(epaId => !targeted.Contains(epaId))
            .ToArray();
        var deactivated = profile is null || untargeted.Length == 0
            ? []
            : await ProgrammeItems.OfCurriculum(_dbContext, profile)
                .NotInForce()
                .Where(item => untargeted.Contains(item.EpaId))
                .Select(item => item.EpaId)
                .ToListAsync(cancellationToken);

        // The key's levels (Q23): each item's pinned scale, and each trajectory's, with their levels' descriptions.
        var itemIds = targets?.Items.Select(item => item.CurriculumItemId).ToArray() ?? [];
        var itemScaleIds = itemIds.Length == 0
            ? new Dictionary<int, int>()
            : (await _dbContext.Set<CurriculumItem>()
                .AsNoTracking()
                .Where(item => itemIds.Contains(item.Id) && item.ScaleId != null)
                .Select(item => new { item.Id, ScaleId = item.ScaleId!.Value })
                .ToListAsync(cancellationToken))
                .ToDictionary(item => item.Id, item => item.ScaleId);
        var levels = await PortfolioLevels.LoadAsync(
            _dbContext,
            itemScaleIds.Values.Concat(trajectories.Select(trajectory => trajectory.ScaleId).OfType<int>()),
            subSpecialityId: null,
            cancellationToken);

        // Q21 (cdS2): the section reads and prints against AsOf, the export's last day, never the day the file was made;
        // so a period's running-or-closed is judged on AsOf too, and a completed record's section reads alike whichever
        // day it is exported (build-plan B2).
        return PortfolioEpaProgress.Build(
            asOf,
            asOf,
            request.FromDate,
            programme,
            targets,
            trajectories,
            deactivated.ToHashSet(),
            itemScaleIds,
            levels);
    }
}
