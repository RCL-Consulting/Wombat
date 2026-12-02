using System.Diagnostics;
using FluentAssertions;
using Xunit.Abstractions;

namespace Wombat.Infrastructure.Tests.Reporting;

/// <summary>
/// T415: every document in <see cref="PdfCorpus" /> passes veraPDF's PDF/UA-1 profile (<c>--flavour ua1</c>), the
/// machine-checkable half of the conformance <see cref="Wombat.Infrastructure.Reporting.PdfMetadata" /> claims.
/// </summary>
/// <remarks>
/// Opt-in, because veraPDF (Java) is not on every machine: set <c>WOMBAT_VERAPDF</c> to its launcher
/// (<c>verapdf.bat</c> on Windows, <c>verapdf</c> elsewhere). <c>WOMBAT_VERAPDF_OUT</c> keeps the rendered files in that
/// directory; otherwise they go to a temporary one, deleted after.
/// </remarks>
[Collection(QuestPdfRenderingCollection.Name)]
public sealed class VeraPdfTests(ITestOutputHelper output)
{
    private const string Variable = "WOMBAT_VERAPDF";

    static VeraPdfTests()
    {
        QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;
    }

    [FactWhenSet(Variable)]
    public async Task EveryDocument_PassesPdfUa1()
    {
        var kept = Environment.GetEnvironmentVariable("WOMBAT_VERAPDF_OUT");
        var directory = string.IsNullOrWhiteSpace(kept)
            ? Directory.CreateTempSubdirectory("wombat-verapdf-").FullName
            : Directory.CreateDirectory(kept).FullName;
        try
        {
            var files = new List<string>();
            foreach (var (name, render) in PdfCorpus.Documents)
            {
                var path = Path.Combine(directory, name + ".pdf");
                await File.WriteAllBytesAsync(path, await render());
                files.Add(path);
            }

            var start = new ProcessStartInfo(Environment.GetEnvironmentVariable(Variable)!)
            {
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
            };
            foreach (var argument in (string[])["--flavour", "ua1", "--format", "text", "--verbose"])
            {
                start.ArgumentList.Add(argument);
            }

            files.ForEach(start.ArgumentList.Add);
            using var process = Process.Start(start)!;
            var stdout = process.StandardOutput.ReadToEndAsync();
            var stderr = process.StandardError.ReadToEndAsync();
            await process.WaitForExitAsync();
            var report = await stdout;
            output.WriteLine(report);
            output.WriteLine(await stderr);

            var verdicts = report.Split('\n').Select(line => line.Trim())
                .Where(line => line.StartsWith("PASS ", StringComparison.Ordinal) || line.StartsWith("FAIL ", StringComparison.Ordinal))
                .ToList();
            verdicts.Should().HaveCount(files.Count, "guard: veraPDF judged every file");
            verdicts.Should().OnlyContain(line => line.StartsWith("PASS ", StringComparison.Ordinal), report);
        }
        finally
        {
            if (string.IsNullOrWhiteSpace(kept))
            {
                Directory.Delete(directory, recursive: true);
            }
        }
    }
}
