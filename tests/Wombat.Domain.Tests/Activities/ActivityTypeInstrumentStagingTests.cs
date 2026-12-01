using Wombat.Domain.Activities;

namespace Wombat.Domain.Tests.Activities;

/// <summary>
/// T179. An activity type's instrument (<see cref="ActivityType.WbaToolKey" />) is staged with its draft, as the schema is:
/// a save changes only <see cref="ActivityType.StagingWbaToolKey" />, a publish makes it the type's and the new version's,
/// and a discard drops it. Before T179 the builder's save wrote the type's key, so a saved draft relabelled every activity
/// of the type and changed the tool gate's verdict before anything was published.
/// </summary>
public sealed class ActivityTypeInstrumentStagingTests
{
    private const string Actor = "builder-admin";
    private const string DisplayFieldsJson = "[]";

    [Fact]
    public void SavingADraftWithAnotherInstrument_StagesIt_AndLeavesThePublishedOneAlone()
    {
        var type = PublishedAs("cbd");

        SaveDraft(type, "mini_cex");

        Assert.Equal("cbd", type.WbaToolKey);
        Assert.Equal("mini_cex", type.StagingWbaToolKey);
        Assert.Equal("cbd", Assert.Single(type.Versions).WbaToolKey);
    }

    [Fact]
    public void PublishingIt_MakesItTheTypes_AndTheNewVersions_AndLeavesTheOldVersionAsItWas()
    {
        var type = PublishedAs("cbd");
        SaveDraft(type, "mini_cex");

        var published = type.PublishDraft(Actor);

        Assert.Equal("mini_cex", type.WbaToolKey);
        Assert.Equal("mini_cex", published.WbaToolKey);
        Assert.Equal("cbd", type.Versions.Single(version => version.Version == 1).WbaToolKey);
        Assert.Null(type.StagingWbaToolKey);
    }

    [Fact]
    public void PublishingADraftThatWithdrawsTheInstrument_PublishesNone()
    {
        var type = PublishedAs("cbd");
        SaveDraft(type, null);

        var published = type.PublishDraft(Actor);

        Assert.Null(type.WbaToolKey);
        Assert.Null(published.WbaToolKey);
    }

    [Fact]
    public void DiscardingIt_DropsTheStagedInstrument()
    {
        var type = PublishedAs("cbd");
        SaveDraft(type, "mini_cex");

        type.DiscardDraft();

        Assert.Equal("cbd", type.WbaToolKey);
        Assert.Null(type.StagingWbaToolKey);
    }

    [Fact]
    public void ASaveThatNamesNoInstrument_TheSeedersPath_StagesTheTypesOwn()
    {
        // The seeders and the seed refresher save without one; a republish must not withdraw the type's instrument.
        var type = PublishedAs("cbd");

        type.SaveDraft(
            ActivityTestData.ValidSchemaJson, ActivityTestData.ValidWorkflowJson, ActivityTestData.ValidCreditRulesJson,
            DisplayFieldsJson, Actor);
        var published = type.PublishDraft(Actor);

        Assert.Equal("cbd", type.WbaToolKey);
        Assert.Equal("cbd", published.WbaToolKey);
    }

    private static ActivityType PublishedAs(string wbaToolKey)
    {
        var type = new ActivityType
        {
            Id = 12,
            Key = "instrument_staging_probe",
            Name = "Instrument staging probe",
            Scope = ActivityScope.Global,
            OwnerUserId = Actor,
            CreatedOn = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
        };

        SaveDraft(type, wbaToolKey);
        Assert.Null(type.WbaToolKey);
        type.PublishDraft(Actor);
        return type;
    }

    private static void SaveDraft(ActivityType type, string? wbaToolKey)
        => type.SaveDraft(
            ActivityTestData.ValidSchemaJson,
            ActivityTestData.ValidWorkflowJson,
            ActivityTestData.ValidCreditRulesJson,
            DisplayFieldsJson,
            Actor,
            wbaToolKey);
}
