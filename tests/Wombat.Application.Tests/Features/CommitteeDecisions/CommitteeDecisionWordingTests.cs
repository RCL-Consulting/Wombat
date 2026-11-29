using FluentAssertions;
using Wombat.Application.Features.CommitteeDecisions;
using Wombat.Domain.CommitteeDecisions;

namespace Wombat.Application.Tests.Features.CommitteeDecisions;

/// <summary>
/// T403 (Q19, K6, C3): a review's kind and a resolved appeal's effect in running text, shared by the committee's mails, the
/// coordinator's digest and the review page. The clauses carry no full stop: a mail continues them (", and it is final.")
/// and the page adds one (<c>ReviewWords</c>).
/// </summary>
public sealed class CommitteeDecisionWordingTests
{
    [Theory]
    [InlineData(CommitteeReviewType.AnnualProgression, false, "annual progression review")]
    [InlineData(CommitteeReviewType.PreGraduation, false, "pre-graduation review")]
    [InlineData(CommitteeReviewType.EntrustmentOnly, false, "entrustment-only review")]
    [InlineData(CommitteeReviewType.AnnualProgression, true, "formative check-in")]
    [InlineData(CommitteeReviewType.PreGraduation, true, "formative check-in")]
    [InlineData(CommitteeReviewType.EntrustmentOnly, true, "formative check-in")]
    public void ReviewInSentence_IsTheTypeLabelInLowerCase_FormativeOverType(CommitteeReviewType type, bool isFormative, string expected)
    {
        CommitteeDecisionWording.ReviewInSentence(type, isFormative).Should().Be(expected);
        CommitteeDecisionWording.ReviewInSentence(type, isFormative).Should()
            .Be(char.ToLowerInvariant(CommitteeDecisionWording.ReviewTypeLabel(type, isFormative)[0]) +
                CommitteeDecisionWording.ReviewTypeLabel(type, isFormative)[1..]);
    }

    [Fact]
    public void Replaces_NamesBothCategories_WithNoFullStop()
        => CommitteeDecisionWording.Replaces(
                CommitteeDecisionCategory.SatisfactoryWithObservations,
                CommitteeDecisionCategory.InadequateProgressAdditionalTraining)
            .Should().Be("Satisfactory with Observations replaces Inadequate Progress — Additional Training");

    [Theory]
    [InlineData(null, null)]
    [InlineData(CommitteeDecisionCategory.SatisfactoryProgress, null)]
    [InlineData(null, CommitteeDecisionCategory.SatisfactoryProgress)]
    public void Replaces_WithEitherCategoryMissing_NamesTheBodies(CommitteeDecisionCategory? replacement, CommitteeDecisionCategory? current)
        => CommitteeDecisionWording.Replaces(replacement, current)
            .Should().Be("The appeal body's decision replaces the committee's");

    [Fact]
    public void StaysInForce_NamesTheCategory_WithNoFullStop()
        => CommitteeDecisionWording.StaysInForce(CommitteeDecisionCategory.InadequateProgressAdditionalTraining)
            .Should().Be("Inadequate Progress — Additional Training stays in force");

    [Fact]
    public void StaysInForce_WithNoCategory_NamesTheCommitteesDecision()
        => CommitteeDecisionWording.StaysInForce(null).Should().Be("The committee's decision stays in force");
}
