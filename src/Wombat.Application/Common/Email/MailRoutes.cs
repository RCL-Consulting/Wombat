using System.Globalization;

namespace Wombat.Application.Common.Email;

/// <summary>
/// The pages a mail links to, and the one join that makes a link absolute on <c>Wombat:BaseUrl</c> (T403, flow 19, T17,
/// Spec § 12): <c>https://wombat.rcl.co.za</c> in production. Each path is a page's <c>@page</c> template, held so by
/// <c>MailRoutesTests</c>. A one-off notice joins through <see cref="AccountNotices.LinkTo" />; a job reads
/// <c>IOptions&lt;WombatOptions&gt;</c> from its scope and calls <see cref="Absolute" />.
/// </summary>
public static class MailRoutes
{
    /// <summary>The registration start path, which keeps the token in the register cookie (T373, T315).</summary>
    public const string RegisterStart = "/account/register/start";

    /// <summary>
    /// The password reset's start path, which keeps the link's code in the reset cookie and answers 303 to the page (T340),
    /// as <see cref="RegisterStart" /> does for an invitation.
    /// </summary>
    public const string PasswordResetStart = "/account/reset-password/start";

    public const string Login = "/account/login";

    /// <summary>The forgotten-password page, where a reset link is asked for (T340): the lockout mail's action (T411).</summary>
    public const string ForgotPassword = "/account/forgot-password";
    public const string ActivityInbox = "/activities/inbox";
    public const string MyActivities = "/activities/mine";
    public const string CommitteeReviews = "/committee/reviews";
    public const string MyAuthorisations = "/portfolio/authorisations";
    public const string MyProgress = "/portfolio/progress";
    public const string DataRights = "/account/data-rights";
    public const string MsfCampaigns = "/msf/campaigns";

    /// <summary>
    /// Programme trainees with "Nothing filed in 30 days" ticked: the web app's <c>ProgrammeLinks.NothingFiled</c>, whose
    /// key (<c>ProgrammeLinks.FiledKey</c>) a test holds equal to <see cref="FiledKey" />.
    /// </summary>
    public const string ProgrammeTraineesNothingFiled = "/programme/trainees?" + FiledKey + "=true";

    /// <summary>The query key of Programme trainees' "Nothing filed" filter.</summary>
    public const string FiledKey = "filed";

    /// <summary>The registration link's path with its token: <c>InvitationLinks.RegistrationUrl</c> joins it.</summary>
    public static string Register(string token)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(token);
        return $"{RegisterStart}?token={Uri.EscapeDataString(token)}";
    }

    /// <summary>The reset link's path with its code: <c>PasswordResetLink.Url</c> joins it (T340).</summary>
    public static string PasswordReset(string code)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(code);
        return $"{PasswordResetStart}?code={Uri.EscapeDataString(code)}";
    }

    public static string Activity(int id) => $"/activities/{Number(id)}";

    public static string MyReview(int id) => $"/committee/my-reviews/{Number(id)}";

    public static string Review(int id) => $"/committee/reviews/{Number(id)}";

    public static string MyMsfReport(int campaignId) => $"/msf/my-reports/{Number(campaignId)}";

    public static string MsfReport(int campaignId) => $"/msf/reports/{Number(campaignId)}";

    public static string ProgrammeTrainee(int profileId) => $"/programme/trainees/{Number(profileId)}";

    /// <summary>
    /// <paramref name="path" /> under <paramref name="baseUrl" />, with one slash between: the one join every mail's link
    /// is made by. A missing base URL leaves the path as it is (a test host's).
    /// </summary>
    public static string Absolute(string? baseUrl, string path)
    {
        ArgumentNullException.ThrowIfNull(path);
        var root = (baseUrl ?? string.Empty).TrimEnd('/');
        return path.Length == 0 || path[0] == '/' ? root + path : $"{root}/{path}";
    }

    private static string Number(int id) => id.ToString(CultureInfo.InvariantCulture);
}
