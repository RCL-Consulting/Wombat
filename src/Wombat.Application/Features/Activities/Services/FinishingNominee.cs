using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Wombat.Application.Common.Interfaces;
using Wombat.Domain.Activities;
using Wombat.Domain.Activities.Schema;
using Wombat.Domain.Activities.Workflow;

namespace Wombat.Application.Features.Activities.Services;

/// <summary>
/// The person whose sign-off finishes an activity (T170): the one nominee field (<c>field:</c> rule) that the pinned
/// workflow's moves into a terminal state name, such as the self-assessment's <c>mentor_user_id</c>.
/// </summary>
/// <remarks>
/// Only when exactly one field finishes it. Where several do (one move by the supervisor, another by the mentor), the
/// version does not say who signed, so nothing is guessed: no field, no person, no label.
/// </remarks>
public static class FinishingNominee
{
    /// <summary>The one field whose nominee finishes <paramref name="workflow" />, or null when none or several do.</summary>
    public static string? FieldOf(Workflow? workflow)
    {
        if (workflow is null)
        {
            return null;
        }

        var terminal = workflow.States.Where(state => state.Terminal).Select(state => state.Key).ToHashSet(StringComparer.Ordinal);
        var fields = new HashSet<string>(StringComparer.Ordinal);
        foreach (var transition in workflow.Transitions.Where(transition => terminal.Contains(transition.To)))
        {
            ActorFieldRules.CollectFieldNames(transition.Actor, fields);
        }

        return fields.Count == 1 ? fields.Single() : null;
    }

    /// <summary>Who <paramref name="dataJson" /> names in that field, or null.</summary>
    public static string? Read(Workflow? workflow, string? dataJson)
    {
        if (FieldOf(workflow) is not { } field || string.IsNullOrWhiteSpace(dataJson))
        {
            return null;
        }

        try
        {
            using var document = JsonDocument.Parse(dataJson);
            return document.RootElement.ValueKind == JsonValueKind.Object &&
                   document.RootElement.TryGetProperty(field, out var value) &&
                   value.ValueKind == JsonValueKind.String &&
                   !string.IsNullOrWhiteSpace(value.GetString())
                ? value.GetString()
                : null;
        }
        catch (JsonException)
        {
            return null;
        }
    }

    /// <summary>That field's label in <paramref name="schema" /> ("Mentor"), or null.</summary>
    public static string? LabelOf(FormSchema? schema, Workflow? workflow)
    {
        if (schema is null || FieldOf(workflow) is not { } field)
        {
            return null;
        }

        var label = schema.Sections.SelectMany(section => section.Fields).FirstOrDefault(entry => entry.Key == field)?.Label;
        return string.IsNullOrWhiteSpace(label) ? null : label.Trim();
    }

    /// <summary>
    /// The label of the finishing nominee field on each activity's PINNED version, by activity id; an activity that is
    /// gone, or whose version names no single such field, is absent.
    /// </summary>
    public static async Task<IReadOnlyDictionary<int, string>> LabelsByActivityAsync(
        IApplicationDbContext dbContext,
        IEnumerable<int> activityIds,
        CancellationToken cancellationToken)
    {
        var ids = activityIds.Distinct().ToArray();
        if (ids.Length == 0)
        {
            return new Dictionary<int, string>();
        }

        var pins = await dbContext.Set<Activity>()
            .AsNoTracking()
            .Where(activity => ids.Contains(activity.Id))
            .Select(activity => new { activity.Id, activity.ActivityTypeId, activity.SchemaVersion })
            .ToListAsync(cancellationToken);
        var typeIds = pins.Select(pin => pin.ActivityTypeId).Distinct().ToArray();
        var versions = await dbContext.Set<ActivityTypeVersion>()
            .AsNoTracking()
            .Where(version => typeIds.Contains(version.ActivityTypeId))
            .Select(version => new { version.ActivityTypeId, version.Version, version.SchemaJson, version.WorkflowJson })
            .ToListAsync(cancellationToken);

        var labels = new Dictionary<(int, int), string?>();
        foreach (var version in versions)
        {
            labels[(version.ActivityTypeId, version.Version)] = LabelOf(TryParse(version.SchemaJson), PinnedWorkflows.TryParse(version.WorkflowJson));
        }

        var result = new Dictionary<int, string>();
        foreach (var pin in pins)
        {
            if (labels.TryGetValue((pin.ActivityTypeId, pin.SchemaVersion), out var label) && label is not null)
            {
                result[pin.Id] = label;
            }
        }

        return result;
    }

    private static FormSchema? TryParse(string? schemaJson)
    {
        if (string.IsNullOrWhiteSpace(schemaJson))
        {
            return null;
        }

        try
        {
            return FormSchemaParser.Parse(schemaJson);
        }
        catch (Exception exception) when (exception is SchemaParseException or JsonException)
        {
            return null;
        }
    }
}
