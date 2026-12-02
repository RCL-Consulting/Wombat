using System.Globalization;

namespace Wombat.Web.Navigation;

/// <summary>
/// Reads a typed value from a page's address (T408). A page takes every <c>[SupplyParameterFromQuery]</c> value as a
/// string and reads it here, because Blazor's own conversion throws on a value it cannot parse
/// (<c>?page=abc</c>, <c>?from=1.5</c>, <c>?filed=yes</c>), and a thrown render answers 500. A value that does not parse
/// is read as though the address did not carry it, as a blank one is. <c>QueryParameterTypeTests</c> holds every page to
/// it.
/// </summary>
public static class QueryValue
{
    /// <summary>The whole number the value spells in invariant digits, or null.</summary>
    public static int? Int(string? value)
        => int.TryParse(value, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var number) ? number : null;

    /// <summary>The id the value spells, or null.</summary>
    public static Guid? Guid(string? value)
        => System.Guid.TryParse(value, CultureInfo.InvariantCulture, out var id) ? id : null;

    /// <summary><c>true</c> or <c>false</c> in any case, or null.</summary>
    public static bool? Bool(string? value)
        => bool.TryParse(value, out var flag) ? flag : null;
}
