using System.Globalization;
using System.Text.RegularExpressions;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Wombat.Application.Common.Email;
using Wombat.Application.Common.Email.Templates;
using Wombat.Application.Common.Interfaces;
using Wombat.Application.Common.Options;
using Wombat.Application.Common.Security;
using Wombat.Application.Features.MultiSourceFeedback;
using Wombat.Application.Tests.TestHelpers;
using Wombat.Domain.MultiSourceFeedback;
using Wombat.Infrastructure.Persistence;
using Wombat.Tests.Shared;

namespace Wombat.Application.Tests.Features.MultiSourceFeedback;

/// <summary>
/// An MSF invitation says whom the feedback is about, on which questionnaire, and over which window. (T202)
/// </summary>
/// <remarks>
/// Until T202 it named the template alone ("MSF request: Annual MSF"): two campaigns on one template sent invitations
/// that could not be told apart, and none said whom the respondent was asked to rate. MSF hides the respondent from the
/// trainee, not the trainee from the respondent (T021), so the trainee is named.
/// </remarks>
public sealed class MsfInvitationEmailTests
{
    private const string RespondUrl = "https://wombat.example/msf/respond";
    private const string TemplateName = "Annual MSF";

    private static readonly DateOnly OpensOn = new(2029, 3, 1);
    private static readonly DateOnly ClosesOn = new(2029, 3, 21);

    private readonly string _databaseName = Guid.NewGuid().ToString();

    [Fact]
    public async Task OpeningACampaign_MailsAnInvitationNamingTheTrainee_TheQuestionnaire_AndTheWindow()
    {
        var campaignId = await SeedDraftAsync("trainee-1", OpensOn, ClosesOn);
        var sender = new CapturingEmailSender();

        await OpenAsync(campaignId, sender, new FakeUserDirectory(("trainee-1", "Thandi Nkosi")).WithTrainees("trainee-1"));

        var message = sender.Messages.Should().ContainSingle().Subject;
        message.To.Should().Be("nurse-1@example.test");
        message.Subject.Should().Be("Feedback request: Thandi Nkosi (Annual MSF, 2029-03-01 to 2029-03-21)");

        message.TextBody.Should().Contain("asks for your multi-source feedback on Thandi Nkosi, a trainee you have worked with.");
        message.TextBody.Should().Contain("Questionnaire: Annual MSF\nFeedback window: 2029-03-01 to 2029-03-21\n");
        message.TextBody.Should().Contain("never shown to Thandi Nkosi");
        message.HtmlBody.Should().Contain("Give feedback on Thandi Nkosi</h1>");
        message.HtmlBody.Should().Contain("Questionnaire:</span> Annual MSF</p>");
        message.DeliveryKey.Should().NotBeNullOrEmpty("the key is kept (T251, K22)");
        MailAssert.Shell(message);
        MailAssert.TwinsAgree(message);

        // The link is still the respondent's own, on a line of its own, and it still works.
        var stored = await ReadInvitationAsync(campaignId);
        var link = message.TextBody.Split('\n', StringSplitOptions.TrimEntries)
            .Single(line => line.StartsWith(RespondUrl + "?token=", StringComparison.Ordinal));
        var token = Uri.UnescapeDataString(link[(RespondUrl + "?token=").Length..]);
        new InvitationTokenService().VerifyToken(token, stored.TokenHash).Should().BeTrue();
        stored.TokenSelector.Should().NotBeNull().And.Be(
            new InvitationTokenService().SelectorOf(token), "the link names its invitation by the selector stored with it (T163)");
        message.Tags.Should().Contain(["msf-invite", $"campaign:{campaignId}"]);
    }

    [Fact]
    public async Task TwoCampaignsOnOneTemplate_SendInvitationsThatCanBeToldApart()
    {
        // Two trainees in one semester, and one trainee in two: all three on the same template.
        var sameWindowOtherTrainee = await SeedDraftAsync("trainee-2", OpensOn, ClosesOn);
        var firstSemester = await SeedDraftAsync("trainee-1", OpensOn, ClosesOn);
        var secondSemester = await SeedDraftAsync("trainee-1", new DateOnly(2029, 9, 1), new DateOnly(2029, 9, 21));
        var directory = new FakeUserDirectory(("trainee-1", "Thandi Nkosi"), ("trainee-2", "Pieter Botha"))
            .WithTrainees("trainee-1", "trainee-2");
        var sender = new CapturingEmailSender();

        await OpenAsync(sameWindowOtherTrainee, sender, directory);
        await OpenAsync(firstSemester, sender, directory);
        await OpenAsync(secondSemester, sender, directory);

        sender.Messages.Should().HaveCount(3);
        sender.Messages.Select(message => message.Subject).Should().OnlyHaveUniqueItems();
        sender.Messages[0].Subject.Should().Contain("Pieter Botha");
        sender.Messages[2].Subject.Should().Contain("2029-09-01 to 2029-09-21");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("   ")]
    public async Task ATraineeWithNoName_IsRefused_BeforeAnyMail_AndNothingChanges(string? storedName)
    {
        var campaignId = await SeedDraftAsync("trainee-1", OpensOn, ClosesOn);
        var before = await ReadInvitationAsync(campaignId);
        var directory = (storedName is null ? FakeUserDirectory.Empty : new FakeUserDirectory(("trainee-1", storedName)))
            .WithTrainees("trainee-1");
        var sender = new CapturingEmailSender();

        await using (var db = CreateDb())
        {
            var open = () => Handler(db, sender, directory)
                .Handle(new OpenMsfCampaignCommand(campaignId, TestPrincipals.Administrator()), CancellationToken.None);

            (await open.Should().ThrowAsync<InvalidOperationException>())
                .Which.Message.Should().Be(OpenMsfCampaignCommandHandler.TraineeHasNoName);

            // The audit pipeline saves the request's context from its catch; nothing may be pending for it to commit.
            await db.SaveChangesAsync();
        }

        sender.Messages.Should().BeEmpty();
        var after = await ReadInvitationAsync(campaignId);
        after.Campaign.State.Should().Be(MsfCampaignState.Draft);
        after.TokenHash.Should().Be(before.TokenHash);
        after.TokenSelector.Should().BeNull("a draft's invitee holds no link, and a refused open issues none (T163)");
    }

    [Fact]
    public void TheInvitation_EncodesTheTraineesNameInItsHtml()
    {
        var message = MsfInvitationEmail.Build(new MsfInvitationEmailContent(
            7, "nurse-1@example.test", "Sam <b>Smith</b>", "MSF & more", OpensOn, ClosesOn, ClosesOn, RespondUrl + "?token=a&b"));

        message.HtmlBody.Should().Contain("Sam &lt;b&gt;Smith&lt;/b&gt;").And.NotContain("<b>Smith</b>");
        message.HtmlBody.Should().Contain("MSF &amp; more");
        message.HtmlBody.Should().Contain("href=\"https://wombat.example/msf/respond?token=a&amp;b\"");
        message.TextBody.Should().Contain("Sam <b>Smith</b>", "the plain-text body is not HTML");
    }

    /// <summary>
    /// The invitation's deadline is the last day its link takes a response, and it names no later date. (T202 review)
    /// </summary>
    /// <remarks>
    /// The invitation is added through the product's own command, so its expiry is whatever the product writes: a week
    /// after the window closes. The auto-close job closes the campaign the day after the window does, and a closed
    /// campaign refuses every link, so a respondent told the expiry date would click during that week and be refused.
    /// </remarks>
    [Fact]
    public async Task TheInvitation_NamesTheLastDayItsLinkWorks_AndNoLaterDate()
    {
        var campaignId = await SeedDraftAsync("trainee-1", OpensOn, ClosesOn, withInvitation: false);
        await using (var db = CreateDb())
        {
            await new AddMsfInvitationCommandHandler(db, new InvitationTokenService(), FakeUserDirectory.Trainees("trainee-1")).Handle(
                new AddMsfInvitationCommand(
                    campaignId, "nurse-1@example.test", MsfRespondentCategory.Nurse, TestPrincipals.Administrator()),
                CancellationToken.None);
        }

        (await ReadInvitationAsync(campaignId)).ExpiresOn
            .Should().BeAfter(ClosesOn, "guard: the product writes an expiry later than the window's close");

        var sender = new CapturingEmailSender();
        await OpenAsync(campaignId, sender, new FakeUserDirectory(("trainee-1", "Thandi Nkosi")).WithTrainees("trainee-1"));

        var message = sender.Messages.Should().ContainSingle().Subject;
        message.TextBody.Should().Contain("The last day to respond is 2029-03-21.");
        message.HtmlBody.Should().Contain("The last day to respond is <span style=\"white-space:nowrap\">2029-03-21</span>.");
        DatesIn(message.Subject, message.TextBody, message.HtmlBody)
            .Should().NotBeEmpty().And.OnlyContain(date => date <= ClosesOn);
    }

    /// <summary>
    /// T164: a learner is asked about the trainee's teaching, not to give multi-source feedback on a colleague, and is
    /// told their answers are pooled with the other learners' rather than grouped by role.
    /// </summary>
    [Fact]
    public void ALearnerFeedbackInvitation_AsksAboutTheTraineesTeaching()
    {
        var message = MsfInvitationEmail.Build(new MsfInvitationEmailContent(
            7, "learner-1@example.test", "Thandi Nkosi", "Learner feedback (interim questionnaire)", OpensOn, ClosesOn, ClosesOn,
            RespondUrl + "?token=t", MsfTemplateKind.LearnerFeedback));

        message.TextBody.Should().Contain("asks for your feedback on the teaching of Thandi Nkosi, a trainee who has taught you.")
            .And.Contain("together with the other learners’ feedback")
            .And.NotContain("multi-source");
        message.HtmlBody.Should().Contain("Give feedback on Thandi Nkosi</h1>")
            .And.Contain("the teaching of Thandi Nkosi")
            .And.NotContain("multi-source");
    }

    /// <summary>
    /// T164: a learner's reminder, like their invitation, asks about the trainee's teaching. Since T206 the reminder is
    /// built from the invitation's content and names the trainee and the one last day, for a learner and a colleague
    /// alike; its subject names neither kind.
    /// </summary>
    [Fact]
    public void ALearnersExpiryReminder_AsksAboutTheTeaching_NotForMultiSourceFeedback()
    {
        const string learnerTemplate = "Learner feedback (interim questionnaire)";
        var learner = MsfExpiryReminderEmail.Build(new MsfInvitationEmailContent(
            7, "learner-1@example.test", "Thandi Nkosi", learnerTemplate, OpensOn, ClosesOn, ClosesOn.AddDays(7),
            RespondUrl + "?token=t", MsfTemplateKind.LearnerFeedback));
        var colleague = MsfExpiryReminderEmail.Build(new MsfInvitationEmailContent(
            7, "nurse-1@example.test", "Thandi Nkosi", TemplateName, OpensOn, ClosesOn, ClosesOn.AddDays(7), RespondUrl + "?token=t"));

        learner.Subject.Should().Be(
            $"Reminder: feedback on Thandi Nkosi ({learnerTemplate}) is due by 2029-03-21", "a learner was never asked for MSF");
        // T403 (R3-M04): the reminder asks for "your feedback" of either kind; the anonymity sentence says which it is.
        learner.TextBody.Should().Contain("asked for your feedback on Thandi Nkosi, and your response has not been received yet.")
            .And.Contain("together with the other learners’ feedback")
            .And.NotContain("multi-source")
            .And.NotContain("respondent role");
        learner.HtmlBody.Should().Contain("Your feedback on Thandi Nkosi is due</h1>")
            .And.NotContain("multi-source")
            .And.NotContain("MSF");
        colleague.Subject.Should().Be($"Reminder: feedback on Thandi Nkosi ({TemplateName}) is due by 2029-03-21");
        colleague.TextBody.Should().Contain("asked for your feedback on Thandi Nkosi")
            .And.Contain("grouped by respondent role");
        colleague.HtmlBody.Should().Contain("Your feedback on Thandi Nkosi is due</h1>");
    }

    /// <summary>An invitation whose own expiry comes first names that expiry as its deadline. (T202 review)</summary>
    [Fact]
    public void AnInvitationThatExpiresBeforeTheWindowCloses_NamesItsExpiryAsTheDeadline()
    {
        var message = MsfInvitationEmail.Build(new MsfInvitationEmailContent(
            7, "nurse-1@example.test", "Thandi Nkosi", TemplateName, OpensOn, ClosesOn, ClosesOn.AddDays(-3), RespondUrl + "?token=t"));

        message.TextBody.Should().Contain("The last day to respond is 2029-03-18.");
        message.HtmlBody.Should().Contain("The last day to respond is <span style=\"white-space:nowrap\">2029-03-18</span>.");
    }

    // ─── K15: who asks is the campaign's creator (T403) ──────────────────────

    /// <summary>
    /// T403, K15: the open names the campaign's creator with their institution, not whoever pressed Open (here an
    /// Administrator), in the body, the preheader and the ask line.
    /// </summary>
    [Fact]
    public async Task TheOpensMail_NamesTheCampaignsCreator_WithTheirInstitution()
    {
        var campaignId = await SeedDraftAsync("trainee-1", OpensOn, ClosesOn);
        await SeedInstitutionAsync();
        var sender = new CapturingEmailSender();

        await OpenAsync(campaignId, sender, Directory().With(Creator()));

        var message = sender.Messages.Should().ContainSingle().Subject;
        message.TextBody.Should().Contain(
                "Pieter Smit at Kgosi Kgari Teaching Hospital asks for your multi-source feedback on Thandi Nkosi, a trainee you have worked with.")
            .And.Contain("You got this email because Pieter Smit added this address to a feedback request about Thandi Nkosi. " +
                         "If you did not expect it, ignore it: no answer is recorded unless you respond.")
            .And.Contain("Questions about this request: ask Pieter Smit at Kgosi Kgari Teaching Hospital.");
        MailAssert.Preheader(message.HtmlBody).Should().Be("Pieter Smit asks for your feedback on Thandi Nkosi by 2029-03-21.");
    }

    /// <summary>T403, K15's fallbacks: a creator with no institution has no "at …"; a deactivated or missing one is "a coordinator".</summary>
    [Theory]
    [InlineData("no institution", "Pieter Smit asks for your multi-source feedback", "Questions about this request: ask Pieter Smit.")]
    [InlineData("deactivated", "A coordinator asks for your multi-source feedback", null)]
    [InlineData("missing", "A coordinator asks for your multi-source feedback", null)]
    [InlineData("no name", "A coordinator asks for your multi-source feedback", null)]
    public async Task ACreatorWhoCannotBeNamedInFull_FallsBack(string creator, string asks, string? askLine)
    {
        var campaignId = await SeedDraftAsync("trainee-1", OpensOn, ClosesOn);
        await SeedInstitutionAsync();
        var directory = creator switch
        {
            "no institution" => Directory().With(Creator() with { InstitutionId = null }),
            "deactivated" => Directory().With(Creator() with { IsDeactivated = true }),
            "no name" => Directory().With(Creator() with { FirstName = " ", LastName = "" }),
            _ => Directory()
        };
        var sender = new CapturingEmailSender();

        await OpenAsync(campaignId, sender, directory);

        var text = sender.Messages.Should().ContainSingle().Subject.TextBody;
        text.Should().Contain(asks);
        if (askLine is null)
        {
            text.Should().Contain("You got this email because a coordinator added this address").And.NotContain("Questions about");
        }
        else
        {
            text.Should().Contain(askLine).And.NotContain(" at Kgosi");
        }
    }

    private static FakeUserDirectory Directory() => new FakeUserDirectory(("trainee-1", "Thandi Nkosi")).WithTrainees("trainee-1");

    /// <summary>The campaign's creator, <c>coordinator-user</c> (SeedDraftAsync), as the directory holds them.</summary>
    internal static Wombat.Application.Common.Interfaces.UserIdentityDetails Creator()
        => new("coordinator-user", "smit@kgk.wombat.local", "Pieter", "Smit", 1, [], [], [Wombat.Domain.Identity.WombatRoles.Coordinator]);

    private async Task SeedInstitutionAsync()
    {
        await using var db = CreateDb();
        if (!await db.Institutions.AnyAsync(institution => institution.Id == 1))
        {
            db.Institutions.Add(new Wombat.Domain.Institutions.Institution
            {
                Id = 1, Name = "Kgosi Kgari Teaching Hospital", ShortCode = "KGK", IsActive = true, CreatedOn = DateTime.UtcNow
            });
            await db.SaveChangesAsync();
        }
    }

    // ─── Helpers ─────────────────────────────────────────────────────────────

    private async Task OpenAsync(int campaignId, IEmailSender sender, IUserAdministrationService directory)
    {
        await using var db = CreateDb();
        await Handler(db, sender, directory)
            .Handle(new OpenMsfCampaignCommand(campaignId, TestPrincipals.Administrator()), CancellationToken.None);
    }

    private static OpenMsfCampaignCommandHandler Handler(
        ApplicationDbContext db,
        IEmailSender sender,
        IUserAdministrationService directory)
        => new(
            db,
            sender,
            new InvitationTokenService(),
            directory,
            Options.Create(new WombatOptions { MsfRespondUrl = RespondUrl }));

    /// <summary>Every yyyy-MM-dd date written in the given texts, outside any token (whose characters border it).</summary>
    private static IReadOnlyList<DateOnly> DatesIn(params string[] texts)
        => texts
            .SelectMany(text => Regex.Matches(text, @"(?<![\w-])\d{4}-\d{2}-\d{2}(?![\w-])", RegexOptions.CultureInvariant))
            .Select(match => DateOnly.ParseExact(match.Value, "yyyy-MM-dd", CultureInfo.InvariantCulture))
            .ToList();

    private async Task<int> SeedDraftAsync(string subjectUserId, DateOnly opensOn, DateOnly closesOn, bool withInvitation = true)
    {
        await using var db = CreateDb();
        if (!await db.Set<Wombat.Domain.Identity.TraineeProfile>().AnyAsync(profile => profile.UserId == subjectUserId))
        {
            // A current trainee (T284: opening a draft, or inviting to one, asks for one, as create does).
            db.Set<Wombat.Domain.Identity.TraineeProfile>().Add(new Wombat.Domain.Identity.TraineeProfile
            {
                UserId = subjectUserId, InstitutionId = 1, CurriculumId = 1,
                ProgrammeStartDate = new DateOnly(2025, 1, 1), ExpectedCompletionDate = new DateOnly(2029, 1, 1),
                IsActive = true
            });
        }

        var template = await db.MsfTemplates.SingleOrDefaultAsync(entity => entity.Name == TemplateName)
            ?? new MsfTemplate { Name = TemplateName, IsActive = true };

        var campaign = new MsfCampaign
        {
            SubjectUserId = subjectUserId,
            InstitutionId = 1,
            CreatedByUserId = "coordinator-user",
            CreatedOn = DateTime.UtcNow,
            OpensOn = opensOn,
            ClosesOn = closesOn,
            State = MsfCampaignState.Draft,
            Template = template,
            Invitations = withInvitation
                ?
                [
                    new MsfInvitation
                    {
                        RespondentEmail = "nurse-1@example.test",
                        RespondentCategory = MsfRespondentCategory.Nurse,
                        TokenHash = "unissued",
                        IssuedOn = DateTime.UtcNow,
                        ExpiresOn = closesOn.AddDays(7)
                    }
                ]
                : []
        };

        db.MsfCampaigns.Add(campaign);
        await db.SaveChangesAsync();
        return campaign.Id;
    }

    private async Task<MsfInvitation> ReadInvitationAsync(int campaignId)
    {
        await using var db = CreateDb();
        return await db.MsfInvitations.AsNoTracking()
            .Include(invitation => invitation.Campaign)
            .SingleAsync(invitation => invitation.CampaignId == campaignId);
    }

    private ApplicationDbContext CreateDb()
        => new(new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(_databaseName)
            .Options);

    private sealed class CapturingEmailSender : IEmailSender
    {
        public List<EmailMessage> Messages { get; } = [];

        public Task SendAsync(EmailMessage message, CancellationToken cancellationToken = default)
        {
            Messages.Add(message);
            return Task.CompletedTask;
        }
    }
}
