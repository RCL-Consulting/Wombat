using Wombat.Domain.Identity;
using Wombat.Web.Components.Pages;
using Wombat.Web.Components.Pages.Account;
using Wombat.Web.Components.Pages.Activities;
using Wombat.Web.Components.Pages.Admin.ActivityTypes;
using Wombat.Web.Components.Pages.Admin.Adoptions;
using Wombat.Web.Components.Pages.Admin.Assessors;
using Wombat.Web.Components.Pages.Admin.Audit;
using Wombat.Web.Components.Pages.Admin.Colleges;
using Wombat.Web.Components.Pages.Admin.Curricula;
using Wombat.Web.Components.Pages.Admin.CurriculumProgress;
using Wombat.Web.Components.Pages.Admin.DataRights;
using Wombat.Web.Components.Pages.Admin.EntrustmentScales;
using Wombat.Web.Components.Pages.Admin.Epas;
using Wombat.Web.Components.Pages.Admin.Institutions;
using Wombat.Web.Components.Pages.Admin.Jobs;
using Wombat.Web.Components.Pages.Admin.Trainees;
using Wombat.Web.Components.Pages.Admin.Users;
using Wombat.Web.Components.Pages.CommitteeDecisions;
using Wombat.Web.Components.Pages.MultiSourceFeedback;
using Wombat.Web.Components.Pages.Portfolio;
using Wombat.Web.Components.Pages.Programme;
using Wombat.Application.Features.Programme;

namespace Wombat.Web.Navigation;

/// <summary>Which item the navigation lights, and how (R2-Rules § 3).</summary>
public enum NavCurrent
{
    /// <summary>Not lit.</summary>
    None,

    /// <summary>The page shown is the item's own page: <c>aria-current="page"</c>.</summary>
    Page,

    /// <summary>The page shown is under the item, its owner for the acting role: <c>aria-current="true"</c>.</summary>
    Owner
}

/// <summary>One crumb of a page's trail: its words, and where it goes (none for the page itself).</summary>
public sealed record Crumb(string Label, string? Href = null);

/// <summary>
/// The owner table (T335, flow 01; R2-Rules § 3; review S9; T331): for a page the navigation does not link to, the item it
/// is under for each acting role. The shell lights that item, and the page's breadcrumbs follow it (D5).
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item><b>A list lights itself</b>, with <c>aria-current="page"</c>: the page shown is the page of an item the acting
/// role's navigation offers (<see cref="NavItem.Page" />).</item>
/// <item><b>A page under a list lights its owner</b> for the acting role, with <c>aria-current="true"</c>: the first
/// entry of <see cref="Table" /> naming the role. At most one item is lit, and never one the navigation does not show.</item>
/// <item><b>Where the acting role has no owner, nothing is lit.</b> "Lights Home" is retired. Following a link never
/// switches the role, so a page outside the acting role's navigation opens with nothing lit.</item>
/// <item><b>An owner is named only for a role the page admits.</b> So a page drawn as Access denied, which admits none of
/// the roles held, has no owner for the acting role, and the refusal lights nothing
/// (<c>ActiveNavItemTests.EveryOwner_IsNamedOnlyForARoleThePageAdmits_AndIsInThatRolesMenu</c> holds every entry to its
/// page's <c>[Authorize]</c>).</item>
/// <item><b>Pages outside the rule</b> (<see cref="Outside" />) light nothing and draw no trail: the account pages, the
/// sign-in pages, the anonymous static pages and the failure pages. On My account the account row's name carries
/// <c>aria-current="page"</c> instead.</item>
/// </list>
/// Every routable page is a navigation item's page, in <see cref="Table" /> or in <see cref="Outside" />;
/// <c>ActiveNavItemTests</c> enumerates them and fails on one that is none of these.
/// </remarks>
public static class NavOwners
{
    /// <summary>An owner: the item a page is under, for these acting roles.</summary>
    public sealed record Owner(IReadOnlyList<string> Roles, NavItem Item);

    private static readonly string[] CatalogueAuthors = [WombatRoles.Administrator, WombatRoles.CollegeAdmin, WombatRoles.InstitutionalAdmin];
    /// <summary>
    /// An owner that is a personal link names no role (T355, E3): the link belongs to the person, not the acting role, so
    /// it owns its pages whatever the role, none included (<see cref="OwnerFor" />).
    /// </summary>
    public static readonly IReadOnlyList<string> UnderAPersonalLink = [];

    private static readonly string[] PanelKeepers = [WombatRoles.Administrator, WombatRoles.InstitutionalAdmin, WombatRoles.SpecialityAdmin, WombatRoles.SubSpecialityAdmin];

    /// <summary>
    /// The College's own pages, under the College admin's Specialities and the Administrator's Colleges (T331: until
    /// T335 the College admin's list lit nothing, since his item's address only redirects there).
    /// </summary>
    private static readonly Owner[] UnderTheCollege =
    [
        new([WombatRoles.CollegeAdmin], NavItems.Specialities),
        new([WombatRoles.Administrator], NavItems.Colleges),
    ];

    /// <summary>
    /// Each page under a list, and its owners in order. An empty list is a page under no list: nothing is lit and its
    /// trail is Home › its title.
    /// </summary>
    public static readonly IReadOnlyDictionary<Type, IReadOnlyList<Owner>> Table = new Dictionary<Type, IReadOnlyList<Owner>>
    {
        // An activity is opened from the inbox, from My activities, from Home and from a review. Its trail follows the
        // acting role's list (D5): for both speciality admins and the Coordinator, Waiting for assessors, the list their
        // Home's rows preview (T358, round 3 item 10); a Committee member or an administrator has none (R2-Rules § 3).
        [typeof(ActivityView)] =
        [
            new([WombatRoles.Assessor], NavItems.ActivityInbox),
            new([WombatRoles.Trainee], NavItems.MyActivities),
            new([WombatRoles.SpecialityAdmin, WombatRoles.SubSpecialityAdmin, WombatRoles.Coordinator], NavItems.WaitingForAssessors),
        ],

        // A committee review. The trainee reads theirs on My committee reviews; this page does not admit them.
        [typeof(ReviewDetail)] =
        [
            new(
                [
                    WombatRoles.CommitteeMember, WombatRoles.Coordinator, WombatRoles.SpecialityAdmin,
                    WombatRoles.SubSpecialityAdmin, WombatRoles.InstitutionalAdmin, WombatRoles.Administrator
                ],
                NavItems.CommitteeReviews),
        ],
        // Schedule a review, a form page of its own since T364 (flow 08, Q1), under Committee reviews for the five roles
        // that schedule: Home › Committee reviews › Schedule a review, whichever page's Schedule opened it (D5).
        [typeof(ScheduleReview)] =
        [
            new(
                [
                    WombatRoles.Coordinator, WombatRoles.SpecialityAdmin, WombatRoles.SubSpecialityAdmin,
                    WombatRoles.InstitutionalAdmin, WombatRoles.Administrator
                ],
                NavItems.CommitteeReviews),
        ],
        // The Coordinator reads the panels on the list, which lights itself; a panel's page does not admit him (T358, D4).
        [typeof(PanelEdit)] = [new(PanelKeepers, NavItems.DecisionPanels)],

        // T331: the MSF report and the coverage are reached from the campaigns, though they live outside /msf/campaigns.
        [typeof(CampaignEdit)] = [new([WombatRoles.Coordinator], NavItems.MsfCampaigns)],
        // T369: New MSF campaign is its own page, under the campaigns as the campaign page is.
        [typeof(NewCampaign)] = [new([WombatRoles.Coordinator], NavItems.MsfCampaigns)],
        [typeof(CampaignReport)] = [new([WombatRoles.Coordinator], NavItems.MsfCampaigns)],
        [typeof(ProgrammeCoverage)] = [new([WombatRoles.Coordinator], NavItems.MsfCampaigns)],
        // T373 (flow 11, Q1): Invite a person is its own page, under Invitations, for both roles that invite.
        [typeof(Components.Pages.Admin.Invitations.InviteAPerson)] =
            [new([WombatRoles.Administrator, WombatRoles.InstitutionalAdmin], NavItems.Invitations)],

        [typeof(RequestDetail)] = [new([WombatRoles.Coordinator, WombatRoles.Administrator], NavItems.DataRightsRequests)],

        [typeof(SpecialitiesList)] = UnderTheCollege,
        [typeof(SpecialityEdit)] = UnderTheCollege,
        [typeof(SubSpecialitiesList)] = UnderTheCollege,
        [typeof(SubSpecialityEdit)] = UnderTheCollege,
        [typeof(CollegeEdit)] = [new([WombatRoles.Administrator], NavItems.Colleges)],
        [typeof(InstitutionEdit)] = [new([WombatRoles.Administrator], NavItems.Institutions)],
        // T376 (flow 12, S12): creating an institution is a page of its own, the Administrator's alone, under Institutions.
        [typeof(InstitutionCreate)] = [new([WombatRoles.Administrator], NavItems.Institutions)],

        [typeof(EpaEdit)] = [new(CatalogueAuthors, NavItems.Epas)],
        [typeof(ActivityTypeEdit)] = [new(CatalogueAuthors, NavItems.ActivityTypes)],
        [typeof(CurriculumItemsEdit)] = [new(CatalogueAuthors, NavItems.Curricula)],
        // T392 (flow 15, Q14, F3): an item's page of its own, under its curriculum's items, for every catalogue author.
        [typeof(CurriculumItemPage)] = [new(CatalogueAuthors, NavItems.Curricula)],
        // T392 (flow 15, Q1): Curriculum adoptions is no menu item; its address sends to Curricula, where both roles adopt.
        [typeof(AdoptionsList)] = [new([WombatRoles.Administrator, WombatRoles.InstitutionalAdmin], NavItems.Curricula)],
        [typeof(CurriculumEdit)] = [new([WombatRoles.Administrator, WombatRoles.CollegeAdmin], NavItems.Curricula)],

        // Linked from Curricula, now that the Administrator's Maintenance card is dropped (R2-Shell-Admin).
        [typeof(CurriculumProgressRebuild)] = [new([WombatRoles.Administrator], NavItems.Curricula)],
        [typeof(EntrustmentScaleEdit)] = [new([WombatRoles.Administrator], NavItems.EntrustmentScales)],

        [typeof(UserDetail)] = [new([WombatRoles.Administrator, WombatRoles.InstitutionalAdmin], NavItems.Users)],
        [typeof(TraineeProfileEdit)] = [new([WombatRoles.InstitutionalAdmin], NavItems.Trainees)],

        // Admit ‹name› (T373, flow 11, Q17): under Trainees for the Institutional admin. The Administrator's menu has no
        // Trainees, so nothing is lit for him and the page gives its trail's Trainees crumb itself (M04b).
        [typeof(AdmitRegistrar)] = [new([WombatRoles.InstitutionalAdmin], NavItems.Trainees)],
        // The old assessor form's route (T376, flow 12, S10): it leads to the person's page, and says what that page says
        // when it cannot, so it sits under Users as the person's page does: Home › Users › User.
        [typeof(AssessorProfileEdit)] = [new([WombatRoles.Administrator, WombatRoles.InstitutionalAdmin], NavItems.Users)],
        [typeof(AuditDetail)] = [new([WombatRoles.Administrator, WombatRoles.InstitutionalAdmin], NavItems.AuditLog)],
        [typeof(ScheduledJobRunsList)] = [new([WombatRoles.Administrator], NavItems.ScheduledJobs)],

        // Her own committee review (T366, flow 09, F8): Home › My committee reviews › the review. Since T403 (flow 19, Q18)
        // the page and its list admit a former trainee too (TraineeOrFormerTrainee), and since B1 a former trainee's menu
        // offers My committee reviews beside My progress, so the review is under it for them as for a Trainee. Whoever's
        // menu does not offer it (a Trainee acting as another role) has the list and the review under My progress, a
        // personal link, as My activities is (T379): Lit takes the first owner the menu offers. The Administrator, admitted
        // until T403, is no longer.
        [typeof(MyReview)] =
            [new(UnderAPersonalLink, NavItems.MyCommitteeReviews), new(UnderAPersonalLink, NavItems.MyProgress)],
        [typeof(MyReviews)] = [new(UnderAPersonalLink, NavItems.MyProgress)],

        // Her own released MSF report (T369, flow 10, S6): Home › MSF reports › the report. Since T404 the page and its list
        // admit a trainee record (TraineeOrFormerTrainee), so the report-released mail opens for a graduate: whoever's menu
        // does not offer MSF reports (a graduate, a Trainee acting as another role) has the list and the report under My
        // progress, a personal link, as My committee reviews' were before B1. Lit takes the first owner the menu offers.
        [typeof(MyMsfReport)] =
            [new(UnderAPersonalLink, NavItems.MsfReports), new(UnderAPersonalLink, NavItems.MyProgress)],
        [typeof(MyMsfReports)] = [new(UnderAPersonalLink, NavItems.MyProgress)],

        // A trainee's STARs are part of their record, reached from Home: under My progress, a personal link, so for a
        // graduate who holds no role as for a Trainee (T379, flow 13, Q3; R3-R08: Home › My progress › My authorisations).
        // Its policy is My progress's, TraineeOrFormerTrainee, since T379; until then the Trainee alone was let in.
        [typeof(MyAuthorisations)] = [new(UnderAPersonalLink, NavItems.MyProgress)],

        // My activities (T379, flow 13, S18; R3-R07): a Trainee's menu offers it, so it lights itself for her (Lit reads the
        // menu first); a former trainee's does not, and it is under My progress for them, Home › My progress › My
        // activities. Anyone else it admits (its bare [Authorize]) is offered neither, and nothing is lit.
        [typeof(MyActivities)] = [new(UnderAPersonalLink, NavItems.MyProgress)],

        // One EPA of the registrar's record (T355, R2), under My progress: a personal link, so it is the owner whatever
        // the acting role, and for a graduate who holds none (E3). The roles are its policy's, TraineeOrFormerTrainee's.
        [typeof(EpaProgress)] = [new(UnderAPersonalLink, NavItems.MyProgress)],

        // A registrar's page, under Programme trainees for the four roles that watch the programme (T358, flow 06):
        // Home › Programme trainees › the registrar. Programme trainees, Waiting for assessors and Entrustment decisions
        // are items now, each lighting itself (R2-Menus m5), so none is here.
        [typeof(ProgrammeTraineeDetail)] = [new([.. ProgrammeScope.RosterRoles], NavItems.ProgrammeTrainees)],

        // The staff export of one registrar's portfolio (T379, flow 13, S2, M4, Q27): its own component, so it lights its
        // fixed owner by route, never the caller's own personal Export portfolio, even for a member of staff who also holds a
        // trainee record. Trainees for the Institutional admin (Home › Trainees › ‹name›'s programme › Export portfolio),
        // Programme trainees for the four programme roles (Home › Programme trainees › ‹name› › Export portfolio). The
        // Administrator, offered neither, has none: Home › Export portfolio.
        [typeof(ExportTraineePortfolio)] =
        [
            new([WombatRoles.InstitutionalAdmin], NavItems.Trainees),
            new([.. ProgrammeScope.RosterRoles], NavItems.ProgrammeTrainees),
        ],
    };

    /// <summary>The pages outside the rule, each with why: nothing is lit on them, and they draw no trail but their own.</summary>
    public static readonly IReadOnlyDictionary<Type, string> Outside = new Dictionary<Type, string>
    {
        [typeof(Profile)] = "My account: the account row's name is the current item",
        [typeof(ChangePassword)] = "an account page: its trail is Home › My account › Change password",
        [typeof(Login)] = "a sign-in page, in the sign-in layout",
        [typeof(Logout)] = "a sign-in page, in the sign-in layout",
        [typeof(Register)] = "a sign-in page, in the sign-in layout",
        [typeof(ForgotPassword)] = "a sign-in page, in the sign-in layout",
        [typeof(ResetPassword)] = "a sign-in page, in the sign-in layout",
        [typeof(LinkExternalLogin)] = "a sign-in page, in the sign-in layout",
        [typeof(MsfRespond)] = "an anonymous static page, in the sign-in layout",
        [typeof(VerifyExport)] = "an anonymous static page anyone holding a portfolio PDF opens",
        [typeof(AccessDenied)] = "a failure page",
        [typeof(NotFound)] = "a failure page",
        [typeof(Error)] = "a failure page",
    };

    /// <summary>My account: the page on which the account row's name, not a nav item, is the current one.</summary>
    public static readonly Type MyAccountPage = typeof(Profile);

    /// <summary>The trail of the change password page, the one account page that has one (R2-Rules § 3).</summary>
    private static readonly Crumb[] UnderMyAccount = [new(NavItems.Home.Label, NavItems.Home.Href), new("My account", "/account/profile")];

    /// <summary>The item the navigation lights on <paramref name="page" />, and how, for this menu and acting role.</summary>
    public static (NavItem? Item, NavCurrent Current) Lit(Type? page, string? role, NavMenuModel? menu)
    {
        if (page is null || menu is null || Outside.ContainsKey(page))
        {
            return (null, NavCurrent.None);
        }

        if (menu.Items.FirstOrDefault(item => item.Page == page) is { } own)
        {
            return (own, NavCurrent.Page);
        }

        return Matching(page, role).FirstOrDefault(menu.Offers) is { } owner ? (owner, NavCurrent.Owner) : (null, NavCurrent.None);
    }

    /// <summary>The item <paramref name="page" /> is under for <paramref name="role" /> in the table, or null.</summary>
    /// <remarks>
    /// One rule for a page under a personal link (T355, E3): an entry declared <see cref="UnderAPersonalLink" /> is owned
    /// whatever the acting role, and with none (a graduate), since the menu offers the link whatever the role. Whether it
    /// is lit is then the menu's to say (<see cref="Lit" />): only where the person is offered the link. An entry that names
    /// roles keeps them, whatever item it is under: My authorisations is under My progress for the Trainee alone (T355,
    /// build review R7, G5).
    /// </remarks>
    public static NavItem? OwnerFor(Type page, string? role) => Matching(page, role).FirstOrDefault();

    /// <summary>
    /// The items <paramref name="page" /> is under for <paramref name="role" />, in the table's order: an entry naming no
    /// role whatever the acting role, and one naming roles for those roles. <see cref="Lit" /> lights the first the menu
    /// offers (T403, flow 19, B1: a review is under My committee reviews where the menu offers it, else My progress).
    /// </summary>
    private static IEnumerable<NavItem> Matching(Type page, string? role)
        => Table.TryGetValue(page, out var owners)
            ? owners.Where(owner => owner.Roles.Count == 0
                    || (role is not null && owner.Roles.Contains(role, StringComparer.Ordinal)))
                .Select(owner => owner.Item)
            : [];

    /// <summary>Whether <paramref name="item" /> is a personal link, the person's rather than the role's (D8).</summary>
    public static bool IsPersonal(NavItem item) => item == NavItems.MyProgress || item == NavItems.MyDataRights;

    /// <summary>
    /// The crumbs before a page's own (D5; R2-Detail-*), or null when the page draws no trail: Home, a list the acting
    /// role's navigation offers, and the pages outside the rule. Under an owner: Home › the owner. A page with no owner for
    /// the acting role, in the table or a list the role's navigation does not offer: Home.
    /// </summary>
    /// <remarks>
    /// A list's own "Home › the list" is the trail its pages inherit; the list draws none itself, as R2-ErrorBar shows.
    /// </remarks>
    public static IReadOnlyList<Crumb>? TrailTo(Type? page, string? role, NavMenuModel? menu)
    {
        if (page is null || menu is null)
        {
            return null;
        }

        if (page == typeof(ChangePassword))
        {
            return UnderMyAccount;
        }

        if (Outside.ContainsKey(page) || page == NavItems.Home.Page)
        {
            return null;
        }

        var (item, current) = Lit(page, role, menu);
        return current switch
        {
            NavCurrent.Page => null,
            NavCurrent.Owner => [new(NavItems.Home.Label, NavItems.Home.Href), new(item!.Label, item.Href)],
            _ => [new(NavItems.Home.Label, NavItems.Home.Href)],
        };
    }
}
