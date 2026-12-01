extern alias WombatWeb;

using Microsoft.Extensions.DependencyInjection;
using WombatWeb::Wombat.Web.Security;

namespace Wombat.Integration.Tests.Hosting;

/// <summary>
/// Where an account endpoint sent the browser, and what it left for the page in the one-time cookie (T341), in one string
/// a test can compare: <c>"/account/profile | RemoveWrongPassword kgk"</c>, or the bare address when it left nothing.
/// </summary>
/// <remarks>
/// Until T341 the outcome was a code in the address, and these tests compared the <c>Location</c> header alone. The address
/// now carries only the page and its <c>returnUrl</c>; the code is the cookie's, read here with the host's own keys.
/// </remarks>
internal static class AccountAnswers
{
    /// <summary>The answer to <paramref name="response" />, read with <paramref name="services" />' Data Protection keys.</summary>
    public static string Of(IServiceProvider services, HttpResponseMessage response)
    {
        var location = response.Headers.Location?.ToString() ?? string.Empty;
        var outcome = OutcomeOf(services, response);
        if (outcome is null)
        {
            return location;
        }

        var parts = new List<string> { string.Join(",", outcome.Codes) };
        if (outcome.Provider is not null)
        {
            parts.Add(outcome.Provider);
        }

        if (outcome.LockedMinutes is { } minutes)
        {
            parts.Add($"{minutes}min");
        }

        return $"{location} | {string.Join(" ", parts)}";
    }

    /// <summary>The outcome <paramref name="response" /> left in the one-time cookie; null when it left none.</summary>
    public static AccountOutcome? OutcomeOf(IServiceProvider services, HttpResponseMessage response)
    {
        if (!response.Headers.TryGetValues("Set-Cookie", out var cookies))
        {
            return null;
        }

        var prefix = AccountOutcomes.CookieName + "=";
        var value = cookies
            .Where(cookie => cookie.StartsWith(prefix, StringComparison.Ordinal))
            .Select(cookie => cookie[prefix.Length..].Split(';')[0])
            .LastOrDefault(candidate => candidate.Length > 0);

        return value is null ? null : services.GetRequiredService<AccountOutcomes>().Peek(value);
    }

    /// <summary>Whether <paramref name="response" /> deleted the one-time cookie: a page that took it.</summary>
    public static bool DeletedTheCookie(HttpResponseMessage response)
        => response.Headers.TryGetValues("Set-Cookie", out var cookies)
           && cookies.Any(cookie => cookie.StartsWith(AccountOutcomes.CookieName + "=;", StringComparison.Ordinal));
}
