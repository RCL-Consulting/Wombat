namespace Wombat.Application.Features.EntrustmentDecisions;

/// <param name="Today">
/// The day the certificate is produced, on the South African calendar (T405, flow 20, cdS7): its status is the effective one
/// on this day. Passed in by the command; the document reads no clock.
/// </param>
public sealed record EntrustmentCertificateRequest(int DecisionId, DateOnly Today);

public sealed record EntrustmentCertificateResult(
    byte[] PdfBytes,
    string FileName,
    string ContentHash);

public interface IEntrustmentCertificatePdfService
{
    Task<EntrustmentCertificateResult> GenerateAsync(EntrustmentCertificateRequest request, CancellationToken cancellationToken);
}
