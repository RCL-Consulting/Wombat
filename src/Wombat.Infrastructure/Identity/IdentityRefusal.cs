using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;

namespace Wombat.Infrastructure.Identity;

/// <summary>
/// A write Identity refused, as a refusal a person can read (T402): fixed words of Wombat's, which the audit row stores as
/// the failed command's result (<c>AuditFailureText</c>), and Identity's codes to the log, never into the message.
/// </summary>
/// <remarks>
/// Until T402 these writes threw Identity's descriptions joined with "; " ("Optimistic concurrency failure, object has been
/// modified.", "Role X does not exist."), or a sentence listing its codes, and the audit log printed that developer
/// wording to an administrator. The registration's refusal (<c>InvitedUserProvisioner</c>) and the password change's
/// (<c>ChangePasswordAudit</c>) were brought to the same rule in the same task.
/// </remarks>
internal static class IdentityRefusal
{
    public const string NameNotSaved = "The name could not be saved. Try again.";

    public const string NotAdmitted = "The trainee could not be admitted. Try again.";

    public const string RoleNotAdded = "The role could not be added. Try again.";

    public const string RoleNotRemoved = "The role could not be removed. Try again.";

    public const string LockoutNotChanged = "The account's lockout could not be changed. Try again.";

    public const string ReminderPreferenceNotSaved = "The reminder preference could not be saved. Try again.";

    /// <summary>
    /// Logs Identity's codes for <paramref name="result" /> against <paramref name="userId" />, and returns the refusal to
    /// throw, carrying <paramref name="words" /> alone.
    /// </summary>
    public static InvalidOperationException Of(string words, IdentityResult result, string userId, ILogger? logger)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(words);
        ArgumentNullException.ThrowIfNull(result);

        logger?.LogWarning("Identity refused a write to user {UserId} ({Codes}): {Refusal}",
            userId, string.Join(", ", result.Errors.Select(error => error.Code)), words);
        return new InvalidOperationException(words);
    }
}
