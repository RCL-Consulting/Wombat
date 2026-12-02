using Wombat.Domain.Activities.Schema;

namespace Wombat.Web.Components.Pages.Admin.ActivityTypes;

/// <summary>Lane A's Publish lines (flow 21, T420): moved fields, conditions, the rating field a condition can hide (Q16, S1, S11).</summary>
internal static partial class BuilderPublishWarnings
{
    /// <summary>
    /// The Form's lines beyond the fields' and the settings', in this order: each field that moves to another section (Q16,
    /// R3-B04), with the rule or condition it now follows there when it has none of its own (S1, A11); each section's and
    /// field's condition the draft adds, changes or removes, read by label and option label (S11, R3-G02); the rating field
    /// a condition can now hide (S11, <c>RatedEvidence</c>). Matched by key across sections (M2).
    /// </summary>
    private static IEnumerable<string> FormLines(FormSchema published, FormSchema draft)
    {
        var lines = new List<string>();
        var publishedHome = Homes(published);
        var draftHome = Homes(draft);
        var words = ConditionFields.Of(draft);

        var sameSection = SectionMap(published, draft);
        foreach (var (key, (draftSection, draftField)) in draftHome)
        {
            if (!publishedHome.TryGetValue(key, out var was) ||
                (sameSection.TryGetValue(was.Section, out var now) && ReferenceEquals(now, draftSection)))
            {
                continue;
            }

            lines.Add(BuilderConditionWords.FieldMoves(draftField.Label, was.Section.Title, draftSection.Title));

            // S1: a field with no rule (or condition) of its own takes its section's; say so where the new one differs.
            var rule = draftField.EditableBy is null && RuleText(draftSection.EditableBy) != RuleText(was.Section.EditableBy);
            var condition = draftField.ShowIf is null && !Equals(draftSection.ShowIf, was.Section.ShowIf) && draftSection.ShowIf is not null;
            if (rule || condition)
            {
                lines.Add(BuilderConditionWords.FieldFollows(draftField.Label, draftSection.Title, rule, condition));
            }
        }

        foreach (var draftSection in draft.Sections)
        {
            if (sameSection.FirstOrDefault(pair => ReferenceEquals(pair.Value, draftSection)).Key is { } publishedSection)
            {
                AddConditionLine(lines, section: true, draftSection.Title, publishedSection.ShowIf, draftSection.ShowIf, words);
            }

            foreach (var draftField in draftSection.Fields)
            {
                if (publishedHome.TryGetValue(draftField.Key, out var was))
                {
                    AddConditionLine(lines, section: false, draftField.Label, was.Field.ShowIf, draftField.ShowIf, words);
                }
            }
        }

        // S11: the rating field, or its section, newly able to be hidden: an activity may then be completed without it.
        if (draft.RatedLevelField is { } rated &&
            draftHome.TryGetValue(rated, out var ratedHome) &&
            CanHide(ratedHome) &&
            !(published.RatedLevelField == rated && publishedHome.TryGetValue(rated, out var ratedWas) && CanHide(ratedWas)))
        {
            lines.Add(BuilderConditionWords.RatingCanBeHidden(ratedHome.Field.Label));
        }

        return lines;
    }

    private static string? RuleText(Wombat.Domain.Activities.Workflow.ActorRule? rule)
        => rule is null ? null : Wombat.Domain.Activities.Workflow.ActorRuleParser.Serialize(rule);

    private static bool CanHide((FormSection Section, FormField Field) home)
        => ShowIf.CanHide(home.Field.ShowIf) || ShowIf.CanHide(home.Section.ShowIf);

    private static void AddConditionLine(
        List<string> lines, bool section, string name, VisibilityRule? published, VisibilityRule? draft, ConditionFields words)
    {
        if (Equals(published, draft))
        {
            return;
        }

        lines.Add(draft is null
            ? BuilderConditionWords.ShownAlwaysFromNow(section, name)
            : BuilderConditionWords.ShownOnlyWhen(section, name, BuilderConditionWords.Body(draft, words)));
    }

    /// <summary>
    /// Which draft section each published section is (lane A's review): the one of the same key; else, for a published
    /// section whose key the draft no longer holds, the draft section at the same position whose key the published version
    /// did not hold (its key renamed). A section renamed is then not "every field moved".
    /// </summary>
    private static IReadOnlyDictionary<FormSection, FormSection> SectionMap(FormSchema published, FormSchema draft)
    {
        var map = new Dictionary<FormSection, FormSection>(ReferenceEqualityComparer.Instance);
        var publishedKeys = published.Sections.Select(section => section.Key).ToHashSet(StringComparer.Ordinal);
        for (var index = 0; index < published.Sections.Count; index++)
        {
            var section = published.Sections[index];
            if (draft.Sections.FirstOrDefault(candidate => candidate.Key == section.Key) is { } same)
            {
                map[section] = same;
            }
            else if (index < draft.Sections.Count && !publishedKeys.Contains(draft.Sections[index].Key))
            {
                map[section] = draft.Sections[index];
            }
        }

        return map;
    }

    /// <summary>Each field by key with the section that holds it (the first declaration's).</summary>
    private static IReadOnlyDictionary<string, (FormSection Section, FormField Field)> Homes(FormSchema schema)
    {
        var homes = new Dictionary<string, (FormSection, FormField)>(StringComparer.Ordinal);
        foreach (var section in schema.Sections)
        {
            foreach (var field in section.Fields)
            {
                homes.TryAdd(field.Key, (section, field));
            }
        }

        return homes;
    }
}
