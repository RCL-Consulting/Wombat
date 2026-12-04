using Microsoft.EntityFrameworkCore;
using Npgsql;
using Wombat.Domain.Institutions;
using Wombat.Infrastructure.Persistence;

namespace Wombat.Integration.Tests.TestSupport;

/// <summary>
/// The institution a test's MSF campaign is raised at, which a campaign must name since T153 (D63): a required foreign
/// key on <c>MsfCampaigns.InstitutionId</c>.
/// </summary>
internal static class MsfCampaignStamp
{
    /// <summary>
    /// Where a campaign about this trainee is raised, as create stamps it: the institution of their active profile, else
    /// of their newest, tracked or saved. A subject with no profile gets a hospital of its own, saved here, since a
    /// campaign must name one.
    /// </summary>
    public static async Task<int> InstitutionOfAsync(ApplicationDbContext db, string subjectUserId)
    {
        var tracked = db.TraineeProfiles.Local
            .Where(profile => profile.UserId == subjectUserId && profile.InstitutionId > 0)
            .OrderByDescending(profile => profile.IsActive)
            .ThenByDescending(profile => profile.Id)
            .Select(profile => (int?)profile.InstitutionId)
            .FirstOrDefault();
        if (tracked is int trackedInstitutionId)
        {
            return trackedInstitutionId;
        }

        var stored = await db.TraineeProfiles.AsNoTracking()
            .Where(profile => profile.UserId == subjectUserId)
            .OrderByDescending(profile => profile.IsActive)
            .ThenByDescending(profile => profile.Id)
            .Select(profile => (int?)profile.InstitutionId)
            .FirstOrDefaultAsync();
        if (stored is int storedInstitutionId)
        {
            return storedInstitutionId;
        }

        var suffix = Guid.NewGuid().ToString("N")[..8];
        var institution = new Institution { Name = $"T153 Hospital {suffix}", ShortCode = $"T153-{suffix}" };
        db.Institutions.Add(institution);
        await db.SaveChangesAsync();
        return institution.Id;
    }

    /// <summary>
    /// Gives <paramref name="userId" /> a running trainee profile at a hospital of its own, written as SQL so that it can
    /// be stored on a schema older than the model, beside a campaign about them written the same way: the T153 migration
    /// stamps each campaign from its trainee's profile, and stops on a campaign whose trainee holds none. Does nothing
    /// when the user already holds a profile.
    /// </summary>
    public static async Task EnsureLegacyProfileAsync(NpgsqlConnection connection, string userId)
    {
        await using (var exists = new NpgsqlCommand(
                         """SELECT EXISTS (SELECT 1 FROM "TraineeProfiles" WHERE "UserId" = $1)""", connection))
        {
            exists.Parameters.Add(new NpgsqlParameter { Value = userId });
            if ((bool)(await exists.ExecuteScalarAsync())!)
            {
                return;
            }
        }

        var suffix = Guid.NewGuid().ToString("N")[..8];
        var collegeId = await InsertAsync(connection,
            """INSERT INTO "Colleges" ("Name", "ShortCode", "CreatedOn", "IsActive") VALUES ($1, $1, TIMESTAMPTZ '2026-06-19 00:00:00+00', TRUE) RETURNING "Id" """,
            $"T153C-{suffix}");
        var specialityId = await InsertAsync(connection,
            """INSERT INTO "Specialities" ("CollegeId", "Name", "IsActive") VALUES ($1, 'Paediatrics', TRUE) RETURNING "Id" """,
            collegeId);
        var subSpecialityId = await InsertAsync(connection,
            """INSERT INTO "SubSpecialities" ("SpecialityId", "Name", "IsActive") VALUES ($1, 'General Paediatrics', TRUE) RETURNING "Id" """,
            specialityId);
        var curriculumId = await InsertAsync(connection,
            """INSERT INTO "Curricula" ("SubSpecialityId", "Name", "Version", "EffectiveFrom", "IsActive") VALUES ($1, 'General Paediatrics', '1', DATE '2025-01-01', TRUE) RETURNING "Id" """,
            subSpecialityId);
        var institutionId = await InsertAsync(connection,
            """INSERT INTO "Institutions" ("Name", "ShortCode", "IsActive", "CreatedOn") VALUES ($1, $1, TRUE, TIMESTAMPTZ '2026-06-19 00:00:00+00') RETURNING "Id" """,
            $"T153H-{suffix}");
        await InsertAsync(connection,
            """INSERT INTO "TraineeProfiles" ("UserId", "InstitutionId", "CurriculumId", "ProgrammeStartDate", "ExpectedCompletionDate", "IsActive") VALUES ($1, $2, $3, DATE '2025-01-01', DATE '2028-12-31', TRUE) RETURNING "Id" """,
            userId, institutionId, curriculumId);
    }

    private static async Task<int> InsertAsync(NpgsqlConnection connection, string sql, params object[] values)
    {
        await using var command = new NpgsqlCommand(sql, connection);
        foreach (var value in values)
        {
            command.Parameters.Add(new NpgsqlParameter { Value = value });
        }

        return Convert.ToInt32(await command.ExecuteScalarAsync(), System.Globalization.CultureInfo.InvariantCulture);
    }
}
