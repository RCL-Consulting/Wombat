namespace Wombat.Domain.Activities;

public sealed class ActivityTypeVersion
{
    public int Id { get; set; }
    public int ActivityTypeId { get; set; }
    public int Version { get; set; }
    public string SchemaJson { get; set; } = string.Empty;
    public string WorkflowJson { get; set; } = string.Empty;
    public string CreditRulesJson { get; set; } = string.Empty;
    public string DisplayFieldsJson { get; set; } = "[]";

    /// <summary>
    /// The instrument this version was published as (T179), a <see cref="Wombat.Domain.Epas.WbaTool" /> key or null: what
    /// the tool gate judges an activity pinned to it by, and what names its evidence category. Copied from the type's
    /// staged key at <see cref="ActivityType.PublishDraft" />.
    /// </summary>
    public string? WbaToolKey { get; set; }
    public string PublishedByUserId { get; set; } = string.Empty;
    public DateTime PublishedOn { get; set; }

    public ActivityType ActivityType { get; set; } = null!;
}
