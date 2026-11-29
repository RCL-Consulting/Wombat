using System.Globalization;
using System.Security.Claims;
using FluentAssertions;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Wombat.Application.Audit;
using Wombat.Application.Common.Interfaces;
using Wombat.Application.Common.Security;
using Wombat.Application.Features.Trainees;
using Wombat.Application.Features.Users;
using Wombat.Application.Features.Users.Commands.AddRoleToUser;
using Wombat.Application.Features.Users.Commands.RemoveRoleFromUser;
using Wombat.Domain.Curricula;
using Wombat.Domain.Identity;
using Wombat.Domain.Institutions;
using Wombat.Infrastructure.Audit;
using Wombat.Infrastructure.Identity;
using Wombat.Infrastructure.Persistence;
using Wombat.Tests.Shared;

namespace Wombat.Integration.Tests.Identity;

/// <summary>
/// T303 on a real PostgreSQL server, through the real user store (<see cref="UserAdministrationService" />) and the real
/// audit pipeline: neither an Administrator nor an InstitutionalAdmin adds Trainee to a pending registrar or a graduate,
/// or removes it from a trainee whose programme is running. Each refusal leaves its failure row and changes no role.
/// </summary>
/// <remarks>
/// <para>
/// The audit trap, as the store has it: <c>UserManager</c> saves each change at once, on the request's context, the one
/// the pipeline's catch writes the failure row through. A refusal that came after the store's write would leave the role
/// changed under a row that says the command failed. The refusal comes before the user is looked up, and the fresh read
/// after the pipeline's saves proves it.
/// </para>
/// <para>
/// Isolated as <c>UserAdministrationSelfAndTraineePostgresTests</c> is: a migrated schema of its own, dropped in a finally
/// and again on dispose.
/// </para>
/// </remarks>
public sealed class TraineeRoleSystemManagedPostgresTests : IAsyncLifetime
{
    private const string PendingRegistrar = "molefe";
    private const string Graduate = "graduate";
    private const string RunningTrainee = "trainee";
    private const string InstitutionalAdmin = "inst-admin-a";
    private const string GlobalAdmin = "global-admin";

    private readonly TestSchemas _schemas = new();

    public Task InitializeAsync() => Task.CompletedTask;

    public Task DisposeAsync() => _schemas.DropAllAsync();

    [Fact]
    public async Task OnPostgres_NeitherAdministratorAddsOrRemovesTrainee_EachRefusalLeavesItsFailureRow_AndNoRoleChanges()
    {
        var schema = await _schemas.CreateAsync();

        try
        {
            await using var root = await MigratedServicesAsync(schema);

            int institutionId;
            await using (var arrange = root.CreateAsyncScope())
            {
                var db = arrange.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                var institution = new Institution { Name = "A", ShortCode = "A", IsActive = true, CreatedOn = DateTime.UtcNow };
                db.Institutions.Add(institution);
                await db.SaveChangesAsync();
                institutionId = institution.Id;

                NomineeSeed.AddUser(db, PendingRegistrar, institutionId, WombatRoles.PendingTrainee);
                NomineeSeed.AddUser(db, Graduate, institutionId);
                NomineeSeed.AddUser(db, RunningTrainee, institutionId, WombatRoles.Trainee);
                NomineeSeed.AddUser(db, InstitutionalAdmin, institutionId, WombatRoles.InstitutionalAdmin);
                NomineeSeed.AddUser(db, GlobalAdmin, institutionId: null, WombatRoles.Administrator);

                // A committee member, so the role the control adds exists, as it does on a seeded database. Since T376 (M2)
                // the control adds one that needs no speciality: an Assessor needs a sub-speciality this fixture adopts none of.
                NomineeSeed.AddUser(db, "member-a", institutionId, WombatRoles.CommitteeMember);
                await db.SaveChangesAsync();
            }

            var callers = new[]
            {
                Caller(GlobalAdmin, institutionId: null, WombatRoles.Administrator),
                Caller(InstitutionalAdmin, institutionId, WombatRoles.InstitutionalAdmin)
            };

            foreach (var caller in callers)
            {
                (await AddRoleAsync(root, new AddRoleToUserCommand(PendingRegistrar, WombatRoles.Trainee, null, null, caller)))
                    .Should().Be(UserAdministrationRules.TraineeRoleByAdmissionOnly);
                (await AddRoleAsync(root, new AddRoleToUserCommand(Graduate, WombatRoles.Trainee, null, null, caller)))
                    .Should().Be(UserAdministrationRules.TraineeRoleByAdmissionOnly);
                (await RemoveRoleAsync(root, new RemoveRoleFromUserCommand(RunningTrainee, WombatRoles.Trainee, caller)))
                    .Should().Be(UserAdministrationRules.TraineeRoleByAdmissionOnly);
            }

            await using (var read = root.CreateAsyncScope())
            {
                var db = read.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                (await RolesOf(db, PendingRegistrar)).Should().BeEquivalentTo([WombatRoles.PendingTrainee]);
                (await RolesOf(db, Graduate)).Should().BeEmpty();
                (await RolesOf(db, RunningTrainee)).Should().BeEquivalentTo([WombatRoles.Trainee]);

                var rows = await db.AuditEntries.AsNoTracking().OrderBy(entry => entry.OccurredAt).ToListAsync();
                rows.Should().HaveCount(6).And.OnlyContain(entry => !entry.Success, "each refusal leaves its failure row");
                rows.Should().OnlyContain(entry => entry.ErrorMessage == UserAdministrationRules.TraineeRoleByAdmissionOnly);
            }

            // The control: the same InstitutionalAdmin adds a role the surface manages to the same pending registrar,
            // through the same real store and pipeline.
            (await AddRoleAsync(root, new AddRoleToUserCommand(PendingRegistrar, WombatRoles.CommitteeMember, null, null, callers[1]))).Should().BeNull();

            await using (var read = root.CreateAsyncScope())
            {
                var db = read.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                (await RolesOf(db, PendingRegistrar)).Should().BeEquivalentTo([WombatRoles.PendingTrainee, WombatRoles.CommitteeMember]);
                (await db.AuditEntries.AsNoTracking().CountAsync(entry => entry.Success)).Should().Be(1);
            }
        }
        finally
        {
            await _schemas.DropAllAsync();
        }
    }

    /// <summary>
    /// T303 review: admission refuses a registrar who already holds Trainee beside PendingTrainee (the state an SSO group
    /// mapping to Trainee still makes) before anything is written. Until then it saved the profile and the scope, took
    /// PendingTrainee away, and then failed on "User already in role 'Trainee'": the admission committed under a failure
    /// row. The control admits a plain pending registrar at the same institution into the same curriculum.
    /// </summary>
    [Fact]
    public async Task OnPostgres_AdmissionRefusesARegistrarWhoAlreadyHoldsTrainee_BeforeAnyWrite_AndTheControlIsAdmitted()
    {
        const string MappedRegistrar = "sso-mapped";
        var schema = await _schemas.CreateAsync();

        try
        {
            await using var root = await MigratedServicesAsync(schema);

            int institutionId, curriculumId, adoptionId;
            await using (var arrange = root.CreateAsyncScope())
            {
                var db = arrange.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                var institution = new Institution { Name = "A", ShortCode = "A", IsActive = true, CreatedOn = DateTime.UtcNow };
                var college = new College { Name = "CMSA", ShortCode = "CMSA", IsActive = true };
                var paediatrics = new Speciality { College = college, Name = "Paediatrics", IsActive = true };
                var curriculum = new Curriculum
                {
                    SubSpeciality = new SubSpeciality { Speciality = paediatrics, Name = "General Paediatrics", IsActive = true },
                    Name = "General Paediatrics",
                    Version = "1",
                    EffectiveFrom = new DateOnly(2024, 1, 1)
                };
                db.AddRange(institution, college, paediatrics, curriculum);
                await db.SaveChangesAsync();

                var adoption = new InstitutionCurriculumAdoption
                {
                    InstitutionId = institution.Id,
                    CurriculumId = curriculum.Id,
                    SubSpecialityId = curriculum.SubSpecialityId,
                    AdoptedOn = new DateOnly(2024, 1, 1),
                    IsActive = true
                };
                db.Add(adoption);

                NomineeSeed.AddUser(db, MappedRegistrar, institution.Id, WombatRoles.PendingTrainee, WombatRoles.Trainee);
                NomineeSeed.AddUser(db, PendingRegistrar, institution.Id, WombatRoles.PendingTrainee);
                await db.SaveChangesAsync();

                (institutionId, curriculumId, adoptionId) = (institution.Id, curriculum.Id, adoption.Id);
            }

            var callers = new[]
            {
                Caller(GlobalAdmin, institutionId: null, WombatRoles.Administrator),
                Caller(InstitutionalAdmin, institutionId, WombatRoles.InstitutionalAdmin)
            };

            foreach (var caller in callers)
            {
                (await AdmitAsync(root, new AdmitTraineeCommand(MappedRegistrar, curriculumId, new DateOnly(2026, 1, 15), null, caller)))
                    .Should().Be(AdmitTraineeCommandHandler.AlreadyHoldsTrainee);
            }

            await using (var read = root.CreateAsyncScope())
            {
                var db = read.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                (await RolesOf(db, MappedRegistrar)).Should().BeEquivalentTo([WombatRoles.PendingTrainee, WombatRoles.Trainee]);
                (await db.TraineeProfiles.AsNoTracking().AnyAsync()).Should().BeFalse("no profile is saved before the refusal");
                (await db.UserSpecialityScopes.AsNoTracking().AnyAsync(scope => scope.UserId == MappedRegistrar)).Should().BeFalse();
                (await db.UserSubSpecialityScopes.AsNoTracking().AnyAsync(scope => scope.UserId == MappedRegistrar)).Should().BeFalse();

                var rows = await db.AuditEntries.AsNoTracking().ToListAsync();
                rows.Should().HaveCount(2).And.OnlyContain(entry => !entry.Success, "each refusal leaves its failure row");
                rows.Should().OnlyContain(entry => entry.ErrorMessage == AdmitTraineeCommandHandler.AlreadyHoldsTrainee);
            }

            // The control: the same InstitutionalAdmin admits a plain pending registrar into the same curriculum, through
            // the same real store and pipeline. Its completion is given: an empty one derived from 2026-01-15 passes on
            // 2027-01-15, and is then refused (T373, F4).
            var mail = new List<Wombat.Application.Common.Email.EmailMessage>();
            (await AdmitAsync(root, new AdmitTraineeCommand(PendingRegistrar, curriculumId, new DateOnly(2026, 1, 15), new DateOnly(2029, 1, 14), callers[1]), mail))
                .Should().BeNull();

            // T373 (Q7): one mail, after the commit, to the registrar's address, in the admission's words.
            mail.Should().ContainSingle().Which.Subject.Should().Be("You are admitted: General Paediatrics (1)", "T403, T1");

            await using (var read = root.CreateAsyncScope())
            {
                var db = read.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                (await RolesOf(db, PendingRegistrar)).Should().BeEquivalentTo([WombatRoles.Trainee]);
                var profile = await db.TraineeProfiles.AsNoTracking().SingleAsync();
                profile.UserId.Should().Be(PendingRegistrar);
                profile.AdoptionId.Should().Be(adoptionId);
                (await db.AuditEntries.AsNoTracking().CountAsync(entry => entry.Success)).Should().Be(1);
            }
        }
        finally
        {
            await _schemas.DropAllAsync();
        }
    }

    /// <summary>
    /// T373 fix pass, B2: the profile, the scope and the role swap are one transaction, as F10's accept is. The promotion
    /// fails after PendingTrainee is taken away (here the Trainee role row does not exist yet, so Identity refuses the
    /// add): nothing of the admission stays, the registrar is still pending with no profile and no scope, and no mail is
    /// sent. Once the role exists, the same admission is done. Until the fix the profile and the scope were committed, and
    /// the registrar held no role at all, while a retry was refused as already admitted.
    /// </summary>
    [Fact]
    public async Task OnPostgres_AFaultInTheRoleSwap_LeavesTheRegistrarPending_WithNothingSaved_AndARetryAdmits()
    {
        var schema = await _schemas.CreateAsync();

        try
        {
            await using var root = await MigratedServicesAsync(schema);

            int institutionId, curriculumId;
            await using (var arrange = root.CreateAsyncScope())
            {
                var db = arrange.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                var institution = new Institution { Name = "A", ShortCode = "A", IsActive = true, CreatedOn = DateTime.UtcNow };
                var college = new College { Name = "CMSA", ShortCode = "CMSA", IsActive = true };
                var paediatrics = new Speciality { College = college, Name = "Paediatrics", IsActive = true };
                var curriculum = new Curriculum
                {
                    SubSpeciality = new SubSpeciality { Speciality = paediatrics, Name = "General Paediatrics", IsActive = true },
                    Name = "General Paediatrics",
                    Version = "1",
                    EffectiveFrom = new DateOnly(2024, 1, 1)
                };
                db.AddRange(institution, college, paediatrics, curriculum);
                await db.SaveChangesAsync();

                db.Add(new InstitutionCurriculumAdoption
                {
                    InstitutionId = institution.Id,
                    CurriculumId = curriculum.Id,
                    SubSpecialityId = curriculum.SubSpecialityId,
                    AdoptedOn = new DateOnly(2024, 1, 1),
                    IsActive = true
                });

                // Invited to no sub-speciality, so the admission also writes the scope (F1). No one holds Trainee, so its
                // role row does not exist: Identity refuses the add after the remove has run.
                NomineeSeed.AddUser(db, PendingRegistrar, institution.Id, WombatRoles.PendingTrainee);
                await db.SaveChangesAsync();

                (await db.Roles.AsNoTracking().AnyAsync(role => role.Name == WombatRoles.Trainee)).Should().BeFalse("guard");
                (institutionId, curriculumId) = (institution.Id, curriculum.Id);
            }

            var caller = Caller(InstitutionalAdmin, institutionId, WombatRoles.InstitutionalAdmin);
            var command = new AdmitTraineeCommand(PendingRegistrar, curriculumId, new DateOnly(2026, 1, 15), new DateOnly(2029, 1, 14), caller);
            var mail = new List<Wombat.Application.Common.Email.EmailMessage>();

            (await AdmitAsync(root, command, mail)).Should().NotBeNull("guard: the role swap failed");

            await using (var read = root.CreateAsyncScope())
            {
                var db = read.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                (await RolesOf(db, PendingRegistrar)).Should().BeEquivalentTo([WombatRoles.PendingTrainee], "the remove was rolled back");
                (await db.TraineeProfiles.AsNoTracking().AnyAsync()).Should().BeFalse("the profile was rolled back");
                (await db.UserSubSpecialityScopes.AsNoTracking().AnyAsync(scope => scope.UserId == PendingRegistrar)).Should().BeFalse();
                (await db.UserSpecialityScopes.AsNoTracking().AnyAsync(scope => scope.UserId == PendingRegistrar)).Should().BeFalse();
                (await db.AuditEntries.AsNoTracking().ToListAsync()).Should().ContainSingle().Which.Success.Should().BeFalse();
            }

            mail.Should().BeEmpty("a failed admission mails nobody");

            await using (var repair = root.CreateAsyncScope())
            {
                var db = repair.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                db.Roles.Add(new IdentityRole(WombatRoles.Trainee) { NormalizedName = WombatRoles.Trainee.ToUpperInvariant() });
                await db.SaveChangesAsync();
            }

            (await AdmitAsync(root, command, mail)).Should().BeNull("the retry admits");
            mail.Should().ContainSingle();

            await using (var read = root.CreateAsyncScope())
            {
                var db = read.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                (await RolesOf(db, PendingRegistrar)).Should().BeEquivalentTo([WombatRoles.Trainee]);
                (await db.TraineeProfiles.AsNoTracking().SingleAsync()).UserId.Should().Be(PendingRegistrar);
                (await db.UserSubSpecialityScopes.AsNoTracking().CountAsync(scope => scope.UserId == PendingRegistrar)).Should().Be(1);
            }
        }
        finally
        {
            await _schemas.DropAllAsync();
        }
    }

    /// <summary>
    /// T376 (flow 12, round 3 M2): Add role writes the role and the union of the scope in one transaction. A fault after
    /// the role (here the scope's write) leaves neither: Zulu is still a Committee member kept to Paediatrics, with no
    /// sub-speciality, and the failure row the audit pipeline saves commits nothing else. The same command through the real
    /// store then adds both, the speciality she held kept.
    /// </summary>
    [Fact]
    public async Task OnPostgres_AddRole_CommitsTheRoleAndTheScopeTogether_AndNeitherAfterAFault()
    {
        var schema = await _schemas.CreateAsync();

        try
        {
            await using var root = await MigratedServicesAsync(schema);

            int institutionId, specialityId, subSpecialityId;
            await using (var arrange = root.CreateAsyncScope())
            {
                var db = arrange.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                var institution = new Institution { Name = "KGK", ShortCode = "KGK", IsActive = true, CreatedOn = DateTime.UtcNow };
                var college = new College { Name = "CMSA", ShortCode = "CMSA", IsActive = true };
                var paediatrics = new Speciality { College = college, Name = "Paediatrics", IsActive = true };
                var curriculum = new Curriculum
                {
                    SubSpeciality = new SubSpeciality { Speciality = paediatrics, Name = "Paediatrics", IsActive = true },
                    Name = "Paediatrics",
                    Version = "1",
                    EffectiveFrom = new DateOnly(2024, 1, 1)
                };
                db.AddRange(institution, college, paediatrics, curriculum);
                await db.SaveChangesAsync();
                institutionId = institution.Id;
                specialityId = paediatrics.Id;
                subSpecialityId = curriculum.SubSpecialityId;

                db.Add(new InstitutionCurriculumAdoption
                {
                    InstitutionId = institutionId,
                    CurriculumId = curriculum.Id,
                    SubSpecialityId = subSpecialityId,
                    AdoptedOn = new DateOnly(2024, 1, 1),
                    IsActive = true
                });
                NomineeSeed.AddUser(db, "zulu", institutionId, WombatRoles.CommitteeMember);
                db.UserSpecialityScopes.Add(new WombatIdentityUserSpecialityScope { UserId = "zulu", SpecialityId = specialityId });
                // So the Assessor role exists, as it does on a seeded database.
                NomineeSeed.AddUser(db, "assessor-a", institutionId, WombatRoles.Assessor);
                await db.SaveChangesAsync();
            }

            var caller = Caller(InstitutionalAdmin, institutionId, WombatRoles.InstitutionalAdmin);
            var command = new AddRoleToUserCommand("zulu", WombatRoles.Assessor, null, subSpecialityId, caller);

            (await AddRoleAsync(root, command, users => new ScopeWriteFails(users)))
                .Should().Be(ScopeWriteFails.Message);

            await using (var read = root.CreateAsyncScope())
            {
                var db = read.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                (await RolesOf(db, "zulu")).Should().BeEquivalentTo([WombatRoles.CommitteeMember], "the role rolled back with the scope");
                (await db.UserSubSpecialityScopes.AsNoTracking().CountAsync(scope => scope.UserId == "zulu")).Should().Be(0);
                (await db.UserSpecialityScopes.AsNoTracking().Where(scope => scope.UserId == "zulu").Select(scope => scope.SpecialityId).ToListAsync())
                    .Should().Equal(specialityId);
            }

            (await AddRoleAsync(root, command)).Should().BeNull();

            await using (var read = root.CreateAsyncScope())
            {
                var db = read.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                (await RolesOf(db, "zulu")).Should().BeEquivalentTo([WombatRoles.CommitteeMember, WombatRoles.Assessor]);
                (await db.UserSubSpecialityScopes.AsNoTracking().Where(scope => scope.UserId == "zulu").Select(scope => scope.SubSpecialityId).ToListAsync())
                    .Should().Equal(subSpecialityId);
                (await db.UserSpecialityScopes.AsNoTracking().Where(scope => scope.UserId == "zulu").Select(scope => scope.SpecialityId).ToListAsync())
                    .Should().Equal([specialityId], "a union: the Committee member's speciality is kept");
            }
        }
        finally
        {
            await _schemas.DropAllAsync();
        }
    }

    /// <summary>The real store, whose scope write fails once the role is written: a fault between M2's two writes.</summary>
    private sealed class ScopeWriteFails(IUserAdministrationService inner) : IUserAdministrationService
    {
        public const string Message = "The scope could not be written.";

        public Task<UserIdentityDetails?> GetByIdAsync(string userId, CancellationToken cancellationToken = default)
            => inner.GetByIdAsync(userId, cancellationToken);

        public Task<IReadOnlyList<UserIdentityDetails>> ListUsersInRoleAsync(string role, CancellationToken cancellationToken = default)
            => inner.ListUsersInRoleAsync(role, cancellationToken);

        public Task<IReadOnlyList<UserIdentityDetails>> ListAllUsersAsync(CancellationToken cancellationToken = default)
            => inner.ListAllUsersAsync(cancellationToken);

        public Task UpdateNamesAsync(string userId, string firstName, string lastName, CancellationToken cancellationToken = default)
            => inner.UpdateNamesAsync(userId, firstName, lastName, cancellationToken);

        public Task UpdateScopeAsync(
            string userId,
            int institutionId,
            IReadOnlyCollection<int> specialityIds,
            IReadOnlyCollection<int> subSpecialityIds,
            CancellationToken cancellationToken = default)
            => throw new InvalidOperationException(Message);

        public Task PromotePendingTraineeAsync(string userId, CancellationToken cancellationToken = default)
            => inner.PromotePendingTraineeAsync(userId, cancellationToken);

        public Task<T> InOneTransactionAsync<T>(Func<CancellationToken, Task<T>> work, CancellationToken cancellationToken = default)
            => inner.InOneTransactionAsync(work, cancellationToken);

        public Task AddRoleAsync(string userId, string role, CancellationToken cancellationToken = default)
            => inner.AddRoleAsync(userId, role, cancellationToken);

        public Task RemoveRoleAsync(string userId, string role, CancellationToken cancellationToken = default)
            => inner.RemoveRoleAsync(userId, role, cancellationToken);

        public Task ResetPasswordAsync(string userId, string newPassword, CancellationToken cancellationToken = default)
            => inner.ResetPasswordAsync(userId, newPassword, cancellationToken);

        public Task SetLockoutAsync(string userId, bool locked, CancellationToken cancellationToken = default)
            => inner.SetLockoutAsync(userId, locked, cancellationToken);
    }

    // ─── The commands, as a request runs them ────────────────────────────────

    private static Task<string?> AddRoleAsync(
        ServiceProvider root,
        AddRoleToUserCommand command,
        Func<IUserAdministrationService, IUserAdministrationService>? wrap = null)
        => RunAsync(root, command, (users, db, request)
            => new AddRoleToUserCommandHandler(wrap is null ? users : wrap(users), db).Handle(request, CancellationToken.None));

    private static Task<string?> RemoveRoleAsync(ServiceProvider root, RemoveRoleFromUserCommand command)
        => RunAsync(root, command, (users, _, request) => new RemoveRoleFromUserCommandHandler(users).Handle(request, CancellationToken.None));

    /// <summary>
    /// Runs one admission as <see cref="RunAsync{TCommand}" /> runs a role command: its own request scope, the real audit
    /// pipeline, and the real store on the request's context. Returns the refusal's words, or null when it was done.
    /// </summary>
    private static async Task<string?> AdmitAsync(ServiceProvider root, AdmitTraineeCommand command, List<Wombat.Application.Common.Email.EmailMessage>? mail = null)
    {
        await using var request = root.CreateAsyncScope();
        var db = request.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var users = new UserAdministrationService(request.ServiceProvider.GetRequiredService<UserManager<WombatIdentityUser>>(), db);

        // T373 (Q7): the admission's mail, on the stub sender, handed to a caller that asks for it.
        var notices = new TestNotices(users);

        try
        {
            await new AuditPipelineBehavior<AdmitTraineeCommand, TraineeProfileDto>(new AuditWriter(db), new FixedAuditContext()).Handle(
                command,
                () => new AdmitTraineeCommandHandler(db, users, notices.Notices).Handle(command, CancellationToken.None),
                CancellationToken.None);
            return null;
        }
        catch (InvalidOperationException refusal)
        {
            return refusal.Message;
        }
        finally
        {
            mail?.AddRange(notices.Sender.Sent);
        }
    }

    /// <summary>
    /// Runs one command in a request scope of its own, inside the real audit pipeline writing through the real
    /// <see cref="AuditWriter" /> on the request's context, the one the real store saves through. Returns the refusal's
    /// words, or null when it was done.
    /// </summary>
    private static async Task<string?> RunAsync<TCommand>(
        ServiceProvider root,
        TCommand command,
        Func<IUserAdministrationService, ApplicationDbContext, TCommand, Task> handle)
        where TCommand : notnull
    {
        await using var request = root.CreateAsyncScope();
        var db = request.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var users = new UserAdministrationService(request.ServiceProvider.GetRequiredService<UserManager<WombatIdentityUser>>(), db);

        try
        {
            await new AuditPipelineBehavior<TCommand, Unit>(new AuditWriter(db), new FixedAuditContext()).Handle(
                command,
                async () =>
                {
                    await handle(users, db, command);
                    return Unit.Value;
                },
                CancellationToken.None);
            return null;
        }
        catch (InvalidOperationException refusal)
        {
            return refusal.Message;
        }
    }

    private static async Task<IReadOnlyList<string>> RolesOf(ApplicationDbContext db, string userId)
        => await db.UserRoles.AsNoTracking()
            .Where(link => link.UserId == userId)
            .Join(db.Roles.AsNoTracking(), link => link.RoleId, role => role.Id, (_, role) => role.Name!)
            .ToListAsync();

    /// <summary>The caller in <paramref name="roles" />; a global Administrator carries no institution.</summary>
    private static ClaimsPrincipal Caller(string userId, int? institutionId, params string[] roles)
    {
        var claims = new List<Claim> { new(ClaimTypes.NameIdentifier, userId) };
        if (institutionId is { } id)
        {
            claims.Add(new Claim(WombatClaimTypes.InstitutionId, id.ToString(CultureInfo.InvariantCulture)));
        }

        claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));
        return new ClaimsPrincipal(new ClaimsIdentity(claims, "test"));
    }

    private sealed class FixedAuditContext : IAuditContextProvider
    {
        public string? UserId => "caller";
        public string? UserDisplay => "Caller";
        public string? IpAddress => "10.0.0.0/24";
        public string? UserAgent => "Test/1.0";
        public int? InstitutionId => null;
        public void DeclareInstitution(int institutionId) { }
        public void DeclareActor(string userId, string display) { }
    }

    private static async Task<ServiceProvider> MigratedServicesAsync(string schema)
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddDbContext<ApplicationDbContext>(options => options.UseNpgsql(TestDatabase.SchemaConnectionString(schema)));
        services.AddIdentity<WombatIdentityUser, IdentityRole>()
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddDefaultTokenProviders();

        var root = services.BuildServiceProvider();

        await using (var migrationScope = root.CreateAsyncScope())
        {
            await migrationScope.ServiceProvider.GetRequiredService<ApplicationDbContext>().Database.MigrateAsync();
        }

        return root;
    }
}
