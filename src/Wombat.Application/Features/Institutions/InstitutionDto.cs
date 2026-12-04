using Wombat.Application.Features.Institutions.Commands.SetInstitutionReviewDate;

namespace Wombat.Application.Features.Institutions;

public sealed record InstitutionDto(
    int Id,
    string Name,
    string ShortCode,
    string? ContactEmail,
    bool IsActive,
    DateTime CreatedOn)
{
    /// <summary>
    /// The institution's committee review date (T438): read by the record's own query, and null from every other reader of
    /// this record, which does not show it.
    /// </summary>
    public InstitutionReviewDateDto? ReviewDate { get; init; }
}
