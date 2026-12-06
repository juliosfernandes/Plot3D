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

    page.goto(url + '#cfd-transparent-layers')
    page.reload()
    page.wait_for_function("document.querySelector('.stats') && document.querySelector('.stats').textContent.includes('ms')", timeout=120000)
    page.wait_for_timeout(1000)
    page.screenshot(path=out + '/blazor-demo-cfd.png')
    print('cfd-transparent-layers:', page.inner_text('.stats'))
    browser.close()

if errors:
    print('page errors:', errors)
    sys.exit(1)
print('BLAZOR SMOKE TEST PASSED')
