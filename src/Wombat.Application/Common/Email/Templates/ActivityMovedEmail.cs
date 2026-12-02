namespace Wombat.Application.Common.Email.Templates;

/// <summary>
/// The mail an activity's move sends (T320, D58, flow 19 R3-A01 to A05): <see cref="BuildRequest" /> to the nominee the move
/// (or a create that is the filing, Q16) hands it to, and <see cref="BuildMoved" /> to the subject when someone else moved
/// it. Whom it goes to is <c>MoveRecipients</c>' decision, never this template's.
/// </summary>
/// <remarks>
/// It says who moved what, when, from which state to which, and links to the activity. It carries no free text: no note,
/// no decline's or return's reason, no form answer (T101, D58). A move that requires a note says only that one was left
/// ("‹Actor› left a note: read it on its page."), never what it says. Every state and move is named by the pinned
/// workflow's label, never its key (T220).
/// </remarks>
public static class ActivityMovedEmail
{
    /// <summary>To the person the move names: "‹Actor› asks you: ‹type› · ‹EPA›" (R3-A01, A05, X02).</summary>
    /// <param name="activityUrl">The activity's page, <see cref="MailRoutes.Activity" />, under the configured base URL.</param>
    public static EmailMessage BuildRequest(
        string toEmail,
        ActivityMoveEmailContent content,
        ActivityRequestKind kind,
        string activityUrl)
    {
        ArgumentNullException.ThrowIfNull(content);

        var actor = content.ActorName;
        var type = content.ActivityTypeName;
        var moves = MovesSentence(content.ReaderMoves);

        // flow 19 R3-A01 "submitted", R3-A05 "filed" (Q16), and build-contracts § 6 row 4 for a move whose key is not
        // `submit` (none in the seeds; a builder-authored type).
        var how = kind switch
        {
            ActivityRequestKind.Filed => $"{actor} filed {Article(type)} {type} on {EmailWords.DayAtTime(content.OccurredOnUtc)}",
            ActivityRequestKind.Submitted => $"{actor} submitted {Article(type)} {type} on {EmailWords.DayAtTime(content.OccurredOnUtc)}",
            _ => $"{actor} chose {content.MoveLabel} on {EmailWords.DayAtTime(content.OccurredOnUtc)}"
        };

        var body = new List<EmailBlock>
        {
            EmailParagraph.Of(kind == ActivityRequestKind.Reassigned
                ? $"{actor} reassigned {Article(type)} {type} to you on {EmailWords.DayAtTime(content.OccurredOnUtc)}. It is {content.ToStateLabel}, in your Activity inbox."
                : $"{how} and named you. It is now {content.ToStateLabel}, in your Activity inbox.")
        };
        if (moves is not null)
        {
            body.Add(EmailParagraph.Of(moves));
        }

        AddFacts(body, content);

        // build-contracts § 6 row 3: with no move of the reader's own, the preheader stops at the inbox.
        var preheader = content.ReaderMoves.Count == 0
            ? $"{content.ToStateLabel}. It is in your Activity inbox."
            : $"{content.ToStateLabel}. It is in your Activity inbox: {EmailWords.OrList(content.ReaderMoves)}.";

        var document = new EmailDocument(
            Subject: $"{actor} asks you: {TypeAndEpa(content)}",
            Preheader: preheader,
            Heading: "A request waits for you",
            Greeting: null,
            Body: body,
            Action: new EmailAction($"Open the {type}", activityUrl, OneTime: false),
            AfterAction: [],
            Footer: new EmailFooter(
                EmailParagraph.Of($"You got this email because {actor} named you on this request."),
                // N3: a mover the directory cannot name is "Someone", and there is nobody to ask (as K15's coordinator).
                actor == EmailWords.Unnamed ? null : EmailParagraph.Of($"Questions about it: ask {actor}."),
                OptOutUrl: null));

        return Message(toEmail, document, ["activity", "activity-request"]);
    }

    /// <summary>To the subject someone else moved an activity for: "Your ‹type› · ‹EPA› moved to ‹State›" (R3-A02 to A04).</summary>
    /// <param name="activityUrl">The activity's page, <see cref="MailRoutes.Activity" />, under the configured base URL.</param>
    public static EmailMessage BuildMoved(string toEmail, ActivityMoveEmailContent content, string activityUrl)
    {
        ArgumentNullException.ThrowIfNull(content);

        var actor = content.ActorName;
        var type = content.ActivityTypeName;
        var to = content.ToStateLabel;

        var body = new List<EmailBlock>
        {
            EmailParagraph.Of(
                $"{actor} chose {content.MoveLabel} on {EmailWords.DayAtTime(content.OccurredOnUtc)}: {content.FromStateLabel} → {to}."),
            // T10 with K5: a note is never quoted, only said to exist, and only where the move requires one.
            EmailParagraph.Of(content.RequiresNote ? $"{actor} left a note: read it on its page." : "Read it on its page.")
        };
        if (MovesSentence(content.ReaderMoves) is { } moves)
        {
            body.Add(EmailParagraph.Of(moves));
        }

        AddFacts(body, content);

        var document = new EmailDocument(
            Subject: $"Your {TypeAndEpa(content)} moved to {to}",
            Preheader: $"{actor} chose {content.MoveLabel}. Read it on its page.",
            Heading: $"Your {type} moved to {to}",
            Greeting: null,
            Body: body,
            Action: new EmailAction($"Open the {type}", activityUrl, OneTime: false),
            AfterAction: [],
            Footer: new EmailFooter(
                EmailParagraph.Of($"You got this email because {actor} moved an activity of yours."),
                Ask: null,
                OptOutUrl: null));

        return Message(toEmail, document, ["activity", "activity-moved"]);
    }

    /// <summary>
    /// To the person a reassignment took a request from (T359): "‹type› · ‹EPA› is no longer with you". It does not name
    /// whom it went to, and carries no link: the request is no longer theirs to open.
    /// </summary>
    /// <param name="subjectName">Whose request it is, "Nomsa Mahlangu".</param>
    public static EmailMessage BuildReassignedAway(string toEmail, ActivityMoveEmailContent content, string subjectName)
    {
        ArgumentNullException.ThrowIfNull(content);

        var actor = content.ActorName;
        var type = content.ActivityTypeName;
        var body = new List<EmailBlock>
        {
            EmailParagraph.Of(
                $"{actor} reassigned {subjectName}'s {type} to someone else on {EmailWords.DayAtTime(content.OccurredOnUtc)}. " +
                "It is no longer in your Activity inbox, and there is nothing more for you to do on it.")
        };
        AddFacts(body, content);

        var document = new EmailDocument(
            Subject: $"{TypeAndEpa(content)} is no longer with you",
            Preheader: $"{actor} reassigned it. Nothing more for you to do.",
            Heading: "A request is no longer with you",
            Greeting: null,
            Body: body,
            Action: null,
            AfterAction: [],
            Footer: new EmailFooter(
                EmailParagraph.Of($"You got this email because you were named on this request until {actor} reassigned it."),
                actor == EmailWords.Unnamed ? null : EmailParagraph.Of($"Questions about it: ask {actor}."),
                OptOutUrl: null));

        return Message(toEmail, document, ["activity", "activity-reassigned"]);
    }

    /// <summary>To the subject whose request someone else reassigned (T359): "Your ‹type› · ‹EPA› is now with ‹new›".</summary>
    /// <param name="toName">Whom it is with now, "Lindiwe Khumalo".</param>
    public static EmailMessage BuildReassignedForSubject(
        string toEmail,
        ActivityMoveEmailContent content,
        string toName,
        string activityUrl)
    {
        ArgumentNullException.ThrowIfNull(content);

        var actor = content.ActorName;
        var type = content.ActivityTypeName;
        var body = new List<EmailBlock>
        {
            EmailParagraph.Of(
                $"{actor} reassigned your {type} on {EmailWords.DayAtTime(content.OccurredOnUtc)}. It is {content.ToStateLabel}, " +
                $"now with {toName}."),
            EmailParagraph.Of("Read it on its page.")
        };
        AddFacts(body, content);

        var document = new EmailDocument(
            Subject: $"Your {TypeAndEpa(content)} is now with {toName}",
            Preheader: $"{actor} reassigned it. Read it on its page.",
            Heading: $"Your {type} is now with {toName}",
            Greeting: null,
            Body: body,
            Action: new EmailAction($"Open the {type}", activityUrl, OneTime: false),
            AfterAction: [],
            Footer: new EmailFooter(
                EmailParagraph.Of($"You got this email because {actor} reassigned an activity of yours."),
                actor == EmailWords.Unnamed ? null : EmailParagraph.Of($"Questions about it: ask {actor}."),
                OptOutUrl: null));

        return Message(toEmail, document, ["activity", "activity-reassigned"]);
    }

    /// <summary>"Your moves on it: A or B." / "Your move on it: A." (K19); null for none (R3-A02).</summary>
    private static string? MovesSentence(IReadOnlyList<string> moves) => moves.Count switch
    {
        0 => null,
        1 => $"Your move on it: {moves[0]}.",
        _ => $"Your moves on it: {EmailWords.OrList(moves)}."
    };

    /// <summary>
    /// The facts lines, by M2's rule applied to the activity (build-contracts § 6 row 5): the EPA only when the activity
    /// has one, the encounter date only when someone stated it; with neither, no facts at all.
    /// </summary>
    private static void AddFacts(List<EmailBlock> body, ActivityMoveEmailContent content)
    {
        var lines = new List<EmailFact>(2);
        if (!string.IsNullOrWhiteSpace(content.EpaCode))
        {
            lines.Add(new EmailFact("EPA", EmailWords.Epa(content.EpaCode, content.EpaTitle ?? string.Empty)));
        }

        if (content.EncounterDate is { } date && !string.IsNullOrWhiteSpace(content.EncounterDateLabel))
        {
            lines.Add(new EmailFact(content.EncounterDateLabel, EmailWords.Day(date)));
        }

        if (lines.Count > 0)
        {
            body.Add(new EmailFacts(lines));
        }
    }

    /// <summary>"Mini-CEX (Paediatrics) · PAED-001", or the type alone when the activity has no EPA.</summary>
    private static string TypeAndEpa(ActivityMoveEmailContent content)
        => string.IsNullOrWhiteSpace(content.EpaCode)
            ? content.ActivityTypeName
            : $"{content.ActivityTypeName} · {content.EpaCode.Trim()}";

    /// <summary>"a Mini-CEX", "an ACAT": by the name's first letter, as a reader says most type names.</summary>
    /// <summary>
    /// "a" or "an" before a type's name, by how it is said (build review pages N4). A word by its first letter ("an
    /// ACAT"'s A, "a Mini-CEX", "a Case-Based Discussion"); an initialism, its first word in capitals, by its first
    /// letter's name: "an MRI review", "an SBA", "an FY review", but "a DOPS", "a UKCAT". A word such as "Unit" or "Hour"
    /// that a vowel letter misleads is not caught; no seeded type is one.
    /// </summary>
    internal static string Article(string name)
    {
        var trimmed = (name ?? string.Empty).TrimStart();
        if (trimmed.Length == 0)
        {
            return "a";
        }

        var firstWord = new string(trimmed.TakeWhile(char.IsLetter).ToArray());
        var initialism = firstWord.Length >= 2 && firstWord.All(char.IsUpper);
        var first = char.ToUpperInvariant(trimmed[0]);
        var vowelSound = initialism ? "AEFHILMNORSX".Contains(first, StringComparison.Ordinal) : "AEIOU".Contains(first, StringComparison.Ordinal);
        return vowelSound ? "an" : "a";
    }

    private static EmailMessage Message(string toEmail, EmailDocument document, IReadOnlyList<string> tags)
    {
        var bodies = EmailTemplateBase.Render(document);
        return new EmailMessage(
            To: toEmail,
            Subject: document.Subject,
            HtmlBody: bodies.Html,
            TextBody: bodies.Text,
            Tags: tags);
    }
}

/// <summary>What an activity's move mail prints (<see cref="ActivityMovedEmail" />), each value plain text.</summary>
/// <param name="ActivityTypeName">The type's name, "Mini-CEX (Paediatrics)".</param>
/// <param name="EpaCode">The activity's EPA code, or null when it has none (<c>Activity.EpaId</c> unset).</param>
/// <param name="EpaTitle">The EPA's title, beside its code.</param>
/// <param name="EncounterDateLabel">
/// The pinned schema's observation field's label, "Date observed"; null when nobody stated the date.
/// </param>
/// <param name="EncounterDate">The stated encounter date; null when it was not stated (<c>ObservedOnSource</c> not Declared).</param>
/// <param name="ActorName">Who moved it, "First Last".</param>
/// <param name="OccurredOnUtc">The move's instant, the one its history row is stamped with.</param>
/// <param name="MoveLabel">The move's label, "Complete" (<c>Workflow.TransitionLabel</c>).</param>
/// <param name="FromStateLabel">The state it left, by the pinned workflow's label.</param>
/// <param name="ToStateLabel">The state it is now in, by the pinned workflow's label.</param>
/// <param name="RequiresNote">Whether the move requires a note: the mail then says one was left, never what it says.</param>
/// <param name="ReaderMoves">The reader's own moves out of the new state, by label, in the workflow's order.</param>
public sealed record ActivityMoveEmailContent(
    string ActivityTypeName,
    string? EpaCode,
    string? EpaTitle,
    string? EncounterDateLabel,
    DateOnly? EncounterDate,
    string ActorName,
    DateTime OccurredOnUtc,
    string MoveLabel,
    string FromStateLabel,
    string ToStateLabel,
    bool RequiresNote,
    IReadOnlyList<string> ReaderMoves);

/// <summary>How a request reached its nominee, for the first sentence of <see cref="ActivityMovedEmail.BuildRequest" />.</summary>
public enum ActivityRequestKind
{
    /// <summary>The author's <c>submit</c>: "‹Actor› submitted a ‹type› on …" (R3-A01).</summary>
    Submitted,

    /// <summary>A create that is the filing (Q16): "‹Actor› filed a ‹type› on …" (R3-A05).</summary>
    Filed,

    /// <summary>Any other move that names a nominee: "‹Actor› chose ‹Move› on …" (build-contracts § 6 row 4).</summary>
    Chose,

    /// <summary>A reassignment that names the reader in place of someone else (T359, T412): "‹Actor› reassigned a ‹type› to you on …".</summary>
    Reassigned
}
