using System.Globalization;

namespace Wombat.Web.Components.Pages.Admin.ActivityTypes;

/// <summary>
/// Repeat this section…'s words (flow 21, T420, lane D; Q10, Q15, A6, A7, M1, M9, N18, S34; boards R3-C01–C07). Words no
/// board draws are marked NEW.
/// </summary>
public static class BuilderRepeatWords
{
    /// <summary>The button that opens the panel, after the section's Shown part (R3-C01).</summary>
    public const string Open = "Repeat this section…";

    /// <summary>The panel's h5, by the open section's title (M9: "Repeat Section 4").</summary>
    public static string Title(string sectionName) => $"Repeat {sectionName}";

    public const string CountLabel = "How many times";

    public const string CountHelp =
        "From 2 to 10. Each copy is an ordinary section: change any of them on its own, and nothing remembers they were repeated.";

    /// <summary>The number refused (R3-C06): empty, not whole, or outside 2 to 10.</summary>
    public const string CountRefused = "Write a whole number from 2 to 10.";

    /// <summary>The list's lead (R3-C02).</summary>
    public static string ListLead(string sectionName) => $"It will write these sections in place of {sectionName}:";

    /// <summary>The first copy's tail in the list: its fields keep their Required (R3-C02).</summary>
    public const string RequiredAsNow = "required as now";

    /// <summary>Every other copy's tail: its fields optional (R3-C02).</summary>
    public const string Optional = "optional";

    /// <summary>The panel's last sentence (M1's, R3-C02).</summary>
    public const string RequiredLine =
        "The first copy keeps each field's Required; the others are optional, as QI Project holds them. A condition inside this section that names one of its fields names that copy's field.";

    /// <summary>The primary button: "Repeat" while the number is refused, "Repeat 3 times" once it is accepted (N18, S-6).</summary>
    public static string Button(int? accepted)
        => accepted is int times ? string.Create(CultureInfo.InvariantCulture, $"Repeat {times} times") : "Repeat";

    public const string Cancel = "Cancel";

    /// <summary>The result, in place under the first copy's head (T7, R3-C03).</summary>
    public static string Wrote(IReadOnlyList<string> titles)
        => string.Create(CultureInfo.InvariantCulture,
            $"Wrote {titles.Count} sections: {ActivityTypeEditWords.JoinAnd(titles)}. Nothing is saved until Save draft.");

    /// <summary>Q15: an outside reference to a field Repeat would rekey (R3-C07), one line each.</summary>
    public static string ReferenceDangles(string fieldLabel, string place)
        => $"Repeat would give {fieldLabel} a new key in each copy, but {place} names it. Change that first.";

    /// <summary>M1: a key a copy would write that a field of another section holds (R3-C07's second sentence), one a key.</summary>
    public static string FieldKeyHeld(string key, string sectionName)
        => $"Repeat would write {key}, which {sectionName} already holds. Change this section's key, or that field's.";

    /// <summary>A section key (or any key) a copy would write that another section already has as its key (R3-C04).</summary>
    public static string SectionKeysHeld(IReadOnlyList<string> keys)
        => $"Repeat would write {ActivityTypeEditWords.JoinAnd(keys)}, which this form already has. Change this section's key, or the number of times.";

    /// <summary>
    /// A7, S34 (R3-C05): one sentence naming every form setting the section holds, "Date delivered, the form's encounter date
    /// field, and EPA, the form's EPA field"; one setting reads "Move it" (NEW: the board draws two).
    /// </summary>
    public static string FormSettings(IReadOnlyList<string> settings)
    {
        var named = settings.Count switch
        {
            1 => settings[0],
            2 => $"{settings[0]}, and {settings[1]}",
            _ => $"{string.Join(", ", settings.Take(settings.Count - 1))}, and {settings[^1]}"
        };
        var them = settings.Count == 1 ? "it" : "them";
        return $"Repeat would copy {named}. A form setting names one field, so a copy cannot be one. Move {them} to another section first.";
    }

    /// <summary>One form setting in <see cref="FormSettings" />: "Date delivered, the form's encounter date field".</summary>
    public static string EncounterDateSetting(string label) => $"{label}, the form's encounter date field";

    public static string RatingSetting(string label) => $"{label}, the form's entrustment rating field";

    public static string EpaSetting(string label) => $"{label}, the form's EPA field";

    /// <summary>NEW (no board): a section or a field of it with no key yet, whose copies' keys cannot be written.</summary>
    public const string KeysMissing = "Give this section and each of its fields a key first.";

    /// <summary>NEW: the workflow's JSON does not parse, so what its moves and states name cannot be checked.</summary>
    public const string WorkflowUnread =
        "Repeat cannot check what the workflow names while its JSON does not read. Fix the workflow JSON first.";

    /// <summary>NEW: the credit rules' JSON does not parse, so what their rules name cannot be checked.</summary>
    public const string CreditUnread =
        "Repeat cannot check what the credit rules name while their JSON does not read. Fix the credit rules JSON first.";
}
