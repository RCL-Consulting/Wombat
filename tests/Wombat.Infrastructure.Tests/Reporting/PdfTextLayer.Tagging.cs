using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace Wombat.Infrastructure.Tests.Reporting;

/// <summary>
/// The machine-checkable half of PDF/UA-1 (ISO 14289-1) that a Wombat PDF can get wrong, read from the file itself (T406),
/// with the same reader as the text layer. Not veraPDF: it holds what the build can break between veraPDF runs.
/// </summary>
/// <remarks>
/// <para>What it checks, each a fault when it fails (the clause of ISO 14289-1, or the Matterhorn Protocol's checkpoint):</para>
/// <list type="bullet">
/// <item>The catalog: <c>/MarkInfo &lt;&lt;/Marked true&gt;&gt;</c> (7.1), a <c>/StructTreeRoot</c> (7.1), <c>/Lang</c>
/// (7.2), <c>/ViewerPreferences</c> with <c>/DisplayDocTitle true</c> (7.1); the XMP's <c>pdfuaid:part</c> 1 (5) and a
/// <c>dc:title</c> (7.1).</item>
/// <item>Every page's content and every form it draws: nothing is painted (text, a path, an image, a form) outside marked
/// content, and every marked-content sequence but an artifact carries an MCID (7.1: "content shall be marked as an
/// artifact or tagged as real content"; Matterhorn 01-001 and 01-002).</item>
/// <item>The structure tree, read depth first: the first heading is an H1 and no heading skips a level downward (7.4.2;
/// Matterhorn 14-002, 14-003); every Figure has <c>/Alt</c> (7.3; 13-004); a Table holds only THead, TBody, TFoot, TR and
/// Caption, a THead/TBody/TFoot only TR, a TR only TH and TD (7.5; 15); a TOCI sits in a TOC; a Link holds its annotation
/// (7.18.5; 28-011).</item>
/// <item>Every link annotation has a <c>/StructParent</c> and <c>/Contents</c> (7.18.1, 7.18.5; 28-004, 28-011); every page
/// with annotations has <c>/Tabs /S</c> (7.18.3; 28-002).</item>
/// </list>
/// </remarks>
internal static partial class PdfTextLayer
{
    /// <summary>One element of the structure tree: its depth (the root's kids are 0), its type, and its /Alt.</summary>
    public sealed record StructureNode(int Depth, string Type, string? Alt);

    /// <summary>The structure tree's elements, depth first, as a screen reader meets them.</summary>
    public static IReadOnlyList<StructureNode> Structure(byte[] pdf)
    {
        var objects = ReadObjects(pdf);
        var catalog = objects.Values.Single(o => TypeIs(o.Dictionary, "Catalog"));
        var root = objects[Reference(catalog.Dictionary, "StructTreeRoot")];
        var nodes = new List<StructureNode>();
        foreach (var kid in StructureKids(objects, root.Dictionary))
        {
            Walk(objects, kid, 0, nodes);
        }

        return nodes;
    }

    /// <summary>Every PDF/UA-1 fault this reader can see (the remarks list them); empty for a conforming file.</summary>
    public static IReadOnlyList<string> PdfUaFaults(byte[] pdf)
    {
        var faults = new List<string>();
        var objects = ReadObjects(pdf);
        var catalog = objects.Values.Single(o => TypeIs(o.Dictionary, "Catalog")).Dictionary;

        if (!Regex.IsMatch(Resolve(objects, catalog, "MarkInfo"), @"/Marked\s+true"))
        {
            faults.Add("The catalog's /MarkInfo does not say /Marked true.");
        }

        if (!catalog.Contains("/StructTreeRoot", StringComparison.Ordinal))
        {
            faults.Add("The catalog has no /StructTreeRoot.");
            return faults;
        }

        if (!Regex.IsMatch(catalog, @"/Lang\s*\("))
        {
            faults.Add("The catalog has no /Lang.");
        }

        if (!Regex.IsMatch(Resolve(objects, catalog, "ViewerPreferences"), @"/DisplayDocTitle\s+true"))
        {
            faults.Add("The catalog's /ViewerPreferences do not say /DisplayDocTitle true.");
        }

        var xmp = Encoding.UTF8.GetString(objects[Reference(catalog, "Metadata")].Stream());
        if (!Regex.IsMatch(xmp, @"<pdfuaid:part>\s*1\s*</pdfuaid:part>|pdfuaid:part\s*=\s*""1"""))
        {
            faults.Add("The XMP does not say pdfuaid:part 1.");
        }

        if (!xmp.Contains("<dc:title>", StringComparison.Ordinal))
        {
            faults.Add("The XMP has no dc:title.");
        }

        var pages = new List<PdfObject>();
        CollectPages(objects, objects[Reference(catalog, "Pages")], pages);
        foreach (var (page, index) in pages.Select((page, index) => (page, index + 1)))
        {
            var resources = Resolve(objects, page.Dictionary, "Resources");
            foreach (var contents in References(page.Dictionary, "Contents"))
            {
                MarkedContentFaults(objects, objects[contents].Stream(), resources, $"page {index}", faults);
            }

            if (page.Dictionary.Contains("/Annots", StringComparison.Ordinal))
            {
                if (!Regex.IsMatch(page.Dictionary, @"/Tabs\s*/S(?![A-Za-z])"))
                {
                    faults.Add($"Page {index} has annotations and no /Tabs /S.");
                }

                foreach (var annotation in AnnotationDictionaries(objects, page.Dictionary))
                {
                    if (!TypeIs(annotation, "Link", key: "Subtype"))
                    {
                        continue;
                    }

                    if (!annotation.Contains("/StructParent", StringComparison.Ordinal))
                    {
                        faults.Add($"A link on page {index} has no /StructParent.");
                    }

                    if (!annotation.Contains("/Contents", StringComparison.Ordinal))
                    {
                        faults.Add($"A link on page {index} has no /Contents.");
                    }
                }
            }
        }

        StructureFaults(objects, catalog, faults);
        return faults;
    }

    // ─── Marked content ─────────────────────────────────────────────────────────

    private static readonly HashSet<string> Painting =
        ["Tj", "TJ", "'", "\"", "f", "F", "f*", "S", "s", "B", "B*", "b", "b*", "sh", "Do", "BI"];

    private static void MarkedContentFaults(
        Dictionary<int, PdfObject> objects,
        byte[] content,
        string resources,
        string where,
        List<string> faults,
        int depth = 0)
    {
        var xObjects = NamedReferences(objects, resources, "XObject");
        var operands = new List<object>();
        var untagged = 0;
        foreach (var token in Tokens(content))
        {
            if (token is not Operator op)
            {
                operands.Add(token);
                continue;
            }

            switch (op.Name)
            {
                case "BMC":
                    depth++;
                    if (((Name)operands[^1]).Value != "Artifact")
                    {
                        faults.Add($"{where}: /{((Name)operands[^1]).Value} BMC is neither an artifact nor tagged (no MCID).");
                    }

                    break;
                case "BDC":
                    var tag = ((Name)operands[^2]).Value;
                    // A span inside tagged content that only replaces its glyphs' text (QuestPDF 2026.9's no-break space,
                    // T415) belongs to the sequence around it, so it needs no MCID of its own.
                    if (tag != "Artifact" && operands[^1] is Name { Value: var properties } && !properties.Contains("/MCID", StringComparison.Ordinal)
                        && !(depth > 0 && properties.Contains("/ActualText", StringComparison.Ordinal)))
                    {
                        faults.Add($"{where}: /{tag} BDC carries no MCID.");
                    }

                    depth++;
                    break;
                case "EMC":
                    depth--;
                    break;
                case "Do" when xObjects.TryGetValue(((Name)operands[^1]).Value, out var xObjectId)
                    && TypeIs(objects[xObjectId].Dictionary, "Form", key: "Subtype"):
                    if (depth == 0)
                    {
                        untagged++;
                    }

                    var form = objects[xObjectId];
                    var formResources = form.Dictionary.Contains("/Resources", StringComparison.Ordinal)
                        ? Resolve(objects, form.Dictionary, "Resources")
                        : resources;
                    // A form drawn inside marked content inherits it; one drawn outside must mark its own.
                    MarkedContentFaults(objects, form.Stream(), formResources, $"{where} (form {xObjectId})", faults, depth);
                    break;
                default:
                    if (depth == 0 && Painting.Contains(op.Name))
                    {
                        untagged++;
                    }

                    break;
            }

            operands.Clear();
        }

        if (untagged > 0)
        {
            faults.Add($"{where}: {untagged.ToString(CultureInfo.InvariantCulture)} painting operators outside any marked content.");
        }
    }

    // ─── Annotations ────────────────────────────────────────────────────────────

    private static IEnumerable<string> AnnotationDictionaries(Dictionary<int, PdfObject> objects, string page)
    {
        var match = Regex.Match(page, @"/Annots\s*(\[[^\]]*\]|\d+\s+\d+\s+R)");
        var value = match.Groups[1].Value;
        if (!value.StartsWith('['))
        {
            // An indirect array: read it from its object.
            var id = int.Parse(IndirectReference().Match(value).Groups[1].Value, CultureInfo.InvariantCulture);
            value = objects[id].Dictionary;
        }

        foreach (Match reference in IndirectReference().Matches(value))
        {
            yield return objects[int.Parse(reference.Groups[1].Value, CultureInfo.InvariantCulture)].Dictionary;
        }
    }

    // ─── The structure tree ─────────────────────────────────────────────────────

    private static readonly Dictionary<string, string[]> AllowedKids = new(StringComparer.Ordinal)
    {
        ["Table"] = ["THead", "TBody", "TFoot", "TR", "Caption"],
        ["THead"] = ["TR"],
        ["TBody"] = ["TR"],
        ["TFoot"] = ["TR"],
        ["TR"] = ["TH", "TD"],
    };

    private static void StructureFaults(Dictionary<int, PdfObject> objects, string catalog, List<string> faults)
    {
        var root = objects[Reference(catalog, "StructTreeRoot")];
        var lastHeading = 0;
        foreach (var kid in StructureKids(objects, root.Dictionary))
        {
            Check(kid, parent: null);
        }

        void Check(int id, string? parent)
        {
            var element = objects[id].Dictionary;
            var type = StructureType(element);
            if (parent is not null && AllowedKids.TryGetValue(parent, out var allowed) && !allowed.Contains(type))
            {
                faults.Add($"A {type} sits in a {parent}.");
            }

            if (type == "TOCI" && parent != "TOC")
            {
                faults.Add($"A TOCI sits in a {parent ?? "the root"}, not a TOC.");
            }

            if (HeadingLevel().Match(type) is { Success: true } heading)
            {
                var level = int.Parse(heading.Groups[1].Value, CultureInfo.InvariantCulture);
                if (lastHeading == 0 && level != 1)
                {
                    faults.Add($"The first heading is an {type}, not an H1.");
                }
                else if (level > lastHeading + 1)
                {
                    faults.Add($"An {type} follows an H{lastHeading.ToString(CultureInfo.InvariantCulture)}: a level is skipped.");
                }

                lastHeading = level;
            }

            if (type == "Figure" && Alt(element) is null)
            {
                faults.Add("A Figure has no /Alt.");
            }

            if (type == "Link" && !Regex.IsMatch(KidsValue(element), @"/Type\s*/OBJR"))
            {
                faults.Add("A Link holds no annotation (OBJR).");
            }

            foreach (var kid in StructureKids(objects, element))
            {
                Check(kid, type);
            }
        }
    }

    private static void Walk(Dictionary<int, PdfObject> objects, int id, int depth, List<StructureNode> nodes)
    {
        var element = objects[id].Dictionary;
        nodes.Add(new StructureNode(depth, StructureType(element), Alt(element)));
        foreach (var kid in StructureKids(objects, element))
        {
            Walk(objects, kid, depth + 1, nodes);
        }
    }

    private static string StructureType(string element)
        => StructureTypeName().Match(element) is { Success: true } match
            ? match.Groups[1].Value
            : throw new InvalidDataException($"A structure element without /S: {element}");

    private static string? Alt(string element)
    {
        var at = OwnKey(element, "Alt");
        if (at < 0)
        {
            return null;
        }

        while (IsWhitespace(element[at]))
        {
            at++;
        }

        byte[] bytes;
        if (element[at] == '(')
        {
            bytes = LiteralString(element, ref at);
        }
        else
        {
            // A hex string: what Skia writes when it is the shorter form (text outside ASCII, as UTF-16BE).
            var close = element.IndexOf('>', at);
            var hex = new string(element[(at + 1)..close].Where(Uri.IsHexDigit).ToArray());
            bytes = Convert.FromHexString(hex.Length % 2 == 0 ? hex : hex + "0");
        }

        // A text string: UTF-16BE behind its byte-order mark, else PDFDocEncoding (Latin-1 for what Wombat writes).
        return bytes is [0xFE, 0xFF, ..]
            ? Encoding.BigEndianUnicode.GetString(bytes, 2, bytes.Length - 2)
            : Encoding.Latin1.GetString(bytes);
    }

    /// <summary>The value of the element's own <c>/K</c>: an array, one reference, an MCID or a dictionary, as written.</summary>
    private static string KidsValue(string element)
    {
        var at = OwnKey(element, "K");
        if (at < 0)
        {
            return string.Empty;
        }

        var position = at;
        while (IsWhitespace(element[position]))
        {
            position++;
        }

        if (element[position] == '[')
        {
            var depth = 0;
            for (var i = position; i < element.Length; i++)
            {
                if (element[i] == '[')
                {
                    depth++;
                }
                else if (element[i] == ']' && --depth == 0)
                {
                    return element[position..(i + 1)];
                }
            }

            throw new InvalidDataException("An unterminated /K array.");
        }

        if (element.AsSpan(position).StartsWith("<<"))
        {
            return element[position..DictionaryEnd(element, position)];
        }

        var reference = Regex.Match(element[position..], @"^(\d+\s+\d+\s+R|\d+)");
        return reference.Value;
    }

    /// <summary>The child structure elements (by object id) of a structure element or the root, in order.</summary>
    private static IEnumerable<int> StructureKids(Dictionary<int, PdfObject> objects, string element)
    {
        // Dictionaries in /K (marked-content and object references) name pages and annotations, not kids: drop them.
        var kids = NestedDictionary().Replace(KidsValue(element), " ");
        foreach (Match reference in IndirectReference().Matches(kids))
        {
            var id = int.Parse(reference.Groups[1].Value, CultureInfo.InvariantCulture);
            if (objects.TryGetValue(id, out var kid) && TypeIs(kid.Dictionary, "StructElem"))
            {
                yield return id;
            }
        }
    }

    /// <summary>
    /// The index just past <c>/‹key›</c> at the dictionary's own level (not inside a nested dictionary or array), or -1.
    /// </summary>
    private static int OwnKey(string dictionary, string key)
    {
        var depth = 0;
        for (var i = 0; i < dictionary.Length; i++)
        {
            switch (dictionary[i])
            {
                case '(':
                    LiteralString(dictionary, ref i);
                    i--;
                    break;
                case '<' when i + 1 < dictionary.Length && dictionary[i + 1] == '<':
                    depth++;
                    i++;
                    break;
                case '<':
                    // A hex string: skip it whole, so its closing '>' never reads as half of a '>>'.
                    i = dictionary.IndexOf('>', i);
                    break;
                case '>' when i + 1 < dictionary.Length && dictionary[i + 1] == '>':
                    depth--;
                    i++;
                    break;
                case '[':
                    depth++;
                    break;
                case ']':
                    depth--;
                    break;
                case '/' when depth == 1
                              && string.CompareOrdinal(dictionary, i + 1, key, 0, key.Length) == 0
                              && (i + 1 + key.Length >= dictionary.Length || !IsRegular(dictionary[i + 1 + key.Length])):
                    return i + 1 + key.Length;
            }
        }

        return -1;
    }

    [GeneratedRegex(@"/S\s*/([A-Za-z0-9]+)")]
    private static partial Regex StructureTypeName();

    [GeneratedRegex(@"^H([1-6])$")]
    private static partial Regex HeadingLevel();

    [GeneratedRegex(@"<<[^<>]*>>")]
    private static partial Regex NestedDictionary();
}
