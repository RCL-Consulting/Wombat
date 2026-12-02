using System.Globalization;
using FluentAssertions;
using Xunit.Abstractions;

namespace Wombat.Infrastructure.Tests.Reporting;

/// <summary>
/// T415: a tagged (PDF/UA-1) render survives garbage collection. QuestPDF 2026.2.4's tagged writer corrupted its output
/// when a collection ran mid-render (T406: 22 of 41 trails bad under forced collection, a 600-move trail bad with none
/// forced). Here a thread forces full, compacting collections without pause while every document in
/// <see cref="PdfCorpus" /> renders many times; every file must read (text layer and structure), show no fault the reader
/// can see, and be byte-identical to the same document rendered with no collection forced.
/// </summary>
/// <remarks>
/// Opt-in, because it runs for minutes: set <c>WOMBAT_PDF_GC_STRESS</c> to the renders per document (e.g. 50).
/// </remarks>
[Collection(QuestPdfRenderingCollection.Name)]
public sealed class PdfUnderCollectionTests(ITestOutputHelper output)
{
    private const string Variable = "WOMBAT_PDF_GC_STRESS";

    static PdfUnderCollectionTests()
    {
        QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;
    }

    [FactWhenSet(Variable)]
    public async Task EveryDocument_RendersWholeAndTheSame_WhileCollectionsAreForced()
    {
        var renders = int.Parse(Environment.GetEnvironmentVariable(Variable)!, CultureInfo.InvariantCulture);
        var references = new Dictionary<string, string>();
        foreach (var (name, render) in PdfCorpus.Documents)
        {
            references[name] = PdfCorpus.Sha256(await render());
        }

        using var stop = new CancellationTokenSource();
        var collections = 0;
        var collector = new Thread(() =>
        {
            // Mostly gen-0 collections (cheap, so the renders still move), every 16th a full compacting one.
            for (var n = 0; !stop.IsCancellationRequested; n++)
            {
                if (n % 16 == 0)
                {
                    GC.Collect(2, GCCollectionMode.Forced, blocking: true, compacting: true);
                    GC.WaitForPendingFinalizers();
                }
                else
                {
                    GC.Collect(0, GCCollectionMode.Forced, blocking: true);
                }

                Interlocked.Increment(ref collections);
                Thread.Sleep(0);
            }
        }) { IsBackground = true };
        collector.Start();

        var bad = new List<string>();
        var total = 0;
        try
        {
            foreach (var (name, render) in PdfCorpus.Documents)
            {
                for (var i = 0; i < renders; i++)
                {
                    total++;
                    var pdf = await render();
                    string? fault = null;
                    try
                    {
                        _ = PdfTextLayer.Pages(pdf);
                        var faults = PdfTextLayer.PdfUaFaults(pdf);
                        if (faults.Count > 0)
                        {
                            fault = string.Join("; ", faults.Take(3));
                        }
                    }
                    catch (Exception e)
                    {
                        fault = $"unreadable: {e.GetType().Name}: {e.Message}";
                    }

                    if (fault is null && PdfCorpus.Sha256(pdf) != references[name])
                    {
                        fault = "other bytes than the reference render";
                    }

                    if (fault is not null)
                    {
                        bad.Add($"{name} #{i}: {fault}");
                    }
                }
            }
        }
        finally
        {
            await stop.CancelAsync();
            collector.Join();
        }

        output.WriteLine($"{total} renders of {PdfCorpus.Documents.Count} documents, {collections} forced collections, {bad.Count} bad.");
        foreach (var line in bad.Take(20))
        {
            output.WriteLine(line);
        }

        collections.Should().BeGreaterThan(total, "guard: collections ran throughout the renders");
        bad.Should().BeEmpty();
    }
}
