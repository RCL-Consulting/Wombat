using System.Security.Claims;
using System.Text.RegularExpressions;
using Bunit;
using Bunit.TestDoubles;
using FluentAssertions;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Wombat.Application.Features.CommitteeDecisions;
using Wombat.Application.Features.Curricula.Quota;
using Wombat.Domain.CommitteeDecisions;
using Wombat.Domain.Identity;
using Wombat.Web.Components.Pages.CommitteeDecisions;
using Wombat.Web.Services;

namespace Wombat.Web.Tests.CommitteeDecisions;

/// <summary>
/// The schedule page asks for the period the review sits for (T131, Decision 4): choosing it fills the evidence window,
/// which stays editable, and the page previews the agenda the planner will give the review, in the aside's one live
/// region (T364, S6). Until a period is chosen there is none (C4), and the six offered are Decisions due's (M5).
/// </summary>
public sealed partial class ReviewsScheduleAgendaPreviewTests : TestContext
{
    private const int Panel = 10;

    private readonly RecordingSender _sender = new();
    private readonly CommitteeReviewPeriodOptionDto _current = CommitteeReviewPeriods.Current(QuotaCalendar.Today());

    public ReviewsScheduleAgendaPreviewTests()
    {
        var auth = this.AddTestAuthorization();
        auth.SetAuthorized("coordinator@test");
        auth.SetRoles(WombatRoles.Coordinator);
        auth.SetClaims(new Claim(ClaimTypes.NameIdentifier, "coordinator-a"));

        Services.AddSingleton<IScopedSender>(_sender);
        Services.AddSingleton(TimeProvider.System);
        _sender
            .On<ListDecisionPanelsQuery>(_ => new[]
            {
                new DecisionPanelSummaryDto(Panel, "General CCC", DecisionPanelScope.Institution, 1, null, 3)
            })
            .On<GetCommitteeReviewsAccessQuery>(_ => new CommitteeReviewsAccessDto(MaySchedule: true, TraineeNote: null))
            .On<GetSchedulingSeatQuery>(_ => null)
            .On<ListSchedulableTraineesQuery>(_ => new[] { new SchedulableTraineeDto("paeds-a", "Palesa Paeds") })
            .On<PreviewCommitteeAgendaQuery>(query => Preview(query.AcademicYear, query.Semester))
            .On<ScheduleCommitteeReviewCommand>(command => new CommitteeReviewListItemDto(
                77, command.TraineeUserId, command.PanelId, "General CCC",
                command.ReviewPeriodFrom, command.ReviewPeriodTo, command.ScheduledOn,
                CommitteeReviewState.Scheduled, null, null)
            {
                AcademicYear = command.AcademicYear,
                Semester = command.Semester
            });
    }

    [Fact]
    public void ThePeriod_StartsEmpty_OffersDecisionsDuesSix_AndChoosingOneFillsTheEvidenceWindow()
    {
        var cut = RenderForm();

        cut.Find("#review-period").GetAttribute("value").Should().BeNullOrEmpty("C4: nothing is chosen for the reader");
        cut.Find("#review-from").GetAttribute("value").Should().BeNullOrEmpty();
        cut.FindAll("#review-period option").Select(option => option.GetAttribute("value"))
            .Should().Equal(new[] { string.Empty }.Concat(CommitteeReviewPeriods.Around(QuotaCalendar.Today()).Select(period => period.Key)));

        cut.Find("#review-period").Change(_current.Key);

        cut.Find("#review-from").GetAttribute("value").Should().Be(_current.WindowFrom.ToString("yyyy-MM-dd"));
        cut.Find("#review-to").GetAttribute("value").Should().Be(_current.WindowTo.ToString("yyyy-MM-dd"));
    }

    [Fact]
    public void ChoosingAnotherPeriod_FillsItsWindow_WhichStaysEditable()
    {
        var cut = RenderForm();
        var earliest = CommitteeReviewPeriods.Around(QuotaCalendar.Today())[0];

        cut.Find("#review-period").Change(earliest.Key);

        cut.Find("#review-from").GetAttribute("value").Should().Be(earliest.WindowFrom.ToString("yyyy-MM-dd"));
        cut.Find("#review-to").GetAttribute("value").Should().Be(earliest.WindowTo.ToString("yyyy-MM-dd"));

        cut.Find("#review-from").Change(earliest.WindowFrom.AddDays(14).ToString("yyyy-MM-dd"));
        cut.Find("#review-from").GetAttribute("value").Should().Be(earliest.WindowFrom.AddDays(14).ToString("yyyy-MM-dd"));
    }

    [Fact]
    public void ThePreview_IsAskedForThePanelTraineeAndPeriod_AndSaysWhatTheReviewWillDecide()
    {
        var cut = RenderForm();

        ChoosePanelAndTrainee(cut);

        var query = _sender.Received.OfType<PreviewCommitteeAgendaQuery>().Last();
        (query.TraineeUserId, query.PanelId, query.AcademicYear, query.Semester)
            .Should().Be(("paeds-a", Panel, _current.AcademicYear, _current.Semester));

        var preview = Text(cut.Find("#agenda-preview"));
        var period = $"{_current.AcademicYear} S{_current.Semester}";
        preview.Should().Contain($"2 EPAs will be on the agenda for {period}.")
            .And.Contain("PAED-001 is due at this sitting.")
            .And.NotContain("defer")
            .And.Contain("PAED-003 — Paediatric ward round · Due by year end")
            .And.Contain("PAED-004 and PAED-005 are decided by Neonatal CCC: schedule them separately.")
            .And.Contain("Already decided in this window, so not on the agenda: PAED-006.");
    }

    [Fact]
    public void EpasAStarAlreadyDecided_AreNamedAlreadyDecidedInThisWindow_AndAreNotOnTheAgenda()
    {
        // T215: the planner leaves off an EPA a STAR already decided in its window, whether or not an agenda line records
        // that STAR, and the preview names it.
        _sender.On<PreviewCommitteeAgendaQuery>(query => Preview(query.AcademicYear, query.Semester) with
        {
            Lines = [Line(3, "PAED-003", "Paediatric ward round", closing: false, CommitteeAgendaLineStatus.DueByYearEnd, $"{query.AcademicYear}")],
            DecidedInWindow = ["PAED-001", "PAED-002", "PAED-006"]
        });
        var cut = RenderForm();

        ChoosePanelAndTrainee(cut);

        var preview = Text(cut.Find("#agenda-preview"));
        preview.Should().Contain($"1 EPA will be on the agenda for {_current.AcademicYear} S{_current.Semester}.")
            .And.Contain("Already decided in this window, so not on the agenda: PAED-001, PAED-002 and PAED-006.")
            .And.NotContain("due at this sitting");
        cut.FindAll("#agenda-preview li").Select(item => Text(item)).Should().ContainSingle()
            .Which.Should().StartWith("PAED-003");
        Text(cut.Find("#agenda-preview-summary")).Should().NotContain("Already decided", "only the opening sentences are live");
    }

    [Fact]
    public void WhereAStarAlreadyDecidedEveryEpaDue_TheLiveSentenceSaysSo_NotThatNoneIsDue()
    {
        // T215 review: the note naming them is outside the live region, so the live sentence must not say the period asks
        // nothing of this panel.
        _sender.On<PreviewCommitteeAgendaQuery>(query => Preview(query.AcademicYear, query.Semester) with
        {
            Lines = [],
            DecidedInWindow = ["PAED-001", "PAED-002"]
        });
        var cut = RenderForm();
        var period = $"{_current.AcademicYear} S{_current.Semester}";

        ChoosePanelAndTrainee(cut, until: "already decided in its window");

        Text(cut.Find("#agenda-preview-summary")).Should().Be(
            $"Every EPA this panel decides that is due for {period} is already decided in its window, so the review will " +
            "have nothing on its agenda.");
        Text(cut.Find("#agenda-preview")).Should().Contain(
            "Already decided in this window, so not on the agenda: PAED-001 and PAED-002.");

        CommitteeAgendaText.PreviewSentences(new CommitteeAgendaPreviewDto(2026, 2, "2026 S2", true, [], [], []))
            .Should().Equal(["No EPA this panel decides is due for 2026 S2."], "with nothing decided, none is due");
    }

    [Fact]
    public void OnlyThePreviewsSummary_IsALiveRegion()
    {
        // A screen reader hears what changed when a choice changes the preview, not every optional line and note again:
        // one narrow live region, with no role="alert" inside it (T364, S6).
        var cut = RenderForm();
        ChoosePanelAndTrainee(cut);

        var live = cut.FindAll("#agenda-preview [aria-live]").Should().ContainSingle().Subject;
        live.Id.Should().Be("agenda-preview-summary");
        live.GetAttribute("aria-live").Should().Be("polite");
        live.ClassList.Should().Contain("agenda-live");
        live.QuerySelectorAll("[role]").Should().BeEmpty();
        Text(live).Should().Contain("will be on the agenda").And.Contain("is due at this sitting")
            .And.NotContain("Due by year end").And.NotContain("schedule them separately");
        cut.Find("#agenda-preview").HasAttribute("role").Should().BeFalse();
        cut.Find("#agenda-preview h2").TextContent.Should().Be("Agenda", "C10: an h2 for the section");
    }

    [Fact]
    public void AFormativeReview_PreviewsNoAgenda()
    {
        var cut = RenderForm();
        ChoosePanelAndTrainee(cut);

        cut.Find("#review-type-Formative").Change(true);

        Text(cut.Find("#agenda-preview")).Should().Be("Agenda A formative review carries no agenda: it decides no EPA.");
    }

    [Fact]
    public void Scheduling_SendsTheChosenPeriod()
    {
        var cut = RenderForm();
        var earliest = CommitteeReviewPeriods.Around(QuotaCalendar.Today())[0];
        ChoosePanelAndTrainee(cut);
        cut.Find("#review-period").Change(earliest.Key);

        cut.Find("#review-panel").Closest("form")!.Submit();
        cut.WaitForState(() => _sender.Received.OfType<ScheduleCommitteeReviewCommand>().Any());

        var command = _sender.Received.OfType<ScheduleCommitteeReviewCommand>().Should().ContainSingle().Subject;
        (command.AcademicYear, command.Semester).Should().Be((earliest.AcademicYear, earliest.Semester));
        (command.ReviewPeriodFrom, command.ReviewPeriodTo).Should().Be((earliest.WindowFrom, earliest.WindowTo));
    }

    // ---- Six full months of training (T430) --------------------------------------------------------------------------

    [Fact]
    public void ASittingBeforeSixFullMonths_SaysNoEpaWillBeOnTheAgenda_AndWhy_AndOffersTheBox()
    {
        _sender.On<PreviewCommitteeAgendaQuery>(query => query.AssessBeforeSixMonths
            ? Preview(query.AcademicYear, query.Semester) with { SixMonthsEndOn = new DateOnly(2026, 7, 14) }
            : Preview(query.AcademicYear, query.Semester) with
            {
                Lines = [],
                SixMonthsEndOn = new DateOnly(2026, 7, 14),
                HeldBackBeforeSixMonths = 2
            });
        var cut = RenderForm();

        ChoosePanelAndTrainee(cut, until: "six months of training");

        cut.FindAll("#agenda-preview-summary p").Select(Text).Should().Equal(
            "No EPA will be on the agenda.",
            "This trainee starts being assessed at the first sitting after 2026-07-14: six months of training, as the " +
            "College requires.");
        cut.Find("#agenda-preview-summary p").ClassList.Should().Contain("agenda-count");
        var box = cut.Find("#review-by-hand");
        box.GetAttribute("type").Should().Be("checkbox");
        box.HasAttribute("checked").Should().BeFalse();
        Text(cut.Find("label[for='review-by-hand']")).Should().Be("Put the EPAs due on the agenda anyway");
        box.GetAttribute("aria-describedby").Should().Be("review-by-hand-help");
        Text(cut.Find("#review-by-hand-help")).Should().Be(
            "Each line will tell the committee it was added before six months of training.");
        cut.Find("#agenda-preview-summary").QuerySelector("#review-by-hand").Should().BeNull("the box is outside the live region");

        box.Change(true);
        cut.WaitForState(() => cut.Find("#agenda-preview-summary").TextContent.Contains("will be on the agenda for"));

        _sender.Received.OfType<PreviewCommitteeAgendaQuery>().Last().AssessBeforeSixMonths.Should().BeTrue();
        cut.Find("#review-by-hand").HasAttribute("checked").Should().BeTrue("the box stays, ticked, so it can be cleared");
        Text(cut.Find("#agenda-preview")).Should().Contain(
            "Put on the agenda by hand: this trainee's six months of training end on 2026-07-14, so each line will tell " +
            "the committee it was added before them.");

        cut.Find("#review-panel").Closest("form")!.Submit();
        cut.WaitForState(() => _sender.Received.OfType<ScheduleCommitteeReviewCommand>().Any());
        _sender.Received.OfType<ScheduleCommitteeReviewCommand>().Should().ContainSingle()
            .Which.AssessBeforeSixMonths.Should().BeTrue();
    }

    [Fact]
    public void ThePreview_IsReadOnTheSittingsDay_AndAgainWhenItChanges()
    {
        var cut = RenderForm();
        ChoosePanelAndTrainee(cut);
        cut.FindAll("#review-by-hand").Should().BeEmpty("the sitting is after six months: nothing is held back");

        cut.Find("#review-scheduled").Change("2026-07-14");
        cut.WaitForState(() => _sender.Received.OfType<PreviewCommitteeAgendaQuery>().Last().SittingOn == new DateOnly(2026, 7, 14));

        cut.Find("#review-panel").Closest("form")!.Submit();
        cut.WaitForState(() => _sender.Received.OfType<ScheduleCommitteeReviewCommand>().Any());
        _sender.Received.OfType<ScheduleCommitteeReviewCommand>().Should().ContainSingle()
            .Which.AssessBeforeSixMonths.Should().BeFalse("nothing was asked for by hand");
    }

    [Fact]
    public void TheBox_IsClearedWhenTheTraineeChanges_NotWhenTheDayDoes()
    {
        _sender
            .On<ListSchedulableTraineesQuery>(_ => new[]
            {
                new SchedulableTraineeDto("paeds-a", "Palesa Paeds"), new SchedulableTraineeDto("paeds-b", "Bongani Paeds")
            })
            .On<PreviewCommitteeAgendaQuery>(query => Preview(query.AcademicYear, query.Semester) with
            {
                Lines = query.AssessBeforeSixMonths ? Preview(query.AcademicYear, query.Semester).Lines : [],
                SixMonthsEndOn = new DateOnly(2026, 7, 14),
                HeldBackBeforeSixMonths = query.AssessBeforeSixMonths ? 0 : 2
            });
        var cut = RenderForm();
        ChoosePanelAndTrainee(cut, until: "six months of training");

        cut.Find("#review-by-hand").Change(true);
        cut.WaitForState(() => _sender.Received.OfType<PreviewCommitteeAgendaQuery>().Last().AssessBeforeSixMonths);

        cut.Find("#review-scheduled").Change("2026-07-10");
        cut.WaitForState(() => _sender.Received.OfType<PreviewCommitteeAgendaQuery>().Last().SittingOn == new DateOnly(2026, 7, 10));
        _sender.Received.OfType<PreviewCommitteeAgendaQuery>().Last().AssessBeforeSixMonths.Should().BeTrue("a day's change keeps it");
        cut.Find("#review-by-hand").HasAttribute("checked").Should().BeTrue();

        cut.Find("#review-trainee").Change("paeds-b");
        cut.WaitForState(() => _sender.Received.OfType<PreviewCommitteeAgendaQuery>().Last().TraineeUserId == "paeds-b");
        _sender.Received.OfType<PreviewCommitteeAgendaQuery>().Last().AssessBeforeSixMonths.Should().BeFalse("another trainee starts unticked");
        cut.Find("#review-by-hand").HasAttribute("checked").Should().BeFalse();
    }

    [Fact]
    public void WhileTheAgendaIsReadAgain_CreateSendsNothing()
    {
        var cut = RenderForm();
        ChoosePanelAndTrainee(cut);
        var gate = new TaskCompletionSource();
        _sender.PreviewGate = gate.Task;

        cut.Find("#review-scheduled").Change("2026-07-10");
        var create = cut.Find("button[type='submit']");
        create.GetAttribute("aria-disabled").Should().Be("true");
        cut.Find("#review-panel").Closest("form")!.Submit();
        _sender.Received.OfType<ScheduleCommitteeReviewCommand>().Should().BeEmpty();

        gate.SetResult();
        cut.WaitForState(() => cut.Find("button[type='submit']").GetAttribute("aria-disabled") is null);
        cut.Find("#review-panel").Closest("form")!.Submit();
        cut.WaitForState(() => _sender.Received.OfType<ScheduleCommitteeReviewCommand>().Any());
    }

    // ---- Fixture ------------------------------------------------------------------------------------------------------

    private IRenderedComponent<ScheduleReview> RenderForm()
    {
        var cut = RenderComponent<ScheduleReview>();
        cut.WaitForState(() => cut.FindAll("#review-period").Count == 1);
        return cut;
    }

    private void ChoosePanelAndTrainee(IRenderedComponent<ScheduleReview> cut, string until = "will be on the agenda")
    {
        if (string.IsNullOrEmpty(cut.Find("#review-period").GetAttribute("value")))
        {
            cut.Find("#review-period").Change(_current.Key);
        }

        cut.Find("#review-panel").Change(Panel.ToString());
        cut.WaitForState(() => cut.FindAll("select#review-trainee option[value='paeds-a']").Count == 1);
        cut.Find("#review-trainee").Change("paeds-a");
        cut.WaitForState(() => cut.Find("#agenda-preview").TextContent.Contains(until));
    }

    private static CommitteeAgendaPreviewDto Preview(int year, int semester)
    {
        var label = $"{year} S{semester}";
        return new CommitteeAgendaPreviewDto(
            year,
            semester,
            label,
            true,
            [
                Line(1, "PAED-001", "Acute admission", closing: true, CommitteeAgendaLineStatus.Due, label),
                Line(3, "PAED-003", "Paediatric ward round", closing: false, CommitteeAgendaLineStatus.DueByYearEnd, $"{year}")
            ],
            [
                new CommitteeAgendaElsewhereDto(4, "PAED-004", "Newborn", 11, "Neonatal CCC", label, CommitteeAgendaElsewhereStatus.NotYetDecided),
                new CommitteeAgendaElsewhereDto(5, "PAED-005", "Sick newborn", 11, "Neonatal CCC", label, CommitteeAgendaElsewhereStatus.NotYetDecided)
            ],
            ["PAED-006"]);
    }

    private static CommitteeAgendaLineDto Line(
        int epaId, string code, string title, bool closing, CommitteeAgendaLineStatus status, string window)
        => new(0, epaId, code, title, CommitteeAgendaLineOrigin.Cadence, 2026, 1, window, closing, false,
            CommitteeAgendaLineState.Due, status, false, false, null, 0);

    private static string Text(AngleSharp.Dom.IElement element) => Whitespace().Replace(element.TextContent, " ").Trim();

    [GeneratedRegex(@"\s+")]
    private static partial Regex Whitespace();

    /// <summary>Answers what a test registers, records every request, and refuses anything unregistered.</summary>
    private sealed class RecordingSender : IScopedSender
    {
        private readonly Dictionary<Type, Func<object, object?>> _answers = [];

        public List<object> Received { get; } = [];

        /// <summary>When set, a preview waits for it before it is answered: the agenda is being read.</summary>
        public Task? PreviewGate { get; set; }

        public RecordingSender On<TRequest>(Func<TRequest, object?> answer)
        {
            _answers[typeof(TRequest)] = request => answer((TRequest)request);
            return this;
        }

        public async Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default)
        {
            if (request is PreviewCommitteeAgendaQuery && PreviewGate is { } gate)
            {
                await gate;
            }

            return (TResponse)Answer(request)!;
        }

        public Task Send(IRequest request, CancellationToken cancellationToken = default)
        {
            Answer(request);
            return Task.CompletedTask;
        }

        private object? Answer(object request)
        {
            Received.Add(request);

            return _answers.TryGetValue(request.GetType(), out var answer)
                ? answer(request)
                : throw new NotSupportedException($"Unhandled request: {request.GetType().Name}");
        }
    }
}
