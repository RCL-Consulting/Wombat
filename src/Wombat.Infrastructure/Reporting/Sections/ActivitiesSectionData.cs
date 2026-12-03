using Wombat.Application.Features.Epas;
using Wombat.Domain.Activities;
using Wombat.Domain.Activities.Workflow;

namespace Wombat.Infrastructure.Reporting;

/// <summary>Section 4's data: the file's activities, grouped by instrument, with what names their fields (lane B).</summary>
/// <param name="Activities">Every activity of the file, in print order (cdS5): its group's, then newest encounter, then id.</param>
/// <param name="Groups">
/// The same activities by activity type, never by its name (T423): the groups in print order, each headed by the type's
/// name, with whose it is where another group shares the name (<see cref="PortfolioTypeGroups" />).
/// </param>
/// <param name="Workflows">Each activity's pinned workflow, or null where it has none that parses: what names its state (T220).</param>
/// <param name="FieldReferences">What the activities' EPA, person and campaign fields name, so none prints as an id (T199).</param>
/// <param name="Levels">
/// The entrustment scales the activities' scale fields resolve to, with each level's description, for the section's
/// closing key (T6, Q23). Null reads as none: no key prints.
/// </param>
internal sealed record ActivitiesSectionData(
    List<Activity> Activities,
    IReadOnlyList<PortfolioTypeGroup> Groups,
    IReadOnlyList<PortfolioTypeSummary> TypeSummaries,
    Dictionary<(int ActivityTypeId, int Version), ActivityTypeVersion> SchemaVersions,
    IReadOnlyDictionary<(int ActivityTypeId, int Version), Workflow?> Workflows,
    EntrustmentRungLookup RungLabels,
    PortfolioFieldReferences FieldReferences,
    PortfolioLevelScales? Levels = null);
