using FluentAssertions;
using Wombat.Application.Features.MultiSourceFeedback;
using Wombat.Domain.MultiSourceFeedback;
using Wombat.Infrastructure.Reporting;
using static Wombat.Infrastructure.Tests.Reporting.RecordSectionsStory;

namespace Wombat.Infrastructure.Tests.Reporting;

/// <summary>
/// T405 (flow 20, lane A): section 5, the released feedback reports (R3-P09, P10, X06). M2's lead; each campaign's facts
/// with its releaser by name (cdS12); the built "Coordinator narrative" (cdN2); each average on its scale (A3, csS16); the
/// withheld groups' line (T249). Rendered and read back against the boards' text.
/// </summary>
[Collection(QuestPdfRenderingCollection.Name)]
public sealed class MsfSectionTests
{
    static MsfSectionTests()
    {
        QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;
    }

    private const string Rating = "Rates the trainee’s overall professional performance.";
    private const string Comment = "What should the trainee keep doing or improve?";

    /// <summary>Dr Molefe's campaign #1 (R3-P09, P10): 8 responses, the peer doctors' 2 withheld.</summary>
    internal static MsfCampaignAggregateReportDto MolefeCampaign(bool withGroups = true)
    {
        static MsfCategoryAggregateDto Group(MsfRespondentCategory category, double average, params string[] comments)
            => new(category, 3, false,
            [
                new MsfQuestionAggregateDto(1, Rating, MsfQuestionType.Scale, new MsfScaleAggregateDto(average, 3), []),
                new MsfQuestionAggregateDto(2, Comment, MsfQuestionType.LongText, null, comments),
            ]);

        IReadOnlyList<MsfCategoryAggregateDto> groups = withGroups
            ?
            [
                new MsfCategoryAggregateDto(MsfRespondentCategory.PeerDoctor, 2, true, []),
                Group(MsfRespondentCategory.Consultant, 4.0,
                    "Sound judgement in clinic; teaches the interns well",
                    "Ready to run a ward; should document escalation decisions more fully",
                    "Thorough on ward rounds; presents concisely"),
                Group(MsfRespondentCategory.Nurse, 13.0 / 3,
                    "Calm and kind with parents at night; hands over clearly",
                    "Leads neonatal resuscitations and explains her decisions to the nurses",
                    "Escalates early and keeps the nursing notes in step"),
            ]
            :
            [
                new MsfCategoryAggregateDto(MsfRespondentCategory.Consultant, 2, true, []),
                new MsfCategoryAggregateDto(MsfRespondentCategory.Nurse, 2, true, []),
            ];

        return new MsfCampaignAggregateReportDto(
            1, Molefe, "Default MSF", MsfCampaignState.Released, 8, 3, 8,
            "Consistently strong feedback from nursing and consultant colleagues; keep documenting escalation decisions",
            true, groups, 2, withGroups ? 2 : 0,
            [new MsfCoveredEpaDto(10, "PAED-010", "Leading", true), new MsfCoveredEpaDto(12, "PAED-012", "Communicating", true)],
            null, Sast(7, 17))
        {
            OpensOn = D,
            ClosesOn = new DateOnly(2026, 12, 13),
            ClosedOn = Sast(7, 16),
            ReleasedOn = Sast(7, 17),
            ReleasedByUserId = Smit,
            ReleasedByName = "Pieter Smit"
        };
    }

    [Fact]
    public async Task DrMolefesCampaign_PrintsR3P09AndP10_WordForWord()
    {
        var pdf = await RenderAsync(PortfolioDataFixture.Frame, msf: new MsfSectionData([MolefeCampaign()]));

        var expected = RecordSectionBoards.Lines("R3-P09", "5 · Multi-Source Feedback")
            .Concat(RecordSectionBoards.Lines("R3-P10", "Nurse · 3 responses", "6 · Audit trail"));
        RecordSectionBoards.HasRun(RecordSectionBoards.Body(pdf, PortfolioDataFixture.Frame), expected, "6 · Audit trail");
    }

    /// <summary>X06: every group withheld. No group prints; the one line says why, and never how many or which.</summary>
    [Fact]
    public async Task ACampaignWithEveryGroupWithheld_PrintsItsFactsAndTheLineOnly_R3X06()
    {
        var pdf = await RenderAsync(PortfolioDataFixture.Frame, msf: new MsfSectionData([MolefeCampaign(withGroups: false)]));
        var body = RecordSectionBoards.Body(pdf, PortfolioDataFixture.Frame);

        body.Should().Contain(RecordSectionBoards.Squeeze(
            "Coordinator narrative Consistently strong feedback from nursing and consultant colleagues; keep documenting escalation decisions " +
            "Respondent groups with fewer than 3 responses are not shown, to protect the respondents’ anonymity. 6 · Audit trail"));
        body.Should().NotContain("Consultant·").And.NotContain("Nurse·").And.NotContain("Average");
    }

    [Theory]
    [InlineData(4.0, "Average 4.0 of 5")]
    [InlineData(13.0 / 3, "Average 4.3 of 5")]
    [InlineData(1.0, "Average 1.0 of 5")]
    public void AnAverage_NamesItsScalesTop(double mean, string printed)
    {
        MsfSectionComponent.ScaleTop.Should().Be(MsfRatingScale.Default.Max(point => point.Value)).And.Be(5);
        MsfSectionComponent.Average(mean).Should().Be(printed);
    }

    /// <summary>cdS12: the loader names who released the campaign, from <c>MsfCampaign.ReviewedByUserId</c>.</summary>
    [Fact]
    public async Task TheReleaser_IsNamed_FromTheCampaignsReviewer()
    {
        await using var db = Db();
        var template = new MsfTemplate
        {
            Name = "Default MSF",
            Kind = MsfTemplateKind.Msf,
            Questions = [new MsfQuestion { Id = 1, Order = 1, Prompt = Rating, Type = MsfQuestionType.Scale, Required = true }]
        };
        var campaign = new MsfCampaign
        {
            Id = 1,
            SubjectUserId = Molefe,
            CreatedByUserId = Smit,
            CreatedOn = Sast(6, 0),
            OpensOn = D,
            ClosesOn = new DateOnly(2026, 12, 13),
            MinimumResponses = 1,
            MinimumCategoryResponses = 1,
            MinimumRespondentCategories = 1,
            State = MsfCampaignState.Released,
            ClosedOn = Sast(7, 16),
            ReleasedOn = Sast(7, 17),
            ReviewedByUserId = Smit,
            Template = template
        };
        var invitation = new MsfInvitation
        {
            RespondentCategory = MsfRespondentCategory.Consultant,
            TokenHash = "token",
            IssuedOn = Sast(6, 1),
            ExpiresOn = new DateOnly(2026, 12, 13),
            RespondedOn = Sast(7, 0)
        };
        var response = new MsfResponse
        {
            SubmittedOn = Sast(7, 0),
            Campaign = campaign,
            Invitation = invitation,
            Answers = [new MsfResponseAnswer { QuestionId = 1, ScaleValue = 4 }]
        };
        invitation.Responses.Add(response);
        campaign.Invitations.Add(invitation);
        campaign.Responses.Add(response);
        db.Set<MsfCampaign>().Add(campaign);
        db.SaveChanges();

        var data = await LoadAsync(db, Molefe);

        var report = data.Msf.Reports.Should().ContainSingle().Subject;
        report.ReleasedByUserId.Should().Be(Smit);
        report.ReleasedByName.Should().Be("Pieter Smit");
        var body = RecordSectionBoards.Body(await RenderAsync(PortfolioDataFixture.Frame, msf: data.Msf), PortfolioDataFixture.Frame);
        body.Should().Contain(RecordSectionBoards.Squeeze(
            "Default MSF · campaign #1 Window 2026-11-29 to 2026-12-13 Closed 2026-11-29 07:16 SAST Released 2026-11-29 07:17 SAST by Pieter Smit Responses 1"));
        body.Should().Contain(RecordSectionBoards.Squeeze("Consultant · 1 response " + Rating + " Average 4.0 of 5 (1 rating)"));
    }

    /// <summary>R3-D05, U04: an empty section prints its heading and its line, without the lead (which is about reports printed).</summary>
    [Fact]
    public async Task ARecordWithNoReleasedReport_PrintsTheSectionWithItsLine_AndNoLead_R3D05()
    {
        var body = RecordSectionBoards.Body(await RenderAsync(PortfolioDataFixture.Frame), PortfolioDataFixture.Frame);

        body.Should().Contain(RecordSectionBoards.Squeeze(
            "5 · Multi-Source Feedback No Multi-Source Feedback report has been released about Lerato Molefe. 6 · Audit trail"));
        body.Should().NotContain(RecordSectionBoards.Squeeze("This section holds aggregate reports only."));
    }

    [Fact]
    public void Campaigns_AreOrderedNewestReleaseFirst_ThenByIdNewestFirst()
    {
        var a = MolefeCampaign() with { CampaignId = 1 };
        var b = MolefeCampaign() with { CampaignId = 2 };
        var c = MolefeCampaign() with { CampaignId = 3, ReleasedOn = Sast(9, 0) };

        MsfSectionData.PrintOrder([a, b, c]).Select(report => report.CampaignId).Should().Equal(3, 2, 1);
    }

    [Fact]
    public async Task TheSection_IsTheSameBytesTwice_AndPrintsNoGuid()
    {
        var pdf = await PdfAssert.SameBytes(() => RenderAsync(PortfolioDataFixture.Frame, msf: new MsfSectionData([MolefeCampaign()])));
        PdfAssert.NoGuid(PdfTextLayer.Pages(pdf));
    }
}
