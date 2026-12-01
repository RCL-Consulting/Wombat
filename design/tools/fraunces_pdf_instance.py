"""Cut Wombat's PDF Fraunces face (T405 § 0): SemiBold at opsz 9, SOFT 0, WONK 1, as a static TrueType font.

Usage: python fraunces_instance.py <fraunces-var.woff2> <out.ttf>
1. fontTools.varLib.instancer pins every axis (wght 600, opsz 9, SOFT 0, WONK 1) with --static semantics.
2. WONK 1 leaves an always-on 'rvrn' lookup (h m n s & ñ -> their .alt glyphs). A PDF's /ToUnicode map is built from
   the cmap, so a glyph reached only through rvrn has no character ("Wombat" extracts as "Wo+bat"). The rvrn
   substitution is folded into the cmap and the rvrn feature dropped: the same glyphs are drawn, and each maps back to
   its character.
3. Saved as plain TrueType (the source is WOFF2), no subsetting, names as the instancer wrote them.
"""
import sys
from fontTools.ttLib import TTFont
from fontTools.varLib import instancer

src, out = sys.argv[1], sys.argv[2]
font = instancer.instantiateVariableFont(
    TTFont(src), {"wght": 600, "opsz": 9, "SOFT": 0, "WONK": 1}, inplace=False, updateFontNames=True, static=True)
gsub = font["GSUB"].table
rvrn = [r for r in gsub.FeatureList.FeatureRecord if r.FeatureTag == "rvrn"]
mapping = {}
for record in rvrn:
    for index in record.Feature.LookupListIndex:
        lookup = gsub.LookupList.Lookup[index]
        assert lookup.LookupType == 1, "rvrn is expected to hold single substitutions only"
        for sub in lookup.SubTable:
            mapping.update(sub.mapping)
for table in font["cmap"].tables:
    for code, glyph in list(table.cmap.items()):
        if glyph in mapping:
            table.cmap[code] = mapping[glyph]
# Drop rvrn from every script's language systems and from the feature list.
keep = [i for i, r in enumerate(gsub.FeatureList.FeatureRecord) if r.FeatureTag != "rvrn"]
remap = {old: new for new, old in enumerate(keep)}
gsub.FeatureList.FeatureRecord = [gsub.FeatureList.FeatureRecord[i] for i in keep]
gsub.FeatureList.FeatureCount = len(keep)
for script in gsub.ScriptList.ScriptRecord:
    systems = [script.Script.DefaultLangSys] + [l.LangSys for l in script.Script.LangSysRecord]
    for system in systems:
        if system is None:
            continue
        system.FeatureIndex = [remap[i] for i in system.FeatureIndex if i in remap]
        system.FeatureCount = len(system.FeatureIndex)
font.flavor = None
font.save(out)
print("folded into cmap:", sorted(mapping.items()))
