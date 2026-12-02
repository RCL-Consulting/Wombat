using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Wombat.Application.Features.Accounts;
using Wombat.Infrastructure.Identity;
using Wombat.Web.Navigation;

namespace Wombat.Web.Security;

/// <summary>
/// The self-service password reset's endpoints (T340, flow 02's option B): asking for a link, the link's start path, and
/// choosing the new password. Paths, codes and words are <see cref="PasswordResetOutcome" />'s.
/// </summary>
/// <remarks>
/// <para>
/// <b>Asking</b> never says whether an address has an account (T287). Every address that gets past the client throttle is
/// answered alike, "Check your email", and no sooner than <see cref="PasswordResetOutcome.AnswerFloor" /> after the request
/// began, whether a mail was queued, the address was unknown, deactivated or institutional, the address's own limit was
/// reached, or the request failed (a fault is logged, never shown: it could be an account's alone). The address goes back
/// to the page in the one-time cookie, never in the address bar.
/// </para>
/// <para>
/// <b>The link</b>: its code is kept in the reset cookie and the browser sent on by 303, so the code is in no address the
/// page is shown at. Whether it still works is the page's question, asked each time it is drawn.
/// </para>
/// <para>
/// <b>Choosing</b>: the account is the code's, never the browser's. A reset changes the account's security stamp, which
/// spends the link and ends every session of the account at the stamp validator's next look (<c>SessionRevalidation</c>,
/// a minute). This browser is signed out at once, whoever it was signed in as, and sent to the sign-in page, which says
/// the password was reset. Each form's antiforgery token is required.
/// </para>
/// </remarks>
public static class PasswordResetEndpoints
{
    /// <summary>The longest address the one-time cookie keeps for "Check your email".</summary>
    private const int KeptAddressLength = 256;

    public static IEndpointRouteBuilder MapPasswordResetEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPost(PasswordResetOutcome.ForgotSubmitPath, AskAsync).AllowAnonymous();
        endpoints.MapGet(PasswordResetOutcome.StartPath, Start).AllowAnonymous();
        endpoints.MapPost(PasswordResetOutcome.SubmitPath, ResetAsync).AllowAnonymous();
        return endpoints;
    }

    private static async Task<IResult> AskAsync(
        ISender sender,
        PasswordResetThrottle throttle,
        AccountOutcomes outcomes,
        TimeProvider clock,
        ILoggerFactory loggerFactory,
        HttpContext httpContext,
        [FromForm] ForgotPasswordRequest request)
    {
        var email = request.Email?.Trim() ?? string.Empty;
        if (email.Length == 0)
        {
            return outcomes.Redirect(httpContext, AccountOutcome.ForgotPassword(PasswordResetOutcome.EmailMissing));
        }

        // The client's limit, before anything is looked up: its refusal depends on no account.
        if (throttle.RefuseClient(httpContext) is { } wait)
        {
            httpContext.Response.Headers.RetryAfter =
                Math.Max(1, (int)Math.Ceiling(wait.TotalSeconds)).ToString(System.Globalization.CultureInfo.InvariantCulture);
            return outcomes.Redirect(httpContext, AccountOutcome.ForgotPassword(PasswordResetOutcome.TooManyRequests));
        }

        var started = clock.GetTimestamp();
        try
        {
            // An address past its limits (T414: per network, and in all), or longer than any account's, is answered as every other, with no mail.
            if (email.Length <= RequestPasswordResetCommandValidator.LongestEmail && throttle.AllowsAddress(httpContext, email))
            {
                await sender.Send(new RequestPasswordResetCommand(email), httpContext.RequestAborted);
            }
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            // Never the address: the log is read beside the mail log, which names mails by reference (T282).
            loggerFactory.CreateLogger(PasswordResetOutcome.LogCategory)
                .LogError(exception, "A password reset link could not be sent.");
        }

        var left = PasswordResetOutcome.AnswerFloor - clock.GetElapsedTime(started);
        if (left > TimeSpan.Zero)
        {
            await Task.Delay(left, clock, httpContext.RequestAborted);
        }

        var kept = email.Length > KeptAddressLength ? email[..KeptAddressLength] : email;
        return outcomes.Redirect(httpContext, AccountOutcome.ForgotPassword(PasswordResetOutcome.Sent, kept));
    }

    private static IResult Start(HttpContext httpContext, PasswordResetCookie resetCookie, [FromQuery] string? code)
    {
        // Held whatever it is worth: the page asks whether it still works each time it is drawn. Anything that is not a
        // code clears a link the browser held, and the page says the link no longer works.
        if (PasswordResetCookie.CanHold(code))
        {
            resetCookie.Open(httpContext, code!);
        }
        else
        {
            PasswordResetCookie.Delete(httpContext);
        }

        httpContext.Response.Headers.Location = PasswordResetOutcome.PagePath;
        httpContext.Response.Headers.CacheControl = "no-store";
        return Results.StatusCode(StatusCodes.Status303SeeOther);
    }

    private static async Task<IResult> ResetAsync(
        ISender sender,
        SignInManager<WombatIdentityUser> signInManager,
        PasswordResetCookie resetCookie,
        AccountOutcomes outcomes,
        ILoggerFactory loggerFactory,
        HttpContext httpContext,
        [FromForm] ResetPasswordRequest request)
    {
        // No cookie: its half hour passed with the form open, or the link was spent in another tab. The page says the link
        // no longer works.
        var code = resetCookie.Read(httpContext);
        if (code is null)
        {
            return Results.LocalRedirect(PasswordResetOutcome.PagePath);
        }

        if (!PasswordResetCookie.Fingerprints(code, request.Link))
        {
            return outcomes.Redirect(httpContext, AccountOutcome.ResetPassword([PasswordResetOutcome.OtherLink]));
        }

        if (string.IsNullOrWhiteSpace(request.NewPassword) || string.IsNullOrWhiteSpace(request.ConfirmPassword))
        {
            return outcomes.Redirect(httpContext, AccountOutcome.ResetPassword([PasswordResetOutcome.FieldsMissing]));
        }

        if (!string.Equals(request.NewPassword, request.ConfirmPassword, StringComparison.Ordinal))
        {
            return outcomes.Redirect(httpContext, AccountOutcome.ResetPassword([PasswordResetOutcome.ConfirmationMismatch]));
        }

        try
        {
            await sender.Send(new ResetPasswordWithLinkCommand(code, request.NewPassword), httpContext.RequestAborted);
        }
        catch (PasswordResetRefusedException refused) when (refused.LinkRefused)
        {
            PasswordResetCookie.Delete(httpContext);
            return Results.LocalRedirect(PasswordResetOutcome.PagePath);
        }
        catch (PasswordResetRefusedException refused)
        {
            return outcomes.Redirect(httpContext, AccountOutcome.ResetPassword(refused.Codes));
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            if (exception is not ValidationException)
            {
                loggerFactory.CreateLogger(PasswordResetOutcome.LogCategory).LogError(exception, "A password reset by link failed.");
            }

            return outcomes.Redirect(httpContext, AccountOutcome.ResetPassword([PasswordResetOutcome.Failed]));
        }

        PasswordResetCookie.Delete(httpContext);

        // Whoever this browser was signed in as: the sign-in page that follows says the password was reset, and a signed-in
        // visitor is sent Home from it (E4). The account's own other sessions end at the stamp validator's next look.
        if (httpContext.User.Identities.Any(identity => identity.IsAuthenticated))
        {
            await signInManager.SignOutAsync();
            ActingRoleSwitchResults.Forget(httpContext);
        }

        return outcomes.Redirect(httpContext, AccountOutcome.SignIn(SignInOutcome.PasswordReset));
    }
}

/// <summary>The forgotten-password form (T340): the address alone.</summary>
internal sealed class ForgotPasswordRequest
{
    public string? Email { get; init; }
}

/// <summary>The reset form (T340). No code: the endpoint reads it from the reset cookie.</summary>
internal sealed class ResetPasswordRequest
{
    /// <summary>The form's binding to the link it was drawn for (<see cref="PasswordResetCookie.Fingerprint" />).</summary>
    public string? Link { get; init; }

    public string? NewPassword { get; init; }

    public string? ConfirmPassword { get; init; }
}
