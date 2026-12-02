using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Wombat.Application.Audit;
using Wombat.Application.Common.Extensions;
using Wombat.Domain.Audit;

namespace Wombat.Web.Security;

/// <summary>
/// The audit rows of a self-service password change (T286), as sign-in writes <c>Login</c> and <c>LoginFailed</c>: one
/// <see cref="ChangedAction" /> row for a change made, and one <see cref="RefusedAction" /> row for every change refused,
/// whatever refused it. A change that trips the lockout writes <see cref="PasswordCheckLockout.ChangePasswordAction" />
/// instead (<see cref="PasswordCheckLockout.EndSessionsAsync" />), never both.
/// </summary>
/// <remarks>
/// <para>
/// Until T286 only the lockout was recorded. The endpoint is a minimal-API handler, not a MediatR command, so the audit
/// pipeline never saw it: the T295 replay's four tries at A.4.2 (a wrong current password, a mismatched confirmation, a
/// password breaking four rules, and a good one) wrote no row between the person's Login and Logout.
/// </para>
/// <para>
/// The person is the signed-in one, named as every row names them (<see cref="AuditActor" />), and stamped with the
/// institution their sign-in carries, read before anything can sign the request out, so their InstitutionalAdmin reads the
/// row (T101). A refusal records the page's words for it (T402), never a password; its codes go to the log. A row
/// that cannot be written is logged and changes nothing the person is told: the change, or the refusal, stands.
/// </para>
/// </remarks>
public static class ChangePasswordAudit
{
    /// <summary>The audit action for a password the person changed.</summary>
    public const string ChangedAction = "ChangePassword";

    /// <summary>The audit action for a change the endpoint refused, short of a lockout.</summary>
    public const string RefusedAction = "ChangePasswordFailed";

    /// <summary>Who is changing it, read from the request's sign-in before anything signs it out.</summary>
    internal static Actor ActorOf(HttpContext httpContext)
    {
        ArgumentNullException.ThrowIfNull(httpContext);

        var user = httpContext.User;
        return new Actor(
            user.FindFirst(ClaimTypes.NameIdentifier)?.Value,
            AuditActor.DisplayOf(user),
            user.GetInstitutionId(),
            PasswordCheckLockout.AuditAddress(httpContext.Connection.RemoteIpAddress),
            httpContext.Request.Headers.UserAgent.ToString() is { Length: > 0 } agent ? agent : null);
    }

    /// <summary>Records a change made.</summary>
    internal static Task ChangedAsync(IAuditWriter auditWriter, ILogger logger, Actor actor)
        => WriteAsync(auditWriter, logger, actor, ChangedAction, success: true, errorMessage: null, discardPending: false);

    /// <summary>
    /// Records a change refused, in the words the page shows for the codes it was sent (T402, <see cref="Words" />); the
    /// codes go to the log. Written alone, with whatever the request still tracks discarded (the audit trap): a change
    /// Identity refused after setting the new hash on the account it tracks (a user validator's refusal) would otherwise be
    /// committed by this row's save.
    /// </summary>
    internal static Task RefusedAsync(
        IAuditWriter auditWriter,
        ILogger logger,
        Actor actor,
        IEnumerable<string> codes,
        IdentityErrorDescriber describer,
        PasswordOptions rules,
        TimeSpan? lockedFor = null)
    {
        var sent = codes.ToList();
        logger.LogInformation("A password change by user {UserId} was refused ({Codes}).", actor.UserId, string.Join(", ", sent));
        return WriteAsync(auditWriter, logger, actor, RefusedAction, success: false,
            errorMessage: Words(sent, describer, rules, lockedFor), discardPending: true);
    }

    /// <summary>
    /// What a refused change's row stores (T402): the sentences the page shows for <paramref name="codes" />, run together
    /// (<see cref="ChangePasswordOutcome.Refusal" />), or for a session that had ended, what the sign-in page says. Until
    /// T402 the row read "The password was not changed (PasswordMismatch).", Identity's and the page's codes.
    /// </summary>
    internal static string Words(IReadOnlyCollection<string> codes, IdentityErrorDescriber describer, PasswordOptions rules, TimeSpan? lockedFor = null)
    {
        if (codes.Contains(SignInOutcome.SessionEnded, StringComparer.Ordinal))
        {
            return ChangePasswordOutcome.SessionEndedMessage;
        }

        var flat = ChangePasswordOutcome.Refusal(codes, describer, rules, lockedFor).Flat;
        return flat.Count == 0 ? ChangePasswordOutcome.GeneralRefusal : string.Join(" ", flat);
    }

    private static async Task WriteAsync(
        IAuditWriter auditWriter,
        ILogger logger,
        Actor actor,
        string action,
        bool success,
        string? errorMessage,
        bool discardPending)
    {
        try
        {
            var entry = AuditEntry.Create(
                occurredAt: DateTime.UtcNow,
                category: AuditCategory.Authentication,
                action: action,
                success: success,
                actorUserId: actor.UserId,
                actorDisplay: actor.Display,
                actorIpAddress: actor.IpAddress,
                actorUserAgent: actor.UserAgent,
                institutionId: actor.InstitutionId,
                errorMessage: errorMessage);
            await (discardPending ? auditWriter.WriteDiscardingPendingChangesAsync(entry) : auditWriter.WriteAsync(entry));
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            logger.LogError(exception, "The password change of user {UserId} could not be written to the audit log ({Action}).",
                actor.UserId, action);
        }
    }

    /// <summary>The person a row names, as the request's sign-in carried them.</summary>
    internal sealed record Actor(string? UserId, string? Display, int? InstitutionId, string? IpAddress, string? UserAgent);
}
