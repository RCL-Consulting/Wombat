using System.Reflection;
using System.Text.RegularExpressions;
using FluentAssertions;
using Microsoft.AspNetCore.Components;
using Wombat.Application.Common.Email;
using Wombat.Web.Components.Shared.Programme;
using Wombat.Web.Security;

namespace Wombat.Web.Tests.Email;

/// <summary>
/// T403 (flow 19, T17, Spec § 12): every page a mail links to is a page the web app declares, read through the
/// <see cref="RouteAttribute" /> of the Web assembly's components, so a moved page breaks this and not a mail.
/// </summary>
public sealed class MailRoutesTests
{
    public static TheoryData<string> EveryRoute() =>
    [
        MailRoutes.Login,
        MailRoutes.ForgotPassword,
        MailRoutes.Activity(21),
        MailRoutes.ActivityInbox,
        MailRoutes.MyActivities,
        MailRoutes.MyReview(1),
        MailRoutes.Review(1),
        MailRoutes.CommitteeReviews,
        MailRoutes.MyAuthorisations,
        MailRoutes.MyProgress,
        MailRoutes.DataRights,
        MailRoutes.MyMsfReport(1),
        MailRoutes.MsfReport(1),
        MailRoutes.MsfCampaigns,
        MailRoutes.ProgrammeTrainee(3),
        MailRoutes.ProgrammeTraineesNothingFiled,
    ];

    [Theory]
    [MemberData(nameof(EveryRoute))]
    public void EachRoute_IsAPageTheWebAppDeclares(string route)
    {
        var path = route.Split('?')[0];
        var templates = typeof(ProgrammeLinks).Assembly.GetTypes()
            .SelectMany(type => type.GetCustomAttributes<RouteAttribute>(inherit: false))
            .Select(attribute => attribute.Template)
            .ToList();

        templates.Should().Contain(template => Matches(template, path), $"{path} is a page's @page");
    }

    [Fact]
    public void TheNothingFiledLink_IsProgrammeLinks()
    {
        MailRoutes.FiledKey.Should().Be(ProgrammeLinks.FiledKey);
        MailRoutes.ProgrammeTraineesNothingFiled.Should().Be(ProgrammeLinks.NothingFiled);
    }

    [Fact]
    public void TheRegistrationLink_StartsAtTheRegisterStartPath()
    {
        MailRoutes.RegisterStart.Should().Be(RegisterOutcome.StartPath);
        MailRoutes.Register("a b/c").Should().Be("/account/register/start?token=a%20b%2Fc");
    }

    [Theory]
    [InlineData("https://wombat.rcl.co.za", "/activities/1", "https://wombat.rcl.co.za/activities/1")]
    [InlineData("https://wombat.rcl.co.za/", "/activities/1", "https://wombat.rcl.co.za/activities/1")]
    [InlineData("https://wombat.rcl.co.za", "activities/1", "https://wombat.rcl.co.za/activities/1")]
    [InlineData(null, "/activities/1", "/activities/1")]
    public void Absolute_JoinsWithOneSlash(string? baseUrl, string path, string expected)
        => MailRoutes.Absolute(baseUrl, path).Should().Be(expected);

    private static bool Matches(string template, string path)
    {
        var pattern = "^" + Regex.Replace(Regex.Escape(template), @"\\\{[^}]*\}", "[^/]+") + "$";
        return Regex.IsMatch(path, pattern, RegexOptions.IgnoreCase);
    }
}
