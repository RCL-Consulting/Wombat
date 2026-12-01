namespace Wombat.Infrastructure.Reporting;

/// <summary>Section 6's data: every recorded move of the file's activities, in the order made (lane B).</summary>
/// <param name="Entries">By moment, then the move's id (cdS5), so moves made in one minute fall the same way on every render.</param>
internal sealed record AuditSectionData(List<AuditEntry> Entries);

/// <summary>One recorded move in the audit trail, its states and the move named as the activity's page names them (T220).</summary>
/// <param name="ActorUserId">Who made the move, as stored.</param>
/// <param name="OccurredOn">The moment, UTC; printed on the South African clock (Q3).</param>
/// <param name="MoveId">The move's id: the order's last tie (cdS5). Never printed.</param>
/// <param name="ActorName">
/// Who made the move, by name (Q2, S14), from <see cref="PortfolioPeople" />: the id where no name is held (an erased mover's
/// pseudonym). Null reads as <paramref name="ActorUserId" />.
/// </param>
/// <param name="IsCreate">The create row, which prints with no From state: "—" then "Draft" (R3-P10).</param>
internal sealed record AuditEntry(
    string ActivityTypeName,
    int ActivityId,
    string FromStateLabel,
    string ToStateLabel,
    string TransitionLabel,
    string ActorUserId,
    DateTime OccurredOn,
    int MoveId = 0,
    string? ActorName = null,
    bool IsCreate = false)
{
    /// <summary>The By column: the name, or the id the record holds where it holds no name.</summary>
    public string By => ActorName ?? ActorUserId;
}
