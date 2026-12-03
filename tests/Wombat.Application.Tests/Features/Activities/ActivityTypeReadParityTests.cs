using System.Security.Claims;
using FluentAssertions;
using FluentAssertions.Execution;
using Microsoft.EntityFrameworkCore;
using Wombat.Application.Common.Security;
using Wombat.Application.Features.Activities.Queries.GetActivityTypeEditor;
using Wombat.Application.Features.Activities.Queries.ListActivityTypesAdmin;
using Wombat.Application.Tests.TestHelpers;
using Wombat.Domain.Activities;
using Wombat.Domain.Identity;
using Wombat.Domain.Institutions;
using Wombat.Infrastructure.Persistence;
using Wombat.Tests.Shared;

namespace Wombat.Application.Tests.Features.Activities;

/// <summary>
/// T422: the builder has one read rule (<c>ActivityTypeListRule</c>). For every caller, the types the editor opens by id
/// are exactly the types the list shows, and a copy (<c>?from=</c>) takes its source exactly from the listed types that are
/// published and not system-managed, as <c>OverseerRuleParityTests</c> holds <c>TraineeScopeResolver</c>'s list to its
/// read. Until T422 the editor read by <c>MayRead</c> alone, so an admin opened another institution's type by its address.
/// </summary>
public sealed class ActivityTypeReadParityTests
{
    private const int InstitutionA = 1;
    private const int InstitutionB = 2;
    private const int Cpsa = 10;
    private const int DemoCollege = 11;
    private const int Paediatrics = 20;
    private const int InternalMedicine = 21;
    private const int GeneralPaediatrics = 30;
    private const int GeneralMedicine = 31;

    private static readonly IReadOnlyDictionary<string, ClaimsPrincipal> Callers = new Dictionary<string, ClaimsPrincipal>
    {
        ["a global Administrator"] = TestPrincipals.Administrator(),
        ["an InstitutionalAdmin at A"] = TestPrincipals.InstitutionalAdmin(InstitutionA),
        ["an InstitutionalAdmin at B"] = TestPrincipals.InstitutionalAdmin(InstitutionB),
        ["a CPSA CollegeAdmin with no institution"] = TestPrincipals.CollegeAdmin(Cpsa),
        ["a CPSA CollegeAdmin whose account is at A"] = WithInstitution(TestPrincipals.CollegeAdmin(Cpsa), InstitutionA),
        ["a Demo College CollegeAdmin"] = TestPrincipals.CollegeAdmin(DemoCollege),
        ["an InstitutionalAdmin at A who is also the CPSA CollegeAdmin"] = WithCollege(TestPrincipals.InstitutionalAdmin(InstitutionA), Cpsa),
        ["a SpecialityAdmin at A"] = TestPrincipals.InRole(WombatRoles.SpecialityAdmin, "speciality-admin", InstitutionA, Paediatrics),
        ["a Coordinator at B"] = TestPrincipals.Coordinator(InstitutionB),
        ["a trainee at A"] = TestPrincipals.Trainee("trainee", InstitutionA),
        ["an InstitutionalAdmin with no institution"] = TestPrincipals.InRole(WombatRoles.InstitutionalAdmin, "no-institution", null)
    };

    public static TheoryData<string> CallerNames()
    {
        var data = new TheoryData<string>();
        foreach (var caller in Callers.Keys)
        {
            data.Add(caller);
        }

        return data;
    }

    [Theory]
    [MemberData(nameof(CallerNames))]
    public async Task TheEditorOpens_ExactlyTheTypesTheListShows(string caller)
    {
        await using var db = await SeededAsync();
        var principal = Callers[caller];

        var listed = (await new ListActivityTypesAdminQueryHandler(db).Handle(new ListActivityTypesAdminQuery(principal), CancellationToken.None))
            .Items.Select(item => item.Id).ToList();

        var opened = new List<int>();
        foreach (var id in await db.ActivityTypes.Select(type => type.Id).ToListAsync())
        {
            if (await Editor(db).Handle(new GetActivityTypeEditorQuery(id, principal), CancellationToken.None) is not null)
            {
                opened.Add(id);
            }
        }

        opened.Should().BeEquivalentTo(listed, caller);
    }

    [Theory]
    [MemberData(nameof(CallerNames))]
    public async Task ACopyTakesItsSource_ExactlyFromTheListedTypesThatArePublished_AndNotSystemManaged(string caller)
    {
        await using var db = await SeededAsync();
        var principal = Callers[caller];

        var offered = (await new ListActivityTypesAdminQueryHandler(db).Handle(new ListActivityTypesAdminQuery(principal), CancellationToken.None))
            .Items.Where(item => item.PublishedVersion > 0 && !item.SystemManaged).Select(item => item.Id).ToList();

        var copied = new List<int>();
        foreach (var id in await db.ActivityTypes.Select(type => type.Id).ToListAsync())
        {
            if (await Editor(db).Handle(new GetActivityTypeEditorQuery(null, principal, CopyFromId: id), CancellationToken.None) is not null)
            {
                copied.Add(id);
            }
        }

        copied.Should().BeEquivalentTo(offered, caller);
    }

    /// <summary>The sets the parity above compares are not trivially equal: each caller kind sees what the rule names.</summary>
    [Fact]
    public async Task Guard_TheListedSetFollowsTheRule()
    {
        await using var db = await SeededAsync();
        var all = await db.ActivityTypes.Select(type => type.Key).ToListAsync();

        using var scope = new AssertionScope();
        (await Listed(db, "a global Administrator")).Should().BeEquivalentTo(all);
        (await Listed(db, "an InstitutionalAdmin at A")).Should().BeEquivalentTo(
            "global_published", "global_draft",
            "a_published", "a_inactive", "a_draft",
            "cpsa_published", "cpsa_sub_published", "demo_published", "msf_cpsa");
        (await Listed(db, "an InstitutionalAdmin at B")).Should().BeEquivalentTo(
            ["global_published", "global_draft", "b_published", "b_draft", "cpsa_published", "cpsa_sub_published", "demo_published", "msf_cpsa"],
            "not A's published type: the gap T422 closes");
        (await Listed(db, "a CPSA CollegeAdmin with no institution")).Should().BeEquivalentTo(
            "global_published", "global_draft",
            "cpsa_published", "cpsa_inactive", "cpsa_draft", "cpsa_sub_published", "cpsa_sub_draft", "demo_published", "msf_cpsa",
            "msf_cpsa_retired");
        (await Listed(db, "a CPSA CollegeAdmin whose account is at A")).Should().BeEquivalentTo(
            await Listed(db, "a CPSA CollegeAdmin with no institution"),
            "an institution claim makes nobody that institution's admin: she opens none of A's types (T422 review)");
        (await Listed(db, "a SpecialityAdmin at A")).Should().NotContain("a_published", "nor does any other role at A");
        (await Listed(db, "an InstitutionalAdmin at A who is also the CPSA CollegeAdmin")).Should().Contain(
            ["a_published", "a_draft", "cpsa_draft"], "each role opens its own");
    }

    private static async Task<List<string>> Listed(ApplicationDbContext db, string caller)
        => (await new ListActivityTypesAdminQueryHandler(db).Handle(new ListActivityTypesAdminQuery(Callers[caller]), CancellationToken.None))
            .Items.Select(item => item.Key).ToList();

    private static GetActivityTypeEditorQueryHandler Editor(ApplicationDbContext db) => new(db, FakeUserDirectory.Empty);

    private static async Task<ApplicationDbContext> SeededAsync()
    {
        var db = new ApplicationDbContext(new DbContextOptionsBuilder<ApplicationDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);
        db.Institutions.AddRange(
            new Institution { Id = InstitutionA, Name = "Kgosi Kgari Teaching Hospital", ShortCode = "KGK", IsActive = true, CreatedOn = DateTime.UtcNow },
            new Institution { Id = InstitutionB, Name = "Baragwanath", ShortCode = "CHBAH", IsActive = true, CreatedOn = DateTime.UtcNow });
        db.Colleges.AddRange(
            new College { Id = Cpsa, Name = "College of Paediatricians of South Africa", ShortCode = "CPSA" },
            new College { Id = DemoCollege, Name = "Demo College", ShortCode = "DEMO-C" });
        db.Specialities.AddRange(
            new Speciality { Id = Paediatrics, CollegeId = Cpsa, Name = "Paediatrics" },
            new Speciality { Id = InternalMedicine, CollegeId = DemoCollege, Name = "Internal Medicine" });
        db.SubSpecialities.AddRange(
            new SubSpeciality { Id = GeneralPaediatrics, SpecialityId = Paediatrics, Name = "General Paediatrics" },
            new SubSpeciality { Id = GeneralMedicine, SpecialityId = InternalMedicine, Name = "General Medicine" });

        db.ActivityTypes.AddRange(
            Type("global_published", ActivityScope.Global, null),
            Type("global_draft", ActivityScope.Global, null, published: false),
            Type("a_published", ActivityScope.Institution, InstitutionA),
            Type("a_inactive", ActivityScope.Institution, InstitutionA, active: false),
            Type("a_draft", ActivityScope.Institution, InstitutionA, published: false),
            Type("b_published", ActivityScope.Institution, InstitutionB),
            Type("b_draft", ActivityScope.Institution, InstitutionB, published: false),
            Type("cpsa_published", ActivityScope.Speciality, Paediatrics),
            Type("cpsa_inactive", ActivityScope.Speciality, Paediatrics, active: false),
            Type("cpsa_draft", ActivityScope.Speciality, Paediatrics, published: false),
            Type("cpsa_sub_published", ActivityScope.SubSpeciality, GeneralPaediatrics),
            Type("cpsa_sub_draft", ActivityScope.SubSpeciality, GeneralPaediatrics, published: false),
            Type("demo_published", ActivityScope.Speciality, InternalMedicine),
            Type("demo_draft", ActivityScope.SubSpeciality, GeneralMedicine, published: false),
            Type("msf_cpsa", ActivityScope.Speciality, Paediatrics, systemManaged: true),
            Type("msf_cpsa_retired", ActivityScope.Speciality, Paediatrics, active: false, systemManaged: true));
        await db.SaveChangesAsync();
        return db;
    }

    private static ActivityType Type(string key, ActivityScope scope, int? scopeId, bool published = true, bool active = true, bool systemManaged = false)
        => new()
        {
            Key = key,
            Name = key,
            Scope = scope,
            ScopeId = scopeId,
            IsActive = active,
            SystemManaged = systemManaged,
            Version = published ? 1 : 0,
            SchemaJson = published ? SchemaJson : null,
            WorkflowJson = published ? WorkflowJson : null,
            CreditRulesJson = published ? CreditRulesJson : null,
            StagingSchemaJson = published ? null : SchemaJson,
            StagingWorkflowJson = published ? null : WorkflowJson,
            StagingCreditRulesJson = published ? null : CreditRulesJson,
            OwnerUserId = "seeder",
            CreatedOn = DateTime.UtcNow
        };

    private static ClaimsPrincipal WithInstitution(ClaimsPrincipal principal, int institutionId)
        => new(new ClaimsIdentity(principal.Claims.Append(new Claim(WombatClaimTypes.InstitutionId, institutionId.ToString())), "test"));

    private static ClaimsPrincipal WithCollege(ClaimsPrincipal principal, int collegeId)
        => new(new ClaimsIdentity(
            principal.Claims
                .Append(new Claim(ClaimTypes.Role, WombatRoles.CollegeAdmin))
                .Append(new Claim(WombatClaimTypes.CollegeId, collegeId.ToString())),
            "test"));

    private const string SchemaJson = """
        {
          "version": 1,
          "sections": [
            { "key": "details", "title": "Details", "fields": [ { "key": "title", "type": "text", "label": "Title", "required": true } ] }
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
