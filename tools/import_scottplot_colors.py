"""
Generates Plot3D's colormaps and palettes from a ScottPlot 5 checkout, so the colors match ScottPlot exactly.

    git clone --depth 1 https://github.com/ScottPlot/ScottPlot.git /tmp/ScottPlot
    python tools/import_scottplot_colors.py /tmp/ScottPlot

Writes src/Plot3D/Colormaps/<Name>.cs and src/Plot3D/Palettes/<Name>.cs (C# 7.3), keeping each source file's
attribution and license notice. Colormap tables are stored as 0xRRGGBB integers.
"""
import glob
import os
import re
import sys

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
OUT_CMAP = os.path.join(ROOT, 'src', 'Plot3D', 'Colormaps')
OUT_PAL = os.path.join(ROOT, 'src', 'Plot3D', 'Palettes')

# Hand-written in Plot3D (formulas, wrappers or helpers), not imported as tables.
SKIP_CMAPS = {'Custom', 'CustomInterpolated', 'CustomPalette', 'Reversed', 'Inverted', 'InvertedHue',
              'Grayscale', 'GrayscaleReversed', 'MellowRainbow'}
SKIP_PALETTES = {'Custom', 'ColorblindFriendlyDark'}


def header(text):
    """Comment lines before the namespace declaration (attribution and license)."""
    head = text.split('namespace ScottPlot')[0].strip()
    head = head.replace('\r\n', '\n')
    return head + '\n\n' if head else ''


def name_of(text, cls):
    m = re.search(r'Name\s*(?:=>|\{\s*get;\s*\}\s*=)\s*"([^"]*)"', text)
    return m.group(1) if m else cls


def colormap_table(text):
    body = text.split('namespace ScottPlot', 1)[1]
    triples = re.findall(r'new\s*\(\s*(\d+)\s*,\s*(\d+)\s*,\s*(\d+)\s*\)', body)
    if triples:
        return [(int(r) << 16) | (int(g) << 8) | int(b) for r, g, b in triples]
    m = re.search(r'(?:int|uint)\[\]\s+\w+\s*=\s*(?:new\s+u?int\[\d*\]\s*)?[\[{](.*?)[\]}]\s*;', body, re.S)
    if not m:
        raise ValueError('no color table')
    return [int(v) & 0xFFFFFF for v in re.findall(r'-?\d+', m.group(1))]


def write_colormap(path):
    cls = os.path.splitext(os.path.basename(path))[0]
    text = open(path, encoding='utf-8').read()
    table = colormap_table(text)
    rows = []
    for i in range(0, len(table), 8):
        rows.append('            ' + ', '.join('0x%06X' % v for v in table[i:i + 8]) + ',')
    src = (header(text) + 'namespace Plot3D.Colormaps\n{\n'
           '    /// <summary>%s colormap (%d colors, the same as ScottPlot 5).</summary>\n'
           '    public class %s : TableColormap\n    {\n'
           '        public %s() : base("%s", Table) { }\n\n'
           '        private static readonly int[] Table =\n        {\n%s\n        };\n    }\n}\n'
           % (name_of(text, cls), len(table), cls, cls, name_of(text, cls), '\n'.join(rows)))
    open(os.path.join(OUT_CMAP, cls + '.cs'), 'w', encoding='utf-8', newline='\n').write(src)
    return cls


def write_palette(path):
    cls = os.path.splitext(os.path.basename(path))[0]
    text = open(path, encoding='utf-8').read()
    body = text.split('namespace ScottPlot', 1)[1]
    m = re.search(r'string\[\]\s+\w+\s*=\s*[\[{](.*?)[\]}]\s*;', body, re.S)
    hexes = re.findall(r'"(#[0-9A-Fa-f]{6,8})"', m.group(1))
    desc_m = re.search(r'Description\s*(?:=>|\{\s*get;\s*\}\s*=)\s*((?:"(?:[^"\\]|\\.)*"\s*\+?\s*)+);', body)
    desc = ' '.join(re.findall(r'"((?:[^"\\]|\\.)*)"', desc_m.group(1))) if desc_m else ''
    desc = re.sub(r'\s+', ' ', desc.replace('unque', 'unique')).strip()
    rows = []
    for i in range(0, len(hexes), 6):
        rows.append('            ' + ', '.join('"%s"' % h for h in hexes[i:i + 6]) + ',')
    src = (header(text) + 'namespace Plot3D.Palettes\n{\n'
           '    /// <summary>%s palette (%d colors, the same as ScottPlot 5).</summary>\n'
           '    public class %s : HexPalette\n    {\n'
           '        public %s() : base("%s", "%s", Hex) { }\n\n'
           '        private static readonly string[] Hex =\n        {\n%s\n        };\n    }\n}\n'
           % (name_of(text, cls), len(hexes), cls, cls, name_of(text, cls), desc.replace('"', '\\"'), '\n'.join(rows)))
    open(os.path.join(OUT_PAL, cls + '.cs'), 'w', encoding='utf-8', newline='\n').write(src)
    return cls


def main():
    sp = os.path.join(sys.argv[1], 'src', 'ScottPlot5', 'ScottPlot5')
    os.makedirs(OUT_CMAP, exist_ok=True)
    os.makedirs(OUT_PAL, exist_ok=True)
    cmaps = [write_colormap(p) for p in sorted(glob.glob(os.path.join(sp, 'Colormaps', '*.cs')))
             if os.path.splitext(os.path.basename(p))[0] not in SKIP_CMAPS]
    pals = [write_palette(p) for p in sorted(glob.glob(os.path.join(sp, 'Palettes', '*.cs')))
            if os.path.splitext(os.path.basename(p))[0] not in SKIP_PALETTES]
    print('%d colormaps: %s' % (len(cmaps), ', '.join(cmaps)))
    print('%d palettes: %s' % (len(pals), ', '.join(pals)))


if __name__ == '__main__':
    main()
