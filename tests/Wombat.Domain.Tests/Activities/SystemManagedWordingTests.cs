using Wombat.Domain.Activities;

namespace Wombat.Domain.Tests.Activities;

/// <summary>
/// T407 (the operator's "wording only", 2026-12-02): what of a system-managed type a person may change. Its words (a
/// field's label and help text, a section's title, an option's label) and nothing else, judged canonical to canonical
/// against the published version.
/// </summary>
public sealed class SystemManagedWordingTests
{
    private const string Schema = """
        {"version":1,"evidence_epa_field":"epa_id","sections":[{"key":"evidence","title":"Evidence","editable_by":"role:Coordinator","fields":[
          {"key":"epa_id","type":"epa","label":"EPA","required":true},
          {"key":"level","type":"choice","label":"Level","help_text":"Choose.","options":["1",{"value":"2","label":"Two"}]},
          {"key":"count","type":"number","label":"Count","validation":{"min":0}}]}]}
        """;

    private const string WithoutCount = """
        {"version":1,"evidence_epa_field":"epa_id","sections":[{"key":"evidence","title":"Evidence","editable_by":"role:Coordinator","fields":[
          {"key":"epa_id","type":"epa","label":"EPA","required":true},
          {"key":"level","type":"choice","label":"Level","help_text":"Choose.","options":["1",{"value":"2","label":"Two"}]}]}]}
        """;

    private const string Workflow = """
        {"version":1,"initial_state":"draft","states":[{"key":"draft","label":"Draft"},{"key":"recorded","label":"Recorded","terminal":true}],"transitions":[{"key":"record","from":"draft","to":"recorded","actor":"role:Coordinator","validation":"all"}]}
        """;

    private const string Credit = """{"counts_for":[]}""";

    [Fact]
    public void ChangedWords_AreNoProblem_WhateverTheJsonsLayout()
    {
        const string reworded = """
            {"sections":[{"title":"What was observed","key":"evidence","editable_by":"role:Coordinator","fields":[
              {"label":"The EPA","key":"epa_id","type":"epa","required":true,"help_text":"Which one."},
              {"key":"level","type":"choice","label":"Rating","options":[{"value":"1","label":"One"},"2"]},
              {"key":"count","type":"number","label":"How many","validation":{"min":0}}]}],"version":1,"evidence_epa_field":"epa_id"}
            """;

        Assert.Empty(SystemManagedWording.Problems(Published(), reworded, Workflow, "{ \"counts_for\": [] }"));
    }

    [Theory]
    [InlineData("\"value\":\"2\"", "\"value\":\"3\"", "Level")]
    [InlineData("\"validation\":{\"min\":0}", "\"validation\":{\"min\":1}", "Count")]
    [InlineData("\"type\":\"number\"", "\"type\":\"text\"", "Count")]
    [InlineData("\"label\":\"Count\"", "\"label\":\"Count\",\"required\":true", "Count")]
    public void AFieldChangedBeyondItsWords_IsRefusedAtThatField(string from, string to, string fieldName)
    {
        var place = Assert.Single(SystemManagedWording.Problems(Published(), Schema.Replace(from, to), Workflow, Credit));

        Assert.Equal(RefusalTab.Form, place.Tab);
        Assert.Equal(SystemManagedWording.FieldChanged(fieldName), place.Sentence);
        Assert.Equal("evidence", place.SectionKey);
    }

    [Fact]
    public void AFieldRenamed_IsRefusedAsTheFormsShape()
        => Assert.Equal(
            SystemManagedWording.FormShapeChanged,
            Assert.Single(SystemManagedWording.Problems(Published(), Schema.Replace("\"key\":\"count\"", "\"key\":\"total\""), Workflow, Credit)).Sentence);

    [Fact]
    public void AFieldRemoved_IsRefusedAsTheFormsShape()
        => Assert.Equal(
            SystemManagedWording.FormShapeChanged,
            Assert.Single(SystemManagedWording.Problems(Published(), WithoutCount, Workflow, Credit)).Sentence);

    [Fact]
    public void FieldsReordered_AreRefusedAsTheFormsShape()
    {
        const string reordered = """
            {"version":1,"evidence_epa_field":"epa_id","sections":[{"key":"evidence","title":"Evidence","editable_by":"role:Coordinator","fields":[
              {"key":"level","type":"choice","label":"Level","help_text":"Choose.","options":["1",{"value":"2","label":"Two"}]},
              {"key":"epa_id","type":"epa","label":"EPA","required":true},
              {"key":"count","type":"number","label":"Count","validation":{"min":0}}]}]}
            """;

        Assert.Equal(
            SystemManagedWording.FormShapeChanged,
            Assert.Single(SystemManagedWording.Problems(Published(), reordered, Workflow, Credit)).Sentence);
    }

    [Fact]
    public void ASectionsOwnership_IsNotItsWords()
    {
        var place = Assert.Single(SystemManagedWording.Problems(
            Published(), Schema.Replace("role:Coordinator", "role:Administrator"), Workflow, Credit));

        Assert.Equal(SystemManagedWording.SectionChanged("Evidence"), place.Sentence);
        Assert.Equal("evidence", place.SectionKey);
    }

    [Fact]
    public void AFormSetting_IsNotAWord()
        => Assert.Equal(
            SystemManagedWording.FormSettingsChanged,
            Assert.Single(SystemManagedWording.Problems(
                Published(), Schema.Replace("\"evidence_epa_field\":\"epa_id\",", string.Empty), Workflow, Credit)).Sentence);

    [Fact]
    public void TheWorkflow_EvenItsLabels_AndTheCreditRules_StayTheReleases()
    {
        var places = SystemManagedWording.Problems(
            Published(),
            Schema,
            Workflow.Replace("\"Recorded\"", "\"Filed\""),
            """{"counts_for":[{"curriculum_item_match":{"epa_field":"epa_id"},"amount":1}]}""");

        Assert.Equal(
            [(RefusalTab.Workflow, SystemManagedWording.WorkflowChanged), (RefusalTab.Credit, SystemManagedWording.CreditChanged)],
            places.Select(place => (place.Tab, place.Sentence)).ToArray());
    }

    [Fact]
    public void APayloadThatDoesNotParse_IsLeftToTheSave()
        => Assert.Empty(SystemManagedWording.Problems(Published(), "{ not json", Workflow, Credit));

    [Fact]
    public void ATypeWithNothingPublished_HasNoWordsToChange()
    {
        var draftOnly = new ActivityType { Key = "msf_cpsa", SystemManaged = true };
        Assert.Throws<InvalidOperationException>(() => SystemManagedWording.Problems(draftOnly, Schema, Workflow, Credit));
    }

    /// <summary>
    /// Flow 21 (T420): a group compares by value, its list included, so a wording-only save of a type holding a group (one
    /// and three levels deep) is no problem; a changed group is the field's.
    /// </summary>
    [Fact]
    public void AGroupedCondition_IsUnchangedByAWordingOnlySave_ButAChangedOneIsNot()
    {
        const string group = ""","show_if":{"any_of":[{"field":"level","operator":"equals","value":"1"},{"all_of":[{"field":"epa_id","operator":"is_set"},{"any_of":[{"field":"level","operator":"is_set"},{"field":"level","operator":"not_equals","value":"2"}]}]}]}""";
        var grouped = Schema.Replace("\"label\":\"Count\",", "\"label\":\"Count\"" + group + ",");
        var type = new ActivityType { Key = "msf_cpsa", Name = "MSF", OwnerUserId = "seed-system", SystemManaged = true };
        type.SaveDraft(grouped, Workflow, Credit, "[]", "seed-system");
        type.PublishDraft("seed-system");

        var reworded = grouped.Replace("\"label\":\"Count\"", "\"label\":\"How many\"");
        Assert.Empty(SystemManagedWording.Problems(type, reworded, Workflow, Credit));

        var regrouped = reworded.Replace("\"any_of\":[{\"field\":\"level\",\"operator\":\"equals\"", "\"all_of\":[{\"field\":\"level\",\"operator\":\"equals\"");
        var place = Assert.Single(SystemManagedWording.Problems(type, regrouped, Workflow, Credit));
        Assert.Equal(SystemManagedWording.FieldChanged("How many"), place.Sentence);
    }

    private static ActivityType Published()
    {
        var type = new ActivityType { Key = "msf_cpsa", Name = "MSF", OwnerUserId = "seed-system", SystemManaged = true };
        type.SaveDraft(Schema, Workflow, Credit, "[]", "seed-system");
        type.PublishDraft("seed-system");
        return type;
    }
}
