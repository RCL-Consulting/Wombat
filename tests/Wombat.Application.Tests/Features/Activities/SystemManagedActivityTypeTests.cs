using Wombat.Tests.Shared;
using System.Security.Claims;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Wombat.Application.Features.Activities.Commands.SaveActivityTypeDraft;
using Wombat.Application.Features.Activities.Dtos;
using Wombat.Application.Features.Activities.Queries.GetActivityTypeEditor;
using Wombat.Application.Features.Activities.Queries.ListActivityTypes;
using Wombat.Application.Tests.TestHelpers;
using Wombat.Domain.Activities;
using Wombat.Domain.Institutions;
using Wombat.Infrastructure.Persistence;

namespace Wombat.Application.Tests.Features.Activities;

/// <summary>
/// T162. A type only the system writes (<see cref="ActivityType.SystemManaged" />, <c>msf_cpsa</c>) is not on the type
/// picker, and the builder can neither set nor clear the flag.
/// </summary>
/// <remarks>
/// The create refusal is in <c>MsfEvidenceFanOutTests</c>, against the real <c>msf_cpsa</c> seed, beside the release it
/// must not stop.
/// </remarks>
public sealed class SystemManagedActivityTypeTests
{
    private const int InstitutionId = 2;
    private const int CollegeId = 10;
    private const int SpecialityId = 20;

    /// <summary>
    /// The picker leaves a system-managed type out, and nothing else changes: its twin, identical but for the flag, is
    /// still offered. Both with a subject (the ladder narrowing runs) and without (the builder's preview).
    /// </summary>
    [Theory]
    [InlineData(null)]
    [InlineData("trainee-1")]
    public async Task ThePicker_LeavesOutASystemManagedType_AndOnlyThat(string? subjectUserId)
    {
        await using var db = CreateDb();
        AddType(db, 1, "msf_cpsa", systemManaged: true);
        AddType(db, 2, "msf_twin", systemManaged: false);
        AddType(db, 3, "reflective_note", systemManaged: false);
        await db.SaveChangesAsync();

        var offered = await new ListActivityTypesQueryHandler(db).Handle(
            new ListActivityTypesQuery(TestPrincipals.Trainee("trainee-1", InstitutionId), subjectUserId),
            CancellationToken.None);

        offered.Select(type => type.Key).Should().BeEquivalentTo("msf_twin", "reflective_note");
    }

    /// <summary>
    /// The builder has no way to say "system-managed": the command carries no such value, so a type made in the builder is
    /// filed by people, as every builder-made type before T162 was. The editor reads the flag out (T398, Q9: the release's
    /// notice, read-only) but nothing sends it back.
    /// </summary>
    [Fact]
    public async Task ATypeMadeInTheBuilder_IsNotSystemManaged_AndTheBuilderCannotSayOtherwise()
    {
        typeof(SaveActivityTypeDraftCommand).GetProperties().Select(property => property.Name)
            .Should().NotContain(name => name.Contains("SystemManaged"), "the builder does not send the flag");
        typeof(ActivityTypeEditorDto).GetProperty(nameof(ActivityTypeEditorDto.SystemManaged))!.SetMethod!
            .ReturnParameter.GetRequiredCustomModifiers()
            .Should().Contain(typeof(System.Runtime.CompilerServices.IsExternalInit), "the editor only reads it out (T398, Q9)");

        var databaseName = Guid.NewGuid().ToString();
        var defaults = await EditorAsync(databaseName, activityTypeId: null);

        await using (var db = CreateDb(databaseName))
        {
            await new SaveActivityTypeDraftCommandHandler(db, FakeUserDirectory.Empty).Handle(
                SaveCommand(defaults, activityTypeId: null, key: "local_audit", name: "Local audit"),
                CancellationToken.None);
        }

        await using var verify = CreateDb(databaseName);
        (await verify.ActivityTypes.SingleAsync(type => type.Key == "local_audit")).SystemManaged.Should().BeFalse();
    }

    /// <summary>
    /// T407 (the operator's "wording only", 2026-12-02): whoever msf_cpsa's scope admits, an Administrator or the College
    /// that owns its discipline, changes its words in the builder: a field's label and help text, a section's title and an
    /// option's label. The save stages them, the publish makes version 2 by that person, and nothing else moves: the
    /// workflow, the credit rules, the option values, the instrument, and the display fields, which the builder sends as
    /// the form's first three fields and the save replaces with the published ones. Until T407 this test asserted that
    /// both were refused to everyone (T334).
    /// </summary>
    [Theory]
    [InlineData("administrator")]
    [InlineData("college-admin")]
    public async Task AWordsOnlySave_AndItsPublish_ChangeTheWords_AndNothingElse(string caller)
    {
        var databaseName = Guid.NewGuid().ToString();
        var typeId = await AddMsfAsync(databaseName, withDraft: false);
        var principal = caller == "administrator" ? TestPrincipals.Administrator() : TestPrincipals.CollegeAdmin(CollegeId);

        var loaded = await EditorAsync(databaseName, typeId, principal);
        loaded.CanWrite.Should().BeFalse("everything but the words stays a reader's");
        loaded.CanEditWording.Should().BeTrue();

        await using (var db = CreateDb(databaseName))
        {
            var saved = await new SaveActivityTypeDraftCommandHandler(db, FakeUserDirectory.Empty).Handle(
                WordsCommand(loaded, typeId, principal, Reworded, displayFieldsJson: """["level","note"]"""),
                CancellationToken.None);
            saved.HasDraft.Should().BeTrue();
            saved.CanEditWording.Should().BeTrue();
        }

        await using (var db = CreateDb(databaseName))
        {
            var published = await PublishHandler(db).Handle(
                new Wombat.Application.Features.Activities.Commands.PublishActivityTypeDraft.PublishActivityTypeDraftCommand(typeId, "words-user", principal),
                CancellationToken.None);
            published.PublishedVersion.Should().Be(2);
        }

        await using var verify = CreateDb(databaseName);
        var stored = await verify.ActivityTypes.Include(type => type.Versions).SingleAsync(type => type.Id == typeId);
        var schema = Wombat.Domain.Activities.Schema.FormSchemaParser.Parse(stored.SchemaJson!);
        schema.Sections[0].Title.Should().Be("The encounter");
        var level = schema.Sections[0].Fields.Single(field => field.Key == "level");
        level.Label.Should().Be("How it went");
        level.HelpText.Should().Be("Pick one.");
        level.Options.Select(option => (option.Value, option.Label)).Should().Equal(("1", "Poorly"), ("2", "Well"));
        schema.Sections[0].Fields.Single(field => field.Key == "note").Label.Should().Be("Comments");

        stored.HasDraft.Should().BeFalse();
        stored.Version.Should().Be(2);
        stored.Versions.Single(version => version.Version == 2).PublishedByUserId.Should().Be("words-user");
        stored.WorkflowJson.Should().Be(stored.Versions.Single(version => version.Version == 1).WorkflowJson, "the workflow is the release's");
        stored.CreditRulesJson.Should().Be(stored.Versions.Single(version => version.Version == 1).CreditRulesJson);
        stored.DisplayFieldsJson.Should().Be("[]", "the display fields are the published ones, not the builder's");
        stored.WbaToolKey.Should().Be("msf");
        stored.Name.Should().Be("Multi-Source Feedback (Paediatrics)");
        stored.SystemManaged.Should().BeTrue();
    }

    /// <summary>
    /// T407: anything beyond words is refused, at its tab, before anything is staged: whatever the page sends, the server
    /// holds the draft to the published version, canonical to canonical.
    /// </summary>
    [Theory]
    [InlineData("field key", RefusalTab.Form)]
    [InlineData("option value", RefusalTab.Form)]
    [InlineData("required", RefusalTab.Form)]
    [InlineData("field type", RefusalTab.Form)]
    [InlineData("new field", RefusalTab.Form)]
    [InlineData("setting", RefusalTab.Form)]
    [InlineData("workflow", RefusalTab.Workflow)]
    [InlineData("credit", RefusalTab.Credit)]
    [InlineData("name", RefusalTab.Details)]
    [InlineData("active", RefusalTab.Details)]
    [InlineData("instrument", RefusalTab.Details)]
    [InlineData("scope", RefusalTab.Details)]
    public async Task ASaveBeyondWords_IsRefused_AtItsTab_AndStagesNothing(string change, RefusalTab tab)
    {
        var databaseName = Guid.NewGuid().ToString();
        var typeId = await AddMsfAsync(databaseName, withDraft: false);
        var principal = TestPrincipals.Administrator();
        var loaded = await EditorAsync(databaseName, typeId, principal);

        var command = WordsCommand(loaded, typeId, principal, Reworded);
        command = change switch
        {
            "field key" => command with { DraftSchemaJson = Reworded.Replace("\"note\"", "\"remarks\"") },
            "option value" => command with { DraftSchemaJson = Reworded.Replace("\"value\":\"2\"", "\"value\":\"3\"") },
            "required" => command with { DraftSchemaJson = Reworded.Replace("\"required\":true", "\"required\":false") },
            "field type" => command with { DraftSchemaJson = Reworded.Replace("\"type\":\"longtext\"", "\"type\":\"text\"") },
            "new field" => command with { DraftSchemaJson = Reworded.Replace("]}]}", "]},{\"key\":\"extra\",\"title\":\"Extra\",\"fields\":[{\"key\":\"x\",\"type\":\"text\",\"label\":\"X\"}]}]}") },
            "setting" => command with { DraftSchemaJson = Reworded.Replace("{\"version\":1,", "{\"version\":1,\"rated_level_field\":\"level\",") },
            "workflow" => command with { DraftWorkflowJson = command.DraftWorkflowJson.Replace("\"Done\"", "\"Finished\"") },
            "credit" => command with { DraftCreditRulesJson = """{"counts_for":[{"curriculum_item_match":{"epa_id":{"from_field":"level"}}}]}""" },
            "name" => command with { Name = "MSF (renamed)" },
            "active" => command with { IsActive = false },
            "instrument" => command with { WbaToolKey = null },
            "scope" => command with { Scope = ActivityScope.Institution, ScopeId = InstitutionId },
            _ => throw new ArgumentOutOfRangeException(nameof(change))
        };

        await using var db = CreateDb(databaseName);
        var save = () => new SaveActivityTypeDraftCommandHandler(db, FakeUserDirectory.Empty).Handle(command, CancellationToken.None);
        var refused = await save.Should().ThrowAsync<ActivityTypeDraftRefusedException>();
        refused.Which.Places.Should().Contain(place => place.Tab == tab, change);

        db.ChangeTracker.Entries().Where(entry => entry.State != EntityState.Unchanged)
            .Should().BeEmpty("a refusal stages nothing for the audit pipeline's save to commit");
        var stored = await db.ActivityTypes.AsNoTracking().SingleAsync(type => type.Id == typeId);
        stored.HasDraft.Should().BeFalse();
        stored.Version.Should().Be(1);
    }

    /// <summary>
    /// T407: an institution's admin, whom msf_cpsa's scope does not admit, may change none of its words: she reads the
    /// active type, so she is told the release's words (N10), and her editor offers nothing.
    /// </summary>
    [Fact]
    public async Task AnOutsider_MayChangeNoneOfItsWords()
    {
        var databaseName = Guid.NewGuid().ToString();
        var typeId = await AddMsfAsync(databaseName, withDraft: false);
        var outsider = TestPrincipals.InstitutionalAdmin(InstitutionId);

        var loaded = await EditorAsync(databaseName, typeId, outsider);
        loaded.CanEditWording.Should().BeFalse();
        loaded.CanWrite.Should().BeFalse();

        await using var db = CreateDb(databaseName);
        var save = () => new SaveActivityTypeDraftCommandHandler(db, FakeUserDirectory.Empty).Handle(
            WordsCommand(loaded, typeId, outsider, Reworded), CancellationToken.None);
        await save.Should().ThrowAsync<UnauthorizedAccessException>().WithMessage(
            "Nothing was saved. Multi-Source Feedback (Paediatrics) is written by the MSF release, so it cannot be changed here.");
    }

    /// <summary>
    /// T407: Publish holds the STAGED draft to the version published now, so a draft that goes beyond words (one a builder
    /// save left before T334, or one saved before a release republished the type) is refused, and the type is unchanged.
    /// </summary>
    [Fact]
    public async Task APublish_HoldsTheStagedDraft_ToTheVersionPublishedNow()
    {
        var databaseName = Guid.NewGuid().ToString();
        var typeId = await AddMsfAsync(databaseName, withDraft: false);
        await using (var db = CreateDb(databaseName))
        {
            var type = await db.ActivityTypes.SingleAsync(entity => entity.Id == typeId);
            type.SaveDraft(Reworded.Replace("\"note\"", "\"remarks\""), type.WorkflowJson!, type.CreditRulesJson!, "[]", "admin-user");
            await db.SaveChangesAsync();
        }

        await using (var db = CreateDb(databaseName))
        {
            var publish = () => PublishHandler(db).Handle(
                new Wombat.Application.Features.Activities.Commands.PublishActivityTypeDraft.PublishActivityTypeDraftCommand(typeId, "admin-user", TestPrincipals.Administrator()),
                CancellationToken.None);
            (await publish.Should().ThrowAsync<ActivityTypeDraftRefusedException>()).Which.Places
                .Should().ContainSingle().Which.Sentence.Should().Be(SystemManagedWording.FormShapeChanged);
        }

        await using var verify = CreateDb(databaseName);
        var stored = await verify.ActivityTypes.SingleAsync(type => type.Id == typeId);
        stored.Version.Should().Be(1, "the publish was refused");
        stored.HasDraft.Should().BeTrue("the draft is left for its author to discard");
    }

    /// <summary>The msf-like schema the T407 tests reword: a section, a choice field with options and help, a note.</summary>
    private const string MsfSchema = """
        {"version":1,"sections":[{"key":"evidence","title":"Evidence","fields":[{"key":"level","type":"choice","label":"Level","required":true,"options":["1",{"value":"2","label":"Two"}]},{"key":"note","type":"longtext","label":"Note","help_text":"Anything else."}]}]}
        """;

    /// <summary><see cref="MsfSchema" /> with every kind of word changed, and nothing else.</summary>
    private const string Reworded = """
        {"version":1,"sections":[{"key":"evidence","title":"The encounter","fields":[{"key":"level","type":"choice","label":"How it went","help_text":"Pick one.","required":true,"options":[{"value":"1","label":"Poorly"},{"value":"2","label":"Well"}]},{"key":"note","type":"longtext","label":"Comments"}]}]}
        """;

    private static Wombat.Application.Features.Activities.Commands.PublishActivityTypeDraft.PublishActivityTypeDraftCommandHandler PublishHandler(ApplicationDbContext db)
        => new(db, FakeUserDirectory.Empty, new Wombat.Infrastructure.Activities.EntrustmentScaleLock(db));

    /// <summary>The command the builder sends on msf_cpsa: everything as loaded, the schema as given.</summary>
    private static SaveActivityTypeDraftCommand WordsCommand(
        ActivityTypeEditorDto loaded,
        int typeId,
        ClaimsPrincipal principal,
        string schemaJson,
        string? displayFieldsJson = null)
        => new(
            typeId,
            loaded.Key,
            loaded.Name,
            loaded.Description,
            loaded.Scope,
            loaded.ScopeId,
            loaded.IsActive,
            loaded.WbaToolKey,
            schemaJson,
            loaded.DraftWorkflowJson,
            loaded.DraftCreditRulesJson,
            displayFieldsJson ?? loaded.DraftDisplayFieldsJson,
            "admin-user",
            principal);

    /// <summary>
    /// T398, the operator's F1 (2026-11-10): a draft a system-managed type holds from a builder save before T334 may be
    /// discarded by whoever the scope admits, an Administrator or the College that owns its discipline, since the seed
    /// refresher skips a type with a draft in flight and nothing else could clear it. The discard drops staged work only:
    /// the published version and the flag are unchanged. An institution's admin, whom the scope does not admit, is refused,
    /// and the editor offers the discard to exactly those it would accept.
    /// </summary>
    [Theory]
    [InlineData("administrator")]
    [InlineData("college-admin")]
    public async Task ADraftASystemManagedTypeHolds_MayBeDiscarded_ByWhoeverItsScopeAdmits(string caller)
    {
        var databaseName = Guid.NewGuid().ToString();
        var typeId = await AddMsfWithADraftAsync(databaseName);
        var principal = caller == "administrator" ? TestPrincipals.Administrator() : TestPrincipals.CollegeAdmin(CollegeId);
        var outsider = TestPrincipals.InstitutionalAdmin(InstitutionId);

        (await EditorAsync(databaseName, typeId, principal)).CanDiscardDraft.Should().BeTrue();
        (await EditorAsync(databaseName, typeId, outsider)).CanDiscardDraft.Should().BeFalse();

        await using (var db = CreateDb(databaseName))
        {
            var refused = () => new Wombat.Application.Features.Activities.Commands.DiscardActivityTypeDraft.DiscardActivityTypeDraftCommandHandler(db, FakeUserDirectory.Empty)
                .Handle(
                    new Wombat.Application.Features.Activities.Commands.DiscardActivityTypeDraft.DiscardActivityTypeDraftCommand(typeId, outsider),
                    CancellationToken.None);
            // T407: refused as her save and publish are, in the release's words (N10), since she reads the active type;
            // before T407 a discard alone was judged by the scope first and refused in the scope's words.
            await refused.Should().ThrowAsync<UnauthorizedAccessException>()
                .WithMessage("Nothing was saved. Multi-Source Feedback (Paediatrics) is written by the MSF release, so it cannot be changed here.");
        }

        await using (var db = CreateDb(databaseName))
        {
            var editor = await new Wombat.Application.Features.Activities.Commands.DiscardActivityTypeDraft.DiscardActivityTypeDraftCommandHandler(db, FakeUserDirectory.Empty)
                .Handle(
                    new Wombat.Application.Features.Activities.Commands.DiscardActivityTypeDraft.DiscardActivityTypeDraftCommand(typeId, principal),
                    CancellationToken.None);
            editor.HasDraft.Should().BeFalse();
            editor.CanDiscardDraft.Should().BeFalse("there is nothing left to discard");
            editor.CanWrite.Should().BeFalse("the discard opens nothing else");
        }

        await using var verify = CreateDb(databaseName);
        var stored = await verify.ActivityTypes.SingleAsync(type => type.Id == typeId);
        stored.HasDraft.Should().BeFalse("the draft was discarded");
        stored.Version.Should().Be(1, "what is published is unchanged");
        stored.SystemManaged.Should().BeTrue();
    }

    /// <summary>msf_cpsa, published by the release, with a draft staged on it as a builder save before T334 left one.</summary>
    private static Task<int> AddMsfWithADraftAsync(string databaseName) => AddMsfAsync(databaseName, withDraft: true);

    /// <summary>msf_cpsa, published by the release (the msf-like schema, the instrument "msf"), with or without a draft.</summary>
    private static async Task<int> AddMsfAsync(string databaseName, bool withDraft)
    {
        await using var db = CreateDb(databaseName);
        db.Colleges.Add(new College { Id = CollegeId, Name = "College of Paediatricians", ShortCode = "CPSA" });
        db.Specialities.Add(new Speciality { Id = SpecialityId, CollegeId = CollegeId, Name = "Paediatrics" });
        db.Set<Wombat.Domain.Epas.WbaTool>().Add(new Wombat.Domain.Epas.WbaTool { Key = "msf", Name = "Multi-source feedback" });
        var type = AddType(db, 0, "msf_cpsa", systemManaged: true, ActivityScope.Speciality, SpecialityId, MsfSchema, wbaToolKey: "msf");
        type.Name = "Multi-Source Feedback (Paediatrics)";
        if (withDraft)
        {
            type.SaveDraft(type.SchemaJson!, type.WorkflowJson!, type.CreditRulesJson!, "[]", "admin-user");
        }

        await db.SaveChangesAsync();
        return type.Id;
    }

    private static async Task<ActivityTypeEditorDto> EditorAsync(string databaseName, int? activityTypeId, ClaimsPrincipal? principal = null)
    {
        await using var db = CreateDb(databaseName);
        return (await new GetActivityTypeEditorQueryHandler(db, FakeUserDirectory.Empty).Handle(
            new GetActivityTypeEditorQuery(activityTypeId, principal ?? TestPrincipals.Administrator()),
            CancellationToken.None))!;
    }

    private static SaveActivityTypeDraftCommand SaveCommand(
        ActivityTypeEditorDto payloads,
        int? activityTypeId,
        string key,
        string name,
        ClaimsPrincipal? principal = null,
        ActivityScope scope = ActivityScope.Institution,
        int? scopeId = InstitutionId)
        => new(
            activityTypeId,
            key,
            name,
            payloads.Description,
            scope,
            scopeId,
            true,
            WbaToolKey: null,
            payloads.DraftSchemaJson,
            payloads.DraftWorkflowJson,
            payloads.DraftCreditRulesJson,
            payloads.DraftDisplayFieldsJson,
            "admin-user",
            principal ?? TestPrincipals.Administrator());

    private static ActivityType AddType(
        ApplicationDbContext db,
        int id,
        string key,
        bool systemManaged,
        ActivityScope scope = ActivityScope.Institution,
        int? scopeId = InstitutionId,
        string? schema = null,
        string? wbaToolKey = null)
    {
        var schemaJson = schema ?? """
            {"version":1,"sections":[{"key":"d","title":"D","fields":[{"key":"note","type":"longtext","label":"Note"}]}]}
            """;
        const string workflowJson = """
            {"version":1,"initial_state":"draft","states":[{"key":"draft","label":"Draft"},{"key":"done","label":"Done","terminal":true}],"transitions":[{"key":"submit","from":"draft","to":"done","actor":"subject","validation":"all"}]}
            """;
        const string creditRulesJson = """{"counts_for":[]}""";

        var type = new ActivityType
        {
            Id = id,
            Key = key,
            Name = key,
            IsActive = true,
            OwnerUserId = "seed-system",
            CreatedOn = DateTime.UtcNow,
            Scope = scope,
            ScopeId = scopeId,
            SystemManaged = systemManaged,
            WbaToolKey = wbaToolKey
        };

        type.SaveDraft(schemaJson, workflowJson, creditRulesJson, "[]", "seed-system");
        type.PublishDraft("seed-system");

        db.ActivityTypes.Add(type);
        return type;
    }

    private static ApplicationDbContext CreateDb(string? databaseName = null)
        => new(new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName ?? Guid.NewGuid().ToString())
            .Options);
}
