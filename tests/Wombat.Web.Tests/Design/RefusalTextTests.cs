using FluentAssertions;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.EntityFrameworkCore;
using Wombat.Application.Common.Persistence;
using Wombat.Web.Components.Shared;

namespace Wombat.Web.Tests.Design;

/// <summary>
/// A refusal is shown in its own words (T213): a validator's as its messages, never FluentValidation's log format, and any
/// other exception's message as it is.
/// </summary>
public sealed class RefusalTextTests
{
    [Fact]
    public void AValidatorsRefusal_IsItsMessages_EachOnce_InTheValidatorsOrder()
    {
        var refusal = new ValidationException(
        [
            new ValidationFailure("PresentUserIds", "A committee decision needs a quorum."),
            new ValidationFailure("Rationale", "'Rationale' must not be empty."),
            new ValidationFailure("PresentUserIds", "A committee decision needs a quorum.")
        ]);

        refusal.Message.Should().StartWith("Validation failed:", "the exception itself is unchanged, for the audit row");
        RefusalText.Of(refusal).Should().Be("A committee decision needs a quorum. 'Rationale' must not be empty.");
    }

    [Fact]
    public void AValidatorsRefusalWithNoFailures_FallsBackToItsMessage()
        => RefusalText.Of(new ValidationException("The request is not valid.")).Should().Be("The request is not valid.");

    public static TheoryData<Exception> DatabaseFailures() => new()
    {
        new DbUpdateException("An error occurred while saving the entity changes. See the inner exception for details."),
        new DbUpdateConcurrencyException("The database operation was expected to affect 1 row(s), but actually affected 0 row(s)."),
        new FakeDbException("Exception while reading from stream"),
        new TimeoutException("The operation has timed out."),
        // EF's execution strategy, around the provider's exception: the text the T295 states sweep found on eight pages.
        // Hidden: the same shape as a lock's busy refusal, which is told apart by its type (below).
        new InvalidOperationException(
            "An exception has been raised that is likely due to a transient failure.",
            new FakeDbException("Exception while reading from stream")),
        new InvalidOperationException(
            "An exception has been raised that is likely due to a transient failure.",
            new TimeoutException("The operation has timed out."))
    };

    [Theory]
    [MemberData(nameof(DatabaseFailures))]
    public void TheDatabasesOwnFailure_IsTheFixedSentence_NeverItsText(Exception failure)
    {
        // T272: the database's text is written for a developer.
        RefusalText.Of(failure).Should().Be(DatabaseFailure.Sentence);
        RefusalText.Of(failure).Should().NotContain(failure.Message);
    }

    [Fact]
    public void ALockThatGaveUpWaiting_IsShownInItsBusySentence_NotHidden()
    {
        // A hold's busy refusal carries the provider's exception directly underneath, as EF's transient wrapper does; its
        // type says it is a refusal written for the person who clicked (T272 review).
        var busy = new Wombat.Application.Common.Interfaces.HoldBusyException(
            Wombat.Infrastructure.Activities.EpaCreditLock.ChangeBusy, new FakeDbException("Exception while reading from stream"));

        RefusalText.Of(busy).Should().Be(Wombat.Infrastructure.Activities.EpaCreditLock.ChangeBusy);
    }

    [Fact]
    public void ARefusalCarryingTheDatabasesRefusalUnderneath_KeepsItsOwnWords()
    {
        // A handler that translates a refused save keeps the save underneath for the audit pipeline (T201); the page
        // shows the translation, not the fixed sentence.
        var refusal = new InvalidOperationException(
            Wombat.Application.Features.Activities.ActivityConcurrency.Changed,
            new DbUpdateConcurrencyException("affected 0 row(s)"));

        RefusalText.Of(refusal).Should().Be(Wombat.Application.Features.Activities.ActivityConcurrency.Changed);
    }

    [Fact]
    public void AnyOtherRefusal_IsItsMessage()
        => RefusalText.Of(new InvalidOperationException("Only the panel's chair can do this."))
            .Should().Be("Only the panel's chair can do this.");

    private sealed class FakeDbException(string message) : System.Data.Common.DbException(message);
}
