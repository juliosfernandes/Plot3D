"""
Opens the published Blazor demo in headless Chromium (Playwright), waits for the plot, drags with the right button to rotate,
saves screenshots and prints the frame times the page reports. Used by the CI job `blazor`.

    python tools/blazor_smoke.py http://localhost:8000/ out-dir
"""
import sys
import time

from playwright.sync_api import sync_playwright

url, out = sys.argv[1], sys.argv[2]
errors = []


def stats(page):
    el = page.query_selector('.stats')
    return '%s (%s)' % (el.inner_text(), el.get_attribute('title'))


def pinch(page, cx, cy, d0, d1, steps=8):
    """Two-finger gesture through CDP touch events: fingers spread from distance d0 to d1, midpoint moving right."""
    cdp = page.context.new_cdp_session(page)
    def points(d, shift):
        return [{'x': cx + shift - d / 2, 'y': cy, 'id': 1}, {'x': cx + shift + d / 2, 'y': cy, 'id': 2}]
    cdp.send('Input.dispatchTouchEvent', {'type': 'touchStart', 'touchPoints': points(d0, 0)})
    for i in range(1, steps + 1):
        t = i / steps
        cdp.send('Input.dispatchTouchEvent', {'type': 'touchMove', 'touchPoints': points(d0 + (d1 - d0) * t, 40 * t)})
        page.wait_for_timeout(60)
    cdp.send('Input.dispatchTouchEvent', {'type': 'touchEnd', 'touchPoints': []})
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
    print('first frame:', stats(page))

    box = page.query_selector('.plot3d-view').bounding_box()
    x, y = box['x'] + box['width'] / 2, box['y'] + box['height'] / 2
    page.mouse.move(x, y)
    page.mouse.down(button='right')
    times = []
    for i in range(10):
        page.mouse.move(x + 8 * (i + 1), y)
        page.wait_for_timeout(150)
        times.append(stats(page))
    print('while dragging (fast mode):', ', '.join(times))
    page.mouse.up(button='right')
    page.wait_for_timeout(1500)
    print('after release (full quality):', stats(page))
    page.screenshot(path=out + '/blazor-demo-rotated.png')

    for mode in ['', '?cpu']:
        for slug in ['axes-matlab-style', 'cfd-transparent-layers', 'parametric-teapot', 'scatter-lorenz']:
            page.goto(url + mode + '#' + slug)
            page.reload()
            page.wait_for_function("document.querySelector('.stats') && document.querySelector('.stats').textContent.includes('ms')", timeout=120000)
            page.wait_for_timeout(500)
            # a few more frames (drag) to see the steady state
            box = page.query_selector('.plot3d-view').bounding_box()
            x, y = box['x'] + box['width'] / 2, box['y'] + box['height'] / 2
            page.mouse.move(x, y); page.mouse.down(button='right')
            samples = []
            for i in range(6):
                page.mouse.move(x + 6 * (i + 1), y); page.wait_for_timeout(300); samples.append(stats(page))
            page.mouse.up(button='right'); page.wait_for_timeout(600)
            print('%-4s %-24s drag: %s | full: %s' % ('cpu' if mode else 'gpu', slug, samples[-1], stats(page)))
            if slug == 'cfd-transparent-layers':
                page.screenshot(path=out + '/blazor-demo-cfd%s.png' % ('-cpu' if mode else ''))

    # phone: layout, recipe sheet, one-finger rotation and two-finger pinch (zoom + pan)
    phone = browser.new_context(viewport={'width': 412, 'height': 915}, device_scale_factor=2.625, is_mobile=True, has_touch=True)
    m = phone.new_page()
    m.on('pageerror', lambda e: errors.append(str(e)))
    m.goto(url + '#axes-matlab-style')
    m.wait_for_function("document.querySelector('.stats') && document.querySelector('.stats').textContent.includes('ms')", timeout=120000)
    m.wait_for_timeout(800)
    m.screenshot(path=out + '/mobile.png')
    box = m.query_selector('.plot-wrap').bounding_box()
    print('mobile plot box: %.0f x %.0f' % (box['width'], box['height']))
    before = m.query_selector('.plot-wrap').screenshot()
    pinch(m, box['x'] + box['width'] / 2, box['y'] + box['height'] / 2, 80, 200)
    m.wait_for_timeout(800)
    after = m.query_selector('.plot-wrap').screenshot()
    m.screenshot(path=out + '/mobile-pinch.png')
    print('pinch changed the view:', before != after)
    if before == after:
        errors.append('pinch did not change the view')
    # inspector: select the first plottable and toggle a checkbox; the view must change
    m.click('.p3i-node >> nth=2')
    m.wait_for_timeout(300)
    m.screenshot(path=out + '/mobile-inspector.png', full_page=True)
    print('inspector rows for the first plottable:', len(m.query_selector_all('.p3i-row')))
    before = m.query_selector('.plot-wrap').screenshot()
    boxes = m.query_selector_all('.p3i-row input[type=checkbox]')
    if boxes:
        boxes[0].click()
        changed = False
        for _ in range(10):   # the repaint can take a while on a slow runner
            m.wait_for_timeout(400)
            if m.query_selector('.plot-wrap').screenshot() != before:
                changed = True
                break
        print('inspector checkbox changed the view:', changed)
        if not changed:
            errors.append('inspector edit did not change the view')
    m.click('.bottom-bar button:nth-child(1)')
    m.wait_for_timeout(500)
    m.screenshot(path=out + '/mobile-menu.png')
    m.click('aside .recipe >> nth=10')
    m.wait_for_timeout(1500)
    m.screenshot(path=out + '/mobile-recipe.png')
    # typed function: load a recipe with an expression surface, type a new one, apply, then an invalid one
    m.goto(url + '#expression-sombrero')
    m.reload()
    m.wait_for_selector('.expr-text', timeout=120000)
    m.wait_for_timeout(800)
    before = m.query_selector('.plot-wrap').screenshot()
    m.fill('.expr-text', 'sin(x) * cos(y) * 5')
    m.click('.expression .apply')
    m.wait_for_timeout(1200)
    changed = m.query_selector('.plot-wrap').screenshot() != before
    print('typed function changed the view:', changed)
    if not changed:
        errors.append('typed function did not change the view')
    m.screenshot(path=out + '/mobile-expression.png', full_page=True)
    m.fill('.expr-text', 'sin(x')
    m.click('.expression .apply')
    m.wait_for_timeout(500)
    err = m.query_selector('.expr-error')
    print('invalid expression message:', err.inner_text() if err else None)
    if not err:
        errors.append('no error message for an invalid expression')
    # animation player on the phone: a tap on the play button plays (the picture keeps changing), a tap on the
    # progress bar seeks
    m = phone.new_page()   # a new page: the demo reads the recipe from the URL when it starts
    m.on('pageerror', lambda e: errors.append(str(e)))
    m.on('console', lambda msg: print('console:', msg.text) if 'Plot3D' in msg.text else None)
    m.goto(url + '#transform-player')
    m.wait_for_function("document.querySelector('.stats') && document.querySelector('.stats').textContent.includes('ms')", timeout=120000)
    m.wait_for_timeout(1500)
    view = m.query_selector('.plot3d-view').bounding_box()
    paused = m.query_selector('.plot3d-view').screenshot()
    m.touchscreen.tap(view['x'] + 26, view['y'] + view['height'] - 18)
    m.wait_for_timeout(1200)
    a = m.query_selector('.plot3d-view').screenshot()
    m.wait_for_timeout(600)
    b = m.query_selector('.plot3d-view').screenshot()
    m.screenshot(path=out + '/mobile-player.png')
    print('player plays after a tap:', a != b and a != paused)
    if not (a != b and a != paused):
        errors.append('the player did not play after a tap on the play button')
    phone.close()
    browser.close()

if errors:
    print('page errors:', errors)
    sys.exit(1)
print('BLAZOR SMOKE TEST PASSED')
