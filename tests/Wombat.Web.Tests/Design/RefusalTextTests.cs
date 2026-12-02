using FluentAssertions;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Wombat.Application.Common.Persistence;
using Wombat.Web.Components.Shared;

namespace Wombat.Web.Tests.Design;

/// <summary>
/// A refusal is shown in its own words (T213): a validator's as its messages, never FluentValidation's log format, and any
/// other refusal's message as it is (<see cref="RefusalText.WordsOf" />). Since T399 an exception that is no refusal (one
/// the framework threw) is the page's fixed sentence, logged (<see cref="RefusalText.Of(Exception, string, ILogger)" />).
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
        RefusalText.WordsOf(refusal).Should().Be("A committee decision needs a quorum. 'Rationale' must not be empty.");
    }

    [Fact]
    public void AValidatorsRefusalWithNoFailures_FallsBackToItsMessage()
        => RefusalText.WordsOf(new ValidationException("The request is not valid.")).Should().Be("The request is not valid.");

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
        RefusalText.WordsOf(failure).Should().Be(DatabaseFailure.Sentence);
        RefusalText.WordsOf(failure).Should().NotContain(failure.Message);
    }

    [Fact]
    public void ALockThatGaveUpWaiting_IsShownInItsBusySentence_NotHidden()
    {
        // A hold's busy refusal carries the provider's exception directly underneath, as EF's transient wrapper does; its
        // type says it is a refusal written for the person who clicked (T272 review).
        var busy = new Wombat.Application.Common.Interfaces.HoldBusyException(
            Wombat.Infrastructure.Activities.EpaCreditLock.ChangeBusy, new FakeDbException("Exception while reading from stream"));

        RefusalText.WordsOf(busy).Should().Be(Wombat.Infrastructure.Activities.EpaCreditLock.ChangeBusy);
    }

    [Fact]
    public void ARefusalCarryingTheDatabasesRefusalUnderneath_KeepsItsOwnWords()
    {
        // A handler that translates a refused save keeps the save underneath for the audit pipeline (T201); the page
        // shows the translation, not the fixed sentence.
        var refusal = new InvalidOperationException(
            Wombat.Application.Features.Activities.ActivityConcurrency.Changed,
            new DbUpdateConcurrencyException("affected 0 row(s)"));

        RefusalText.WordsOf(refusal).Should().Be(Wombat.Application.Features.Activities.ActivityConcurrency.Changed);
    }

    [Fact]
    public void AnyOtherRefusal_IsItsMessage()
        => RefusalText.WordsOf(new InvalidOperationException("Only the panel's chair can do this."))
            .Should().Be("Only the panel's chair can do this.");

    // ─── A refusal, or a failure (T399) ─────────────────────────────────────

    private const string Failed = "That did not go through, so nothing has changed. Try again, or come back in a few minutes.";

    [Fact]
    public void ARefusalThrownByWombat_IsShownInItsWords_AndNotLogged()
    {
        var log = new RecordingLogger();
        var refusal = Thrown(() => throw new InvalidOperationException("Only the panel's chair can do this."));

        RefusalText.IsRefusal(refusal).Should().BeTrue();
        RefusalText.Of(refusal, Failed, log).Should().Be("Only the panel's chair can do this.");
        log.Errors.Should().Be(0, "a refusal is no failure");
    }

    [Fact]
    public void AValidatorsRefusal_IsItsMessages_ThroughOf()
        => RefusalText.Of(
                new ValidationException([new ValidationFailure("Rationale", "'Rationale' must not be empty.")]), Failed, new RecordingLogger())
            .Should().Be("'Rationale' must not be empty.");

    public static TheoryData<Exception> Failures() => new()
    {
        // The framework's own InvalidOperationException, written for a developer: thrown by LINQ, not by Wombat.
        Thrown(() => _ = Array.Empty<int>().First()),
        Thrown(() => throw new NullReferenceException("Object reference not set to an instance of an object.")),
        Thrown(() => throw new ArgumentException("Value does not fall within the expected range.")),
        // Never thrown: no throw site, so nothing says Wombat wrote it.
        new InvalidOperationException("Sequence contains no elements.")
    };

    [Theory]
    [MemberData(nameof(Failures))]
    public void AFailure_IsThePagesFixedSentence_NeverItsText_AndIsLogged(Exception failure)
    {
        var log = new RecordingLogger();

        RefusalText.IsRefusal(failure).Should().BeFalse();
        RefusalText.Of(failure, Failed, log).Should().Be(Failed).And.NotContain(failure.Message);
        log.Errors.Should().Be(1, "the failure's text goes to the log instead");
    }

    [Theory]
    [MemberData(nameof(DatabaseFailures))]
    public void TheDatabasesOwnFailure_ThroughOf_IsItsFixedSentence_AndIsLogged(Exception failure)
    {
        var log = new RecordingLogger();

        RefusalText.IsRefusal(failure).Should().BeFalse();
        RefusalText.Of(failure, Failed, log).Should().Be(DatabaseFailure.Sentence);
        log.Errors.Should().Be(1);
    }

    [Fact]
    public void ALockThatGaveUpWaiting_ThroughOf_IsItsBusySentence()
    {
        var busy = Thrown(() => throw new Wombat.Application.Common.Interfaces.HoldBusyException(
            Wombat.Infrastructure.Activities.EpaCreditLock.ChangeBusy, new FakeDbException("Exception while reading from stream")));

        RefusalText.Of(busy, Failed, new RecordingLogger()).Should().Be(Wombat.Infrastructure.Activities.EpaCreditLock.ChangeBusy);
    }

    private static Exception Thrown(Action action)
    {
        try
        {
            action();
        }
        catch (Exception exception)
        {
            return exception;
        }

        throw new InvalidOperationException("The action threw nothing.");
    }

    private sealed class RecordingLogger : ILogger
    {
        public int Errors { get; private set; }

        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
        {
            if (logLevel >= LogLevel.Error)
            {
                Errors++;
            }
        }
    }

    private sealed class FakeDbException(string message) : System.Data.Common.DbException(message);
}
