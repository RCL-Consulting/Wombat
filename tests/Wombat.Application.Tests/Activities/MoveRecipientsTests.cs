using FluentAssertions;
using Wombat.Application.Features.Activities.Services;
using Wombat.Domain.Activities.Workflow;

namespace Wombat.Application.Tests.Activities;

/// <summary>
/// T320, D58 (flow 19 Q16, build settlements 2 and 3): whom a move mails, over the shipped workflows. The nominee a field
/// names for the next move, read from the data the move writes; the subject when someone else moved; never a role, never
/// the mover.
/// </summary>
public sealed class MoveRecipientsTests
{
    private const string Trainee = "trainee-1";
    private const string Assessor = "assessor-1";
    private const string OtherAssessor = "assessor-2";
    private const string Coordinator = "coordinator-1";

    private static readonly string Named = $$"""{ "assessor_user_id": "{{Assessor}}" }""";

    [Fact]
    public void TheSubjectsSubmit_NamesOnlyTheFieldsNominee()
    {
        // D58: Submit, Draft → Requested, mails the assessor in assessor_user_id; a move the subject makes does not mail them.
        MoveRecipients.For(Workflow("mini_cex_cpsa"), "requested", Named, Trainee, Trainee)
            .Should().Equal(new MoveRecipient(Assessor, MoveRecipientKind.Nominee));
    }

    [Theory]
    [InlineData("mini_cex_cpsa", "completed")]
    [InlineData("mini_cex_cpsa", "declined")]
    [InlineData("reflective_exercise_cpsa", "draft")]
    [InlineData("reflective_exercise_cpsa", "discussed")]
    public void TheAssessorsMove_NamesTheSubject(string seed, string toState)
    {
        // Complete, decline, a reflection's return and its discussion: a move by someone other than the subject.
        MoveRecipients.For(Workflow(seed), toState, Named, Trainee, Assessor)
            .Should().Equal(new MoveRecipient(Trainee, MoveRecipientKind.Subject));
    }

    [Theory]
    [InlineData("mini_cex_cpsa")]
    [InlineData("reflective_exercise_cpsa")]
    public void TheSubjectsCancel_NamesNobody(string seed)
    {
        // Cancelled awaits nobody, and the subject made the move (K25's known gap: the request mail goes stale).
        MoveRecipients.For(Workflow(seed), "cancelled", Named, Trainee, Trainee).Should().BeEmpty();
    }

    [Fact]
    public void AStateAwaitingARole_NamesNoNominee()
    {
        // teaching_session's accept is role:SpecialityAdmin+scope:speciality: a role is many people, the inbox serves them.
        MoveRecipients.For(Workflow("teaching_session"), "submitted", Named, Trainee, Trainee).Should().BeEmpty();
    }

    [Fact]
    public void AnAdminsMoveForARole_StillNamesTheSubject()
    {
        MoveRecipients.For(Workflow("teaching_session"), "accepted", "{}", Trainee, Coordinator)
            .Should().Equal(new MoveRecipient(Trainee, MoveRecipientKind.Subject));
    }

    [Fact]
    public void TheAssessorsOwnAccept_NamesOnlyTheSubject()
    {
        // The generic Mini-CEX's accept leads to a state whose next move is the same assessor's: the mover is never mailed
        // about their own move (build settlement 2).
        MoveRecipients.For(Workflow("mini_cex"), "accepted", Named, Trainee, Assessor)
            .Should().Equal(new MoveRecipient(Trainee, MoveRecipientKind.Subject));
    }

    [Fact]
    public void ACreatorsSubmitForAnother_NamesTheNomineeAndTheSubject()
    {
        // Two independent rules; each person once (build settlement 3).
        MoveRecipients.For(Workflow("mini_cex_cpsa"), "requested", Named, Trainee, Coordinator)
            .Should().Equal(
                new MoveRecipient(Assessor, MoveRecipientKind.Nominee),
                new MoveRecipient(Trainee, MoveRecipientKind.Subject));
    }

    [Fact]
    public void TheNominee_IsReadFromTheDataTheMoveWrites()
    {
        // The merged data, as a submit whose own patch names the assessor: the field read is the one passed, whatever the
        // stored data held (K3, S1).
        var merged = $$"""{ "assessor_user_id": "{{OtherAssessor}}", "observed_on": "2026-11-02" }""";

        MoveRecipients.For(Workflow("mini_cex_cpsa"), "requested", merged, Trainee, Trainee)
            .Should().Equal(new MoveRecipient(OtherAssessor, MoveRecipientKind.Nominee));
    }

    [Fact]
    public void AFieldThatNamesNobody_MailsNoNominee()
    {
        MoveRecipients.For(Workflow("mini_cex_cpsa"), "requested", "{}", Trainee, Trainee).Should().BeEmpty();
        MoveRecipients.For(Workflow("mini_cex_cpsa"), "requested", "not json", Trainee, Trainee).Should().BeEmpty();
    }

    [Fact]
    public void ANomineeWhoIsTheSubject_IsNotMailedAsANominee()
    {
        var self = $$"""{ "assessor_user_id": "{{Trainee}}" }""";

        MoveRecipients.For(Workflow("mini_cex_cpsa"), "requested", self, Trainee, Coordinator)
            .Should().Equal(new MoveRecipient(Trainee, MoveRecipientKind.Subject));
    }

    [Fact]
    public void ACreateBornRequested_NamesTheNominee_AndADraftBornCreateNobody()
    {
        // Q16: the create calls the rule with the initial state and the created data, and mails only the nominee.
        var generic = Workflow("mini_cex");
        MoveRecipients.For(generic, generic.InitialState, Named, Trainee, Trainee)
            .Should().Equal(new MoveRecipient(Assessor, MoveRecipientKind.Nominee));

        var cpsa = Workflow("mini_cex_cpsa");
        MoveRecipients.For(cpsa, cpsa.InitialState, Named, Trainee, Trainee).Should().BeEmpty();
    }

    private static Workflow Workflow(string seed)
        => WorkflowParser.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Activities", "Seeds", seed, "workflow.json")));
}
