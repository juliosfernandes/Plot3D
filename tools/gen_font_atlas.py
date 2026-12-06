"""
Generates src/Plot3D.OpenGL/FontAtlas.bin: a signed distance field (SDF) atlas of Liberation Sans Regular
(SIL OFL 1.1, metric-compatible with Arial) for the OpenGL text renderer, so it needs no System.Drawing and no
installed font (roadmap, phase 2). One texture serves every size and text drawn in 3D planes.

    python tools/gen_font_atlas.py [path/to/LiberationSans-Regular.ttf]

Format (raw deflate): "P3DF", int32 version, int32 em size (px), float32 spread (px), int32 atlas width,
int32 atlas height, int32 glyph count, glyphs (int32 code point, int16 x, y, w, h in the atlas, float32 left and
top of the box relative to the pen on the baseline, y up, in px at the em size), then width*height bytes
(128 = on the outline, larger inside).
"""
import os
import struct
import sys
import zlib

import numpy as np
from PIL import Image, ImageDraw, ImageFont
from scipy.ndimage import distance_transform_edt

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
FONT = sys.argv[1] if len(sys.argv) > 1 else '/usr/share/fonts/truetype/liberation/LiberationSans-Regular.ttf'
OUT = os.path.join(ROOT, 'src', 'Plot3D.OpenGL', 'FontAtlas.bin')

EM = 40            # glyph size in the atlas (px per em)
SPREAD = 5.0       # distance range encoded around the outline (px at EM)
SUPER = 4          # rasterize at SUPER x EM for accurate distances
ATLAS_W = 1024
# same ranges as tools/gen_text_metrics.py
RANGES = [(0x20, 0x17F), (0x391, 0x3C9), (0x2010, 0x2027), (0x2070, 0x209F), (0x2190, 0x2199),
          (0x2212, 0x2212), (0x221A, 0x221E)]

from fontTools.ttLib import TTFont
cmap = TTFont(FONT).getBestCmap()
font = ImageFont.truetype(FONT, EM * SUPER)
pad = int(np.ceil(SPREAD)) + 1

glyphs = []
for start, end in RANGES:
    for cp in range(start, end + 1):
        if cp not in cmap or cp == 0x20:
            continue
        ch = chr(cp)
        size = EM * SUPER * 3
        img = Image.new('L', (size, size), 0)
        base = (EM * SUPER, EM * SUPER * 2)               # pen position on the baseline
        ImageDraw.Draw(img).text(base, ch, font=font, fill=255, anchor='ls')
        a = np.asarray(img)
        ys, xs = np.nonzero(a > 0)
        if len(xs) == 0:
            continue
        # box in atlas pixels, aligned to SUPER, with padding for the spread
        x0 = (xs.min() // SUPER - pad) * SUPER
        y0 = (ys.min() // SUPER - pad) * SUPER
        x1 = (xs.max() // SUPER + 1 + pad) * SUPER
        y1 = (ys.max() // SUPER + 1 + pad) * SUPER
        crop = a[y0:y1, x0:x1] >= 128
        inside = distance_transform_edt(crop)
        outside = distance_transform_edt(~crop)
        signed = (inside - outside) / SUPER                 # px at EM, positive inside
        # sample at the centers of the EM-sized pixels
        sampled = signed[SUPER // 2::SUPER, SUPER // 2::SUPER]
        values = np.clip(128 + sampled * (127.0 / SPREAD), 0, 255).astype(np.uint8)
        left = (x0 - base[0]) / SUPER
        top = (base[1] - y0) / SUPER
        glyphs.append((cp, values, left, top))

# shelf packing, tallest first
glyphs.sort(key=lambda g: -g[1].shape[0])
x = y = shelf = 0
placed = []
for cp, values, left, top in glyphs:
    h, w = values.shape
    if x + w > ATLAS_W:
        x = 0
        y += shelf + 1
        shelf = 0
    placed.append((cp, x, y, w, h, left, top, values))
    x += w + 1
    shelf = max(shelf, h)
height = y + shelf
atlas_h = 1
while atlas_h < height:
    atlas_h *= 2
atlas = np.zeros((atlas_h, ATLAS_W), np.uint8)
for cp, gx, gy, w, h, left, top, values in placed:
    atlas[gy:gy + h, gx:gx + w] = values

placed.sort(key=lambda p: p[0])
data = bytearray(b'P3DF')
data += struct.pack('<iifiii', 1, EM, SPREAD, ATLAS_W, atlas_h, len(placed))
for cp, gx, gy, w, h, left, top, values in placed:
    data += struct.pack('<ihhhhff', cp, gx, gy, w, h, left, top)
data += atlas.tobytes()
comp = zlib.compressobj(9, zlib.DEFLATED, -15)
packed = comp.compress(bytes(data)) + comp.flush()
open(OUT, 'wb').write(packed)
Image.fromarray(atlas).save('/tmp/font_atlas_preview.png')
print('%d glyphs, atlas %dx%d, %d bytes (%d raw)' % (len(placed), ATLAS_W, atlas_h, len(packed), len(data)))
