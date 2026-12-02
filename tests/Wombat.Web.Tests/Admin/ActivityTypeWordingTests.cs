using Bunit;
using FluentAssertions;
using Wombat.Application.Features.Activities.Dtos;
using Wombat.Domain.Activities;
using Wombat.Domain.Activities.Schema;
using Wombat.Domain.Identity;
using Wombat.Web.Components.Pages.Admin.ActivityTypes;

namespace Wombat.Web.Tests.Admin;

/// <summary>
/// T407 (the operator's "wording only", 2026-12-02): the builder on a system-managed type, to whoever may change its words.
/// Its labels, help text, section titles and option labels are inputs; everything else reads as a reader's; Save draft and
/// Publish are offered. The server holds the rest (<c>SystemManagedWording</c>), so the page need only offer the words.
/// </summary>
public sealed class ActivityTypeWordingTests : TestContext
{
    public ActivityTypeWordingTests() => BuilderKit.SignIn(this, WombatRoles.CollegeAdmin);

    [Fact]
    public void TheWordsWriter_IsToldWhatTheyMayChange_AndOfferedSaveAndPublish()
    {
        var cut = BuilderKit.Render(this, new BuilderSender(Msf()));

        cut.Find("h1").TextContent.Should().Be("Edit Multi-Source Feedback (Paediatrics)");
        cut.Find("#activity-type-wording").TextContent.Should().Be(
            "Written by the MSF release. Only its words can be changed here: field labels, help text, section titles and option labels. "
            + "When the MSF release next changes this form, its words replace yours. Nobody is offered it when filing an activity.");
        cut.FindAll("#activity-type-read-only").Should().BeEmpty();
        cut.FindAll("#builder-save").Should().ContainSingle();
        cut.FindAll("#builder-publish").Should().ContainSingle();
        cut.FindAll("#add-section").Should().BeEmpty("no section is added to a release's form");
        cut.FindAll("button").Should().NotContain(button => button.TextContent.Trim() == "Add field");
        cut.FindAll("#observation-date-field, #rated-level-field, #evidence-epa-field").Should().BeEmpty("the form settings are the release's");
    }

    [Fact]
    public void AField_OffersItsWordsAlone()
    {
        var cut = BuilderKit.Render(this, new BuilderSender(Msf()));

        cut.FindAll("button").Should().NotContain(button => (button.GetAttribute("aria-label") ?? string.Empty).StartsWith("Delete", StringComparison.Ordinal));
        cut.FindAll("button").Should().NotContain(button => (button.GetAttribute("aria-label") ?? string.Empty).StartsWith("Move", StringComparison.Ordinal));

        BuilderKit.Named(cut, "Edit field Audience").Click();

        cut.FindAll("#field-label").Should().ContainSingle();
        cut.FindAll("#field-help").Should().ContainSingle();
        cut.Find("#field-options").GetAttribute("aria-describedby").Should().Be("field-options-help");
        cut.Find(".field-editor-inplace").TextContent.Should().Contain(ActivityTypeEditWords.WordingOptionsHelp);
        cut.FindAll("#field-key, #field-type, #field-required, #field-catalogue, #field-scale, #field-role").Should().BeEmpty();
        cut.Find(".field-editor-inplace code").TextContent.Should().Be("audience");
    }

    [Fact]
    public void Flow21_AFieldsCondition_IsReadAsText_NoShownPart_NoSection()
    {
        // R3-A18 (S10): the wording-only mode reads Shown as text and offers none of the Shown part or Move to section…
        var cut = BuilderKit.Render(this, new BuilderSender(Msf()));

        BuilderKit.Named(cut, "Edit field Audience").Click();

        var editor = cut.Find(".field-editor-inplace");
        editor.QuerySelectorAll("dt").Select(term => term.TextContent.Trim()).Should().Contain("Shown");
        editor.QuerySelectorAll("dd").Last().TextContent.Trim().Should().Be("Always");
        cut.FindAll("[id^=shown-], [id^=move-], fieldset.condition-row").Should().BeEmpty();
        editor.QuerySelectorAll("fieldset").Should().BeEmpty("R3-A18: Shown is text only");
        editor.QuerySelectorAll("legend").Select(legend => legend.TextContent.Trim()).Should().NotContain(["Shown", "Section"]);

        BuilderKit.Named(cut, "Done with field Audience").Click();
        BuilderKit.Named(cut, "Edit section Teaching session").Click();
        cut.FindAll("[id^=shown-], fieldset.condition-row").Should().BeEmpty();
    }

    [Fact]
    public void ASection_OffersItsTitleAlone()
    {
        var cut = BuilderKit.Render(this, new BuilderSender(Msf()));

        BuilderKit.Named(cut, "Edit section Teaching session").Click();

        cut.FindAll("#section-title").Should().ContainSingle();
        cut.FindAll("#section-key").Should().BeEmpty();
    }

    [Fact]
    public void SaveDraft_SendsTheNewWords_AndEverythingElseAsLoaded()
    {
        var sender = new BuilderSender(Msf());
        var cut = BuilderKit.Render(this, sender);

        BuilderKit.Named(cut, "Edit field Audience").Click();
        cut.Find("#field-label").Change("Who attended");
        cut.Find("#field-options").Change("Interns | Interns on rotation\nRegistrars");
        cut.Find("#builder-save").Click();

        var save = sender.Saves.Should().ContainSingle().Which;
        save.Key.Should().Be("msf_cpsa");
        save.Name.Should().Be("Multi-Source Feedback (Paediatrics)");
        save.Scope.Should().Be(ActivityScope.Speciality);
        save.ScopeId.Should().Be(5);
        save.IsActive.Should().BeTrue();

        var sent = FormSchemaParser.Parse(save.DraftSchemaJson);
        var audience = sent.Sections[0].Fields.Single(field => field.Key == "audience");
        audience.Label.Should().Be("Who attended");
        audience.Options.Select(option => (option.Value, option.Label)).Should().Equal(("Interns", "Interns on rotation"), ("Registrars", "Registrars"));
        SystemManagedWording.SameBeyondWording(FormSchemaParser.Parse(BuilderKit.KgkSchema), sent)
            .Should().BeTrue("the page sends nothing but the words changed");
    }

    /// <summary>
    /// The builder's round trip changes nothing of either system-managed seed but its layout, so a words-only save from
    /// the page is never refused for something the person did not touch.
    /// </summary>
    [Theory]
    [InlineData("msf_cpsa")]
    [InlineData("learner_feedback_cpsa")]
    public void TheBuildersRoundTrip_KeepsASystemManagedSeedWhole(string key)
    {
        var seed = File.ReadAllText(Path.Combine(RepoRoot(), "src", "Wombat.Infrastructure", "Activities", "Seeds", key, "schema.json"));

        var roundTripped = BuilderSchemaModel.Parse(seed).ToJson();

        FormSchemaParser.Serialize(FormSchemaParser.Parse(roundTripped))
            .Should().Be(FormSchemaParser.Serialize(FormSchemaParser.Parse(seed)));
    }

    /// <summary>Flow 21 (T420, lane C, S10; R3-D20): the wording mode's Workflow is a reader's: no tables to edit, no diagram, no JSON.</summary>
    [Fact]
    public void TheWorkflowTab_IsAReadersRead_FlowTwentyOne()
    {
        var cut = BuilderKit.Render(this, new BuilderSender(Msf()));
        BuilderKit.Tab(cut, "Workflow");

        cut.FindAll("caption").Select(caption => caption.TextContent.Trim()).Should().Equal("States, as saved", "Moves, as saved");
        cut.FindAll("#wf-start, #wf-add-state, #wf-add-move, #wf-json-toggle, figure.workflow-diagram").Should().BeEmpty();
        cut.Find("#panel-workflow").QuerySelectorAll("button").Should().BeEmpty();
    }

    private static string RepoRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "Wombat.sln")))
        {
            directory = directory.Parent;
        }

        return directory?.FullName ?? throw new InvalidOperationException("Wombat.sln not found above the test's output.");
    }

    /// <summary>A published system-managed type, to a caller its scope admits: CanWrite false, CanEditWording true.</summary>
    private static ActivityTypeEditorDto Msf() => BuilderKit.Kgk(hasDraft: false, publishedVersion: 1, canWrite: false) with
    {
        Name = "Multi-Source Feedback (Paediatrics)",
        Key = "msf_cpsa",
        Scope = ActivityScope.Speciality,
        ScopeId = 5,
        ScopeTargetName = "Paediatrics",
        Owner = new ActivityTypeOwnerDto(ActivityTypeOwnerKind.College, "CPSA"),
        SystemManaged = true,
        WrittenBy = "the MSF release",
        CanEditWording = true,
        Versions = [new ActivityTypeVersionDto(1, BuilderKit.SavedOn, "seed-system") { PublishedByName = "Wombat's catalogue" }]
    };
}
