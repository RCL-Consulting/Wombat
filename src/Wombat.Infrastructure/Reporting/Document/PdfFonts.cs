using QuestPDF.Drawing;

namespace Wombat.Infrastructure.Reporting;

/// <summary>
/// The faces every Wombat PDF draws with, and the mark (T405, flow 20, M6, Q5, cdS13): Adobe's static Source Sans 3
/// Regular, SemiBold and Bold and Source Code Pro Regular, unchanged; and a Fraunces SemiBold instance cut at opsz 9, SOFT 0,
/// WONK 1 (dsN2) from the site's own variable font (<c>design/tools/fraunces_pdf_instance.py</c>). Each is a file shipped
/// beside the application with its OFL text, never compiled into it (W-011): <c>Reporting/Fonts/</c> under
/// <see cref="AppContext.BaseDirectory" />, copied there by the build and by <c>dotnet publish</c>.
/// </summary>
/// <remarks>
/// <para>
/// <b>Why only these.</b> <see cref="QuestPDF.Settings.UseEnvironmentFonts" /> is off, so no face is read from the host:
/// the same data gives the same bytes on one host (T078), and a character the faces lack cannot be drawn from whatever a
/// machine happens to have. Cross-host bytes may differ (DirectWrite on Windows, FreeType on Linux; P1, accepted): a file
/// is checked against the hashes the host that made it recorded.
/// </para>
/// <para>
/// <b>Why a custom name.</b> Each face is registered under its family's name, so the three Source Sans 3 weights are one
/// family whichever name table a platform's font library reads (the static SemiBold's legacy family is
/// "Source Sans 3 Semibold"; the Fraunces instance's is "Fraunces 9pt SemiBold").
/// </para>
/// <para>
/// <b>A missing file stops the host.</b> Startup registers the faces (<c>DependencyInjection</c>); a face or its licence
/// absent from the directory throws <see cref="FileNotFoundException" /> naming the file and the directory, so a deploy
/// that dropped them fails at once rather than at the first PDF.
/// </para>
/// </remarks>
internal static class PdfFonts
{
    /// <summary>The body face: every word but the wordmark and the commands.</summary>
    public const string Body = "Source Sans 3";

    /// <summary>The wordmark's face: "Wombat" in the footer.</summary>
    public const string Display = "Fraunces";

    /// <summary>The commands' face (".pdf-mono").</summary>
    public const string Mono = "Source Code Pro";

    /// <summary>The faces, by file name, the family each is registered under, and the licence file beside it.</summary>
    internal static readonly IReadOnlyList<(string File, string Family, string Licence)> Faces =
    [
        ("SourceSans3-Regular.ttf", Body, "OFL-SourceSans3.txt"),
        ("SourceSans3-Semibold.ttf", Body, "OFL-SourceSans3.txt"),
        ("SourceSans3-Bold.ttf", Body, "OFL-SourceSans3.txt"),
        ("SourceCodePro-Regular.ttf", Mono, "OFL-SourceCodePro.txt"),
        ("Fraunces-SemiBold-opsz9.ttf", Display, "OFL-Fraunces.txt"),
    ];

    /// <summary>The directory the faces ship in: <c>Reporting/Fonts/</c> beside the application's assemblies.</summary>
    public static string FontDirectory { get; } = Path.Combine(AppContext.BaseDirectory, "Reporting", "Fonts");

    /// <summary>A shipped file's full path, or <see cref="FileNotFoundException" /> naming what is missing and where.</summary>
    internal static string PathOf(string file, string directory)
    {
        var path = Path.Combine(directory, file);
        return File.Exists(path)
            ? path
            : throw new FileNotFoundException(
                $"The PDF font file {file} is missing from {directory}. Wombat's PDF faces ship as files beside the "
                + "application (src/Wombat.Infrastructure/Reporting/Fonts, copied to Reporting/Fonts by the build and by "
                + "dotnet publish), each with its OFL licence; restore the directory and start again.",
                path);
    }

    private static readonly Lazy<bool> Registered = new(Register, LazyThreadSafetyMode.ExecutionAndPublication);

    private static readonly Lazy<string> Mark = new(
        () => ReadText("Wombat.Reporting.Brand.wombat-mark.svg"), LazyThreadSafetyMode.ExecutionAndPublication);

    /// <summary>The brand mark's SVG (<c>wwwroot/brand/wombat-mark.svg</c>, copied).</summary>
    public static string MarkSvg => Mark.Value;

    /// <summary>Registers the five faces once in the process and turns host fonts off. Idempotent.</summary>
    public static void EnsureRegistered() => _ = Registered.Value;

    private static bool Register()
    {
        QuestPDF.Settings.UseEnvironmentFonts = false;
        foreach (var (file, family, licence) in Faces)
        {
            _ = PathOf(licence, FontDirectory);
            using var stream = File.OpenRead(PathOf(file, FontDirectory));
            FontManager.RegisterFontWithCustomName(family, stream);
        }

        return true;
    }

    private static Stream Open(string resource)
        => typeof(PdfFonts).Assembly.GetManifestResourceStream(resource)
           ?? throw new InvalidOperationException($"The embedded resource {resource} is missing.");

    private static string ReadText(string resource)
    {
        using var reader = new StreamReader(Open(resource));
        return reader.ReadToEnd();
    }
}
