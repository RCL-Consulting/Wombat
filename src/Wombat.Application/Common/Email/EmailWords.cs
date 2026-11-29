using System.Globalization;
using Wombat.Domain.Curricula;

namespace Wombat.Application.Common.Email;

/// <summary>
/// The words every mail prints a day, a time, a count or a name with (T403, flow 19, Q5, K19). A day is ISO and South
/// African, a time "HH:mm SAST", never the server's culture or clock; the shell keeps each unbreakable
/// (<see cref="Templates.EmailTemplateBase.Render" />). The web app's <c>SastTime</c> is not visible from here, so the two
/// are held equal by <c>EmailTimeAgreesTests</c>.
/// </summary>
public static class EmailWords
{
    /// <summary>South Africa's offset from UTC, all year: no daylight saving (as <see cref="ProgrammeCalendar" />).</summary>
    private static readonly TimeSpan SouthAfricanOffset = TimeSpan.FromHours(2);

    /// <summary>A calendar day, ISO: "2026-11-12".</summary>
    public static string Day(DateOnly day) => day.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    /// <summary>An instant's South African clock: "05:05 SAST".</summary>
    public static string Time(DateTime utc)
        => (AsUtc(utc) + SouthAfricanOffset).ToString("HH:mm", CultureInfo.InvariantCulture) + " SAST";

    /// <summary>
    /// An instant's South African day and clock: "2026-11-12 at 05:05 SAST". The day is
    /// <see cref="ProgrammeCalendar.DateOf" />'s, so the two never disagree: 22:30 UTC is "2026-11-13 at 00:30 SAST".
    /// </summary>
    public static string DayAtTime(DateTime utc) => $"{Day(ProgrammeCalendar.DateOf(AsUtc(utc)))} at {Time(utc)}";

    /// <summary>"1 STAR", "3 STARs". Nought is the caller's own words ("no STAR").</summary>
    public static string Count(int n, string one, string many)
        => $"{n.ToString(CultureInfo.InvariantCulture)} {(n == 1 ? one : many)}";

    /// <summary>"1 day", "8 days"; never "1 days" (T403, K19).</summary>
    public static string Days(int n) => Count(n, "day", "days");

    /// <summary>"Complete", "Complete or Decline", "Accept, Decline or Cancel".</summary>
    public static string OrList(IReadOnlyList<string> items)
    {
        ArgumentNullException.ThrowIfNull(items);
        return items.Count switch
        {
            0 => string.Empty,
            1 => items[0],
            _ => $"{string.Join(", ", items.Take(items.Count - 1))} or {items[^1]}"
        };
    }

    /// <summary>An EPA by its code and title: "PAED-001 — Providing paediatric emergency care to children".</summary>
    public static string Epa(string code, string title)
    {
        var trimmedCode = (code ?? string.Empty).Trim();
        var trimmedTitle = (title ?? string.Empty).Trim();
        if (trimmedTitle.Length == 0)
        {
            return trimmedCode;
        }

        return trimmedCode.Length == 0 ? trimmedTitle : $"{trimmedCode} — {trimmedTitle}";
    }

    /// <summary>A person as the directory names them: "First Last", trimmed; either part may be missing.</summary>
    public static string Name(string? first, string? last)
        => string.Join(' ', new[] { first?.Trim(), last?.Trim() }.Where(part => !string.IsNullOrEmpty(part)));

    /// <summary>
    /// A person the directory has no name for, where a sentence must name someone: "Someone named you …" (T403, build
    /// review N3). A mail that names its sender so drops its "Questions about it: ask …" line, which would ask nobody.
    /// </summary>
    public const string Unnamed = "Someone";

    /// <summary>
    /// A greeting, "Hi Thandi," or "Dear Lerato Molefe,", or none (null) when there is no name to greet: never "Dear ,"
    /// (T403, build review N6). The shell draws no greeting paragraph for null.
    /// </summary>
    public static string? Greeting(string salutation, string? name)
        => string.IsNullOrWhiteSpace(name) ? null : $"{salutation} {name.Trim()},";

    private static DateTime AsUtc(DateTime utc) => DateTime.SpecifyKind(utc, DateTimeKind.Utc);
}
