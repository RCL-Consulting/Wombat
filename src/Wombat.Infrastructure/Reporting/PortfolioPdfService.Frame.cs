using Microsoft.EntityFrameworkCore;
using Wombat.Application.Features.Reporting;
using Wombat.Domain.Curricula;
using Wombat.Domain.Epas;
using Wombat.Domain.Identity;
using Wombat.Domain.Institutions;
using Wombat.Infrastructure.Identity;

namespace Wombat.Infrastructure.Reporting;

internal sealed partial class PortfolioPdfService
{
    /// <summary>
    /// The frame's data (T405, flow 20): the trainee's name, the issuer (the preferred profile's institution, S2), the
    /// programme, the College and the default scale (Q23), the record day (A1), the period, the request (cdS4) and the base
    /// URL. With no profile there is no issuer and no programme (T27, cdN7): the "Unknown Institution" and "Unknown
    /// Programme" fallbacks are gone.
    /// </summary>
    private async Task<PortfolioFrameData> LoadFrameAsync(
        PortfolioExportRequest request,
        TraineeProfile? traineeProfile,
        CancellationToken cancellationToken)
    {
        // The curriculum is national now (T091); the trainee's institution is held directly on the profile.
        var institution = traineeProfile is not null
            ? await _dbContext.Set<Institution>()
                .AsNoTracking()
                .FirstOrDefaultAsync(i => i.Id == traineeProfile.InstitutionId, cancellationToken)
            : null;

        var user = await _dbContext.Set<WombatIdentityUser>()
            .AsNoTracking()
            .Where(u => u.Id == request.TraineeUserId)
            .Select(u => new { u.FirstName, u.LastName })
            .FirstOrDefaultAsync(cancellationToken);
        var name = user is null ? string.Empty : $"{user.FirstName} {user.LastName}".Trim();

        var subSpeciality = traineeProfile?.Curriculum.SubSpeciality;

        // The facts' "EPAs and entrustment scale" (Q23): the College whose catalogue the curriculum is, and the
        // sub-speciality's default scale. Read by id, so a row that is missing leaves the fact out rather than the profile.
        var collegeName = subSpeciality?.Speciality is { } speciality
            ? await _dbContext.Set<College>()
                .AsNoTracking()
                .Where(college => college.Id == speciality.CollegeId)
                .Select(college => string.IsNullOrWhiteSpace(college.ShortCode) ? college.Name : college.Name + " (" + college.ShortCode + ")")
                .FirstOrDefaultAsync(cancellationToken)
            : null;
        var scaleName = subSpeciality?.DefaultEntrustmentScaleId is { } scaleId
            ? await _dbContext.Set<EntrustmentScale>()
                .AsNoTracking()
                .Where(scale => scale.Id == scaleId)
                .Select(scale => scale.Name)
                .FirstOrDefaultAsync(cancellationToken)
            : null;
        return new PortfolioFrameData(
            TraineeName: name.Length > 0 ? name : request.TraineeUserId,
            InstitutionName: institution?.Name,
            ProgrammeName: ProgrammeNameOf(traineeProfile?.Curriculum),
            SpecialityName: subSpeciality?.Speciality?.Name,
            SubSpecialityName: subSpeciality?.Name,
            SubSpecialityId: subSpeciality?.Id,
            CollegeName: collegeName,
            DefaultScaleName: scaleName,
            Programme: PortfolioProgramme.Of(traineeProfile),
            ProgrammeStartDate: traineeProfile?.ProgrammeStartDate,
            RecordDay: request.RecordDay,
            FromDate: request.FromDate,
            ToDate: request.ToDate,
            DataExportRequest: request.DataExportRequest,
            BaseUrl: _baseUrl);
    }

    /// <summary>
    /// "Paediatric EPA Curriculum (11.1)": the curriculum's name and its version (R3-P01, D01, U01), as the certificate's
    /// "EPAs and entrustment scale" prints it; the name alone when no version is held. The College prints as
    /// "‹name› (‹short code›)" the same way (T405 sweep: the frame printed the bare names).
    /// </summary>
    internal static string? ProgrammeNameOf(Curriculum? curriculum)
        => curriculum is null
            ? null
            : string.IsNullOrWhiteSpace(curriculum.Version) ? curriculum.Name : $"{curriculum.Name} ({curriculum.Version})";
}
