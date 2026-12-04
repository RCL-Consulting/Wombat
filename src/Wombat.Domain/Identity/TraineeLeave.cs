namespace Wombat.Domain.Identity;

/// <summary>
/// The kinds of leave that interrupt a registrar's training and push out their expected completion (T139): the two the
/// College named (EPA-PROGRAMME § 3F, the follow-up's question 3, 2026-12-04). Stored as its number;
/// <c>CK_TraineeLeaves_Kind</c> refuses any other.
/// </summary>
/// <remarks>
/// No "Other": the College named these two, and nothing in Wombat reads the kind beyond showing it. A third kind is one
/// enum member, one check-constraint value and one label, when the College names one.
/// </remarks>
public enum TraineeLeaveKind
{
    /// <summary>Maternity leave.</summary>
    Maternity = 0,

    /// <summary>Long sick leave.</summary>
    LongSick = 1
}

/// <summary>
/// One interruption of a registrar's training (T139): from one day to another, both inclusive, of one kind. Every day of it
/// is added to the programme's 48 months of training (<see cref="ProgrammeLength" />), so the expected completion moves out
/// by its length. Recorded and removed only through <see cref="TraineeProfile.RecordLeave" /> and
/// <see cref="TraineeProfile.RemoveLeave" />, which hold it inside the programme and apart from every other leave.
/// </summary>
/// <remarks>
/// Leave moves only the expected completion. It does not pause semester targets, the finishing exemption (D49), or the six
/// months a registrar trains before a committee sitting (T430): the operator's default, Proposed in T139.
/// </remarks>
public sealed class TraineeLeave
{
    public int Id { get; private set; }

    public int TraineeProfileId { get; private set; }

    /// <summary>The first day of leave.</summary>
    public DateOnly FromDate { get; private set; }

    /// <summary>The last day of leave, on or after <see cref="FromDate" />.</summary>
    public DateOnly ToDate { get; private set; }

    public TraineeLeaveKind Kind { get; private set; }

    /// <summary>The days the leave holds, both ends included: what it adds to the expected completion.</summary>
    public int Days => ProgrammeLength.LeaveDays(FromDate, ToDate);

    private TraineeLeave()
    {
    }

    internal TraineeLeave(DateOnly fromDate, DateOnly toDate, TraineeLeaveKind kind)
    {
        FromDate = fromDate;
        ToDate = toDate;
        Kind = kind;
    }
}
