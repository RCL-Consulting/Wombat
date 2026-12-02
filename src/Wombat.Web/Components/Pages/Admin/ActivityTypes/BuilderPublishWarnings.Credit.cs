using Wombat.Application.Features.Activities.Queries.GetActivityTypeEditor;
using Wombat.Domain.Activities.Credit;
using Wombat.Domain.Activities.Schema;

namespace Wombat.Web.Components.Pages.Admin.ActivityTypes;

/// <summary>Lane B's Publish lines (flow 21, T420): a credit rule added, removed or changed, by its sentence.</summary>
internal static partial class BuilderPublishWarnings
{
    /// <summary>
    /// The Credit's lines, rule by rule in order: a rule only the draft has is added, one only the published version has is
    /// removed, one whose directive differs changes, each by its sentence (the reader's words, the draft form's labels). The
    /// directives are compared as parsed, never as text. None when either side does not parse (the save refuses that).
    /// </summary>
    private static IEnumerable<string> CreditLines(string? publishedCredit, string draftCredit, FormSchema draftSchema)
    {
        if (string.IsNullOrWhiteSpace(publishedCredit) || string.IsNullOrWhiteSpace(draftCredit))
        {
            return [];
        }

        CreditRules published;
        CreditRules draft;
        try
        {
            published = CreditRulesParser.Parse(publishedCredit);
            draft = CreditRulesParser.Parse(draftCredit);
        }
        catch (Exception exception) when (exception is CreditRulesParseException or ArgumentException)
        {
            return [];
        }

        var labels = draftSchema.Sections
            .SelectMany(section => section.Fields)
            .GroupBy(field => field.Key, StringComparer.Ordinal)
            .ToDictionary(group => group.Key, group => group.First().Label, StringComparer.Ordinal);
        string? LabelOf(string key) => labels.TryGetValue(key, out var label) ? label : null;
        string Sentence(CreditDirective directive) => CreditRuleSentences.For(directive, LabelOf);

        var lines = new List<string>();
        var count = Math.Max(published.CountsFor.Count, draft.CountsFor.Count);
        for (var index = 0; index < count; index++)
        {
            var number = index + 1;
            var before = index < published.CountsFor.Count ? published.CountsFor[index] : null;
            var after = index < draft.CountsFor.Count ? draft.CountsFor[index] : null;
            if (before is null && after is not null)
            {
                lines.Add(CreditEditorWords.RuleAdded(number, Sentence(after)));
            }
            else if (before is not null && after is null)
            {
                lines.Add(CreditEditorWords.RuleRemoved(number, Sentence(before)));
            }
            else if (before is not null && after is not null && before != after)
            {
                lines.Add(CreditEditorWords.RuleChanged(number, Sentence(before), Sentence(after)));
            }
        }

        return lines;
    }
}
