using Wombat.Domain.Activities.Schema;

namespace Wombat.Web.Components.Pages.Admin.ActivityTypes;

/// <summary>Lane A's part of the page (flow 21, T420): the Shown and Section parts' callbacks, the preview's hidden line.</summary>
public partial class ActivityTypeEdit
{
    /// <summary>The field Move to section… last moved, and the schema as it stood after the move (T7: "until the next change").</summary>
    private (BuilderFieldModel Field, string SchemaAfter)? _moved;

    /// <summary>
    /// What the conditions refuse before sending, at the row's control (NEW words): a row with no field (Only when… with
    /// an empty row), a test that compares with no value, a number test with a value that is no number. A row left like
    /// that would otherwise be dropped from the rule unseen (<c>BuilderConditionModel.ToRule</c>) or refused at the
    /// section or field, not at the row.
    /// </summary>
    private IReadOnlyList<BuilderPageProblem> ConditionProblems()
    {
        var problems = new List<BuilderPageProblem>();
        for (var s = 0; s < _builderSchema.Sections.Count; s++)
        {
            var section = _builderSchema.Sections[s];
            AddConditionProblems(problems, section, null, BuilderIds.SectionOwner(s));
            for (var f = 0; f < section.Fields.Count; f++)
            {
                AddConditionProblems(problems, section, section.Fields[f], BuilderIds.FieldOwner(s, f));
            }
        }

        return problems;
    }

    /// <summary>Whether the field a row names stores a number (Number, Scale, Likert, Rating): its "is" compares a number.</summary>
    private bool IsNumberField(string? key)
        => _builderSchema.Sections.SelectMany(section => section.Fields)
            .FirstOrDefault(field => string.Equals(field.Key.Trim(), key?.Trim(), StringComparison.Ordinal))?.Type
            is FieldType.Number or FieldType.Scale or FieldType.Likert or FieldType.Rating;

    private void AddConditionProblems(List<BuilderPageProblem> problems, BuilderSectionModel section, BuilderFieldModel? field, string owner)
    {
        var condition = field?.Condition ?? section.Condition;
        if (!condition.OnlyWhen || condition.IsKept)
        {
            return;
        }

        var placeName = field is null
            ? ActivityTypeEditWords.FormSectionPrefix(BuilderRefusal.Name(section))
            : ActivityTypeEditWords.FormFieldPrefix(BuilderRefusal.Name(field));
        for (var index = 0; index < condition.Rows.Count; index++)
        {
            var row = condition.Rows[index];
            var number = index + 1;
            string? inputId = null;
            string? message = null;
            if (string.IsNullOrWhiteSpace(row.Field))
            {
                inputId = BuilderIds.ConditionField(owner, number);
                message = condition.Rows.Count == 1 ? BuilderConditionWords.OnlyRowNeedsAField : BuilderConditionWords.RowNeedsAField;
            }
            else if (ShowIf.TryParseOperator(row.Test, out var test) &&
                     test is not (VisibilityOperator.IsSet or VisibilityOperator.IsNotSet) &&
                     string.IsNullOrWhiteSpace(row.Value))
            {
                // A space alone is no value: ToRule would write none, and the Domain refuse it unplaced at save.
                inputId = BuilderIds.ConditionValue(owner, number);
                message = BuilderConditionWords.RowNeedsAValue;
            }
            else if ((test is VisibilityOperator.GreaterThan or VisibilityOperator.LessThan ||
                      (test is VisibilityOperator.EqualTo or VisibilityOperator.NotEqualTo && IsNumberField(row.Field))) &&
                     !decimal.TryParse(row.Value!.Trim(), System.Globalization.NumberStyles.AllowLeadingSign | System.Globalization.NumberStyles.AllowDecimalPoint,
                         System.Globalization.CultureInfo.InvariantCulture, out _))
            {
                inputId = BuilderIds.ConditionValue(owner, number);
                message = BuilderConditionWords.NotANumber(row.Value);
            }

            if (inputId is not null && message is not null)
            {
                problems.Add(new BuilderPageProblem(inputId, placeName, message)
                {
                    GoTo = new BuilderGoTo(BuilderTab.Form) { Section = section, Field = field, InputId = inputId, ConditionNumber = number }
                });
            }
        }
    }

    /// <summary>
    /// The control a Form line goes to inside its open editor (a condition's Field, Test or Value, a kept rule's JSON box),
    /// or null while the part does not render it: the line then lands on the field's or the section's key. A line for a kept
    /// rule opens its JSON box first, so the box is there to take the focus (S19, R3-A13).
    /// </summary>
    private string? ConditionTarget(BuilderGoTo goTo)
    {
        if (goTo.Section is not { } section || !_builderSchema.Sections.Contains(section))
        {
            return null;
        }

        var condition = goTo.Field?.Condition ?? section.Condition;
        if (goTo.InputId is not { } inputId)
        {
            return null;
        }

        if (condition.IsKept)
        {
            if (!condition.OnlyWhen)
            {
                return null;
            }

            condition.KeptJsonOpen = true;
            return inputId;
        }

        return condition.OnlyWhen && goTo.ConditionNumber is { } number && number >= 1 && number <= condition.Rows.Count ? inputId : null;
    }

    /// <summary>
    /// After Move to section… (T7, S22): the field's editor stays open where the field now stands, its section unfolded,
    /// and the focus goes to the editor's h4, which names the in-place status line.
    /// </summary>
    private void OnFieldMoved(BuilderFieldModel field)
    {
        if (FieldPosition(field) is not { } at)
        {
            return;
        }

        _folded.Remove(_builderSchema.Sections[at.Section]);
        _openSection = null;
        _openField = field;
        _moved = (field, TryDraftSchemaJson() ?? string.Empty);
        _focusId = BuilderIds.Heading(FieldEditorId(at.Section, at.Field));
    }

    /// <summary>"Moved to Section 2, at its end." while nothing has changed since the move (T7), else null.</summary>
    private string? MovedStatus(BuilderFieldModel field, int s)
        => _moved is { } moved && ReferenceEquals(moved.Field, field) && string.Equals(TryDraftSchemaJson() ?? string.Empty, moved.SchemaAfter, StringComparison.Ordinal)
            ? BuilderConditionWords.MovedTo(BuilderRefusal.Name(_builderSchema.Sections[s]))
            : null;
}
