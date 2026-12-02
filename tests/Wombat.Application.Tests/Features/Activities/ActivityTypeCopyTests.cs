using Wombat.Tests.Shared;
using System.Security.Claims;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Wombat.Application.Common;
using Wombat.Application.Features.Activities.Commands.SaveActivityTypeDraft;
using Wombat.Application.Features.Activities.Dtos;
using Wombat.Application.Features.Activities.Queries.GetActivityTypeEditor;
using Wombat.Application.Tests.TestHelpers;
using Wombat.Domain.Activities;
using Wombat.Domain.Epas;
using Wombat.Domain.Identity;
using Wombat.Domain.Institutions;
using Wombat.Infrastructure.Persistence;

namespace Wombat.Application.Tests.Features.Activities;

/// <summary>
/// New from an existing type (flow 21, T420, lane D; Q9, Q18, T17, S12) and the name rule (T18, S13): <c>?from=‹id›</c>
/// copies exactly what the chooser offers (a published, not system-managed type the caller's list shows), and only its
/// published version; a save refuses a name another type the caller can read already holds.
/// </summary>
public sealed class ActivityTypeCopyTests : IAsyncLifetime
{
    private const int InstitutionA = 1;
    private const int InstitutionB = 2;
    private const int Cpsa = 10;
    private const int Paediatrics = 20;

    private ApplicationDbContext _db = null!;
    private ActivityType _teachingLog = null!;
    private ActivityType _miniCex = null!;
    private ActivityType _msf = null!;
    private ActivityType _unpublished = null!;
    private ActivityType _otherInstitutions = null!;
    private ActivityType _otherInstitutionsDraft = null!;

    public async Task InitializeAsync()
    {
        _db = new ApplicationDbContext(new DbContextOptionsBuilder<ApplicationDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);
        _db.Institutions.AddRange(
            new Institution { Id = InstitutionA, Name = "Kgosi Kgari Teaching Hospital", ShortCode = "KGK", IsActive = true, CreatedOn = DateTime.UtcNow },
            new Institution { Id = InstitutionB, Name = "Baragwanath", ShortCode = "CHBAH", IsActive = true, CreatedOn = DateTime.UtcNow });
        _db.Colleges.Add(new College { Id = Cpsa, Name = "College of Paediatricians of South Africa", ShortCode = "CPSA" });
        _db.Specialities.Add(new Speciality { Id = Paediatrics, CollegeId = Cpsa, Name = "Paediatrics" });
        _db.WbaTools.Add(new WbaTool { Key = "mini_cex", Name = "Mini-CEX" });

        _teachingLog = Type("kgk_teaching_log", "KGK Teaching Session Log", ActivityScope.Institution, InstitutionA);
        _teachingLog.Description = "A registrar's log.";
        // A draft in flight that differs from the published version: the copy never reads it (T17, S12 b).
        _teachingLog.StagingSchemaJson = SchemaWith("draft_only");
        _teachingLog.StagingWorkflowJson = WorkflowJson;
        _teachingLog.StagingCreditRulesJson = CreditRulesJson;
        _teachingLog.StagingWbaToolKey = "mini_cex";

        _miniCex = Type("mini_cex_cpsa", "Mini-CEX (Paediatrics)", ActivityScope.Speciality, Paediatrics);
        _miniCex.WbaToolKey = "mini_cex";
        _msf = Type("msf_cpsa", "Multi-Source Feedback (Paediatrics)", ActivityScope.Speciality, Paediatrics);
        _msf.SystemManaged = true;
        _unpublished = Type("kgk_qi_project", "KGK QI Project", ActivityScope.Institution, InstitutionA);
        _unpublished.Version = 0;
        _unpublished.SchemaJson = null;
        _unpublished.WorkflowJson = null;
        _unpublished.CreditRulesJson = null;
        _unpublished.StagingSchemaJson = SchemaWith("plan");
        _unpublished.StagingWorkflowJson = WorkflowJson;
        _unpublished.StagingCreditRulesJson = CreditRulesJson;
        _otherInstitutions = Type("chbah_log", "Baragwanath Log", ActivityScope.Institution, InstitutionB);
        _otherInstitutionsDraft = Type("chbah_draft", "Baragwanath Draft", ActivityScope.Institution, InstitutionB);
        _otherInstitutionsDraft.Version = 0;

        _db.ActivityTypes.AddRange(_teachingLog, _miniCex, _msf, _unpublished, _otherInstitutions, _otherInstitutionsDraft);
        await _db.SaveChangesAsync();
    }

    public Task DisposeAsync()
    {
        _db.Dispose();
        return Task.CompletedTask;
    }

    private static ClaimsPrincipal Mbatha => TestPrincipals.InstitutionalAdmin(InstitutionA);

    [Fact]
    public async Task ACopy_CarriesThePublishedVersionOnly_AndStartsAsANewType()
    {
        var copy = await CopyAsync(_teachingLog.Id, Mbatha);

        copy.Should().NotBeNull();
        copy!.Id.Should().Be(0);
        copy.Key.Should().BeEmpty("a copy's key is blank (build note 15)");
        copy.Name.Should().Be("KGK Teaching Session Log (copy)");
        copy.Description.Should().BeNull("T17: the description is not copied");
        copy.IsActive.Should().BeTrue();
        copy.WbaToolKey.Should().BeNull("T17: the instrument is not copied; the page asks it");
        copy.PublishedVersion.Should().Be(0);
        copy.HasDraft.Should().BeFalse();
        copy.CanWrite.Should().BeTrue();
        copy.Scope.Should().Be(ActivityScope.Institution);
        copy.ScopeId.Should().Be(InstitutionA);
        copy.DraftSchemaJson.Should().Contain("\"published_field\"").And.NotContain("draft_only", "S12 b: only the published JSON");
        copy.CopiedFrom.Should().BeEquivalentTo(new ActivityTypeCopySourceDto(
            _teachingLog.Id, "KGK Teaching Session Log", "Kgosi Kgari Teaching Hospital", null) { Version = 1 });
        copy.WorkflowRead.Should().NotBeNull();
        copy.CreditRead.Should().NotBeNull();
    }

    [Fact]
    public async Task ACopyOfAnInstrument_NamesItsInstrument_AndCarriesNone()
    {
        var copy = await CopyAsync(_miniCex.Id, Mbatha);

        copy!.WbaToolKey.Should().BeNull();
        copy.CopiedFrom!.WbaToolName.Should().Be("Mini-CEX");
        copy.CopiedFrom.OwnerWords.Should().Be("CPSA");
        copy.Scope.Should().Be(ActivityScope.Institution, "a copy starts in the caller's first writable scope, not the source's");
    }

    [Fact]
    public async Task WhatTheChooserWouldNotOffer_IsUnavailable()
    {
        (await CopyAsync(_msf.Id, Mbatha)).Should().BeNull("a system-managed type is never offered (Q18)");
        (await CopyAsync(_unpublished.Id, Mbatha)).Should().BeNull("an unpublished type has no published version");
        (await CopyAsync(_otherInstitutions.Id, Mbatha)).Should().BeNull("another institution's type is not on her list (Q18 (a))");
        (await CopyAsync(_otherInstitutionsDraft.Id, Mbatha)).Should().BeNull();
        (await CopyAsync(9999, Mbatha)).Should().BeNull();
    }

    [Fact]
    public async Task AnAdministrator_MayCopyWhatTheirListShows()
    {
        var copy = await CopyAsync(_otherInstitutions.Id, TestPrincipals.Administrator());

        copy.Should().NotBeNull();
        copy!.Scope.Should().Be(ActivityScope.Global, "an Administrator's first writable scope");
    }

    [Fact]
    public async Task AnIdWithTheCopy_IsAnOrdinaryRead()
    {
        var editor = await new GetActivityTypeEditorQueryHandler(_db, FakeUserDirectory.Empty)
            .Handle(new GetActivityTypeEditorQuery(_teachingLog.Id, Mbatha, CopyFromId: _miniCex.Id), CancellationToken.None);

        editor!.Id.Should().Be(_teachingLog.Id);
        editor.CopiedFrom.Should().BeNull();
    }

    [Fact]
    public async Task ACopySaved_IsAnOrdinaryNewType()
    {
        var copy = (await CopyAsync(_teachingLog.Id, Mbatha))!;

        var saved = await SaveAsync(null, "kgk_case_presentation_log", "KGK Case Presentation Log", copy.DraftSchemaJson);

        saved.Id.Should().BeGreaterThan(0);
        saved.CopiedFrom.Should().BeNull();
        var stored = await _db.ActivityTypes.AsNoTracking().SingleAsync(type => type.Key == "kgk_case_presentation_log");
        stored.SystemManaged.Should().BeFalse();
        stored.WbaToolKey.Should().BeNull();
        stored.StagingWbaToolKey.Should().BeNull();
        stored.StagingSchemaJson.Should().Contain("published_field");
    }

    [Theory]
    [InlineData("KGK Teaching Session Log")]
    [InlineData("  kgk teaching session log ")]
    public async Task ANameAnotherReadableTypeHolds_IsRefusedAtName(string name)
    {
        var save = () => SaveAsync(null, "kgk_new", name, SchemaWith("x"));

        var refusal = (await save.Should().ThrowAsync<FieldRefusalException>()).Which;
        refusal.Field.Should().Be(nameof(SaveActivityTypeDraftCommand.Name));
        refusal.Message.Should().Be(
            $"Another activity type, kgk_teaching_log (Kgosi Kgari Teaching Hospital), is already named '{name.Trim()}'. Give this one another name.");
        (await _db.ActivityTypes.AnyAsync(type => type.Key == "kgk_new")).Should().BeFalse("refused before anything is staged");
    }

    [Fact]
    public async Task ACollegeTypesName_IsRefusedToo_NamedByItsCollege()
    {
        var save = () => SaveAsync(null, "kgk_mini", "Mini-CEX (Paediatrics)", SchemaWith("x"));

        (await save.Should().ThrowAsync<FieldRefusalException>()).Which.Message
            .Should().Contain("mini_cex_cpsa (CPSA)");
    }

    [Fact]
    public async Task ATypeKeepsItsOwnName()
    {
        var saved = await SaveAsync(_teachingLog.Id, "kgk_teaching_log", "KGK Teaching Session Log", SchemaWith("x"));

        saved.Name.Should().Be("KGK Teaching Session Log");
    }

    [Fact]
    public async Task ANameOnlyATypeTheCallerCannotRead_Holds_IsAccepted()
    {
        // S13's limit: another institution's type is not on her list, so its name does not refuse hers (T423).
        var saved = await SaveAsync(null, "kgk_log", "Baragwanath Log", SchemaWith("x"));

        saved.Name.Should().Be("Baragwanath Log");
    }

    [Fact]
    public async Task ASecondCopyLeftAsCopy_IsRefused()
    {
        var copy = (await CopyAsync(_teachingLog.Id, Mbatha))!;
        await SaveAsync(null, "kgk_first_copy", copy.Name, copy.DraftSchemaJson);

        var second = () => SaveAsync(null, "kgk_second_copy", copy.Name, copy.DraftSchemaJson);

        (await second.Should().ThrowAsync<FieldRefusalException>()).Which.Message
            .Should().Be("Another activity type, kgk_first_copy (Kgosi Kgari Teaching Hospital), is already named 'KGK Teaching Session Log (copy)'. Give this one another name.");
    }

    [Fact]
    public async Task ATypeThatAlreadySharesAName_StaysSaveable_UntilItsNameChanges()
    {
        // The lane D review, item 2: two types may share a name from before T18; each must still save as it is.
        var twin = Type("kgk_twin", "KGK Teaching Session Log", ActivityScope.Institution, InstitutionA);
        _db.ActivityTypes.Add(twin);
        await _db.SaveChangesAsync();

        (await SaveAsync(twin.Id, "kgk_twin", "kgk teaching session log ", SchemaWith("x"))).Name
            .Should().Be("kgk teaching session log", "the same name, but for case and spaces, is no change");

        var rename = () => SaveAsync(twin.Id, "kgk_twin", "Mini-CEX (Paediatrics)", SchemaWith("x"));
        (await rename.Should().ThrowAsync<FieldRefusalException>()).Which.Message.Should().Contain("mini_cex_cpsa (CPSA)");
    }

    [Fact]
    public async Task AccentedNames_AreComparedIgnoringCase()
    {
        // The lane D review, item 3: compared in .NET, ordinal ignoring case, never by the database's lower().
        _db.ActivityTypes.Add(Type("kgk_revue", "Révision clinique", ActivityScope.Institution, InstitutionA));
        await _db.SaveChangesAsync();

        var same = () => SaveAsync(null, "kgk_revue_2", "RÉVISION CLINIQUE", SchemaWith("x"));
        (await same.Should().ThrowAsync<FieldRefusalException>()).Which.Message.Should().Contain("kgk_revue (");

        (await SaveAsync(null, "kgk_revue_3", "Revision clinique", SchemaWith("x"))).Name
            .Should().Be("Revision clinique", "an unaccented name is another name");
    }

    [Fact]
    public async Task ACollegeAdmin_CannotCopyAnotherCollegesUnpublishedType_NorOneOffTheirList()
    {
        _db.Colleges.Add(new College { Id = 11, Name = "College of Physicians", ShortCode = "CP" });
        _db.Specialities.Add(new Speciality { Id = 21, CollegeId = 11, Name = "Internal Medicine" });
        var otherCollegesDraft = Type("cp_draft", "CP draft", ActivityScope.Speciality, 21);
        otherCollegesDraft.Version = 0;
        otherCollegesDraft.SchemaJson = null;
        var otherCollegesInactive = Type("cp_inactive", "CP inactive", ActivityScope.Speciality, 21);
        otherCollegesInactive.IsActive = false;
        _db.ActivityTypes.AddRange(otherCollegesDraft, otherCollegesInactive);
        await _db.SaveChangesAsync();
        var kruger = TestPrincipals.CollegeAdmin(Cpsa);

        (await CopyAsync(otherCollegesDraft.Id, kruger)).Should().BeNull();
        (await CopyAsync(otherCollegesInactive.Id, kruger)).Should().BeNull("an inactive type of another College is not on his list");
        (await CopyAsync(_miniCex.Id, kruger)).Should().NotBeNull("his own College's published type is");
        var otherCollegesPublished = Type("cp_published", "CP published", ActivityScope.Speciality, 21);
        _db.ActivityTypes.Add(otherCollegesPublished);
        await _db.SaveChangesAsync();
        (await CopyAsync(otherCollegesPublished.Id, kruger)).Should().NotBeNull(
            "another College's published type is on his list, as R3-F11's DEMO-C group draws it (Q18: the list's rule)");
    }

    [Fact]
    public async Task AnInstitutionsType_IsUnavailable_ToACallerWithNoInstitution()
    {
        var noInstitution = TestPrincipals.CollegeAdmin(Cpsa);

        (await CopyAsync(_teachingLog.Id, noInstitution)).Should().BeNull("an institution's type is on no list but its own institution's");
    }

    private Task<ActivityTypeEditorDto?> CopyAsync(int fromId, ClaimsPrincipal principal)
        => new GetActivityTypeEditorQueryHandler(_db, FakeUserDirectory.Empty)
            .Handle(new GetActivityTypeEditorQuery(null, principal, CopyFromId: fromId), CancellationToken.None);

    private Task<ActivityTypeEditorDto> SaveAsync(int? id, string key, string name, string schemaJson)
        => new SaveActivityTypeDraftCommandHandler(_db, FakeUserDirectory.Empty).Handle(
            new SaveActivityTypeDraftCommand(
                id, key, name, null, ActivityScope.Institution, InstitutionA, true, null,
                schemaJson, WorkflowJson, CreditRulesJson, "[]", "mbatha", Mbatha),
            CancellationToken.None);

    private static ActivityType Type(string key, string name, ActivityScope scope, int? scopeId) => new()
    {
        Key = key,
        Name = name,
        Scope = scope,
        ScopeId = scopeId,
        IsActive = true,
        Version = 1,
        SchemaJson = SchemaWith("published_field"),
        WorkflowJson = WorkflowJson,
        CreditRulesJson = CreditRulesJson,
        OwnerUserId = "seeder",
        CreatedOn = DateTime.UtcNow
    };

    private static string SchemaWith(string fieldKey) => $$"""
        {
          "version": 1,
          "sections": [
            { "key": "details", "title": "Details", "fields": [ { "key": "{{fieldKey}}", "type": "text", "label": "Title", "required": true } ] }
          ]
        }
        """;

    private const string WorkflowJson = """
        {
          "version": 1,
          "initial_state": "draft",
          "states": [
            { "key": "draft", "label": "Draft" },
            { "key": "submitted", "label": "Submitted", "terminal": true }
          ],
          "transitions": [
            { "key": "submit", "from": "draft", "to": "submitted", "actor": "subject", "validation": "all" }
          ]
        }
        """;

    private const string CreditRulesJson = """{ "counts_for": [] }""";
}
