namespace Wombat.Application.Common.Email.Templates;

/// <summary>
/// The invitation to register (T373; T403, flow 19, R3-I01–I03, X01, X04, K01): what the invitation is for, who invited
/// the reader when that can be said, and the one-time link in the copy box.
/// </summary>
/// <remarks>
/// <para>
/// The inviter is named only when <paramref name="inviterName" /> is given, which the issue and the resend decide by Q14's
/// rule (<c>InvitationMailWords.InviterAsync</c>): issued as Institutional admin by an issuer still active. An
/// Administrator's invitation names nobody (R3-I02), and then the footer names the invited address and no one to ask.
/// </para>
/// <para>
/// A resend (T7) says that the link is new and that the earlier one no longer works: the invitation holds one link
/// (<c>ResendInvitationCommandHandler</c>), so the earlier mail's link was retired with the store.
/// </para>
/// </remarks>
public static class InvitationEmail
{
    public const string Heading = "Register for Wombat";

    /// <param name="roleAndScope">
    /// What the invitation is for, in the pages' words: "Trainee in Paediatrics / Paediatrics at Kgosi Kgari Teaching
    /// Hospital" (<c>InvitationScopeWords.RoleAndScope</c>; T373, S12), the body's.
    /// </param>
    /// <param name="roleAtPlace">
    /// The role's label and the institution or College alone, "Trainee at Kgosi Kgari Teaching Hospital": the subject's
    /// (T403, T1), which leaves the disciplines to the body.
    /// </param>
    /// <param name="inviterName">The inviter's name by Q14's rule; null when the mail names nobody (R3-I02).</param>
    /// <param name="expiresOn">The link's last day on the South African calendar: it works until the end of it (F7).</param>
    /// <param name="deliveryKey">
    /// What the mail worker hands back with the mail's outcome: the invitation and its link
    /// (<c>Invitation.DeliveryKey</c>), so that the invitations list can say whether it arrived (T283).
    /// </param>
    /// <param name="resend">A new link for an invitation whose mail was not delivered (R3-I03, T7).</param>
    public static EmailMessage Build(
        string toEmail,
        string roleAndScope,
        string roleAtPlace,
        string? inviterName,
        string registrationUrl,
        DateOnly expiresOn,
        string deliveryKey,
        bool resend = false)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(toEmail);
        ArgumentException.ThrowIfNullOrWhiteSpace(roleAndScope);
        ArgumentException.ThrowIfNullOrWhiteSpace(roleAtPlace);
        ArgumentException.ThrowIfNullOrWhiteSpace(registrationUrl);
        ArgumentException.ThrowIfNullOrWhiteSpace(deliveryKey);

        var inviter = string.IsNullOrWhiteSpace(inviterName) ? null : inviterName.Trim();
        var lastDay = EmailWords.Day(expiresOn);

        var subject = resend
            ? $"Your new Wombat invitation link: {roleAtPlace}"
            : $"Your Wombat invitation: {roleAtPlace}";

        var preheader = resend
            ? $"This link replaces the one in an earlier email. It works until {lastDay}."
            : inviter is null
                ? $"You are invited to Wombat. Your link works until {lastDay}."
                : $"{inviter} invited you to Wombat. Your link works until {lastDay}.";

        var invited = inviter is null
            ? $"You are invited to Wombat as {roleAndScope}."
            : $"{inviter} invited you to Wombat as {roleAndScope}.";

        var link = resend
            ? $"This is a new link. It replaces the link in the earlier email, which no longer works. It is yours alone, and it works until {lastDay}."
            : $"Register with the link below. It is yours alone, and it works until {lastDay}.";

        // T6: the footer names the invited address, and whom to ask only when someone can be named (Q14).
        var why = inviter is null
            ? EmailParagraph.Of(
                "You got this email because ",
                new EmailAddress(toEmail),
                " was invited to Wombat. If you did not expect it, ignore it: nothing happens unless you register.")
            : EmailParagraph.Of(
                $"You got this email because {inviter} invited ",
                new EmailAddress(toEmail),
                " to Wombat. If you did not expect it, ignore it: nothing happens unless you register.");
        var ask = inviter is null ? null : EmailParagraph.Of($"Questions about this invitation: ask {inviter}.");

        var bodies = EmailTemplateBase.Render(new EmailDocument(
            subject,
            preheader,
            Heading,
            null,
            [EmailParagraph.Of(invited), EmailParagraph.Of(link)],
            new EmailAction(Heading, registrationUrl, OneTime: true),
            [],
            new EmailFooter(why, ask, null)));

        // No role in the tags either (S12): the mail's own words are its only record of what it is for.
        return new EmailMessage(
            To: toEmail,
            Subject: subject,
            HtmlBody: bodies.Html,
            TextBody: bodies.Text,
            Tags: ["invitation"],
            DeliveryKey: deliveryKey);
    }
}
