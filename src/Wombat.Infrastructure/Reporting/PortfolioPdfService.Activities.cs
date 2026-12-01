using Wombat.Application.Features.Reporting;
using Wombat.Domain.Activities.Schema;

namespace Wombat.Infrastructure.Reporting;

internal sealed partial class PortfolioPdfService
{
    /// <summary>Section 4's data (lane B): the activities in their order, grouped by instrument, and what names their fields.</summary>
    private async Task<ActivitiesSectionData> LoadActivitiesAsync(
        PortfolioExportRequest request,
        PortfolioActivityRead read,
        CancellationToken cancellationToken)
    {
        // By instrument, then newest encounter first, to agree with the date the PDF prints beside each activity (T119),
        // then the id, so two activities of one instrument on one day fall the same way on every render (cdS5). In memory
        // with the one comparer, never the database's collation.
        var activities = read.Activities
            .OrderBy(activity => activity.ActivityType.Name, ReportOrder.Text)
            .ThenByDescending(activity => activity.ObservedOn)
            .ThenBy(activity => activity.Id)
            .ToList();

        // T199: an EPA, person or campaign field stores an id, which the export printed ("EPA: 3"). Each is named here,
        // once per kind, and handed to the composer, which has no database.
        var fieldReferences = await PortfolioFieldReferences.LoadAsync(
            _dbContext, activities, read.ParsedSchemas, request.TraineeUserId, cancellationToken);

        var activitiesByType = activities
            .GroupBy(activity => activity.ActivityType.Name)
            .ToDictionary(group => group.Key, group => group.ToList());

        var typeSummaries = activitiesByType
            // The order the activities section prints the same groups in.
            .OrderBy(pair => pair.Key, ReportOrder.Text)
            .Select(pair => new PortfolioTypeSummary(pair.Key, pair.Value.Count, pair.Value.Count(read.IsComplete)))
            .ToList();

        // The closing key (T6, Q23): every scale a pinned schema's scale field resolves to, with its levels' descriptions.
        // The component keys only the levels its cards print.
        var scaleIds = read.ParsedSchemas.Values
            .SelectMany(schema => schema.Sections)
            .SelectMany(section => section.Fields)
            .Where(field => field.Type == FieldType.Scale)
            .Select(field => read.RungLabels.ResolveScaleKey(field.ScaleKey))
            .OfType<int>()
            .Distinct()
            .ToList();
        var levels = await PortfolioLevels.LoadAsync(_dbContext, scaleIds, subSpecialityId: null, cancellationToken);

        return new ActivitiesSectionData(
            activities,
            activitiesByType,
            typeSummaries,
            read.SchemaVersions,
            read.Workflows,
            read.RungLabels,
            fieldReferences,
            levels);
    }
}
