using Wombat.Application.Features.Activities.Dtos;
using Wombat.Domain.Activities;
using Wombat.Domain.Activities.Credit;
using Wombat.Domain.Activities.Schema;
using Wombat.Domain.Activities.Workflow;

namespace Wombat.Application.Features.Activities.Queries.GetActivityTypeEditor;

/// <summary>
/// What the builder shows of a type's three payloads beyond their JSON (T398, flow 17): the workflow and the credit rules
/// in words (Q2, S9, J12; R2-B04, B05, D02, D03, R3-D05), and the JSON laid out for its editor (Q13, S11, J14). Computed
/// here so a page never parses a DSL (<c>WorkflowReadout</c> and <c>CreditReadout</c> render it).
/// </summary>
/// <remarks>
/// Flow 21 (T420, build-contracts § 0.7): the shared helpers here (§ 0's), the workflow's read in
/// <c>ActivityTypeReadout.Workflow.cs</c> (lane C's) and the credit rules' in <c>ActivityTypeReadout.Credit.cs</c> (lane B's).
/// </remarks>
internal static partial class ActivityTypeReadout
{
    /// <summary>The schema laid out for the page (Q13, S11); the text as it is when it does not parse.</summary>
    public static string LaidOutSchema(string schemaJson)
        => TryParse(() => FormSchemaParser.Parse(schemaJson)) is { } schema
            ? FormSchemaParser.Serialize(schema, indented: true)
            : schemaJson;

    /// <summary>The workflow laid out for the page (Q13, S11); the text as it is when it does not parse.</summary>
    public static string LaidOutWorkflow(string workflowJson)
        => TryParse(() => WorkflowParser.Parse(workflowJson)) is { } workflow
            ? WorkflowParser.Serialize(workflow, indented: true)
            : workflowJson;

    /// <summary>The credit rules laid out for the page (Q13, S11); the text as it is when they do not parse.</summary>
    public static string LaidOutCreditRules(string creditRulesJson)
        => TryParse(() => CreditRulesParser.Parse(creditRulesJson)) is { } rules
            ? CreditRulesParser.Serialize(rules, indented: true)
            : creditRulesJson;

    /// <summary>A field's label by its key in the schema, the first declaration's; null for a key it does not hold.</summary>
    internal static Func<string, string?> FieldLabels(string schemaJson)
    {
        var schema = TryParse(() => FormSchemaParser.Parse(schemaJson));
        if (schema is null)
        {
            return _ => null;
        }

        var labels = schema.Sections
            .SelectMany(section => section.Fields)
            .GroupBy(field => field.Key, StringComparer.Ordinal)
            .ToDictionary(group => group.Key, group => group.First().Label, StringComparer.Ordinal);

        return key => labels.TryGetValue(key, out var label) ? label : null;
    }

    // A stored payload predating a rule still parses; one that does not (only a hand-written row could) is not read.
    internal static T? TryParse<T>(Func<T> parse)
        where T : class
    {
        try
        {
            return parse();
        }
        catch (Exception exception) when (exception is IActivityTypeRefusal or ArgumentException)
        {
            return null;
        }
    }
}
