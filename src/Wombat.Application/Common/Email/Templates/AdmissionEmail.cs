namespace Wombat.Application.Common.Email.Templates;

/// <summary>
/// Tells a registrar that they have been admitted (T373, flow 11, Q7, decided T367): to which curriculum, in which training
/// year or from which day, and that their open sessions ended once. Sent by the admission after its save, through
/// <c>AccountNotices</c>, so a refused admission mails nobody and a failed send never fails the admission.
/// </summary>
/// <remarks>
/// No other data (R3-0-spec-2, "Mails"): not the institution's or the admitter's name, not the expected completion. Until
/// T373 admission sent no mail, and the registrar learnt of it only when her session ended (T279). In the flow 19 shell
/// since T403 (R3-D01, D02): the subject names the curriculum (T1), the footer says why and whom to ask (T19).
/// </remarks>
public static class AdmissionEmail
{
    public const string Heading = "You are admitted";

    public const string SignedOutOnce =
        "If you were signed in to Wombat, you have been signed out once: sign in again to log activities and follow your progress.";

    /// <summary>The subject (T403, T1): "You are admitted: Paediatric EPA Curriculum (11.1)".</summary>
    public static string Subject(string curriculumName, string curriculumVersion)
        => $"You are admitted: {Curriculum(curriculumName, curriculumVersion)}";

    /// <param name="trainingYear">The training year on the day of the admission; null when the programme has not started.</param>
    /// <param name="signInUrl">The sign-in page under the configured base URL.</param>
    public static EmailMessage Build(
        string toEmail,
        string curriculumName,
        string curriculumVersion,
        int? trainingYear,
        DateOnly programmeStart,
        string signInUrl)
    {
        var subject = Subject(curriculumName, curriculumVersion);

        var bodies = EmailTemplateBase.Render(new EmailDocument(
            subject,
            "Sign in again to log activities and follow your progress.",
            Heading,
            null,
            [
                EmailParagraph.Of(Admitted(curriculumName, curriculumVersion, trainingYear, programmeStart)),
                EmailParagraph.Of(SignedOutOnce)
            ],
            new EmailAction("Sign in to Wombat", signInUrl, OneTime: false),
            [],
            new EmailFooter(
                EmailParagraph.Of("You got this email because your Wombat account was admitted to a training programme."),
                EmailParagraph.Of("Questions about your programme: ask your programme’s coordinator."),
                null)));

        return new EmailMessage(
            To: toEmail,
            Subject: subject,
            HtmlBody: bodies.Html,
            TextBody: bodies.Text,
            Tags: ["trainee", "admitted"]);
    }

    /// <summary>
    /// "You have been admitted to the Paediatric EPA Curriculum (11.1), in training year 4." or, before the programme
    /// starts, "… (11.1). Your programme starts on 2027-01-15."
    /// </summary>
    public static string Admitted(string curriculumName, string curriculumVersion, int? trainingYear, DateOnly programmeStart)
        => trainingYear is { } year
            ? $"You have been admitted to the {Curriculum(curriculumName, curriculumVersion)}, in training year {year}."
            : $"You have been admitted to the {Curriculum(curriculumName, curriculumVersion)}. Your programme starts on {EmailWords.Day(programmeStart)}.";

    private static string Curriculum(string curriculumName, string curriculumVersion)
        => $"{curriculumName} ({curriculumVersion})";
}
