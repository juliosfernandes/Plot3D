"""
Converts the raw frames written by src/tests/Plot3D.GLTests (RGBA, bottom-up rows) into PNGs.

    python tools/gl_frames_to_png.py <gl-output-dir> [png-dir]
"""
import glob
import os
import sys

from PIL import Image

src = sys.argv[1]
dst = sys.argv[2] if len(sys.argv) > 2 else src
os.makedirs(dst, exist_ok=True)
width, height = (int(v) for v in open(os.path.join(src, 'size.txt')).read().split())
count = 0
for path in sorted(glob.glob(os.path.join(src, '*.rgba'))):
    image = Image.frombytes('RGBA', (width, height), open(path, 'rb').read()).transpose(Image.FLIP_TOP_BOTTOM)
    background = Image.new('RGBA', image.size, (255, 255, 255, 255))
    Image.alpha_composite(background, image).convert('RGB').save(
        os.path.join(dst, os.path.basename(path)[:-5] + '.png'))
    count += 1
print('converted', count, 'frames')
