using System.Text.Json;
using Wombat.Domain.Activities;
using Wombat.Domain.Activities.Schema;
using Wombat.Domain.Activities.Workflow;

namespace Wombat.Domain.Tests.Activities;

/// <summary>
/// T276: the two domain halves of what an erasure does to activities. <see cref="Workflow.AuthorsWithdrawal" /> picks the
/// move that withdraws an in-flight activity (the author's, never an assessor's judgment), and
/// <see cref="ActorFieldRules.RenameNominee" /> moves a person's id out of nominee fields, and only nominee fields.
/// </summary>
public sealed class ErasureWorkflowHelpersTests
{
    private const string SchemaJson = """
        {
          "version": 1,
          "sections": [
            {
              "key": "request",
              "title": "Request",
              "fields": [
                { "key": "assessor_user_id", "type": "user", "label": "Assessor" },
                { "key": "supervisor", "type": "text", "label": "Supervisor" },
                { "key": "notes", "type": "text", "label": "Notes" }
              ]
            }
          ]
        }
        """;

    /// <summary>The generic Mini-CEX's workflow, plus a <c>supervisor</c> text field that a <c>field:</c> rule names.</summary>
    private const string WorkflowJson = """
        {
          "version": 1,
          "initial_state": "requested",
          "states": [
            { "key": "requested", "label": "Requested" },
            { "key": "accepted", "label": "Accepted", "editable_by": "field:supervisor" },
            { "key": "completed", "label": "Completed", "terminal": true },
            { "key": "declined", "label": "Declined" },
            { "key": "cancelled", "label": "Cancelled" }
          ],
          "transitions": [
            { "key": "accept", "from": "requested", "to": "accepted", "actor": "field:assessor_user_id" },
            { "key": "decline", "from": "requested", "to": "declined", "actor": "field:assessor_user_id" },
            { "key": "cancel", "from": ["requested", "accepted"], "to": "cancelled", "actor": "subject|field:assessor_user_id" },
            { "key": "complete", "from": "accepted", "to": "completed", "actor": "field:assessor_user_id" }
          ]
        }
        """;

    private static readonly FormSchema Schema = FormSchemaParser.Parse(SchemaJson);
    private static readonly Workflow Flow = WorkflowParser.Parse(WorkflowJson);

    [Fact]
    public void TheAuthorsWithdrawal_IsTheirCancel_NeverTheAssessorsDecline_DeclaredFirst()
    {
        Assert.Equal("cancel", Flow.AuthorsWithdrawal("requested", subjectIsCreator: true)?.Key);
        Assert.Equal("cancel", Flow.AuthorsWithdrawal("accepted", subjectIsCreator: false)?.Key);
    }

    [Fact]
    public void AStateWithNoWithdrawalTheAuthorMayTake_HasNone()
    {
        var reviewOnly = WorkflowParser.Parse("""
            {
              "version": 1,
              "initial_state": "draft",
              "states": [
                { "key": "draft", "label": "Draft" },
                { "key": "submitted", "label": "Submitted" },
                { "key": "rejected", "label": "Rejected" },
                { "key": "verified", "label": "Verified", "terminal": true }
              ],
              "transitions": [
                { "key": "submit", "from": "draft", "to": "submitted", "actor": "subject" },
                { "key": "verify", "from": "submitted", "to": "verified", "actor": "role:SpecialityAdmin" },
                { "key": "reject", "from": "submitted", "to": "rejected", "actor": "role:SpecialityAdmin" }
              ]
            }
            """);

        // A reviewer's reject is a judgment, not a withdrawal; and submit leads on to credit.
        Assert.Null(reviewOnly.AuthorsWithdrawal("submitted", subjectIsCreator: true));
        Assert.Null(reviewOnly.AuthorsWithdrawal("draft", subjectIsCreator: true));
    }

    [Fact]
    public void ACreatorsWithdrawal_CountsOnlyWhenTheSubjectCreatedIt()
    {
        var byCreator = WorkflowParser.Parse("""
            {
              "version": 1,
              "initial_state": "draft",
              "states": [
                { "key": "draft", "label": "Draft" },
                { "key": "completed", "label": "Completed", "terminal": true },
                { "key": "cancelled", "label": "Cancelled" }
              ],
              "transitions": [
                { "key": "complete", "from": "draft", "to": "completed", "actor": "role:Assessor" },
                { "key": "cancel", "from": "draft", "to": "cancelled", "actor": "creator" }
              ]
            }
            """);

        Assert.Equal("cancel", byCreator.AuthorsWithdrawal("draft", subjectIsCreator: true)?.Key);
        Assert.Null(byCreator.AuthorsWithdrawal("draft", subjectIsCreator: false));
    }

    /// <summary>
    /// The withdrawal test is <see cref="Workflow.TransitionsLeadingOn" />'s (T148): a builder-made <c>cancelled</c> with a
    /// <c>reopen</c> back to where it came from reaches credit only through the state it left, so its cancel is a withdrawal.
    /// </summary>
    [Fact]
    public void ACancelWhoseStateCanBeReopened_IsStillTheAuthorsWithdrawal()
    {
        var reopenable = WorkflowParser.Parse("""
            {
              "version": 1,
              "initial_state": "requested",
              "states": [
                { "key": "requested", "label": "Requested" },
                { "key": "completed", "label": "Completed", "terminal": true },
                { "key": "cancelled", "label": "Cancelled" }
              ],
              "transitions": [
                { "key": "complete", "from": "requested", "to": "completed", "actor": "role:Assessor" },
                { "key": "cancel", "from": "requested", "to": "cancelled", "actor": "subject" },
                { "key": "reopen", "from": "cancelled", "to": "requested", "actor": "subject" }
              ]
            }
            """);

        Assert.True(reopenable.CanReachTerminal("cancelled"), "guard: the cancelled state can reach credit, through requested");
        Assert.Equal("cancel", reopenable.AuthorsWithdrawal("requested", subjectIsCreator: true)?.Key);
        Assert.Null(reopenable.AuthorsWithdrawal("cancelled", subjectIsCreator: true));
    }

    [Fact]
    public void RenameNominee_RewritesEveryNomineeFieldNamingThePerson_AndNothingElse()
    {
        const string data = """{"notes":"erased-1","assessor_user_id":"erased-1","supervisor":"erased-1"}""";

        var renamed = ActorFieldRules.RenameNominee(Schema, Flow, data, "erased-1", "deleted_user_ab12cd34");

        using var document = JsonDocument.Parse(renamed!);
        Assert.Equal("deleted_user_ab12cd34", document.RootElement.GetProperty("assessor_user_id").GetString()); // a user field
        Assert.Equal("deleted_user_ab12cd34", document.RootElement.GetProperty("supervisor").GetString()); // named by a field: rule
        Assert.Equal("erased-1", document.RootElement.GetProperty("notes").GetString()); // free text is no nominee's value
    }

    [Fact]
    public void RenameNominee_IsNull_WhenNoNomineeFieldNamesThePerson()
    {
        Assert.Null(ActorFieldRules.RenameNominee(Schema, Flow, """{"assessor_user_id":"someone-else","notes":"erased-1"}""", "erased-1", "p"));
        Assert.Null(ActorFieldRules.RenameNominee(Schema, Flow, "{}", "erased-1", "p"));
    }

    [Fact]
    public void RenameNominee_RenamesANomineeInAHistoryRowsDroppedValues()
    {
        // T425: a row's DroppedJson has the data's shape (key to value), so the one rename serves it as it serves a snapshot.
        const string dropped = """{"assessor_user_id":"erased-1","notes":"erased-1"}""";

        var renamed = ActorFieldRules.RenameNominee(Schema, Flow, dropped, "erased-1", "deleted_user_9");

        Assert.NotNull(renamed);
        using var document = JsonDocument.Parse(renamed!);
        Assert.Equal("deleted_user_9", document.RootElement.GetProperty("assessor_user_id").GetString());
        Assert.Equal("erased-1", document.RootElement.GetProperty("notes").GetString());
    }
}
