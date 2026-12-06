"""
Opens the published Blazor demo in headless Chromium (Playwright), waits for the plot, drags the mouse to rotate,
saves screenshots and prints the frame times the page reports. Used by the CI job `blazor`.

    python tools/blazor_smoke.py http://localhost:8000/ out-dir
"""
import sys
import time

from playwright.sync_api import sync_playwright

url, out = sys.argv[1], sys.argv[2]
errors = []
with sync_playwright() as p:
    browser = p.chromium.launch()
    page = browser.new_page(viewport={'width': 1280, 'height': 800})
    page.on('console', lambda m: print('console:', m.type, m.text) if m.type in ('error', 'warning') else None)
    page.on('pageerror', lambda e: errors.append(str(e)))
    start = time.time()
    page.goto(url + '#axes-matlab-style')
    page.wait_for_selector('.plot3d-view canvas', timeout=120000)
    page.wait_for_function("document.querySelector('.stats') && document.querySelector('.stats').textContent.includes('ms')", timeout=120000)
    print('loaded and first frame in %.1f s' % (time.time() - start))
    page.wait_for_timeout(1000)
    page.screenshot(path=out + '/blazor-demo.png')
    print('first frame:', page.inner_text('.stats'))

    box = page.query_selector('.plot3d-view').bounding_box()
    x, y = box['x'] + box['width'] / 2, box['y'] + box['height'] / 2
    page.mouse.move(x, y)
    page.mouse.down()
    times = []
    for i in range(10):
        page.mouse.move(x + 8 * (i + 1), y)
        page.wait_for_timeout(150)
        times.append(page.inner_text('.stats'))
    print('while dragging (fast mode):', ', '.join(times))
    page.mouse.up()
    page.wait_for_timeout(1500)
    print('after release (full quality):', page.inner_text('.stats'))
    page.screenshot(path=out + '/blazor-demo-rotated.png')

    for mode in ['', '?cpu']:
        for slug in ['axes-matlab-style', 'cfd-transparent-layers', 'parametric-teacup', 'scatter-lorenz']:
            page.goto(url + mode + '#' + slug)
            page.reload()
            page.wait_for_function("document.querySelector('.stats') && document.querySelector('.stats').textContent.includes('ms')", timeout=120000)
            page.wait_for_timeout(500)
            # a few more frames (drag) to see the steady state
            box = page.query_selector('.plot3d-view').bounding_box()
            x, y = box['x'] + box['width'] / 2, box['y'] + box['height'] / 2
            page.mouse.move(x, y); page.mouse.down()
            samples = []
            for i in range(6):
                page.mouse.move(x + 6 * (i + 1), y); page.wait_for_timeout(120); samples.append(page.inner_text('.stats'))
            page.mouse.up(); page.wait_for_timeout(600)
            print('%-4s %-24s drag: %s | full: %s' % ('cpu' if mode else 'gpu', slug, samples[-1], page.inner_text('.stats')))
            if slug == 'cfd-transparent-layers':
                page.screenshot(path=out + '/blazor-demo-cfd%s.png' % ('-cpu' if mode else ''))
    browser.close()

if errors:
    print('page errors:', errors)
    sys.exit(1)
print('BLAZOR SMOKE TEST PASSED')
