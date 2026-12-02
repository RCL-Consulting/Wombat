using System.Globalization;
using Wombat.Web.Components.Shared;

namespace Wombat.Web.Components.Pages.Admin.ActivityTypes;

/// <summary>
/// New from an existing type and Copy to a new type (flow 21, T420, lane D; Q9, Q18, Q21, T15–T17, S12; boards R3-F01,
/// F05–F11, F13, R2-F02–F04, F12). Words no board draws are marked NEW.
/// </summary>
public static class CopyWords
{
    /// <summary>The copy's address (Q9): <c>/admin/activity-types/new?from=‹id›</c>.</summary>
    public static string NewFrom(int sourceId)
        => string.Create(CultureInfo.InvariantCulture, $"{CatalogueLinks.NewActivityType}?{FromParameter}={sourceId}");

    /// <summary>The address's query parameter naming the source.</summary>
    public const string FromParameter = "from";

    // ---- the list's dialog ----

    /// <summary>The list header's second action, and the dialog's title (R3-F01, R2-F02).</summary>
    public const string Trigger = "New from an existing type…";

    public const string DialogTitle = "New from an existing type";

    /// <summary>
    /// The dialog's body (R2-F02, R3-F11, Q21): where the new draft is made, "Kgosi Kgari Teaching Hospital" or "the College
    /// of Paediatricians of South Africa"; with no place to name, NEW, the sentence without it (an Administrator, whose
    /// first writable scope is the platform's).
    /// </summary>
    public static string DialogBody(string? place)
        => place is null
            ? "Its published version is copied into a new draft: the form, the workflow and the credit rules. Nothing is saved until you press Save draft."
            : $"Its published version is copied into a new draft in {place}: the form, the workflow and the credit rules. Nothing is saved until you press Save draft.";

    /// <summary>A College admin's place in the body (Q21: "the College of …").</summary>
    public static string College(string collegeName) => $"the {collegeName}";

    public const string WhichLabel = "Copy which type?";

    public const string ChooseAType = "Choose a type";

    public const string WhichHelp = "The published types you can read. A type a Wombat release writes is not offered.";

    /// <summary>Copy pressed with no type (R2-F04), under the field.</summary>
    public const string ChooseATypeToCopy = "Choose a type to copy.";

    public const string Copy = "Copy";

    /// <summary>T15 (R2-F12): the trigger unavailable, its reason beside it.</summary>
    public const string NothingToCopy = "Nothing is published that you can copy.";

    // ---- the builder ----

    /// <summary>T16 (R3-F10): the header's link on a published, not system-managed type.</summary>
    public const string CopyToNewType = "Copy to a new type";

    /// <summary>The copy's standing notice above the strip (R3-F05): "A copy of KGK Teaching Session Log, version 1. …".</summary>
    public static string CopiedFrom(string sourceName, int version)
        => string.Create(CultureInfo.InvariantCulture,
            $"A copy of {sourceName}, version {version}. Nothing is saved until you press Save draft.");

    /// <summary>"This tool is"'s unchosen state, apart from "Not a WBA instrument" (S12 c, N23).</summary>
    public const string ChooseWhatThisTypeIs = "Choose what this type is";

    /// <summary>"This tool is" left on its unchosen state at Save draft (R3-F09).</summary>
    public const string ChooseWhatThisTypeIsRefused = "Choose what this type is.";

    /// <summary>
    /// The copy's own line, leading "This tool is"'s help until the first save (R3-F05): "Not copied: choose what this type
    /// is. KGK Teaching Session Log is not a WBA instrument." / "… Mini-CEX (Paediatrics) is Mini-CEX."
    /// </summary>
    public static string ToolNotCopied(string sourceName, string? sourceToolName)
        => sourceToolName is null
            ? $"Not copied: choose what this type is. {sourceName} is not a WBA instrument."
            : $"Not copied: choose what this type is. {sourceName} is {sourceToolName}.";

    // ---- Copy to a new type's guard (S12 d; NEW: no board draws it) ----

    /// <summary>NEW: the question Copy to a new type asks while the page holds unsaved edits.</summary>
    public static string LeaveTitle(string name) => $"Copy {name} without your edits?";

    /// <summary>NEW.</summary>
    public const string LeaveBody =
        "Your edits on this page are not saved. A copy starts from the published version, and leaving this page loses them. Save draft first to keep them.";

    /// <summary>NEW.</summary>
    public const string LeaveConfirm = "Copy without them";

    /// <summary>NEW.</summary>
    public const string LeaveCancel = "Keep editing";
}
