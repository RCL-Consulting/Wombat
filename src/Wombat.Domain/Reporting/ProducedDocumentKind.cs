namespace Wombat.Domain.Reporting;

/// <summary>
/// Which document Wombat produced and recorded (T405, flow 20, Q8, cdS14): what Verify answers for a hash. The values are
/// stored; never renumber one.
/// </summary>
public enum ProducedDocumentKind
{
    /// <summary>A portfolio export (every row recorded before T405 is one).</summary>
    Portfolio = 1,

    /// <summary>A STAR's certificate.</summary>
    StarCertificate = 2,

    /// <summary>The PDF summary inside a data-rights access or export download.</summary>
    DataExportSummary = 3
}
