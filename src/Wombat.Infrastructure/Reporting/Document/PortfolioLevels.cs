using Microsoft.EntityFrameworkCore;
using Wombat.Application.Common.Interfaces;
using Wombat.Domain.Epas;
using Wombat.Domain.Institutions;

namespace Wombat.Infrastructure.Reporting;

/// <summary>One entrustment scale's levels as a key prints them (Q23): in the scale's order, each with its description.</summary>
internal sealed record PortfolioLevelScale(int Id, string Name, IReadOnlyList<(string Label, string? Description)> Levels);

/// <summary>The scales a document's sections print keys for, by id, and the sub-speciality's default (Q23).</summary>
internal sealed record PortfolioLevelScales(IReadOnlyDictionary<int, PortfolioLevelScale> Scales, PortfolioLevelScale? Default)
{
    public static PortfolioLevelScales Empty { get; } = new(new Dictionary<int, PortfolioLevelScale>(), null);

    /// <summary>The scale with <paramref name="id" />, or null when it was not loaded.</summary>
    public PortfolioLevelScale? For(int id) => Scales.GetValueOrDefault(id);
}

/// <summary>
/// The level read (T405, flow 20, Q23): levels by scale and label with their descriptions, one key per scale a section
/// prints, and the default scale of the trainee's sub-speciality (<see cref="SubSpeciality.DefaultEntrustmentScaleId" />).
/// Lanes A and B both read levels through this.
/// </summary>
internal static class PortfolioLevels
{
    public static async Task<PortfolioLevelScales> LoadAsync(
        IApplicationDbContext db,
        IEnumerable<int> scaleIds,
        int? subSpecialityId,
        CancellationToken cancellationToken = default)
    {
        var defaultScaleId = subSpecialityId is { } subId
            ? await db.Set<SubSpeciality>()
                .AsNoTracking()
                .Where(sub => sub.Id == subId)
                .Select(sub => sub.DefaultEntrustmentScaleId)
                .FirstOrDefaultAsync(cancellationToken)
            : null;

        var ids = scaleIds.Append(defaultScaleId ?? 0).Where(id => id > 0).Distinct().ToArray();
        if (ids.Length == 0)
        {
            return PortfolioLevelScales.Empty;
        }

        var scales = await db.Set<EntrustmentScale>()
            .AsNoTracking()
            .Where(scale => ids.Contains(scale.Id))
            .Select(scale => new { scale.Id, scale.Name })
            .ToListAsync(cancellationToken);
        var levels = await db.Set<EntrustmentLevel>()
            .AsNoTracking()
            .Where(level => ids.Contains(level.ScaleId))
            .Select(level => new { level.Id, level.ScaleId, level.Order, level.Label, level.Description })
            .ToListAsync(cancellationToken);

        var byId = scales.ToDictionary(
            scale => scale.Id,
            scale => new PortfolioLevelScale(
                scale.Id,
                scale.Name,
                levels.Where(level => level.ScaleId == scale.Id)
                    .OrderBy(level => level.Order)
                    .ThenBy(level => level.Id)
                    .Select(level => (level.Label, level.Description))
                    .ToList()));

        return new PortfolioLevelScales(byId, defaultScaleId is { } id ? byId.GetValueOrDefault(id) : null);
    }
}
