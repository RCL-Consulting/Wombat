namespace Wombat.Application.Features.Reporting;

/// <param name="Principal">
/// The caller, so the PDF's CONTENTS obey the same gate that authorised the export. (T101)
/// </param>
/// <param name="RecordDay">
/// The day Wombat produced the file, on the South African calendar (T405, flow 20, A1): page 1's "Record as on" and every
/// present-tense state in the file. Passed in by the command; nothing that composes the document reads a clock, so two
/// exports of the same data on one day give one file.
/// </param>
/// <param name="DataExportRequest">The data-rights request a data-export summary is part of (cdS4); null for a portfolio.</param>
/// <remarks>
/// Without this the export gate and the export body disagreed: access was decided from the trainee's
/// current <c>TraineeProfile</c> while the activities query filtered on subject and dates alone. So a
/// Coordinator at the trainee's NEW institution received, in one PDF, assessments stamped to the old
/// one — rows <c>/activities/{id}</c> refuses them individually — and activities filed before the
/// subject had a profile at all were bundled in although no overseer may open them. Passing the
/// principal down makes the bundle exactly the union of what the caller may read one by one.
/// </remarks>
public sealed record PortfolioExportRequest(
    string TraineeUserId,
    DateOnly? FromDate,
    DateOnly? ToDate,
    System.Security.Claims.ClaimsPrincipal Principal,
    DateOnly RecordDay,
    DataExportRequestRef? DataExportRequest = null);

/// <summary>
/// The data-rights request a data-export summary belongs to (T405, flow 20, cdS4): its id, whether it was an Access or an
/// Export request, and when it was made.
/// </summary>
public sealed record DataExportRequestRef(
    Guid Id,
    Wombat.Domain.DataRights.DataRightsRequestType Type,
    DateTime RequestedOnUtc);

public sealed record PortfolioExportResult(
    byte[] PdfBytes,
    string FileName,
    string ContentHash);

/// <summary>
/// What Verify says of a hash (T379, flow 13, S10): its first generation and who made it, how many times the same file was
/// produced and the last time, and the first one's trainee, filter and file. People are ids, never names: Verify is open
/// to anyone holding the file.
/// </summary>
/// <param name="Kind">Which document the file is (T405, flow 20, Q8): a portfolio, a STAR's certificate or a data-export summary.</param>
/// <param name="Star">A certificate's STAR and its status now (Q11, Q16); null for every other kind, and for a STAR no longer held.</param>
/// <param name="DataRightsRequestId">A data-export summary's request (R3-V03); null for every other kind.</param>
/// <param name="ArchiveFileName">The zip a data-export summary was downloaded in; null for every other kind.</param>
public sealed record PortfolioExportRecordDto(
    string TraineeUserId,
    string FirstExportedByUserId,
    DateTime FirstExportedOn,
    DateTime LastExportedOn,
    int Count,
    DateOnly? FilterFromDate,
    DateOnly? FilterToDate,
    string ContentHash,
    string FileName,
    VerifiedDocumentKind Kind = VerifiedDocumentKind.Portfolio,
    StarStatusNowDto? Star = null,
    Guid? DataRightsRequestId = null,
    string? ArchiveFileName = null);

/// <summary>The kinds of PDF Verify answers for (T405, flow 20, Q8), as the page names them.</summary>
public enum VerifiedDocumentKind
{
    Portfolio = 1,
    StarCertificate = 2,
    DataExportSummary = 3
}

/// <summary>
/// A certified STAR's status on the day Verify is asked, on the South African calendar (T405, flow 20, Q11, Q16, cdS7):
/// an Active STAR whose expiry date has passed is no longer in force, before the expiry job marks it.
/// </summary>
/// <param name="DecisionId">The STAR's number.</param>
/// <param name="InForce">Whether it is in force today.</param>
/// <param name="Why">
/// When it is not: what ended it, never a reason or a name (Q16): "Superseded by STAR #18, issued 2026-11-29.", "Revoked
/// on 2026-11-29 at 07:39 SAST.", "Its expiry date, 2026-12-19, passed."; null while it is in force.
/// </param>
public sealed record StarStatusNowDto(int DecisionId, bool InForce, string? Why);
