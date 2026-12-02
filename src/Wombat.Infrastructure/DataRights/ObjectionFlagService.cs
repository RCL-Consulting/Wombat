using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Wombat.Application.Features.DataRights.Commands;
using Wombat.Application.Features.DataRights.Queries;
using Wombat.Infrastructure.Identity;

namespace Wombat.Infrastructure.DataRights;

internal sealed class ObjectionFlagService : IObjectionFlagUpdater, IObjectionFlagReader
{
    private readonly UserManager<WombatIdentityUser> _userManager;
    private readonly ILogger<ObjectionFlagService>? _logger;

    public ObjectionFlagService(UserManager<WombatIdentityUser> userManager, ILogger<ObjectionFlagService>? logger = null)
    {
        _userManager = userManager;
        _logger = logger;
    }

    public async Task<ReminderEmailsSaved> UpdateAsync(
        string userId,
        bool optOutOfDigestEmails,
        CancellationToken cancellationToken)
    {
        var user = await _userManager.FindByIdAsync(userId)
            ?? throw new InvalidOperationException("User not found.");

        // T387 (N3): the result says whether this save changed anything, against the stored state, not the page's.
        var changed = user.OptOutOfDigestEmails != optOutOfDigestEmails;
        if (changed)
        {
            user.OptOutOfDigestEmails = optOutOfDigestEmails;
            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                throw IdentityRefusal.Of(IdentityRefusal.ReminderPreferenceNotSaved, result, user.Id, _logger);
            }
        }

        return new ReminderEmailsSaved(optOutOfDigestEmails, changed);
    }

    public async Task<ObjectionFlagsDto> GetAsync(string userId, CancellationToken cancellationToken)
    {
        var user = await _userManager.FindByIdAsync(userId)
            ?? throw new InvalidOperationException("User not found.");

        return new ObjectionFlagsDto(user.OptOutOfDigestEmails);
    }
}
