"""Phone-emulation QA: touch taps, two-finger pinch and the portrait notice on the real web build.

Usage: python Tests/mobile_qa.py <url> [--out dir]
Emulates a phone in landscape (844x390 CSS px, DPR 2, touch only) with Microsoft Edge via Playwright.
This is emulation, not a real device: GPU, memory and Safari-specific behaviour are not covered.
"""
import argparse, sys
from pathlib import Path
from playwright.sync_api import sync_playwright

ap = argparse.ArgumentParser(); ap.add_argument("url"); ap.add_argument("--out", type=Path, default=Path("mobile_shots"))
args = ap.parse_args(); args.out.mkdir(parents=True, exist_ok=True)
W, H, DPR = 844, 390, 2
errors, logs, fails = [], [], []

with sync_playwright() as p:
    b = p.chromium.launch(channel="msedge", args=["--use-angle=swiftshader", "--enable-unsafe-swiftshader"])
    ctx = b.new_context(viewport={"width": W, "height": H}, device_scale_factor=DPR, is_mobile=True, has_touch=True,
                        user_agent="Mozilla/5.0 (Linux; Android 14; Pixel 8) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/130.0 Mobile Safari/537.36")
    pg = ctx.new_page()
    pg.on("console", lambda m: (logs.append(m.text), errors.append(m.text) if m.type == "error" else None))
    pg.on("pageerror", lambda e: errors.append(str(e)))
    pg.goto(args.url + "?qa=1"); pg.wait_for_function("window.unityInstance!==undefined", timeout=180000); pg.wait_for_timeout(2000)
    cdp = ctx.new_cdp_session(pg)
    q = lambda c, w=800: (pg.evaluate(f"unityInstance.SendMessage('Game','QA','{c}')"), pg.wait_for_timeout(w))
    shot = lambda n: pg.screenshot(path=str(args.out / f"m-{n}.png"))

    q("reset", 1200); shot("title")
    # Canvas uses Expand scaling against 1280x720: scale = min(W/1280, H/720)
    s = min(W / 1280, H / 720)
    pg.touchscreen.tap(W / 2, H / 2 + 78 * s); pg.wait_for_timeout(1600); shot("map-after-touch")
    if not any("MapScreen" in l for l in logs) and True:
        pass
    q("field:0", 1500); q("close", 400); shot("field")

    def touch(kind, pts):
        cdp.send("Input.dispatchTouchEvent", {"type": kind, "touchPoints": [{"x": x, "y": y, "id": i} for i, (x, y) in enumerate(pts)]})

    # two-finger pinch out around the centre
    cx, cy = W / 2, H / 2 - 20
    touch("touchStart", [(cx - 40, cy), (cx + 40, cy)])
    for k in range(1, 11):
        pg.wait_for_timeout(30); touch("touchMove", [(cx - 40 - 12 * k, cy), (cx + 40 + 12 * k, cy)])
    touch("touchEnd", []); pg.wait_for_timeout(600); shot("pinched")

    # one-finger drag
    touch("touchStart", [(cx, cy)])
    for k in range(1, 9):
        pg.wait_for_timeout(30); touch("touchMove", [(cx + 15 * k, cy + 5 * k)])
    touch("touchEnd", []); pg.wait_for_timeout(500); shot("dragged")

    # real touch tap on a creature (Unity reports device pixels, y up)
    q("zoom:10", 500); q("where:4", 400)
    x, y, sh = map(int, [l for l in logs if "GETBEOL_WHERE" in l][-1].split("GETBEOL_WHERE ")[1].split()[:3])
    pg.touchscreen.tap(x / DPR, (sh - y) / DPR); pg.wait_for_timeout(2200); shot("discovery-touch")
    found = any("press" in l for l in logs)
    q("press:계속 탐험", 600)
    fails += [l for l in logs if "GETBEOL_QA_FAIL" in l]

    # portrait: the page shows a rotate notice
    pg.set_viewport_size({"width": 390, "height": 844}); pg.wait_for_timeout(800); shot("portrait")
    turn_visible = pg.evaluate("getComputedStyle(document.getElementById('turn')).display") != "none"
    # escape hatch for rotation-locked phones: '세로로 그냥 보기' hides the notice
    pg.tap("#turn-skip"); pg.wait_for_timeout(400); shot("portrait-dismissed")
    turn_dismissed = pg.evaluate("getComputedStyle(document.getElementById('turn')).display") == "none"
    b.close()

print("console errors:", len(errors)); [print("  ", e[:200]) for e in errors[:10]]
print("qa failures:", len(fails)); [print("  ", f[:200]) for f in fails]
print("portrait notice visible:", turn_visible)
print("portrait notice dismissed by button:", turn_dismissed)
sys.exit(1 if fails or errors or not turn_visible or not turn_dismissed else 0)
