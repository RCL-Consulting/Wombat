using Wombat.Application.Features.Reporting;

namespace Wombat.Infrastructure.Reporting;

/// <summary>
/// What the portfolio's and the summary's frame print (T405, flow 20): the title page, the running header, the footer and
/// the metadata. Loaded by <c>PortfolioPdfService.Frame.cs</c>; every section receives it too, for the record day and the
/// trainee's name.
/// </summary>
/// <param name="TraineeName">The trainee's display name; their user id when no name is held.</param>
/// <param name="InstitutionName">The issuer: the preferred profile's institution (T101, S2). Null with no programme (T27).</param>
/// <param name="ProgrammeName">The curriculum's name; null with no programme.</param>
/// <param name="CollegeName">The College whose catalogue the curriculum is (Q23, the facts' "EPAs and entrustment scale").</param>
/// <param name="DefaultScaleName">The sub-speciality's default entrustment scale's name (Q23).</param>
/// <param name="Programme">The programme's state and last day, as section 3 reads it.</param>
/// <param name="ProgrammeStartDate">The programme's first day; null with no programme.</param>
/// <param name="RecordDay">The day Wombat produced the file, South African calendar (A1): "Record as on".</param>
/// <param name="FromDate">The export's first encounter day, or null for none.</param>
/// <param name="ToDate">The export's last encounter day, or null for none.</param>
/// <param name="DataExportRequest">The request a data-export summary is part of (cdS4); null for a portfolio.</param>
/// <param name="BaseUrl"><c>Wombat:BaseUrl</c>; null or empty prints T22's fallback.</param>
internal sealed record PortfolioFrameData(
    string TraineeName,
    string? InstitutionName,
    string? ProgrammeName,
    string? SpecialityName,
    string? SubSpecialityName,
    int? SubSpecialityId,
    string? CollegeName,
    string? DefaultScaleName,
    PortfolioProgramme Programme,
    DateOnly? ProgrammeStartDate,
    DateOnly RecordDay,
    DateOnly? FromDate,
    DateOnly? ToDate,
    DataExportRequestRef? DataExportRequest,
    string? BaseUrl)
{
    /// <summary>Whether this is a data-export summary rather than a portfolio.</summary>
    public bool IsSummary => DataExportRequest is not null;

    /// <summary>Whether the trainee has a programme on record (X02 when not).</summary>
    public bool HasProgramme => Programme.State != PortfolioProgrammeState.None;
}
