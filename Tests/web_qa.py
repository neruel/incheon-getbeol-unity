"""Drive the Unity Web build in a real browser and capture every main screen.

Usage:  python Tests/web_qa.py http://127.0.0.1:8766/ [--out docs/screenshots] [--size 1280x720]
Needs Playwright (uses the installed Microsoft Edge). The page is opened with ?qa=1, which enables the
developer QA bridge (QAHooks); normal players never see it.
Also performs real pointer clicks on a creature to verify that hit-testing matches the drawing.
"""
import argparse, json, sys, time
from pathlib import Path
from playwright.sync_api import sync_playwright

ROOT = Path(__file__).resolve().parents[1]
ap = argparse.ArgumentParser()
ap.add_argument("url")
ap.add_argument("--out", type=Path, default=ROOT / "docs/screenshots")
ap.add_argument("--size", default="1280x720")
ap.add_argument("--prefix", default="")
ap.add_argument("--only", default="")
args = ap.parse_args()
w, h = map(int, args.size.split("x"))
args.out.mkdir(parents=True, exist_ok=True)

errors, logs = [], []
with sync_playwright() as p:
    browser = p.chromium.launch(channel="msedge", args=["--enable-unsafe-swiftshader", "--use-angle=swiftshader", "--autoplay-policy=no-user-gesture-required"])
    ctx = browser.new_context(viewport={"width": w, "height": h}, device_scale_factor=1, accept_downloads=True)
    page = ctx.new_page()
    page.on("console", lambda m: (logs.append(m.text), errors.append(m.text) if m.type == "error" else None))
    page.on("pageerror", lambda e: errors.append(str(e)))
    url = args.url + ("&" if "?" in args.url else "?") + "qa=1"
    t0 = time.time()
    page.goto(url)
    page.wait_for_function("window.unityInstance !== undefined", timeout=180000)
    print(f"loaded in {time.time() - t0:.1f}s")
    page.wait_for_timeout(1500)

    def qa(cmd, wait=900):
        page.evaluate(f"window.unityInstance.SendMessage('Game','QA','{cmd}')")
        page.wait_for_timeout(wait)

    def shot(name):
        if args.only and args.only not in name: return
        path = args.out / f"{args.prefix}{name}.png"
        page.screenshot(path=str(path))
        print("shot", path.name)

    qa("reset", 1500)
    shot("01-title")
    qa("map", 1500); shot("02-map")
    qa("brief:0", 900); shot("02b-brief")
    qa("field:0", 1800); shot("03-field-intro")
    qa("close", 900)
    shot("03-field")
    qa("hint", 500); shot("03b-field-hint")
    page.mouse.click(420, 520); page.wait_for_timeout(120); shot("03d-miss")   # tap on bare mud -> ripple
    qa("time:50", 1300); shot("03e-helper")   # 45 s without progress -> guide crab tip
    # real pointer click on the selected creature, computed from the game's own layout
    qa("close", 300); qa("where:4", 400)
    where = [l for l in logs if "GETBEOL_WHERE" in l][-1].split("GETBEOL_WHERE ")[1].split()
    x, y, sh = map(int, where[:3])
    page.mouse.click(x, h - y)   # canvas pixels == CSS pixels at DPR 1; Unity's y axis points up
    page.wait_for_timeout(2200); shot("04-discovery")   # must show the discovery card
    print("real click at", x, h - y)
    qa("press:계속 탐험", 700)
    qa("find:1", 1400); qa("press:계속 탐험", 400)
    qa("field:0", 1200); qa("find:1", 2000); shot("04b-revisited")   # already in the journal
    qa("press:계속 탐험", 400)
    for i in [0, 2, 3, 4, 5]: qa(f"find:{i}", 1400); qa("press:계속 탐험", 400)
    # first clear: the otter postcard pops up 2.3 s after the result screen; let it arrive, close it,
    # then capture the stars/badge/report underneath (the badge has landed by then)
    page.wait_for_timeout(2600); qa("close", 900); shot("06-result")
    qa("journal:0", 1500); shot("05-journal")
    qa("collect:3", 200); qa("audit", 1500); print([l for l in logs if "GETBEOL_AUDIT" in l][-1:])
    qa("collect:3", 300); qa("journal:2", 1500); shot("05b-journal-complete")
    qa("field:1", 1500); qa("close", 400); qa("time:300", 900); shot("03c-timeout")
    qa("close", 300); qa("tide", 1200); shot("07-tide-low")
    page.mouse.click(w * .5 + 490 - 122 - 75, h - 101)  # approx "밀물" button; also checks real clicks
    page.wait_for_timeout(3500); shot("07b-tide-click")
    qa("settings", 800); shot("08-settings")
    qa("about", 800); shot("09-about")
    qa("visit:1", 800); shot("10-visit")
    qa("rewards", 900); shot("11-rewards")
    qa("close", 300)
    with page.expect_download(timeout=20000) as d:
        qa("card:4", 1500)
    d.value.save_as(str(args.out / f"{args.prefix}goods-card.png")); print("download", d.value.suggested_filename)
    with page.expect_download(timeout=20000) as d:
        qa("badge:2", 1500)
    d.value.save_as(str(args.out / f"{args.prefix}goods-badge.png")); print("download", d.value.suggested_filename)
    browser.close()

fails = [l for l in logs if "GETBEOL_QA_FAIL" in l]
print("console errors:", len(errors))
for e in errors[:20]: print("  ", e[:300])
print("qa failures:", len(fails))
for f in fails[:20]: print("  ", f[:400])
sys.exit(1 if fails else 0)
