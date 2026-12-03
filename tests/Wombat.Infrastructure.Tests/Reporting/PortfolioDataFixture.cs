using Wombat.Application.Features.Epas;
using Wombat.Application.Features.Reporting;
using Wombat.Domain.Activities;
using Wombat.Domain.Activities.Workflow;
using Wombat.Infrastructure.Reporting;

namespace Wombat.Infrastructure.Tests.Reporting;

/// <summary>
/// A minimal portfolio to render from (T405, flow 20, contracts § 0.8): Dr Molefe's frame, as R3-P01 draws it, on record day
/// 2026-11-29, and every section empty. A lane's test extends it with <c>with</c>.
/// </summary>
internal static class PortfolioDataFixture
{
    public static readonly DateOnly RecordDay = new(2026, 11, 29);

    public const string BaseUrl = "https://wombat.rcl.co.za";

    /// <summary>Dr Molefe's completed programme (R3-P01).</summary>
    public static PortfolioFrameData Frame { get; } = new(
        TraineeName: "Lerato Molefe",
        InstitutionName: "Kgosi Kgari Teaching Hospital",
        ProgrammeName: "Paediatric EPA Curriculum (11.1)",
        SpecialityName: "Paediatrics",
        SubSpecialityName: "Paediatrics",
        SubSpecialityId: 1,
        CollegeName: "College of Paediatricians of South Africa (CPSA)",
        DefaultScaleName: "CPSA Paediatric Entrustment Scale v11.1",
        Programme: new PortfolioProgramme(PortfolioProgrammeState.Completed, RecordDay),
        ProgrammeStartDate: new DateOnly(2023, 1, 15),
        RecordDay: RecordDay,
        FromDate: new DateOnly(2023, 1, 15),
        ToDate: RecordDay,
        DataExportRequest: null,
        BaseUrl: BaseUrl);

    /// <summary>An empty activities section.</summary>
    public static ActivitiesSectionData NoActivities { get; } = Activities([]);

    /// <summary>The activities section holding <paramref name="activities" />, as one group headed <paramref name="typeName" />.</summary>
    public static ActivitiesSectionData Activities(
        IReadOnlyList<Activity> activities,
        Dictionary<(int ActivityTypeId, int Version), ActivityTypeVersion>? schemaVersions = null,
        IReadOnlyDictionary<(int ActivityTypeId, int Version), Workflow?>? workflows = null,
        string typeName = "Activity")
        => new(
            activities.ToList(),
            activities.Count == 0
                ? []
                : [new PortfolioTypeGroup(activities[0].ActivityTypeId, typeName, activities.ToList())],
            [],
            schemaVersions ?? [],
            workflows ?? new Dictionary<(int ActivityTypeId, int Version), Workflow?>(),
            EntrustmentRungLookup.Empty,
            PortfolioFieldReferences.Empty);

    /// <summary>The portfolio: Dr Molefe's frame and every section empty.</summary>
    public static PortfolioData Empty { get; } = new(
        Frame,
        new StarsSectionData([]),
        new CommitteeSectionData([], new Dictionary<string, string>()),
        PortfolioEpaProgress.Build(
            RecordDay,
            RecordDay,
            null,
            new PortfolioProgramme(PortfolioProgrammeState.Completed, RecordDay),
            null,
            [],
            new HashSet<int>()),
        NoActivities,
        new MsfSectionData([]),
        new AuditSectionData([]));

    /// <summary>The data-export summary's request (R3-D01): an Export request made 2026-11-29 08:43 SAST.</summary>
    public static DataExportRequestRef SummaryRequest { get; } = new(
        new Guid("6f1c2d3e-4b5a-4c6d-8e7f-901a2b3c4d5e"),
        Wombat.Domain.DataRights.DataRightsRequestType.Export,
        new DateTime(2026, 11, 29, 6, 43, 0, DateTimeKind.Utc));
}
