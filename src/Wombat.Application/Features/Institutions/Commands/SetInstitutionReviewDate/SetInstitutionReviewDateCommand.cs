using System.Security.Claims;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Wombat.Application.Common.Extensions;
using Wombat.Application.Common.Interfaces;
using Wombat.Domain.Curricula;
using Wombat.Domain.Institutions;

namespace Wombat.Application.Features.Institutions.Commands.SetInstitutionReviewDate;

/// <summary>
/// Sets the day an institution's committee holds its semester-1 review, every year, its semester-2 review falling six
/// months later; or clears it, with both null, back to each semester's own end (T438). For an Administrator or the
/// institution's own InstitutionalAdmin (T056).
/// </summary>
/// <remarks>
/// The date moves the sitting, never the semester (<see cref="CommitteeReviewDate" />): the decisions-due page counts a
/// trainee's six months of training to it and reads a window as missed only once it has passed. Nothing is stored that
/// it changes, so a change needs no rebuild. Its own command, not a field of <c>UpdateInstitutionCommand</c>, so a caller of
/// that one cannot clear it by leaving it out.
/// </remarks>
public sealed record SetInstitutionReviewDateCommand(
    int InstitutionId,
    int? Month,
    int? Day,
    ClaimsPrincipal Principal) : IRequest<InstitutionReviewDateDto>;

/// <summary>What the institution's review date is now (T438).</summary>
/// <param name="Month">The semester-1 review's month, or null when none is set.</param>
/// <param name="Day">Its day, or null when none is set.</param>
/// <param name="SemesterOneLabel">"15 May", or null.</param>
/// <param name="SemesterTwoLabel">"15 November", or null.</param>
public sealed record InstitutionReviewDateDto(
    int InstitutionId,
    int? Month,
    int? Day,
    string? SemesterOneLabel,
    string? SemesterTwoLabel)
{
    public static InstitutionReviewDateDto Of(int institutionId, CommitteeReviewDate? date)
        => new(institutionId, date?.Month, date?.Day, date?.SemesterOneLabel, date?.SemesterTwoLabel);
}

public sealed class SetInstitutionReviewDateCommandValidator : AbstractValidator<SetInstitutionReviewDateCommand>
{
    /// <summary>A month without a day, or a day without a month (T438).</summary>
    public const string BothOrNeither = "Choose both the month and the day, or Not set for both. The review date was not saved.";

    /// <summary>A day the month does not have, or a month outside April to September (T438).</summary>
    public const string NotADay =
        "Choose a day from April to September that the month has. The review date was not saved.";

    public SetInstitutionReviewDateCommandValidator()
    {
        RuleFor(command => command.InstitutionId).GreaterThan(0);
        RuleFor(command => command.Principal).NotNull();
        RuleFor(command => command)
            .Must(command => command.Month.HasValue == command.Day.HasValue)
            .WithName("Day")
            .WithMessage(BothOrNeither);
        RuleFor(command => command)
            .Must(command => CommitteeReviewDate.IsValid(command.Month!.Value, command.Day!.Value))
            .When(command => command.Month.HasValue && command.Day.HasValue)
            .WithName("Day")
            .WithMessage(NotADay);
    }
}

public sealed class SetInstitutionReviewDateCommandHandler
    : IRequestHandler<SetInstitutionReviewDateCommand, InstitutionReviewDateDto>
{
    private readonly IApplicationDbContext _dbContext;

    public SetInstitutionReviewDateCommandHandler(IApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<InstitutionReviewDateDto> Handle(SetInstitutionReviewDateCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request.Principal);
        if (!request.Principal.CanAccessInstitution(request.InstitutionId))
        {
            throw new UnauthorizedAccessException("You do not have permission to set this institution's review date.");
        }

        var institution = await _dbContext.Set<Institution>()
                              .SingleOrDefaultAsync(entity => entity.Id == request.InstitutionId, cancellationToken)
                          ?? throw new KeyNotFoundException($"Institution {request.InstitutionId} was not found.");

        CommitteeReviewDate? date = request.Month is { } month && request.Day is { } day
            ? new CommitteeReviewDate(month, day)
            : null;

        institution.SetReviewDate(date);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return InstitutionReviewDateDto.Of(institution.Id, institution.ReviewDate);
    }
}
