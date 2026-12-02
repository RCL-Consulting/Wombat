using Microsoft.AspNetCore.Components;
using Wombat.Web.Navigation;

namespace Wombat.Web.Components.Pages.Admin.ActivityTypes;

/// <summary>
/// Lane D's part of the page (flow 21, T420; Q9, Q18, T16, T17, S12): <c>/admin/activity-types/new?from=‹id›</c>, the
/// copy's defaults ("This tool is" asked, with its own unchosen state), and Copy to a new type in the header.
/// </summary>
/// <remarks>
/// S12: (a) the source is read as the chooser offers it, and anything else is the page's Unavailable (the editor query
/// answers null); (b) only its published payloads; (c) "Choose what this type is" is a state apart from "Not a WBA
/// instrument", refused at Save draft; (d) Copy to a new type asks first while the page holds unsaved edits
/// (<see cref="CopyToNewTypeAction" />); (e) a <c>?from</c> change on the same page reads it again.
/// </remarks>
public partial class ActivityTypeEdit
{
    /// <summary>"This tool is"'s value while a copy's instrument is not yet chosen (S12 c): no instrument key is a bare "?".</summary>
    internal const string ToolUnchosen = "?";

    private const string ToolInputId = "type-wba-tool";

    /// <summary>
    /// The address's <c>?from=</c>, the type a new one is copied from, as typed: a string, read through
    /// <see cref="QueryValue" />, so a value that is no number reads as absent rather than failing the page (T408).
    /// </summary>
    [SupplyParameterFromQuery(Name = CopyWords.FromParameter)]
    public string? From { get; set; }

    /// <summary>The type to copy from: the address's <c>?from=</c> on the new type's address only.</summary>
    private int? CopyFromId => IsNewRoute ? QueryValue.Int(From) : null;

    /// <summary>Whether the header offers Copy to a new type (T16: a published, not system-managed type, a reader's too).</summary>
    private bool OffersCopy => !IsNewRoute && CopyToNewTypeAction.OffersFor(_editor);

    /// <summary>The page is a copy not yet saved: its instrument is asked (T17), and its notice stands (R3-F05).</summary>
    private bool IsUnsavedCopy => _editor?.CopiedFrom is not null;

    /// <summary>"This tool is"'s help: on an unsaved copy led by the copy's own line (R3-F05), else ToolHelp as built (M5).</summary>
    private string ToolHelpText => _editor?.CopiedFrom is { } source
        ? $"{CopyWords.ToolNotCopied(source.Name, source.WbaToolName)} {ActivityTypeEditWords.ToolHelp}"
        : ActivityTypeEditWords.ToolHelp;

    /// <summary>The copy's standing notice above the strip (R3-F05); null on any other page.</summary>
    private string? CopyNotice => _editor?.CopiedFrom is { } source ? CopyWords.CopiedFrom(source.Name, source.Version) : null;

    /// <summary>R3-F09: a copy's "This tool is" left on its unchosen state is refused before sending, at its select.</summary>
    private void AddCopyProblems(BuilderRefusal refusal)
    {
        if (string.Equals(_wbaToolKey, ToolUnchosen, StringComparison.Ordinal))
        {
            refusal.AddDetails(ToolInputId, CopyWords.ChooseWhatThisTypeIsRefused);
        }
    }
}
