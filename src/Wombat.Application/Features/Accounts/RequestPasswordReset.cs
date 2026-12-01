using FluentValidation;
using MediatR;
using Microsoft.Extensions.Options;
using Wombat.Application.Audit;
using Wombat.Application.Common.Email.Templates;
using Wombat.Application.Common.Interfaces;
using Wombat.Application.Common.Options;

namespace Wombat.Application.Features.Accounts;

/// <summary>
/// Someone on the forgotten-password page asked for a reset link for <paramref name="Email" /> (T340, flow 02's option
/// B). When an account that may be sent one holds the address (<see cref="PasswordResetLink.CanReset" />), it is mailed
/// the link; otherwise nothing is sent. Either way the handler returns the same nothing, and throws for neither, so the
/// page's answer cannot say which it was.
/// </summary>
/// <remarks>
/// <para>
/// The address is redacted from the audit row the pipeline writes (T101, T286: a row never holds an address). When an
/// account holds the address the row names that account, by its name, and its institution's administrators read it, as
/// a sign-in lockout's row does (T101): a run of requests against one person is theirs to see. A request for an address
/// no account holds names nobody and is stamped with no institution, so only an Administrator reads it.
/// </para>
/// <para>
/// The mail is queued, not sent, on the request's path (<c>QueuedEmailSender</c>), and the endpoint holds every answer to
/// one floor of time, so a stopwatch cannot tell the two apart either.
/// </para>
/// </remarks>
public sealed record RequestPasswordResetCommand([property: Redact] string Email) : IRequest;

public sealed class RequestPasswordResetCommandValidator : AbstractValidator<RequestPasswordResetCommand>
{
    /// <summary>The longest address the request reads: Identity's column is 256.</summary>
    public const int LongestEmail = 256;

    public RequestPasswordResetCommandValidator()
    {
        RuleFor(command => command.Email).NotEmpty().MaximumLength(LongestEmail);
    }
}

public sealed class RequestPasswordResetCommandHandler : IRequestHandler<RequestPasswordResetCommand>
{
    private readonly IPasswordResetAccounts _accounts;
    private readonly IEmailSender _emailSender;
    private readonly IAuditContextProvider _auditContext;
    private readonly IOptions<WombatOptions> _options;

    public RequestPasswordResetCommandHandler(
        IPasswordResetAccounts accounts,
        IEmailSender emailSender,
        IAuditContextProvider auditContext,
        IOptions<WombatOptions> options)
    {
        _accounts = accounts;
        _emailSender = emailSender;
        _auditContext = auditContext;
        _options = options;
    }

    public async Task Handle(RequestPasswordResetCommand request, CancellationToken cancellationToken)
    {
        var account = await _accounts.FindByEmailAsync(request.Email.Trim(), cancellationToken);
        if (account is null)
        {
            return;
        }

        // The row is the account's, read from the server's own data, never from the request (DeclareActor's rule).
        _auditContext.DeclareActor(account.UserId, AuditActor.NameOf(account.FirstName, account.LastName));
        if (account.InstitutionId is { } institutionId)
        {
            _auditContext.DeclareInstitution(institutionId);
        }

        if (!PasswordResetLink.CanReset(account))
        {
            return;
        }

        var token = await _accounts.IssueTokenAsync(account.UserId, cancellationToken);
        var link = PasswordResetLink.Url(_options.Value.BaseUrl, PasswordResetLink.Code(account.UserId, token));

        // To the account's own address, as stored: never the one typed, which may differ in case or spaces.
        await _emailSender.SendAsync(
            PasswordResetEmail.Build(account.Email, link, PasswordResetLink.Minutes(_accounts.LinkLifetime)),
            cancellationToken);
    }
}
