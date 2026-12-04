using Wombat.Application.Features.Activities;
using Wombat.Application.Features.Curricula;
using Wombat.Application.Features.Reporting;
using Wombat.Domain.Activities.Schema;

namespace Wombat.Infrastructure.Reporting;

internal sealed partial class PortfolioPdfService
{
    /// <summary>Section 4's data (lane B): the activities by type (T423), in their order, and what names their fields.</summary>
    private async Task<ActivitiesSectionData> LoadActivitiesAsync(
        PortfolioExportRequest request,
        PortfolioActivityRead read,
        IReadOnlyDictionary<int, EndedEpaName> epaNames,
        CancellationToken cancellationToken)
    {
        // By activity type, never by its name (T423): two types sharing a name print as two headings, each saying whose
        // it is, and one type's activities stay one group across its versions. Whose a type is is read only for types
        // whose name another in the file shares. Within a group, newest encounter first, to agree with the date the PDF
        // prints beside each activity (T119), then the id, so two activities of one type on one day fall the same way on
        // every render (cdS5). In memory with the one comparer, never the database's collation.
        var sharing = PortfolioTypeGroups.SharingAName(read.Activities);
        var owners = sharing.Count == 0
            ? new Dictionary<int, ActivityTypeOwnerWords>()
            : await ActivityTypeAdminScope.OwnerWordsAsync(_dbContext, sharing, cancellationToken);
        var groups = PortfolioTypeGroups.Build(read.Activities, owners);
        var activities = groups.SelectMany(group => group.Activities).ToList();

        // T199: an EPA, person or campaign field stores an id, which the export printed ("EPA: 3"). Each is named here,
        // once per kind, and handed to the composer, which has no database.
        var fieldReferences = await PortfolioFieldReferences.LoadAsync(
            _dbContext, activities, read.ParsedSchemas, request.TraineeUserId, cancellationToken, epaNames);

        // The order the activities section prints the same groups in.
        var typeSummaries = groups
            .Select(group => new PortfolioTypeSummary(group.Heading, group.Activities.Count, group.Activities.Count(read.IsComplete)))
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
            groups,
            typeSummaries,
            read.SchemaVersions,
            read.Workflows,
            read.RungLabels,
            fieldReferences,
            levels);
    }
}
