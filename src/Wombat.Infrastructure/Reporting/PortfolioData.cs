namespace Wombat.Infrastructure.Reporting;

/// <summary>
/// The portfolio's data, one record per section (T405, flow 20, contracts § 0.4), so each lane edits only its own section's
/// data and loader. Built by <see cref="PortfolioPdfService" />'s loader partials; the composer has no database.
/// </summary>
internal sealed record PortfolioData(
    PortfolioFrameData Frame,
    StarsSectionData Stars,
    CommitteeSectionData Committee,
    PortfolioEpaProgress Progress,
    ActivitiesSectionData Activities,
    MsfSectionData Msf,
    AuditSectionData Audit);
