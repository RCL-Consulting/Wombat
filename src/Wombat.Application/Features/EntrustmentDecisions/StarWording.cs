using System.Globalization;
using Wombat.Application.Common.Email;
using Wombat.Domain.Curricula;
using Wombat.Domain.EntrustmentDecisions;

namespace Wombat.Application.Features.EntrustmentDecisions;

/// <summary>
/// The words every surface says a STAR stopped being in force with (T405, flow 20, cdS10): My authorisations and the STAR
/// register (through <c>StarWords</c>, T366) and the portfolio's and the certificate's PDFs. Moved here from the web app's
/// <c>StarWords</c>, as <c>CommitteeDecisionWording</c> was in flow 19, taking primitives so a page (from DTOs) and a PDF
/// (from entities) say the same thing the same way.
/// </summary>
public static class StarWording
{
    /// <summary>
    /// The day a STAR stopped being in force: a revocation's South African day, or the day after an expiry date, since a
    /// STAR is valid through it (S3). Null for one still in force, and for a superseded one (no supersession day is stored).
    /// </summary>
    public static DateOnly? Since(EntrustmentDecisionStatus status, DateTime? revokedOnUtc, DateOnly? expiresOn)
        => status switch
        {
            EntrustmentDecisionStatus.Revoked when revokedOnUtc is { } revokedOn
                => ProgrammeCalendar.DateOf(DateTime.SpecifyKind(revokedOn, DateTimeKind.Utc)),
            EntrustmentDecisionStatus.Expired when expiresOn is { } lastDay => lastDay.AddDays(1),
            _ => null
        };

    /// <summary>
    /// Why it is no longer in force, in the reviser's name and words (Q8, T367): "Revoked by Refilwe Mokoena: Staged on
    /// …"; "Its expiry date, 2026-11-02, passed."; "Expired." for an expired one with no date held. Empty for any other
    /// status.
    /// </summary>
    public static string Why(EntrustmentDecisionStatus status, string? revokedByName, string? reason, DateOnly? expiresOn)
        => status switch
        {
            EntrustmentDecisionStatus.Revoked => Revoked(revokedByName, reason),
            EntrustmentDecisionStatus.Expired when expiresOn is { } lastDay => $"Its expiry date, {EmailWords.Day(lastDay)}, passed.",
            // A stored Expired STAR with no expiry date cannot come from MarkExpired, but a "why" is never left empty.
            EntrustmentDecisionStatus.Expired => "Expired.",
            _ => string.Empty
        };

    /// <summary>
    /// "Superseded by STAR #18, issued 2026-10-13." (no supersession date is stored); with <paramref name="atLevel" />, the
    /// PDF's "Superseded by STAR #18, issued 2026-10-13, at level 5." (cdS10).
    /// </summary>
    public static string Superseded(int successorId, DateOnly? successorIssuedOn, string? atLevel = null)
    {
        var issued = successorIssuedOn is { } issuedOn ? $", issued {EmailWords.Day(issuedOn)}" : string.Empty;
        var level = atLevel is null ? string.Empty : $", at level {atLevel}";
        return string.Create(CultureInfo.InvariantCulture, $"Superseded by STAR #{successorId}{issued}{level}.");
    }

    /// <summary>
    /// The register's row line under a revoked or superseded STAR (S4, C22): "Revoked 2026-10-13 at 09:12 SAST by Refilwe
    /// Mokoena: Staged on …"; "Superseded by STAR #18, issued 2026-10-13.". Null for a row with nothing to add.
    /// </summary>
    public static string? RowLine(
        EntrustmentDecisionStatus status,
        DateTime? revokedOnUtc,
        string? revokedByName,
        string? reason,
        int? successorId,
        DateOnly? successorIssuedOn)
    {
        switch (status)
        {
            case EntrustmentDecisionStatus.Revoked when revokedOnUtc is { } revokedOn:
                var by = revokedByName is null ? string.Empty : $" by {revokedByName}";
                var said = string.IsNullOrWhiteSpace(reason) ? "." : $": {reason}";
                return $"Revoked {EmailWords.DayAtTime(revokedOn)}{by}{said}";
            case EntrustmentDecisionStatus.Superseded when successorId is { } successor:
                return Superseded(successor, successorIssuedOn);
            default:
                return null;
        }
    }

    private static string Revoked(string? by, string? reason)
    {
        var lead = by is null ? "Revoked" : $"Revoked by {by}";
        return string.IsNullOrWhiteSpace(reason) ? lead + "." : $"{lead}: {reason}";
    }
}
