using FluentValidation;
using MediatR;
using Wombat.Application.Audit;
using Wombat.Application.Common.Interfaces;

namespace Wombat.Application.Features.Accounts;

/// <summary>
/// Sets a new password with a reset link's <paramref name="Code" /> (T340). The account is the code's, never the caller's;
/// the code and the password are redacted from the audit row.
/// </summary>
/// <remarks>
/// <para>
/// Refused with <see cref="PasswordResetRefusedException" />, so the pipeline's row says it failed and why, never with a
/// password or a token: a link that no longer works (<see cref="PasswordResetRefusedException.LinkRefused" />: expired,
/// used, for an account deactivated or moved to its institution's sign-in since it was sent, or not a code at all), or a
/// password Identity's rules refuse, with their codes (the link still works, and the page asks again).
/// </para>
/// <para>
/// The row names the account the code names, once the token is found good, and is stamped with its institution, so its
/// administrators read it. A code that names nobody, or a token Identity refuses, names nobody: a stranger's guess is not
/// put in anyone's log.
/// </para>
/// </remarks>
public sealed record ResetPasswordWithLinkCommand(
    [property: Redact] string Code,
    [property: Redact] string NewPassword) : IRequest;

public sealed class ResetPasswordWithLinkCommandValidator : AbstractValidator<ResetPasswordWithLinkCommand>
{
    public ResetPasswordWithLinkCommandValidator()
    {
        RuleFor(command => command.Code).NotEmpty();

        // No minimum: Identity's rules judge the password, and the page names each rule broken (T339, E11).
        RuleFor(command => command.NewPassword).NotEmpty().MaximumLength(256);
    }
}

public sealed class ResetPasswordWithLinkCommandHandler : IRequestHandler<ResetPasswordWithLinkCommand>
{
    private readonly IPasswordResetAccounts _accounts;
    private readonly IAuditContextProvider _auditContext;

    public ResetPasswordWithLinkCommandHandler(IPasswordResetAccounts accounts, IAuditContextProvider auditContext)
    {
        _accounts = accounts;
        _auditContext = auditContext;
    }

    public async Task Handle(ResetPasswordWithLinkCommand request, CancellationToken cancellationToken)
    {
        if (PasswordResetLink.Read(request.Code) is not { } link)
        {
            throw PasswordResetRefusedException.Link();
        }

        var (userId, token) = link;

        var account = await _accounts.FindByLinkAsync(userId, token, cancellationToken);
        if (account is null)
        {
            throw PasswordResetRefusedException.Link();
        }

        _auditContext.DeclareActor(account.UserId, AuditActor.NameOf(account.FirstName, account.LastName));
        if (account.InstitutionId is { } institutionId)
        {
            _auditContext.DeclareInstitution(institutionId);
        }

        // Deactivated, or moved to its institution's sign-in, since the mail was sent: the link goes with it.
        if (!PasswordResetLink.CanReset(account))
        {
            throw PasswordResetRefusedException.Link();
        }

        var result = await _accounts.ResetAsync(account.UserId, token, request.NewPassword, cancellationToken);
        switch (result.Kind)
        {
            case PasswordResetResultKind.Reset:
                return;
            case PasswordResetResultKind.PasswordRefused:
                throw PasswordResetRefusedException.Password(result.Codes);
            default:
                throw PasswordResetRefusedException.Link();
        }
    }
}

/// <summary>
/// Whether a reset link can still be used (T340): its code names an account, Identity still accepts its token, and the
/// account may be reset (<see cref="PasswordResetLink.CanReset" />). The answer is the account's address, masked
/// (<see cref="PasswordResetLink.Mask" />), so the page can say whose password it resets; null when the link does not
/// work. The start path and the page ask before the form is shown, so a used or expired link is said at once, not after a
/// password is typed.
/// </summary>
/// <remarks>
/// The address is shown because the start path will hold any link a browser is sent to: someone could plant a link to an
/// account of their own in another person's browser, who would then set that account's password and sign in to it (a
/// login CSRF). The masked address lets the person see the account is not theirs (T340 review).
/// </remarks>
public sealed record CheckPasswordResetLinkQuery([property: Redact] string Code) : IRequest<string?>;

public sealed class CheckPasswordResetLinkQueryHandler : IRequestHandler<CheckPasswordResetLinkQuery, string?>
{
    private readonly IPasswordResetAccounts _accounts;

    public CheckPasswordResetLinkQueryHandler(IPasswordResetAccounts accounts)
    {
        _accounts = accounts;
    }

    public async Task<string?> Handle(CheckPasswordResetLinkQuery request, CancellationToken cancellationToken)
    {
        if (PasswordResetLink.Read(request.Code) is not { } link)
        {
            return null;
        }

        var account = await _accounts.FindByLinkAsync(link.UserId, link.Token, cancellationToken);
        return PasswordResetLink.CanReset(account) ? PasswordResetLink.Mask(account!.Email) : null;
    }
}

/// <summary>A reset refused (T340): the link no longer works, or the new password breaks a rule.</summary>
public sealed class PasswordResetRefusedException : InvalidOperationException
{
    /// <summary>What the audit row says for a link that no longer works.</summary>
    public const string LinkRefusedMessage = "The reset link has expired or has already been used.";

    private PasswordResetRefusedException(string message, bool linkRefused, IReadOnlyList<string> codes)
        : base(message)
    {
        LinkRefused = linkRefused;
        Codes = codes;
    }

    /// <summary>The link no longer works; nothing changed.</summary>
    public bool LinkRefused { get; }

    /// <summary>For a refused password, Identity's error codes; empty for a refused link.</summary>
    public IReadOnlyList<string> Codes { get; }

    public static PasswordResetRefusedException Link() => new(LinkRefusedMessage, linkRefused: true, []);

    public static PasswordResetRefusedException Password(IReadOnlyList<string> codes)
        => new($"The new password was refused ({string.Join(", ", codes)}).", linkRefused: false, codes);
}
