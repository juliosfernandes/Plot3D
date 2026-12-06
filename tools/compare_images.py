"""
Compares rendered figures with the approved baseline (roadmap, phase 0).

    python tools/compare_images.py <baseline-dir> <render-dir> [--diff-dir DIR] [--fail-above FRACTION]

For every PNG in the baseline with a counterpart in the render dir, reports:
- changed: fraction of pixels whose largest channel difference exceeds --threshold (default 48 of 255);
- mean:    mean absolute difference over all channels (0-255).

Antialiasing and text rasterization differ slightly between machines, so a handful of changed pixels along
edges is normal; a real regression (a plottable missing, axes moved, wrong colors) changes a large fraction.

Writes a diff image per changed figure (changed pixels in red over a faded render) to --diff-dir.
With --fail-above, exits with code 1 if any figure changed more than that fraction (default: report only).
"""
import argparse
import glob
import os
import sys

from PIL import Image, ImageChops


def compare(baseline_path, render_path, threshold):
    a = Image.open(baseline_path).convert('RGB')
    b = Image.open(render_path).convert('RGB')
    if a.size != b.size:
        return None, None, a.size, b.size
    diff = ImageChops.difference(a, b)
    channels = diff.split()
    largest = ImageChops.lighter(ImageChops.lighter(channels[0], channels[1]), channels[2])
    histogram = largest.histogram()
    total = a.size[0] * a.size[1]
    changed = sum(histogram[threshold + 1:]) / float(total)
    mean = sum(i * n for i, n in enumerate(diff.convert('L').histogram())) / float(total)
    return changed, mean, largest, b


def write_diff(largest, render, threshold, path):
    mask = largest.point(lambda v: 255 if v > threshold else 0)
    faded = Image.blend(render, Image.new('RGB', render.size, 'white'), 0.7)
    red = Image.new('RGB', render.size, (230, 0, 0))
    Image.composite(red, faded, mask).save(path)


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument('baseline')
    parser.add_argument('render')
    parser.add_argument('--diff-dir')
    parser.add_argument('--threshold', type=int, default=48)
    parser.add_argument('--fail-above', type=float)
    args = parser.parse_args()

    if args.diff_dir:
        os.makedirs(args.diff_dir, exist_ok=True)

    rows, failures, missing = [], [], []
    for baseline_path in sorted(glob.glob(os.path.join(args.baseline, '*.png'))):
        name = os.path.basename(baseline_path)
        render_path = os.path.join(args.render, name)
        if not os.path.exists(render_path):
            missing.append(name)
            continue
        changed, mean, largest, render = compare(baseline_path, render_path, args.threshold)
        if changed is None:
            rows.append((name, 'size %s -> %s' % (largest, render), ''))
            failures.append(name)
            continue
        rows.append((name, '%.4f' % changed, '%.2f' % mean))
        if args.diff_dir and changed > 0:
            write_diff(largest, render, args.threshold, os.path.join(args.diff_dir, name))
        if args.fail_above is not None and changed > args.fail_above:
            failures.append(name)

    width = max([len(r[0]) for r in rows] + [10])
    print('%-*s  %10s  %6s' % (width, 'figure', 'changed', 'mean'))
    for name, changed, mean in rows:
        print('%-*s  %10s  %6s' % (width, name, changed, mean))
    print('compared %d figures; missing renders: %s' % (len(rows), missing or 'none'))
    if failures:
        print('IMAGE REGRESSIONS (> %s changed): %s' % (args.fail_above, ', '.join(failures)))
        sys.exit(1)
    print('IMAGE COMPARISON OK')


if __name__ == '__main__':
    main()
