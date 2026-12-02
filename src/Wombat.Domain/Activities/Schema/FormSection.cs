using Wombat.Domain.Activities.Workflow;

namespace Wombat.Domain.Activities.Schema;

public sealed record FormSection(
    string Key,
    string Title,
    VisibilityRule? ShowIf,
    IReadOnlyList<FormField> Fields,
    ActorRule? EditableBy);
