using Wombat.Domain.Activities.Credit;
using Wombat.Domain.Activities.Schema;

namespace Wombat.Domain.Activities;

/// <summary>
/// The rule that keeps an activity's EPA and the EPA its credit lands on the same field (T137).
/// </summary>
/// <remarks>
/// <para>
/// <see cref="Activity.EpaId" /> is stamped from the field the pinned schema's <c>evidence_epa_field</c> names. Credit
/// finds its curriculum item through a directive's <c>curriculum_item_match</c>. Two properties naming one fact is how
/// the list and the progress page end up describing different EPAs, so a type is publishable only when the two cannot
/// disagree. Two shapes pass, and nothing else does:
/// <list type="bullet">
///   <item>
///     <b>A type about one EPA.</b> The schema declares the pointer, and every directive credits through
///     <c>epa_field</c> naming the pointer's field. No directive may target an item (a literal
///     <c>curriculum_item_id</c> or a <c>curriculum_item_field</c>): the credit engine resolves an item target FIRST
///     (<c>CreditTargetResolver.DescribeTarget</c>), and that item's EPA is a database fact nobody picked, so a row
///     stamped with the EPA the trainee chose could have credited another.
///   </item>
///   <item>
///     <b>A type about no single EPA.</b> No pointer, and no directive reads an <c>epa_field</c>. It may credit a fixed
///     item or an item field (journal club, a procedure log), because its rows stamp no EPA and so cannot contradict
///     what they credit.
///   </item>
/// </list>
/// A directive naming an item target AND an <c>epa_field</c> is refused under both: whichever of the two the engine
/// used, the other would be a second, unenforced statement of what was credited.
/// </para>
/// <para>
/// Crediting is therefore single-EPA-field by design. A type cannot credit two EPA fields with two directives, and
/// cannot credit from an EPA held in a field of another type (a <c>number</c>): the pointer must name an <c>epa</c>
/// field (<see cref="FormSchemaParser" />), and credit must read the pointer. Both refusals say so directly rather than
/// suggesting a pointer the parser would then refuse.
/// </para>
/// <para>
/// Refused at save and at publish, beside <see cref="ActorFieldRules.EnsurePublishable" />, rather than defaulted:
/// making a directive with no <c>epa_field</c> fall back to the pointer was the alternative, and it was rejected. It
/// would make the credit rules mean something they do not say, so every reader of <c>epa_field</c> (the credit engine,
/// the EPA→tool gate, the rebuild, the EPA picker's narrowing) would have to learn the default, and the one that did not
/// would disagree. It would also change what an existing <c>curriculum_item_field</c> directive falls through to. And a
/// default alone does not stop a directive that names a different field, so the refusal would be needed anyway.
/// </para>
/// <para>
/// Not in either parser, because it spans two DSLs, and so that a stored version predating the rule still loads. The
/// readers that cope with the shapes it now refuses (the tool gate, <c>CreditRuleFields</c>) keep doing so for those
/// pinned versions.
/// </para>
/// </remarks>
public static class EvidenceEpa
{
    /// <summary>
    /// Throws <see cref="CreditRulesParseException" /> unless every credit directive agrees with the schema's
    /// <c>evidence_epa_field</c>: through <c>epa_field</c> naming the pointer when there is one, or by targeting an item
    /// or nothing when there is none. See the type's remarks.
    /// </summary>
    /// <remarks>
    /// Each problem is one <see cref="RefusalPlace" /> on the Credit tab at its directive's number (T398, flow 17, Q6,
    /// R3-D04); the message is their sentences joined, word for word as before.
    /// </remarks>
    public static void EnsureCreditAgrees(FormSchema schema, CreditRules creditRules)
    {
        var places = CreditProblems(schema, creditRules);
        if (places.Count > 0)
        {
            throw new CreditRulesParseException(string.Join(" ", places.Select(place => place.Sentence)), places);
        }
    }

    /// <summary>
    /// Every problem <see cref="EnsureCreditAgrees" /> refuses, each at its directive, one place a distinct sentence;
    /// empty when there is none (T398, Q6).
    /// </summary>
    public static IReadOnlyList<RefusalPlace> CreditProblems(FormSchema schema, CreditRules creditRules)
    {
        ArgumentNullException.ThrowIfNull(schema);
        ArgumentNullException.ThrowIfNull(creditRules);

        var pointer = schema.EvidenceEpaField;
        var problems = new List<RefusalPlace>();

        var fields = schema.Sections
            .SelectMany(section => section.Fields)
            .GroupBy(field => field.Key, StringComparer.Ordinal)
            .ToDictionary(group => group.Key, group => group.First(), StringComparer.Ordinal);

        for (var index = 0; index < creditRules.CountsFor.Count; index++)
        {
            var rule = index + 1;
            var directive = creditRules.CountsFor[index];
            var match = directive.CurriculumItemMatchRule;

            // F2 (flow 21, T420): what the credit editor writes, checked whatever wrote it. S6, refusal 7, a kept card's field.
            if (directive.Amount < 1)
            {
                problems.Add(At(rule, CountsBelowOne, RefusalKind.CreditAmountBelowOne));
            }

            if (!string.IsNullOrWhiteSpace(directive.MinimumLevelField))
            {
                var levelField = directive.MinimumLevelField;
                if (!fields.TryGetValue(levelField, out var level))
                {
                    problems.Add(At(rule,
                        $"Rule {rule} takes its level from '{levelField}', which is not a field of this form. A level comes from a Scale field.",
                        RefusalKind.CreditLevelFieldNamesNoField) with
                    {
                        NamedField = levelField
                    });
                }
                else if (level.Type != FieldType.Scale)
                {
                    problems.Add(At(rule,
                        $"Rule {rule} takes its level from {level.Label}, which is a {FieldTypeLabels.For(level.Type)} field. A level comes from a Scale field.",
                        RefusalKind.CreditLevelFieldNotScale) with
                    {
                        NamedField = levelField
                    });
                }
            }

            if (!string.IsNullOrWhiteSpace(match.CurriculumItemField) && !fields.ContainsKey(match.CurriculumItemField))
            {
                problems.Add(At(rule,
                    $"Rule {rule} finds its curriculum item in '{match.CurriculumItemField}', which is not a field of this form.",
                    RefusalKind.CreditItemFieldNamesNoField) with
                {
                    NamedField = match.CurriculumItemField
                });
            }

            var epaField = string.IsNullOrWhiteSpace(match.EpaField) ? null : match.EpaField;
            var itemTarget = DescribeItemTarget(match);

            if (itemTarget is not null && epaField is not null)
            {
                problems.Add(At(rule,
                    $"Credit rule {rule} names both {itemTarget} and epa_field '{epaField}'. Credit lands on the item " +
                    "whenever it resolves, so the EPA field would not say what was credited. " +
                    (pointer is null ? "Name one of them." : $"Credit through epa_field '{pointer}' alone.")));
                continue;
            }

            if (itemTarget is not null)
            {
                if (pointer is not null)
                {
                    problems.Add(At(rule,
                        $"Credit rule {rule} credits {itemTarget}, but the form's activities are filed against the EPA " +
                        $"in '{pointer}'. That item's EPA need not be the one picked, so a row could show one EPA and " +
                        $"credit another. Credit through epa_field '{pointer}' instead, or remove evidence_epa_field " +
                        "if the form is about no single EPA."));
                }

                continue;
            }

            if (epaField is null)
            {
                continue;
            }

            if (pointer is not null)
            {
                if (!string.Equals(epaField, pointer, StringComparison.Ordinal))
                {
                    // R3-D04: worded at the directive as "Rule 1 reads its EPA from 'epa', but this form's EPA field is
                    // 'epa_id'. Use 'epa_id'."; this sentence is the summary's line, after "Credit, rule 1:" (T13, N2).
                    problems.Add(At(rule,
                        $"Credit rule {rule} reads its EPA from field '{epaField}', but the form's EPA field is " +
                        $"'{pointer}'. The EPA an activity is filed against and the EPA it credits must be the same field.",
                        RefusalKind.CreditEpaFieldDisagrees) with
                    {
                        NamedField = epaField,
                        ExpectedField = pointer
                    });
                }

                continue;
            }

            var field = schema.Sections
                .SelectMany(section => section.Fields)
                .FirstOrDefault(candidate => string.Equals(candidate.Key, epaField, StringComparison.Ordinal));

            if (field is null)
            {
                problems.Add(At(rule,
                    $"Credit rule {rule} reads its EPA from field '{epaField}', which is not a field of the form.") with
                {
                    NamedField = epaField
                });
            }
            else if (field.Type != FieldType.Epa)
            {
                problems.Add(At(rule,
                    $"Credit rule {rule} reads its EPA from field '{epaField}', which is a '{field.Type}' field. Credit " +
                    "by EPA must read the form's EPA field, which must be an 'epa' field: change the field's type to " +
                    "EPA, or credit from an EPA field.") with
                {
                    NamedField = epaField
                });
            }
            else
            {
                problems.Add(At(rule,
                    $"Credit rule {rule} reads its EPA from field '{epaField}', but the form does not say which " +
                    $"field carries the activity's EPA. Set evidence_epa_field to '{epaField}' (in the builder: " +
                    "Form settings, EPA field).") with
                {
                    NamedField = epaField
                });
            }
        }

        return ActorFieldRules.Distinct(problems);
    }

    /// <summary>S6: a credit rule's amount below 1, in the summary after "Credit, rule ‹n›:".</summary>
    public const string CountsBelowOne = "Counts must be a whole number from 1.";

    private static RefusalPlace At(int directiveNumber, string sentence, RefusalKind kind = RefusalKind.Other)
        => new(RefusalTab.Credit, kind, sentence) { DirectiveNumber = directiveNumber };

    private static string? DescribeItemTarget(CurriculumItemMatchRule match)
    {
        if (match.CurriculumItemId.HasValue)
        {
            return $"curriculum item {match.CurriculumItemId.Value}";
        }

        return string.IsNullOrWhiteSpace(match.CurriculumItemField)
            ? null
            : $"the curriculum item in field '{match.CurriculumItemField}'";
    }
}
