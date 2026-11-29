using Microsoft.EntityFrameworkCore;
using Wombat.Application.Common.Email;
using Wombat.Application.Common.Email.Templates;
using Wombat.Application.Common.Interfaces;
using Wombat.Domain.Institutions;

namespace Wombat.Application.Features.MultiSourceFeedback;

/// <summary>
/// Who an MSF request says asks for the feedback (T403, flow 19, K15): the campaign's creator
/// (<c>MsfCampaign.CreatedByUserId</c>), never who pressed Open or Resend, nor the reminder job. The one rule, read alike by
/// <see cref="OpenMsfCampaignCommandHandler" />, <see cref="ResendMsfLinksCommandHandler" /> and the reminder job
/// (<c>MsfInvitationExpiryReminderJob</c>), so the three mails a respondent may get cannot name different people.
/// </summary>
public static class MsfCampaignRequester
{
    /// <summary>
    /// The creator by name with their institution's name; <see cref="MsfRequester.Unnamed" /> ("A coordinator asks …", no
    /// ask line) when the account is missing or deactivated or has no name, and no institution when the account has none
    /// (Spec § 13's fallbacks). A deactivated creator is not named: they can answer no question about the request.
    /// </summary>
    public static async Task<MsfRequester> ReadAsync(
        IApplicationDbContext dbContext,
        IUserAdministrationService users,
        string createdByUserId,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(createdByUserId))
        {
            return MsfRequester.Unnamed;
        }

        var creator = await users.GetByIdAsync(createdByUserId, cancellationToken);
        if (creator is null || creator.IsDeactivated)
        {
            return MsfRequester.Unnamed;
        }

        var name = EmailWords.Name(creator.FirstName, creator.LastName);
        if (name.Length == 0)
        {
            return MsfRequester.Unnamed;
        }

        var institutionName = creator.InstitutionId is int institutionId
            ? await dbContext.Set<Institution>()
                .Where(institution => institution.Id == institutionId)
                .Select(institution => institution.Name)
                .FirstOrDefaultAsync(cancellationToken)
            : null;

        return new MsfRequester(name, string.IsNullOrWhiteSpace(institutionName) ? null : institutionName.Trim());
    }
}
