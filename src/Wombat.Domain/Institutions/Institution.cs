using Wombat.Domain.Curricula;

namespace Wombat.Domain.Institutions;

public sealed class Institution
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string ShortCode { get; set; } = string.Empty;

    /// <summary>
    /// The key a seeder finds this row by, <c>demo</c> for the Demo Institution, or null for an institution an
    /// administrator made (T229). Written when a seeder creates the row and never changed after: no command writes it, so
    /// a new name or short code cannot lose it.
    /// </summary>
    public string? SeedKey { get; init; }

    public string? ContactEmail { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedOn { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// The month of the institution's semester-1 committee review (T438), or null when none is set. Written only through
    /// <see cref="SetReviewDate" />, with <see cref="SemesterOneReviewDay" />: both or neither, as the table's check holds.
    /// </summary>
    public int? SemesterOneReviewMonth { get; private set; }

    /// <summary>The day of <see cref="SemesterOneReviewMonth" /> (T438), or null when none is set.</summary>
    public int? SemesterOneReviewDay { get; private set; }

    /// <summary>
    /// When the institution's committee reviews each semester (T438), or null for the calendar before T438: each
    /// semester's review read as falling when the semester ends.
    /// </summary>
    public CommitteeReviewDate? ReviewDate => CommitteeReviewDate.From(SemesterOneReviewMonth, SemesterOneReviewDay);

    /// <summary>Sets the semester-1 review's day, or clears it with null (T438).</summary>
    public void SetReviewDate(CommitteeReviewDate? reviewDate)
    {
        SemesterOneReviewMonth = reviewDate?.Month;
        SemesterOneReviewDay = reviewDate?.Day;
    }

    // Specialities are owned by College (national), not Institution — see T091.
    // Institution-scoped concepts (trainees, activity types, forms) carry a direct InstitutionId.
}
