using Bunit;
using FluentAssertions;
using Wombat.Domain.Activities;
using Wombat.Domain.Activities.Schema;
using Wombat.Domain.Activities.Workflow;
using Wombat.Domain.Identity;

namespace Wombat.Web.Tests.Admin;

/// <summary>
/// T418: the builder's "Who fills in" input on a section and on a field, writing the <c>editable_by</c> grammar
/// <c>ActorRuleMatcher</c> reads, read back in words, and refused in words before anything is sent.
/// </summary>
public sealed class ActivityTypeEditableByTests : TestContext
{
    /// <summary>KGK's form with the assessment section a supervisor fills in, as a rated tool declares it.</summary>
    private static readonly string RuledSchema = BuilderKit.KgkSchema.Replace(
        "\"title\": \"Teaching session\",",
        "\"title\": \"Teaching session\", \"editable_by\": \"field:supervisor_user_id\",");

    public ActivityTypeEditableByTests() => BuilderKit.SignIn(this, WombatRoles.InstitutionalAdmin);

    [Fact]
    public void AStoredSectionRule_IsShownAsWritten_AndReadInWords()
    {
        var cut = BuilderKit.Render(this, new BuilderSender(BuilderKit.Kgk(draftSchema: RuledSchema)));

        BuilderKit.Named(cut, "Edit section Teaching session").Click();

        var input = cut.Find("#section-editable-by");
        input.GetAttribute("value").Should().Be("field:supervisor_user_id");
        cut.Find("label[for='section-editable-by']").TextContent.Trim().Should().Be("Who fills in this section");
        cut.Find("#section-editable-by-reads").TextContent.Should().Be("Reads: The person Supervising consultant names.");
        input.GetAttribute("aria-describedby").Should().Be("section-editable-by-help section-editable-by-reads");
    }

    [Fact]
    public void ABlankRule_ReadsAsTheDefault_AndSavesNoEditableBy()
    {
        var sender = new BuilderSender(BuilderKit.Kgk());
        var cut = BuilderKit.Render(this, sender);

        EditField(cut, "Topic");
        cut.Find("#field-editable-by-reads").TextContent.Should().Be("Whoever fills in its section (the usual).");
        BuilderKit.Named(cut, "Edit section Teaching session").Click();
        cut.Find("#section-editable-by-reads").TextContent.Should().Be("The registrar, or whoever filed it (the usual).");

        BuilderKit.Button(cut, "Save draft").Click();

        sender.Saves.Should().ContainSingle().Which.DraftSchemaJson.Should().NotContain("editable_by");
    }

    [Fact]
    public void AFieldRule_IsSavedOnTheField_InTheGrammarTheMatcherReads()
    {
        var sender = new BuilderSender(BuilderKit.Kgk());
        var cut = BuilderKit.Render(this, sender);

        EditField(cut, "Learning objectives");
        cut.Find("#field-editable-by").Change(" field:supervisor_user_id + role:Assessor | role:Coordinator ");
        cut.Find("#field-editable-by-reads").TextContent
            .Should().Be("Reads: The person Supervising consultant names, who is also an Assessor, or a Coordinator.");

        BuilderKit.Button(cut, "Save draft").Click();

        var saved = FormSchemaParser.Parse(sender.Saves.Should().ContainSingle().Subject.DraftSchemaJson);
        var objectives = saved.Sections.Single().Fields.Single(field => field.Key == "objectives");
        ActorRuleParser.Serialize(objectives.EditableBy!).Should().Be("field:supervisor_user_id+role:Assessor|role:Coordinator");
        saved.Sections.Single().Fields.Where(field => field.Key != "objectives").Should().OnlyContain(field => field.EditableBy == null);
        saved.Sections.Single().EditableBy.Should().BeNull();
    }

    [Fact]
    public void ASectionRule_IsSavedOnTheSection_AndAStoredOneSurvivesASaveThatNeverTouchesIt()
    {
        var sender = new BuilderSender(BuilderKit.Kgk(draftSchema: RuledSchema));
        var cut = BuilderKit.Render(this, sender);

        EditField(cut, "Topic");
        cut.Find("#field-label").Change("Topic taught");
        BuilderKit.Button(cut, "Save draft").Click();

        var saved = FormSchemaParser.Parse(sender.Saves.Should().ContainSingle().Subject.DraftSchemaJson);
        ActorRuleParser.Serialize(saved.Sections.Single().EditableBy!).Should().Be("field:supervisor_user_id");
    }

    [Theory]
    [InlineData("the assessor", "Write subject, creator, role:, scope: or field: with a name, joined by + or |.")]
    [InlineData("role:", "Write subject, creator, role:, scope: or field: with a name, joined by + or |.")]
    [InlineData("role:Registrar", "Wombat has no role called 'Registrar'.")]
    [InlineData("role:Assessor+scope:ward", "Wombat has no scope called 'ward'. Use institution, speciality or subspeciality.")]
    [InlineData("field:topic", "field:topic must name a person field on this form, and 'topic' is not one.")]
    [InlineData("field:nobody", "field:nobody must name a person field on this form, and 'nobody' is not one.")]
    public void ARuleThatCannotBeSaved_IsRefusedInWords_AndNothingIsSent(string rule, string words)
    {
        var sender = new BuilderSender(BuilderKit.Kgk());
        var cut = BuilderKit.Render(this, sender);

        EditField(cut, "Learning objectives");
        cut.Find("#field-editable-by").Change(rule);
        BuilderKit.Button(cut, "Save draft").Click();

        sender.Saves.Should().BeEmpty();
        cut.Find("#refusal-summary li").TextContent.Trim()
            .Should().Be($"Form, field Learning objectives: Who fills it in: {words}");
        cut.Find("#tab-form").TextContent.Trim().Should().Be("Form 1 problem");

        var input = cut.Find("#field-editable-by");
        input.GetAttribute("aria-invalid").Should().Be("true");
        input.GetAttribute("aria-describedby").Should().StartWith("field-editable-by-refusal");
        cut.Find("#field-editable-by-refusal").TextContent.Should().Be(words);
        cut.FindAll("#field-editable-by-reads").Should().BeEmpty("the refusal says why it cannot be read");
    }

    [Fact]
    public void ARefusedSectionRule_LinesToTheSectionsInput()
    {
        var sender = new BuilderSender(BuilderKit.Kgk());
        var cut = BuilderKit.Render(this, sender);

        BuilderKit.Named(cut, "Edit section Teaching session").Click();
        cut.Find("#section-editable-by").Change("role:Nobody");
        BuilderKit.Button(cut, "Save draft").Click();

        sender.Saves.Should().BeEmpty();
        cut.Find("#refusal-summary li").TextContent.Trim()
            .Should().Be("Form, section Teaching session: Who fills it in: Wombat has no role called 'Nobody'.");

        cut.Find("#refusal-summary a").Click();
        BuilderKit.FocusedIds(this).Should().EndWith("section-editable-by");
    }

    /// <summary>
    /// The save's own check (review: a command sent directly is refused as the page refuses): its place lands at the
    /// field's input, in the page's words.
    /// </summary>
    [Fact]
    public void TheSavesRefusalOfAnUnknownRole_IsWordedAtTheFieldsInput()
    {
        var sender = new BuilderSender(BuilderKit.Kgk())
        {
            SaveRefusal = new ActivityTypeDraftRefusedException(
            [
                new RefusalPlace(RefusalTab.Form, RefusalKind.UnknownActorName,
                    "Field 'objectives' editable_by names the role 'Registrar', which Wombat does not hold.")
                {
                    SectionKey = "session",
                    FieldKeys = ["objectives"],
                    UnknownRole = "Registrar"
                }
            ])
        };
        var cut = BuilderKit.Render(this, sender);

        BuilderKit.Button(cut, "Save draft").Click();

        cut.Find("#refusal-summary li").TextContent.Trim()
            .Should().Be("Form, field Learning objectives: Who fills it in: Wombat has no role called 'Registrar'.");
        cut.Find("#refusal-summary a").Click();
        cut.Find("#field-editable-by").GetAttribute("aria-invalid").Should().Be("true");
        cut.Find("#field-editable-by-refusal").TextContent.Should().Be("Wombat has no role called 'Registrar'.");
        BuilderKit.FocusedIds(this).Should().EndWith("field-editable-by");
    }

    [Fact]
    public void ARuleWombatCannotWord_IsSavedAsWritten_AndSaysSo()
    {
        var sender = new BuilderSender(BuilderKit.Kgk());
        var cut = BuilderKit.Render(this, sender);

        EditField(cut, "Learning objectives");
        cut.Find("#field-editable-by").Change("role:Assessor+scope:institution");

        cut.Find("#field-editable-by-reads").TextContent.Should().Be("Wombat cannot put this rule in words; it is saved as written.");
        BuilderKit.Button(cut, "Save draft").Click();
        sender.Saves.Should().ContainSingle();
    }

    [Fact]
    public void AReader_SeesWhoFillsItIn_InWords()
    {
        var cut = BuilderKit.Render(this, new BuilderSender(BuilderKit.Kgk(draftSchema: RuledSchema, canWrite: false)));

        BuilderKit.Named(cut, "View section Teaching session").Click();

        cut.FindAll("#section-editable-by").Should().BeEmpty();
        var terms = cut.FindAll(".field-editor-inplace dt").Select(term => term.TextContent.Trim()).ToList();
        var index = terms.IndexOf("Who fills it in");
        index.Should().BeGreaterThan(-1);
        cut.FindAll(".field-editor-inplace dd").Select(definition => definition.TextContent.Trim()).ElementAt(index)
            .Should().Be("The person Supervising consultant names");
    }

    private static void EditField(IRenderedComponent<Wombat.Web.Components.Pages.Admin.ActivityTypes.ActivityTypeEdit> cut, string label)
        => BuilderKit.Named(cut, $"Edit field {label}").Click();
}
