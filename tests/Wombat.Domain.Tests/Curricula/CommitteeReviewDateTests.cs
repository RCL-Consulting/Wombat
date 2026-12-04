using Wombat.Domain.Curricula;
using Wombat.Domain.Institutions;

namespace Wombat.Domain.Tests.Curricula;

/// <summary>
/// An institution's own committee review date (T438): six months apart, April to September for semester 1, and the
/// semesters themselves unmoved.
/// </summary>
public sealed class CommitteeReviewDateTests
{
    [Theory]
    [InlineData(5, 15, "2026-05-15", "2026-11-15")]
    [InlineData(6, 30, "2026-06-30", "2026-12-30")]
    // A review after semester 1's end: semester 2's falls in the next calendar year.
    [InlineData(7, 15, "2026-07-15", "2027-01-15")]
    // Six months on from 31 August has no 31st: the last day of February, a leap year's included.
    [InlineData(8, 31, "2026-08-31", "2027-02-28")]
    [InlineData(4, 1, "2026-04-01", "2026-10-01")]
    [InlineData(9, 30, "2026-09-30", "2027-03-30")]
    public void TheSecondReviewIsSixMonthsAfterTheFirst(int month, int day, string semesterOne, string semesterTwo)
    {
        var date = new CommitteeReviewDate(month, day);

        Assert.Equal(DateOnly.Parse(semesterOne), date.For(new AcademicPeriod(2026, 1)));
        Assert.Equal(DateOnly.Parse(semesterTwo), date.For(new AcademicPeriod(2026, 2)));
    }

    [Fact]
    public void ALeapYearsFebruaryTakesThe29th()
        => Assert.Equal(new DateOnly(2028, 2, 29), new CommitteeReviewDate(8, 31).SemesterTwoOn(2027));

    [Theory]
    [InlineData(3, 31)]
    [InlineData(10, 1)]
    [InlineData(1, 15)]
    [InlineData(4, 31)]
    [InlineData(6, 31)]
    [InlineData(9, 31)]
    [InlineData(5, 0)]
    [InlineData(5, 32)]
    public void ADayOutsideAprilToSeptemberOrNotInItsMonthIsRefused(int month, int day)
    {
        Assert.False(CommitteeReviewDate.IsValid(month, day));
        Assert.Throws<ArgumentOutOfRangeException>(() => new CommitteeReviewDate(month, day));
        Assert.Null(CommitteeReviewDate.From(month, day));
    }

    [Fact]
    public void NoneSetIsNull()
    {
        Assert.Null(CommitteeReviewDate.From(null, null));
        Assert.Null(CommitteeReviewDate.From(5, null));
        Assert.Null(CommitteeReviewDate.ReviewOn(null, new AcademicPeriod(2026, 1)));
    }

    [Fact]
    public void TheLastRepresentableYearsSecondReviewIsTotal()
        => Assert.Equal(DateOnly.MaxValue, new CommitteeReviewDate(7, 1).SemesterTwoOn(DateOnly.MaxValue.Year));

    [Fact]
    public void TheLabelsNameTheDayAndMonth()
    {
        var date = new CommitteeReviewDate(5, 15);
        Assert.Equal("15 May", date.SemesterOneLabel);
        Assert.Equal("15 November", date.SemesterTwoLabel);
    }

    /// <summary>
    /// The operator's reading (T438, Proposed): the review date moves the sitting, never the bucket. An encounter on 1 June
    /// is semester 1 and one on 1 July semester 2 whatever the institution's review date, set or not.
    /// </summary>
    [Theory]
    [InlineData(null, null)]
    [InlineData(5, 15)]
    [InlineData(8, 31)]
    public void AReviewDateNeverMovesTheSemesterAnEncounterIsBucketedIn(int? month, int? day)
    {
        var institution = new Institution { Name = "Elsewhere", ShortCode = "ELS" };
        institution.SetReviewDate(CommitteeReviewDate.From(month, day));

        Assert.Equal(new AcademicPeriod(2026, 1), AcademicPeriod.Containing(new DateOnly(2026, 6, 1)));
        Assert.Equal(new AcademicPeriod(2026, 1), AcademicPeriod.Containing(new DateOnly(2026, 6, 30)));
        Assert.Equal(new AcademicPeriod(2026, 2), AcademicPeriod.Containing(new DateOnly(2026, 7, 1)));
        Assert.Equal(new DateOnly(2026, 12, 31), new AcademicPeriod(2026, 2).End);
        Assert.Equal(month, institution.SemesterOneReviewMonth);
        Assert.Equal(day, institution.SemesterOneReviewDay);
    }

    [Fact]
    public void ClearingTheDateClearsBothColumns()
    {
        var institution = new Institution { Name = "Elsewhere", ShortCode = "ELS" };
        institution.SetReviewDate(new CommitteeReviewDate(5, 15));
        institution.SetReviewDate(null);

        Assert.Null(institution.SemesterOneReviewMonth);
        Assert.Null(institution.SemesterOneReviewDay);
        Assert.Null(institution.ReviewDate);
    }
}
