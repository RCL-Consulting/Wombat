using System.Text.RegularExpressions;
using FluentAssertions;

namespace Wombat.Architecture.Tests;

/// <summary>
/// The forcing function for T325: Wombat reads time on one clock. A person reads a time in South African time, labelled
/// (<c>SastTime</c>), and "today" is the South African date from an injected <c>TimeProvider</c>
/// (<c>QuotaCalendar.Today</c>, <c>ProgrammeCalendar.DateOf</c>; DESIGN.md's "today" rule), so a test can pin 22:30 UTC,
/// which is already tomorrow in South Africa. The server's zone (dev is SAST, the Linode box UTC) and the bare UTC date
/// are the two other clocks the T295 replay found printed and compared; each call below reads one of them.
/// </summary>
/// <remarks>
/// A source scan of every <c>.cs</c> and <c>.razor</c> under <c>src/</c>, comments stripped, so a comment may still name
/// what it warns against (SastTime's "Never ToLocalTime()").
/// </remarks>
public sealed partial class ServerClockTests
{
    /// <summary>Each call that reads the server's zone or the UTC date as today, with why it is refused.</summary>
    private static readonly (string Call, Regex Pattern)[] Clocks =
    [
        ("DateTime.Today (the server's date)", new Regex(@"\bDateTime\s*\.\s*Today\b")),
        ("DateTime.Now (the server's zone)", new Regex(@"\bDateTime\s*\.\s*Now\b")),
        ("DateTimeOffset.Now (the server's zone)", new Regex(@"\bDateTimeOffset\s*\.\s*Now\b")),
        // A calendar date is made from an instant in one place only, ProgrammeCalendar.DateOf, which adds South Africa's
        // offset first. Any other DateOnly.FromDateTime(…) takes the UTC date of a UTC instant (utcNow, ClosedOn,
        // GetUtcNow().UtcDateTime), a day behind from 22:00 UTC, or is a second home-made calendar (T325 review).
        (FromDateTime, new Regex(@"\bDateOnly\s*\.\s*FromDateTime\s*\(")),
        ("an instant's .Date (the UTC midnight, not the South African day)",
            new Regex(@"\b(?:UtcNow|UtcDateTime|utcNow)\s*\.\s*Date\b")),
        ("DateTime.UtcNow.Year (the UTC year, a year behind on 31 December from 22:00 UTC)",
            new Regex(@"\bDateTime\s*\.\s*UtcNow\s*\.\s*Year\b")),
        (".ToLocalTime() (the server's zone)", new Regex(@"\.\s*ToLocalTime\s*\(\s*\)")),
        ("TimeZoneInfo.Local (the server's zone)", new Regex(@"\bTimeZoneInfo\s*\.\s*Local\b")),
    ];

    private const string FromDateTime = "DateOnly.FromDateTime(…) (a date of an instant, outside ProgrammeCalendar)";

    /// <summary>
    /// Sources allowed a call above, by path under <c>src/</c> and the call, each with its reason. An audit timestamp is
    /// <c>DateTime.UtcNow</c> (or the injected <c>TimeProvider</c>'s), which none of these is, so it needs no entry.
    /// </summary>
    private static readonly Dictionary<(string Path, string Call), string> Allowed = new()
    {
        [("Wombat.Domain/Curricula/ProgrammeCalendar.cs", FromDateTime)] =
            "the one conversion: DateOf adds South Africa's offset before it takes the date",
    };

    [Fact]
    public void No_source_reads_the_servers_zone_or_the_UTC_date_as_today()
    {
        var root = SolutionRoot();
        var sources = Sources(root).ToList();
        sources.Should().HaveCountGreaterThan(500, "guard: the scan finds the solution's sources, or it proves nothing");

        var violations = sources
            .SelectMany(path => Violations(File.ReadAllText(path))
                .Select(violation => (Path: Path.GetRelativePath(Path.Combine(root, "src"), path).Replace('\\', '/'), violation.Call, violation.Line)))
            .Where(violation => !Allowed.ContainsKey((violation.Path, violation.Call)))
            .Select(violation => $"src/{violation.Path}:{violation.Line}: {violation.Call}")
            .ToList();

        violations.Should().BeEmpty(
            "a time is printed in South African time, labelled (SastTime), and today is QuotaCalendar.Today(TimeProvider) " +
            "with the TimeProvider injected, so a test can pin 22:30 UTC (T325; DESIGN.md's today rule)");
    }

    [Fact]
    public void The_scan_finds_each_call_and_ignores_one_in_a_comment()
    {
        // The mutation check, kept: one .ToLocalTime() added anywhere fails the scan above.
        Violations("var at = run.StartedAt.ToLocalTime();").Select(violation => violation.Call)
            .Should().Equal(".ToLocalTime() (the server's zone)");
        Violations("@(row.On.ToLocalTime())").Should().HaveCount(1, "a .razor expression is scanned too");
        Violations("var today = DateOnly.FromDateTime(DateTime.UtcNow);").Should().HaveCount(1);
        Violations("var today = DateOnly.FromDateTime(utcNow);").Should().HaveCount(1, "any instant, not only DateTime.UtcNow");
        Violations("var day = DateOnly.FromDateTime(_clock.GetUtcNow().UtcDateTime);").Should().HaveCount(1);
        Violations("var day = DateOnly.FromDateTime(campaign.ClosedOn);").Should().HaveCount(1);
        Violations("var midnight = DateTime.UtcNow.Date;").Should().HaveCount(1);
        Violations("var day = ProgrammeCalendar.DateOf(_clock.GetUtcNow().UtcDateTime);").Should().BeEmpty("the one way to a day");
        Violations("var at = ExpiresOn.ToDateTime(TimeOnly.MinValue);").Should().BeEmpty("a date to an instant reads no clock");
        Violations("var url = \"https://example.org\"; var today = DateTime.Today;").Should().HaveCount(1,
            "a // inside a literal starts no comment, so the code after it is still read");
        Violations("var today = DateTime.Today;\nvar now = DateTime.Now;").Select(violation => violation.Line).Should().Equal(1, 2);
        Violations("var at = DateTime.UtcNow; var s = _time.GetUtcNow();").Should().BeEmpty("UTC timestamps are not a clock of their own");
        Violations("// Never ToLocalTime(), which is the server's zone.\n/* DateTime.Today */\n@* DateTime.Now *@").Should().BeEmpty();
        Violations("var words = \"DateTime.Today\";").Should().HaveCount(1, "a literal is kept, so a sentence naming a call is still read");
    }

    private static IEnumerable<(string Call, int Line)> Violations(string source)
    {
        var code = StripComments(source);
        return Clocks.SelectMany(clock => clock.Pattern.Matches(code)
            .Select(match => (clock.Call, Line: code[..match.Index].Count(character => character == '\n') + 1)));
    }

    // C# line and block comments and Razor's @* *@, each replaced by spaces with its newlines kept, so a line number holds.
    // A string literal is matched first and kept whole, so a // or /* inside one (an address) starts no comment.
    private static string StripComments(string source)
        => CommentPattern().Replace(
            source,
            match => match.Value.StartsWith('"') || match.Value.StartsWith('\'')
                ? match.Value
                : new string(match.Value.Select(character => character == '\n' ? '\n' : ' ').ToArray()));

    [GeneratedRegex(@"'(?:[^'\\\n]|\\.)'|""(?:[^""\\\n]|\\.)*""|@\*.*?\*@|/\*.*?\*/|//[^\n]*", RegexOptions.Singleline)]
    private static partial Regex CommentPattern();

    private static IEnumerable<string> Sources(string root)
        => Directory.EnumerateFiles(Path.Combine(root, "src"), "*.*", SearchOption.AllDirectories)
            .Where(path => path.EndsWith(".cs", StringComparison.Ordinal) || path.EndsWith(".razor", StringComparison.Ordinal))
            .Where(path =>
            {
                var parts = path.Split(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
                return !parts.Contains("bin") && !parts.Contains("obj");
            });

    private static string SolutionRoot()
    {
        for (var directory = new DirectoryInfo(AppContext.BaseDirectory); directory is not null; directory = directory.Parent)
        {
            if (File.Exists(Path.Combine(directory.FullName, "Wombat.sln")))
            {
                return directory.FullName;
            }
        }

        throw new InvalidOperationException($"No Wombat.sln above {AppContext.BaseDirectory}.");
    }
}
