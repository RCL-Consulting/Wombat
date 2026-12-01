using System.Text.RegularExpressions;
using FluentAssertions;

namespace Wombat.Web.Tests.Design;

/// <summary>
/// T338 (T329's family): a failed load says fixed words, never an exception's own text. <c>StatePanel</c> shows the
/// <c>LoadError</c> its page gives it, so the rule is on the pages: no load error is set from an exception's
/// <c>Message</c>, which goes to the log. A handler's typed refusal (<c>refused.Message</c>, a field's error) is
/// Wombat's own words and is not a load error, so it is not caught here.
/// </summary>
public sealed partial class LoadErrorWordsTests
{
    [Fact]
    public void NoLoadError_IsAnExceptionsMessage()
    {
        var web = Stylesheet.WebFile("Components");
        var files = Directory.EnumerateFiles(web, "*.*", SearchOption.AllDirectories)
            .Where(path => path.EndsWith(".razor", StringComparison.Ordinal) || path.EndsWith(".cs", StringComparison.Ordinal))
            .ToList();
        files.Should().HaveCountGreaterThan(200, "guard: the scan finds the components");

        files.SelectMany(path => RawLoadError().Matches(File.ReadAllText(path))
                .Select(match => $"{Path.GetRelativePath(web, path)}: {match.Value}"))
            .Should().BeEmpty("a failed load is fixed words with Try again or a reload; the exception is the log's");
    }

    [Fact]
    public void TheRule_CatchesTheShapesItIsFor()
    {
        // The mutation check, kept: ActivityForm's old line, and a StatePanel handed a message directly.
        RawLoadError().IsMatch("      _loadError = exception.Message;").Should().BeTrue();
        RawLoadError().IsMatch("""<StatePanel LoadError="@ex.Message" />""").Should().BeTrue();
        RawLoadError().IsMatch("      _actionError = refused.Message;").Should().BeFalse("a typed refusal's words are Wombat's");
        RawLoadError().IsMatch("      _loadError = EpaPageWords.LoadFailed;").Should().BeFalse();
    }

    [GeneratedRegex(@"(?:_loadError\s*=|LoadError=""@\(?)\s*(?:ex|exception|e|error)\.Message\b")]
    private static partial Regex RawLoadError();
}
