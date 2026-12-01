namespace Wombat.Domain.Reporting;

/// <summary>
/// One PDF Wombat produced and recorded by its SHA-256, so Verify can answer for it (T078, T379). Since T405 (flow 20, Q8,
/// cdS14) every kind is recorded here: a portfolio, a STAR's certificate, a data-export summary. The table keeps its name.
/// </summary>
public sealed class PortfolioExport
{
    public int Id { get; set; }
    public string TraineeUserId { get; set; } = string.Empty;
    public string ExportedByUserId { get; set; } = string.Empty;
    public DateTime ExportedOn { get; set; }
    public DateOnly? FilterFromDate { get; set; }
    public DateOnly? FilterToDate { get; set; }
    public string ContentHash { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;

    /// <summary>Which document this is. Rows recorded before T405 are portfolios.</summary>
    public ProducedDocumentKind Kind { get; set; } = ProducedDocumentKind.Portfolio;

    /// <summary>A certificate's STAR; null for every other kind.</summary>
    public int? EntrustmentDecisionId { get; set; }

    /// <summary>A data-export summary's request; null for every other kind.</summary>
    public Guid? DataRightsRequestId { get; set; }

    /// <summary>The zip a data-export summary was downloaded in ("data-export-….zip"); null for every other kind.</summary>
    public string? ArchiveFileName { get; set; }
}
