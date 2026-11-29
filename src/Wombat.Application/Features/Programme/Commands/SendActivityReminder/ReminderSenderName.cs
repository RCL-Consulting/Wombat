using Wombat.Application.Common.Email;
using Wombat.Application.Common.Users;

namespace Wombat.Application.Features.Programme.Commands.SendActivityReminder;

/// <summary>
/// How a coordinator's reminder names its sender (T403, K9; build review S3): the directory's name for the person who
/// sends it, or "Someone" when the directory has none, never their user id. The mail's subject and body and Send a
/// reminder's dialog, which quotes that subject before the send, read this one rule.
/// </summary>
public static class ReminderSenderName
{
    /// <summary>The sender with no name in the directory.</summary>
    public const string Unnamed = EmailWords.Unnamed;

    /// <summary>The name <paramref name="names" /> holds for <paramref name="userId" />, else <see cref="Unnamed" />.</summary>
    public static string Of(UserDisplayNames names, string userId)
    {
        ArgumentNullException.ThrowIfNull(names);
        return names.NameOrNull(userId) ?? Unnamed;
    }
}
