namespace Wombat.Web.Components.Pages.Admin.ActivityTypes;

/// <summary>Lane D's part of the page (flow 21, T420): Repeat this section….</summary>
public partial class ActivityTypeEdit
{
    /// <summary>
    /// What Repeat refuses before sending: none. Repeat refuses before writing, in its own panel (Q15), and what it writes
    /// is ordinary sections, which the save judges as any other.
    /// </summary>
    private IReadOnlyList<BuilderPageProblem> RepeatProblems() => [];

    /// <summary>
    /// The status line under a section's head (T7, S22, R3-C03): what the last Repeat wrote, under its first copy, until the
    /// form is read again (a save, a publish or a discard reads a new model).
    /// </summary>
    private string? RepeatStatus(BuilderSectionModel section)
        => _builderSchema.LastRepeat is { } last && ReferenceEquals(last.First, section) ? last.Words : null;
}
