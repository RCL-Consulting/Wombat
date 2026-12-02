using System.Security.Claims;
using FluentAssertions;
using Wombat.Application.Common.Security;
using Wombat.Domain.Activities;
using Wombat.Domain.Activities.Schema;
using Wombat.Domain.Activities.Workflow;
using Wombat.Domain.Identity;
using Wombat.Infrastructure.Activities;

namespace Wombat.Infrastructure.Tests.Activities;

/// <summary>
/// Flow 21 (T420, S9, build-contracts § 0.3): <see cref="Workflow.WritersIn" />, the words the builder and the reader show
/// for who may write the form in a state, agrees with <see cref="FieldPermissionEvaluator" />'s state gate, which is not
/// changed, in every state of every seed: nobody in a final or dead-end state; in any other, whoever its rule (or the
/// usual) admits.
/// </summary>
public sealed class StateWritersAgreementTests
{
    public static TheoryData<string> SeedDirectories
    {
        get
        {
            var data = new TheoryData<string>();
            foreach (var directory in Directory.EnumerateDirectories(Path.Combine(AppContext.BaseDirectory, "Activities", "Seeds")))
            {
                data.Add(Path.GetFileName(directory));
            }

            return data;
        }
    }

    private static readonly ActorRule Usual = ActorRuleParser.Parse("subject|creator");

    [Theory]
    [MemberData(nameof(SeedDirectories))]
    public void WritersIn_AgreesWithTheStateGate_InEveryState(string seedKey)
    {
        var folder = Path.Combine(AppContext.BaseDirectory, "Activities", "Seeds", seedKey);
        var schema = FormSchemaParser.Parse(File.ReadAllText(Path.Combine(folder, "schema.json")));
        var workflow = WorkflowParser.Parse(File.ReadAllText(Path.Combine(folder, "workflow.json")));
        var evaluator = new FieldPermissionEvaluator();

        // A person every rule of the corpus admits on the field level: the subject and creator, holding every role.
        var principal = new ClaimsPrincipal(new ClaimsIdentity(
            WombatRoles.All.Select(role => new Claim(ClaimTypes.Role, role))
                .Append(new Claim(ClaimTypes.NameIdentifier, "registrar-1"))
                .Append(new Claim(WombatClaimTypes.InstitutionId, "10")),
            "test"));

        foreach (var state in workflow.States)
        {
            var activity = new Activity
            {
                SubjectUserId = "registrar-1",
                CreatedByUserId = "registrar-1",
                CurrentState = state.Key,
                InstitutionId = 10
            };

            var gated = evaluator.GetWritableFieldKeys(schema, workflow, activity, principal);
            var ungated = evaluator.GetWritableFieldKeys(schema, workflow, activity, principal, ignoreStateGate: true);
            var writers = workflow.WritersIn(state.Key);
            var gateOpen = writers.Kind switch
            {
                StateWriterKind.Final or StateWriterKind.NoMoveLeaves => false,
                StateWriterKind.Rule => ActorRuleMatcher.Matches(writers.Rule!, activity, principal),
                _ => ActorRuleMatcher.Matches(Usual, activity, principal)
            };

            gated.Should().BeEquivalentTo(
                gateOpen ? ungated : [],
                "state '{0}' of '{1}' reads {2}", state.Key, seedKey, writers.Kind);
        }
    }
}
