using Microsoft.EntityFrameworkCore;
using Wombat.Application.Common.Interfaces;
using Wombat.Domain.Activities.Credit;
using Wombat.Domain.Curricula;

namespace Wombat.Application.Features.Activities.Queries.GetActivityTypeEditor;

/// <summary>Lane B's part of the editor query (flow 21, T420): the names of the items credit rules name by id.</summary>
public sealed partial class GetActivityTypeEditorQueryHandler
{
    /// <summary>
    /// The name of each curriculum item <paramref name="creditRules" /> names by id (a kept card's literal item, R2-E07), by
    /// id: "‹EPA code› ‹EPA title›, in ‹curriculum›" (NEW words; R2-E07's DATA chip: "the item's name, by id, from any
    /// curriculum"). An id no item answers to is left out, and the card then says the built "curriculum item ‹id›".
    /// </summary>
    /// <remarks>
    /// Only a national item (a College's, <c>OwningInstitutionId</c> null) is named: an institution's own item is never
    /// named to another institution (T211), and this signature (§ 0's) carries neither the caller nor the type's scope, so
    /// an institution's own item reads "curriculum item ‹id›" to everyone, its own institution included (the lane B review).
    /// </remarks>
    /// <remarks>
    /// Static, with the context, since <see cref="ForCallerAsync" /> is: the commands' returned editors carry it too. One
    /// query, and none when the rules name no item by id (every seed).
    /// </remarks>
    private static async Task<IReadOnlyDictionary<int, string>> CreditItemNamesAsync(
        IApplicationDbContext dbContext,
        CreditRules creditRules,
        CancellationToken cancellationToken)
    {
        var ids = creditRules.CountsFor
            .Select(directive => directive.CurriculumItemMatchRule.CurriculumItemId)
            .OfType<int>()
            .Distinct()
            .ToList();
        if (ids.Count == 0)
        {
            return new Dictionary<int, string>();
        }

        var rows = await dbContext.Set<CurriculumItem>()
            .Where(item => ids.Contains(item.Id) && item.OwningInstitutionId == null)
            .Select(item => new { item.Id, item.Epa.Code, item.Epa.Title, Curriculum = item.Curriculum.Name })
            .ToListAsync(cancellationToken);

        return rows.ToDictionary(row => row.Id, row => CurriculumItemName(row.Code, row.Title, row.Curriculum));
    }

    /// <summary>A curriculum item as a credit card names it: "PAED-001 Providing paediatric emergency care, in CPSA Paediatrics".</summary>
    internal static string CurriculumItemName(string epaCode, string epaTitle, string curriculumName)
        => $"{epaCode} {epaTitle}, in {curriculumName}";
}
