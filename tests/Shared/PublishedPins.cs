using Wombat.Domain.Activities;

namespace Wombat.Tests.Shared;

/// <summary>
/// A fixture type written straight into its live columns, given the version row a publish would have written beside it.
/// </summary>
/// <remarks>
/// Every reader that judges an existing activity reads the activity's pinned <see cref="ActivityTypeVersion" /> and never
/// the type's live columns (T416), and <see cref="ActivityType.PublishDraft" /> always writes that row. A fixture that sets
/// the live columns by hand therefore needs the row too, or its activities are pinned to nothing.
/// </remarks>
internal static class PublishedPins
{
    private const string EmptyCreditRules = """{ "counts_for": [] }""";

    /// <summary>Adds a version row at <see cref="ActivityType.Version" /> (1 when unset) copying the live columns.</summary>
    public static ActivityType WithPinnedVersion(this ActivityType type)
    {
        ArgumentNullException.ThrowIfNull(type);

        if (type.Version <= 0)
        {
            type.Version = 1;
        }

        if (type.Versions.Any(version => version.Version == type.Version))
        {
            return type;
        }

        type.Versions.Add(new ActivityTypeVersion
        {
            Version = type.Version,
            SchemaJson = type.SchemaJson ?? string.Empty,
            WorkflowJson = type.WorkflowJson ?? string.Empty,
            // A version's three documents are required (ActivityTypeVersionConfiguration); a fixture with no credit rules
            // credits nothing, which is what an empty rule set says.
            CreditRulesJson = string.IsNullOrWhiteSpace(type.CreditRulesJson) ? EmptyCreditRules : type.CreditRulesJson,
            DisplayFieldsJson = type.DisplayFieldsJson,
            WbaToolKey = type.WbaToolKey,
            PublishedByUserId = string.IsNullOrEmpty(type.OwnerUserId) ? "seed-system" : type.OwnerUserId,
            PublishedOn = type.CreatedOn
        });

        return type;
    }
}
