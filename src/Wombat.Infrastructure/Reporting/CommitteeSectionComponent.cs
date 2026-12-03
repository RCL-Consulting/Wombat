using System.Globalization;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;
using Wombat.Application.Common.Email;
using Wombat.Application.Features.CommitteeDecisions;
using Wombat.Domain.Curricula;
using Wombat.Domain.CommitteeDecisions;

namespace Wombat.Infrastructure.Reporting;

/// <summary>
/// Section 2, the committee's decisions. Lane A's (T405, flow 20; R3-P03, D02, U02, M01, M02, X05, X05b): a card per review,
/// newest first (T25), kept whole (dsS1); a review an appeal touched in three parts, the committee's decision, the appeal
/// and the appeal body's decision (T9), none struck through.
/// </summary>
internal static class CommitteeSectionComponent
{
    public const int Number = 2;
    public const string Name = "committee";
    public const string Heading = "Committee decisions";
    public const string ContentsTitle = "Committee decisions";

    /// <summary>The empty section's line (csS14, T19).</summary>
    public const string NoneRatified = "No committee review of this record has been ratified.";

    /// <summary>The lead, with the record day (A2): a review's status is a present-tense state.</summary>
    public static string Lead(DateOnly recordDay)
        => $"Each ratified review of this record, newest first, with its status on {EmailWords.Day(recordDay)} and any appeal against it.";

    /// <summary>The contents line's count: "2 reviews", "1 review", "none ratified".</summary>
    public static string ContentsCount(CommitteeSectionData data, PortfolioFrameData frame)
    {
        ArgumentNullException.ThrowIfNull(data);
        _ = frame;
        var count = data.Reviews.Count;
        return count switch
        {
            0 => "none ratified",
            1 => "1 review",
            _ => $"{count.ToString(CultureInfo.InvariantCulture)} reviews"
        };
    }

    public static void Compose(IContainer container, CommitteeSectionData data, PortfolioFrameData frame)
    {
        ArgumentNullException.ThrowIfNull(data);
        ArgumentNullException.ThrowIfNull(frame);

        // The heading and the lead never end a page alone (R3-P02's note: section 2's heading moves with the first card):
        // SectionHeading keeps them with the first card.
        container.SectionHeading(Name, $"{Number} · {Heading}", Lead(frame.RecordDay), content => content.Column(column =>
        {
            if (data.Reviews.Count == 0)
            {
                column.Item().PaddingTop(PdfSpace.Sm).Text(NoneRatified).Style(PdfType.Body);
                return;
            }

            foreach (var review in data.Reviews)
            {
                column.Item().Element(e => ComposeReview(e, review, frame.RecordDay));
            }
        }));
    }

    /// <summary>
    /// Who was recorded as present when the review's current decision was taken, in T25's order, or null when nobody was
    /// recorded (T165). <see cref="PresentLine(IEnumerable{CommitteeDecisionAttendee}, IReadOnlyDictionary{string, string})" />.
    /// </summary>
    internal static string? PresentLine(CommitteeReview review, IReadOnlyDictionary<string, string> attendeeNames)
    {
        ArgumentNullException.ThrowIfNull(review);
        return review.GetCurrentDecision() is { } decision ? PresentLine(decision.Attendees, attendeeNames) : null;
    }

    /// <summary>
    /// Who sat for one decision, by name (T165): the chair first, then the members by display name, then the external
    /// members by display name (csS17, T25; T370's order), ties by user id: "Thandi Zulu (chair), David Naidoo, Sarah Botha,
    /// John van Rensburg (external)". Null when nobody was recorded.
    /// </summary>
    /// <remarks>
    /// A name the map does not hold prints as the id, which is what a reader is shown for a person with no name on record
    /// elsewhere (T142); a blank would read as nobody.
    /// </remarks>
    internal static string? PresentLine(IEnumerable<CommitteeDecisionAttendee> attendees, IReadOnlyDictionary<string, string> attendeeNames)
    {
        ArgumentNullException.ThrowIfNull(attendees);
        ArgumentNullException.ThrowIfNull(attendeeNames);
        var named = attendees
            .Select(attendee => (attendee.Role, attendee.UserId, Name: attendeeNames.GetValueOrDefault(attendee.UserId, attendee.UserId)))
            .OrderBy(attendee => RoleOrder(attendee.Role))
            .ThenBy(attendee => attendee.Name, ReportOrder.Text)
            .ThenBy(attendee => attendee.UserId, StringComparer.Ordinal)
            .Select(attendee => attendee.Role switch
            {
                DecisionPanelMemberRole.Chair => $"{attendee.Name} (chair)",
                DecisionPanelMemberRole.External => $"{attendee.Name} (external)",
                _ => attendee.Name
            })
            .ToList();
        return named.Count == 0 ? null : string.Join(", ", named);

        static int RoleOrder(DecisionPanelMemberRole role) => role switch
        {
            DecisionPanelMemberRole.Chair => 0,
            DecisionPanelMemberRole.Member => 1,
            _ => 2
        };
    }

    /// <summary>"13: STAR #6, #7, …, #18" (S4), or "None".</summary>
    internal static string StarsIssuedLine(IReadOnlyList<int> stars)
        => stars.Count == 0
            ? "None"
            : string.Create(CultureInfo.InvariantCulture, $"{stars.Count}: STAR {string.Join(", ", stars.Select(id => $"#{id}"))}");

    /// <summary>"2026-11-29 at 08:02 SAST by Thandi Zulu (chair)" (S9).</summary>
    internal static string RatifiedLine(DateTime ratifiedOnUtc, string? ratifiedBy)
        => ratifiedBy is null ? EmailWords.DayAtTime(ratifiedOnUtc) : $"{EmailWords.DayAtTime(ratifiedOnUtc)} by {ratifiedBy}";

    /// <summary>
    /// The appeal's lines, in order (T9, T10, csS6, cdN8): who lodged it and when, the reason as written, then what became
    /// of it on the record day: undecided; dismissed; or remitted, with what replaced what and who resolved it.
    /// </summary>
    internal static IReadOnlyList<(string? Label, string Text)> AppealLines(
        CommitteeAppealView appeal,
        CommitteeDecisionView? committee,
        CommitteeDecisionView? appealBody,
        DateOnly recordDay)
    {
        ArgumentNullException.ThrowIfNull(appeal);
        var lines = new List<(string? Label, string Text)>
        {
            (null, $"Lodged {EmailWords.DayAtTime(appeal.LodgedOnUtc)} by {appeal.LodgedBy}."),
            ("Reason:", appeal.Reason)
        };

        switch (appeal.Outcome)
        {
            case null:
                lines.Add((null, $"The appeal body has not decided it on {EmailWords.Day(recordDay)}."));
                break;
            case CommitteeAppealOutcome.Remitted:
                // AppealOutcomeLabel's words with the moment after the outcome's name (cdN8): "Remitted 2026-11-29 at 07:43
                // SAST: the appeal body replaces the decision."
                var name = CommitteeDecisionWording.AppealOutcomeName(CommitteeAppealOutcome.Remitted);
                var rest = CommitteeDecisionWording.AppealOutcomeLabel(CommitteeAppealOutcome.Remitted)[name.Length..];
                lines.Add((null, appeal.ResolvedOnUtc is { } resolvedOn
                    ? $"{name} {EmailWords.DayAtTime(resolvedOn)}{rest}."
                    : $"{name}{rest}."));
                lines.Add((null, $"{CommitteeDecisionWording.Replaces(appealBody?.Category, committee?.Category)}."));
                if (appeal.ResolvedBy is { } resolvedBy)
                {
                    lines.Add((null, $"Resolved by {resolvedBy}."));
                }

                break;
            default:
                lines.Add((null, $"{CommitteeDecisionWording.AppealOutcomeLabel(appeal.Outcome.Value)}."));
                break;
        }

        return lines;
    }

    /// <summary>"Satisfactory with Observations, from the appeal body, 2026-11-29" (csS6): which decision stands.</summary>
    internal static string StandingDecisionLine(CommitteeDecisionView appealBody, DateTime? resolvedOnUtc)
    {
        ArgumentNullException.ThrowIfNull(appealBody);
        var outcome = CommitteeDecisionWording.OutcomeLabel(appealBody.Category);
        return resolvedOnUtc is { } resolvedOn
            ? $"{outcome}, from the appeal body, {EmailWords.Day(ProgrammeCalendar.DateOf(DateTime.SpecifyKind(resolvedOn, DateTimeKind.Utc)))}"
            : $"{outcome}, from the appeal body";
    }

    private static void ComposeReview(IContainer container, CommitteeReviewView review, DateOnly recordDay)
    {
        container.Card().Column(column =>
        {
            column.Item().SemanticHeading3().Text(string.Create(CultureInfo.InvariantCulture, $"{review.TypeLine} · review #{review.Id}")).Style(PdfType.H3);

            var appeal = review.Appeal;
            var head = new List<(string, string)> { ("Status", CommitteeDecisionWording.StateLabel(review.State)) };
            if (appeal is null)
            {
                // A review no appeal touched: one block, its decision first (R3-P03).
                head.AddRange(DecisionFields(review.Decision, present: false));
                head.AddRange(SittingFields(review));
                head.AddRange(RatificationFields(review, review.Decision));
                column.Item().Element(e => RecordFields.Compose(e, head));
                return;
            }

            if (review.AppealBodyDecision is { } standing)
            {
                head.Add(("Standing decision", StandingDecisionLine(standing, appeal.ResolvedOnUtc)));
            }

            head.AddRange(SittingFields(review));
            column.Item().Element(e => RecordFields.Compose(e, head));

            column.Item().CardPart().Column(part =>
            {
                part.Item().SemanticHeading4().Text("The committee’s decision").Style(PdfType.H4);
                var fields = DecisionFields(review.Decision, present: false).Concat(RatificationFields(review, review.Decision)).ToList();
                part.Item().Element(e => RecordFields.Compose(e, fields));
            });

            column.Item().CardPart().Column(part =>
            {
                part.Item().SemanticHeading4().Text("The appeal").Style(PdfType.H4);
                part.Item().PaddingTop(PdfSpace.Half).Column(lines =>
                {
                    lines.Spacing(PdfSpace.Xs);
                    foreach (var (label, text) in AppealLines(appeal, review.Decision, review.AppealBodyDecision, recordDay))
                    {
                        lines.Item().Text(line =>
                        {
                            line.DefaultTextStyle(PdfType.Body);
                            if (label is not null)
                            {
                                line.Span(label).SemiBold();
                                line.Span(" ");
                            }

                            line.Span(text);
                        });
                    }
                });
            });

            if (review.AppealBodyDecision is { } appealBody)
            {
                column.Item().CardPart().Column(part =>
                {
                    part.Item().SemanticHeading4().Text("The appeal body’s decision").Style(PdfType.H4);
                    var fields = DecisionFields(appealBody, present: true).ToList();
                    part.Item().Element(e => RecordFields.Compose(e, fields));
                });
            }
        });
    }

    /// <summary>Decision, Rationale, Conditions (when recorded), and Present with <paramref name="present" />.</summary>
    private static IEnumerable<(string, string)> DecisionFields(CommitteeDecisionView? decision, bool present)
    {
        if (decision is null)
        {
            yield break;
        }

        yield return ("Decision", CommitteeDecisionWording.OutcomeLabel(decision.Category));
        yield return ("Rationale", decision.Rationale);
        if (!string.IsNullOrWhiteSpace(decision.Conditions))
        {
            yield return ("Conditions", decision.Conditions);
        }

        if (present && decision.Present is { } who)
        {
            yield return ("Present", who);
        }
    }

    private static IEnumerable<(string, string)> SittingFields(CommitteeReviewView review)
    {
        yield return ("Panel", review.PanelName);
        yield return ("Review period", $"{EmailWords.Day(review.ReviewPeriodFrom)} to {EmailWords.Day(review.ReviewPeriodTo)}");
        yield return ("Scheduled", EmailWords.Day(review.ScheduledOn));

        // T170: only where the snapshot froze one, so a record without a self-assessment prints as before.
        if (review.SelfAssessment is { } selfAssessment)
        {
            yield return (SelfAssessmentLabel, selfAssessment);
        }
    }

    /// <summary>The card's label for the self-assessment the review read (T170).</summary>
    internal const string SelfAssessmentLabel = "Self-assessment";

    /// <summary>
    /// The self-assessment a review's snapshot froze, as its card prints it (T170): "Self-Assessment and Learning Plan
    /// (Paediatrics) #41 · Signed off · dated 2026-06-30 · Mentor: Thandi Zulu", each part only where the line holds it.
    /// The state is the one frozen when the review started, not the activity's state today. Who signed it off is named by
    /// <paramref name="signOffLabel" />, the form's own label for them, else "Signed off by".
    /// </summary>
    internal static string SelfAssessmentLine(CommitteeEvidence line, IReadOnlyDictionary<string, string> names, string? signOffLabel = null)
    {
        ArgumentNullException.ThrowIfNull(line);
        ArgumentNullException.ThrowIfNull(names);

        var parts = new List<string> { line.SourceLabel };
        if ((line.SourceStateLabel ?? line.SourceState) is { Length: > 0 } state)
        {
            parts.Add(state);
        }

        if (line.ObservedOn is { } dated)
        {
            parts.Add($"dated {EmailWords.Day(dated)}");
        }

        if (!string.IsNullOrEmpty(line.AssessorUserId))
        {
            var name = names.GetValueOrDefault(line.AssessorUserId, line.AssessorUserId);
            parts.Add(string.IsNullOrWhiteSpace(signOffLabel) ? $"Signed off by {name}" : $"{signOffLabel}: {name}");
        }

        return string.Join(" · ", parts);
    }

    /// <summary>Present (the ratified decision's sitting), Ratified, STARs issued.</summary>
    private static IEnumerable<(string, string)> RatificationFields(CommitteeReviewView review, CommitteeDecisionView? decision)
    {
        if (decision?.Present is { } present)
        {
            yield return ("Present", present);
        }

        if (review.RatifiedOnUtc is { } ratifiedOn)
        {
            yield return ("Ratified", RatifiedLine(ratifiedOn, review.RatifiedBy));
        }

        yield return ("STARs issued", StarsIssuedLine(review.StarsIssued));
    }

    /// <summary>
    /// The review's type as the portfolio prints it: "Formative check-in" for a formative review, which decides nothing
    /// whatever its stored type, else the type's own label (T361, review R1; T309 item 2).
    /// </summary>
    internal static string TypeLine(CommitteeReview review)
        => CommitteeDecisionWording.ReviewTypeLabel(review.ReviewType, review.IsFormative);

    /// <summary>
    /// The decision's outcome as the portfolio prints it: its progression category in words, or, for an entrustment-only
    /// review's decision, which records none, that it decided entrustment only (T131 slice 5). Never a blank.
    /// </summary>
    internal static string DecisionLine(CommitteeDecision decision)
        => CommitteeDecisionWording.OutcomeLabel(decision.Category);
}
