using FluentAssertions;
using Wombat.Infrastructure.Reporting;

namespace Wombat.Infrastructure.Tests.Reporting;

/// <summary>
/// T406: every certificate claims PDF/UA-1 and is tagged: its title the H1, "What this statement says" an H2 (set as an h3,
/// no level skipped), its fields a table whose labels are row headers, its footer read at the page's end (the one place an
/// Active STAR's certificate names the Verify page) with the mark an artifact; no fault the reader can see.
/// </summary>
public sealed partial class EntrustmentCertificateTextLayerTests
{
    public static TheoryData<string> Statuses => ["Active", "Active #2", "Superseded", "Expired", "Revoked", "#17"];

    /// <summary>A certificate in each state, rendered: the opt-in checks' corpus (<see cref="PdfCorpus" />, T415).</summary>
    internal static IReadOnlyList<(string Name, Func<Task<byte[]>> Render)> EveryCertificate { get; } =
        new (string Name, CertificateData Data)[]
        {
            ("certificate-active", Star1), ("certificate-active-2", Star2), ("certificate-superseded", Star2Superseded),
            ("certificate-expired", Star2Expired), ("certificate-revoked", Star5Revoked), ("certificate-17", Star17),
        }.Select(pair => (pair.Name, (Func<Task<byte[]>>)(() =>
            EntrustmentCertificatePdfService.RenderAsync(pair.Data, BaseUrl, CancellationToken.None)))).ToList();

    [Theory]
    [MemberData(nameof(Statuses))]
    public async Task EveryCertificate_IsTagged_AndHasNoFault(string which)
    {
        var data = which switch
        {
            "Active" => Star1,
            "Active #2" => Star2,
            "Superseded" => Star2Superseded,
            "Expired" => Star2Expired,
            "Revoked" => Star5Revoked,
            _ => Star17
        };

        var pdf = await PdfAssert.SameBytes(() => EntrustmentCertificatePdfService.RenderAsync(data, BaseUrl, CancellationToken.None));

        PdfTextLayer.PdfUaFaults(pdf).Should().BeEmpty();
        var structure = PdfTextLayer.Structure(pdf);
        structure.Where(node => node.Type is "H1" or "H2").Select(node => (node.Type, node.Alt)).Should().Equal(
            ("H1", EntrustmentCertificatePdfService.Title), ("H2", "What this statement says"));
        structure.Count(node => node.Type == "TH").Should().BeGreaterThanOrEqualTo(4, "the fields' labels are row headers");
        structure.Should().NotContain(node => node.Type == "Figure", "the mark beside \"Wombat\" is decoration, an artifact");
    }
}
