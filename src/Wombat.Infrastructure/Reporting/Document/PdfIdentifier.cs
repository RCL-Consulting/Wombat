using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace Wombat.Infrastructure.Reporting;

/// <summary>
/// Makes a tagged PDF's identifier content-derived (T406), so the same data still gives the same bytes (T078, A1).
/// </summary>
/// <remarks>
/// <para>
/// <b>Why.</b> With PDF/UA conformance on, QuestPDF (2026.2.4 and 2026.9.2 alike; Skia's PDF backend) writes an XMP
/// packet, and with it an identifier made afresh on every render: the trailer's <c>/ID</c> and the XMP's <c>xmpMM:DocumentID</c> and
/// <c>xmpMM:InstanceID</c> (<c>uuid:…</c>). QuestPDF warns that the setting "makes the document non-reproducible";
/// measured, that id, written four times, is the only thing that differs between two renders. Provenance here is the
/// file's SHA-256 (T078), so a random id would make every export of the same data a different file. This is the
/// content-derived id PdfMetadata's Q4 anticipated.
/// </para>
/// <para>
/// <b>How.</b> The id is blanked (the XMP's two UUIDs to zeros, the trailer's <c>/ID</c> to zeros in hex), the blanked file
/// is hashed (SHA-256), and the first 16 bytes of that hash, stamped as an RFC 9562 version 8 (custom) UUID, are written
/// back: in the XMP at the same length, so no object moves; in the trailer as <c>[&lt;hex&gt; &lt;hex&gt;]</c>, which
/// nothing points past (<c>startxref</c> names the table before it). Skia writes the trailer's id as a hex or a literal
/// string, whichever is shorter (about one render in seventy is literal, measured), so its length varies and the
/// rewritten trailer is the one form. A writer change that moves the id somewhere this does not find (a compressed XMP
/// packet, a second id) throws rather than ship a file that differs on every render. A file with no trailer id (QuestPDF
/// writes none untagged) is returned as it is.
/// </para>
/// </remarks>
internal static partial class PdfIdentifier
{
    private const string BlankUuid = "00000000-0000-0000-0000-000000000000";

    public static byte[] MakeContentDerived(byte[] pdf)
    {
        ArgumentNullException.ThrowIfNull(pdf);
        var text = Encoding.Latin1.GetString(pdf);

        var xref = text.LastIndexOf("\nxref", StringComparison.Ordinal);
        var trailer = xref < 0 ? null : TrailerId().Match(text, xref);
        if (trailer is null || !trailer.Success)
        {
            // An untagged render (a test's own document, without PdfMetadata.Settings) writes no id: nothing random to replace.
            return pdf;
        }

        var first = StringBytes(trailer.Groups[1].Value);
        var second = StringBytes(trailer.Groups[2].Value);
        if (first.Length != 16 || !first.AsSpan().SequenceEqual(second))
        {
            throw new InvalidDataException("The trailer's /ID is not one 16-byte id written twice (T406): the writer changed.");
        }

        var uuid = Hyphenated(Convert.ToHexString(first)).ToLowerInvariant();
        var uuidAt = AllIndexes(text, uuid);
        if (uuidAt.Count != 2 || uuidAt.Any(at => at > trailer.Index))
        {
            throw new InvalidDataException(
                $"The PDF's id is written {uuidAt.Count} times as a UUID before its trailer, not twice (T406): the writer changed.");
        }

        var blanked = WithTrailerId(pdf, trailer, new string('0', 32));
        foreach (var at in uuidAt)
        {
            Encoding.ASCII.GetBytes(BlankUuid).CopyTo(blanked, at);
        }

        var id = SHA256.HashData(blanked).AsSpan(0, 16).ToArray();
        id[6] = (byte)((id[6] & 0x0F) | 0x80); // version 8: custom
        id[8] = (byte)((id[8] & 0x3F) | 0x80); // the RFC 9562 variant
        var hex = Convert.ToHexString(id);

        var result = WithTrailerId(pdf, trailer, hex);
        var derivedUuid = Encoding.ASCII.GetBytes(Hyphenated(hex).ToLowerInvariant());
        foreach (var at in uuidAt)
        {
            // Before the trailer, so the offset holds in the rewritten file.
            derivedUuid.CopyTo(result, at);
        }

        return result;
    }

    /// <summary>The file with its trailer's <c>/ID</c> replaced by <c>/ID [&lt;hex&gt; &lt;hex&gt;]</c>.</summary>
    private static byte[] WithTrailerId(byte[] pdf, Match trailer, string hex)
    {
        var replacement = Encoding.ASCII.GetBytes($"/ID [<{hex}> <{hex}>]");
        var result = new byte[pdf.Length - trailer.Length + replacement.Length];
        pdf.AsSpan(0, trailer.Index).CopyTo(result);
        replacement.CopyTo(result, trailer.Index);
        pdf.AsSpan(trailer.Index + trailer.Length).CopyTo(result.AsSpan(trailer.Index + replacement.Length));
        return result;
    }

    /// <summary>The bytes of a PDF string as written: <c>&lt;hex&gt;</c>, or <c>(literal)</c> with its escapes.</summary>
    private static byte[] StringBytes(string written)
    {
        if (written.StartsWith('<'))
        {
            var hex = new string(written[1..^1].Where(Uri.IsHexDigit).ToArray());
            return Convert.FromHexString(hex.Length % 2 == 0 ? hex : hex + "0");
        }

        var bytes = new List<byte>();
        for (var i = 1; i < written.Length - 1; i++)
        {
            var c = written[i];
            if (c != '\\')
            {
                bytes.Add((byte)c);
                continue;
            }

            var escaped = written[++i];
            if (escaped is >= '0' and <= '7')
            {
                var octal = escaped - '0';
                for (var digits = 1; digits < 3 && written[i + 1] is >= '0' and <= '7'; digits++)
                {
                    octal = (octal * 8) + (written[++i] - '0');
                }

                bytes.Add((byte)octal);
            }
            else if (escaped is '\r' or '\n')
            {
                // A line continuation: the backslash and the end of line are not part of the string.
                if (escaped == '\r' && written[i + 1] == '\n')
                {
                    i++;
                }
            }
            else
            {
                bytes.Add((byte)(escaped switch
                {
                    'n' => '\n',
                    'r' => '\r',
                    't' => '\t',
                    'b' => '\b',
                    'f' => '\f',
                    _ => escaped
                }));
            }
        }

        return bytes.ToArray();
    }

    private static string Hyphenated(string hex)
        => $"{hex[..8]}-{hex[8..12]}-{hex[12..16]}-{hex[16..20]}-{hex[20..]}";

    private static List<int> AllIndexes(string text, string value)
    {
        var found = new List<int>();
        for (var at = text.IndexOf(value, StringComparison.Ordinal);
             at >= 0;
             at = text.IndexOf(value, at + value.Length, StringComparison.Ordinal))
        {
            found.Add(at);
        }

        return found;
    }

    // Each part a hex string, or a literal string whose escapes (a backslash and the character after it) are taken whole:
    // the id is random bytes, so a literal may hold parentheses, which Skia escapes.
    [GeneratedRegex(@"/ID\s*\[\s*(<[0-9A-Fa-f\s]*>|\((?:\\.|[^\\()])*\))\s*(<[0-9A-Fa-f\s]*>|\((?:\\.|[^\\()])*\))\s*\]", RegexOptions.Singleline)]
    private static partial Regex TrailerId();
}
