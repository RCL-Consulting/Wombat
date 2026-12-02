using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Wombat.Application.Features.Activities.Queries.GetActivityTypeEditor;
using Wombat.Application.Tests.TestHelpers;
using Wombat.Domain.Activities;
using Wombat.Domain.Activities.Credit;
using Wombat.Domain.Curricula;
using Wombat.Domain.Epas;
using Wombat.Domain.Institutions;
using Wombat.Infrastructure.Persistence;
using Wombat.Tests.Shared;

namespace Wombat.Application.Tests.Features.Activities;

/// <summary>
/// Flow 21 (T420, lane B): one credit rule in words, read alike by a reader's read and the writer's cards
/// (<see cref="CreditRuleSentences" />), and the editor query's names of the curriculum items a rule names by id (R2-E07).
/// </summary>
public sealed class CreditRuleWordsTests : IAsyncLifetime
{
    private ApplicationDbContext _db = null!;

    private static readonly Func<string, string?> Labels = key => key switch
    {
        "epa_id" => "EPA",
        "overall_level" => "Supervision required for this encounter",
        "item" => "Item",
        _ => null
    };

    [Theory]
    [InlineData("epa_id", null, null, "overall_level", null,
        "Counts 1 towards the curriculum item for the EPA in EPA, at the level Supervision required for this encounter records.")]
    [InlineData("epa_id", null, null, null, "3", "Counts 1 towards the curriculum item for the EPA in EPA, at the fixed level 3.")]
    [InlineData(null, null, "item", null, null, "Counts 1 towards the curriculum item in Item.")]
    [InlineData(null, 7, null, null, null, "Counts 1 towards curriculum item 7.")]
    [InlineData(null, null, null, null, null, "Counts 1 towards no curriculum item.")]
    [InlineData("gone", null, null, "missing", null, "Counts 1 towards the curriculum item for the EPA in 'gone', at the level 'missing' records.")]
    public void ARule_IsOneSentence(string? epaField, int? itemId, string? itemField, string? levelField, string? levelFixed, string expected)
        => CreditRuleSentences.For(new CreditDirective(new CurriculumItemMatchRule(epaField, itemId, itemField), 1, levelField, levelFixed), Labels)
            .Should().Be(expected);

    [Fact]
    public void ALiteralItem_ReadsByItsName_WhereOneIsGiven()
        => CreditRuleSentences.For(
                new CreditDirective(new CurriculumItemMatchRule(null, 7, null), 2, null, null),
                Labels,
                new Dictionary<int, string> { [7] = "PAED-001 Emergencies, in CPSA Paediatrics" })
            .Should().Be("Counts 2 towards PAED-001 Emergencies, in CPSA Paediatrics.");

    [Fact]
    public void ACountsAsTyped_ReadsAsTyped_UntilItIsRefused()
        => CreditRuleSentences.For("1.5", new CurriculumItemMatchRule("epa_id", null, null), null, null, Labels)
            .Should().Be("Counts 1.5 towards the curriculum item for the EPA in EPA.");

    [Fact]
    public void WhatTheSentenceDoesNotWord_IsNamedByItsProperty_S6()
    {
        CreditRuleSentences.Unworded(new CreditDirective(new CurriculumItemMatchRule("epa_id", null, null), 1, "overall_level", "3"))
            .Should().Equal("minimum_level_fixed");
        CreditRuleSentences.Unworded(new CreditDirective(new CurriculumItemMatchRule("epa_id", 7, "item"), 1, null, null))
            .Should().Equal("curriculum_item_field", "epa_field");
        CreditRuleSentences.Unworded(new CreditDirective(new CurriculumItemMatchRule("epa_id", null, null), 1, "overall_level", null))
            .Should().BeEmpty();
    }

    [Fact]
    public async Task TheEditorRead_NamesTheNationalItemsItsRulesNameById_NeverAnInstitutionsOwn_T211()
    {
        var editor = await new GetActivityTypeEditorQueryHandler(_db, new FakeUserDirectory()).Handle(
            new GetActivityTypeEditorQuery(100, TestPrincipals.Administrator()), CancellationToken.None);

        editor!.CurriculumItemNames.Should().BeEquivalentTo(new Dictionary<int, string> { [5] = "EPA-001 Demo EPA, in IM Core" });
        // The reader's sentence names the item as the writer's card does (lane B's deviation 4).
        editor.CreditRead!.Sentences.Should().Equal(
            "Counts 1 towards EPA-001 Demo EPA, in IM Core.", "Counts 1 towards curriculum item 6.", "Counts 1 towards curriculum item 999.");
    }

    public async Task InitializeAsync()
    {
        _db = new ApplicationDbContext(new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);
        _db.Colleges.Add(new College { Id = 11, Name = "Demo College", ShortCode = "DEMO-C" });
        _db.Specialities.Add(new Speciality { Id = 21, CollegeId = 11, Name = "Internal Medicine" });
        _db.SubSpecialities.Add(new SubSpeciality { Id = 31, SpecialityId = 21, Name = "General Medicine" });
        _db.Epas.Add(new Epa { Id = 4, SubSpecialityId = 31, Code = "EPA-001", Title = "Demo EPA" });
        _db.Curricula.Add(new Curriculum { Id = 41, SubSpecialityId = 31, Name = "IM Core", Version = "1" });
        _db.Institutions.Add(new Institution { Id = 2, Name = "Baragwanath", ShortCode = "CHBAH", IsActive = true, CreatedOn = DateTime.UtcNow });
        _db.Epas.Add(new Epa { Id = 6, SubSpecialityId = 31, OwningInstitutionId = 2, Code = "BARA-001", Title = "Another's own" });
        _db.CurriculumItems.AddRange(
            new CurriculumItem { Id = 5, CurriculumId = 41, EpaId = 4 },
            new CurriculumItem { Id = 6, CurriculumId = 41, EpaId = 6, OwningInstitutionId = 2 });
        _db.ActivityTypes.Add(new ActivityType
        {
            Id = 100,
            Key = "literal_probe",
            Name = "Literal probe",
            Scope = ActivityScope.Global,
            OwnerUserId = "admin",
            CreatedOn = DateTime.UtcNow,
            Version = 1,
            SchemaJson = """{ "version": 1, "sections": [ { "key": "s", "title": "S", "fields": [ { "key": "title", "type": "text", "label": "Title" } ] } ] }""",
            WorkflowJson = """{ "version": 1, "initial_state": "draft", "states": [ { "key": "draft", "label": "Draft" }, { "key": "done", "label": "Done", "terminal": true } ], "transitions": [ { "key": "submit", "from": "draft", "to": "done", "actor": "subject", "validation": "all" } ] }""",
            CreditRulesJson = """{ "counts_for": [ { "curriculum_item_match": { "curriculum_item_id": 5 }, "amount": 1 }, { "curriculum_item_match": { "curriculum_item_id": 6 }, "amount": 1 }, { "curriculum_item_match": { "curriculum_item_id": 999 }, "amount": 1 } ] }"""
        });
        await _db.SaveChangesAsync();
    }

    public Task DisposeAsync()
    {
        _db.Dispose();
        return Task.CompletedTask;
    }
}
