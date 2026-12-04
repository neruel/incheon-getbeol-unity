"""Multi-ratio & mobile QA: phone portrait (390x844), phone landscape (844x390), tablet portrait (768x1024),
and tablet landscape (1024x768) on the real Unity Web build.

Usage: python Tests/mobile_qa.py <url> [--out dir]
Checks touch taps, double-tap zoom, two-finger pinch, one-finger drag, category filter, portrait overflow audit,
and live mid-expedition rotation preserving FieldRun progress.
"""
import argparse, sys
from pathlib import Path
from playwright.sync_api import sync_playwright

ap = argparse.ArgumentParser()
ap.add_argument("url")
ap.add_argument("--out", type=Path, default=Path("mobile_shots"))
args = ap.parse_args()
args.out.mkdir(parents=True, exist_ok=True)

PW, PH, DPR = 390, 844, 2
errors, logs, fails = [], [], []


def last_tag(prefix):
    hits = [l for l in logs if prefix in l]
    return hits[-1].split(prefix, 1)[1].strip() if hits else ""


with sync_playwright() as p:
    b = p.chromium.launch(
        channel="msedge",
        args=["--use-angle=swiftshader", "--enable-unsafe-swiftshader", "--autoplay-policy=no-user-gesture-required"],
    )
    ctx = b.new_context(
        viewport={"width": PW, "height": PH},
        device_scale_factor=DPR,
        is_mobile=True,
        has_touch=True,
        user_agent="Mozilla/5.0 (Linux; Android 14; Pixel 8) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/130.0 Mobile Safari/537.36",
    )
    pg = ctx.new_page()
    pg.on("console", lambda m: (logs.append(m.text), errors.append(m.text) if m.type == "error" else None))
    pg.on("pageerror", lambda e: errors.append(str(e)))
    pg.goto(args.url + ("&" if "?" in args.url else "?") + "qa=1")
    pg.wait_for_function("window.unityInstance!==undefined", timeout=180000)
    pg.wait_for_timeout(1800)
    cdp = ctx.new_cdp_session(pg)

    def q(c, w=800):
        pg.evaluate(f"unityInstance.SendMessage('Game','QA','{c}')")
        pg.wait_for_timeout(w)

    def shot(name):
        pg.screenshot(path=str(args.out / f"{name}.png"))
        print("shot", f"{name}.png")

    def touch(kind, pts):
        cdp.send("Input.dispatchTouchEvent", {
            "type": kind,
            "touchPoints": [{"x": x, "y": y, "id": i} for i, (x, y) in enumerate(pts)],
        })

    # --- 1. PHONE PORTRAIT (390x844, DPR 2) ---
    shot("p-00-landscape-tip")
    q("reset", 1200)
    shot("p-01-title")
    q("map", 1200)
    shot("p-02-map")
    q("brief:0", 800)
    shot("p-02b-brief")
    q("note:0", 800)
    shot("p-02c-science")
    q("close", 400)
    q("visit:0", 800)
    shot("p-02d-visit")
    q("close", 400)

    # Field in portrait: double-tap zoom + real touch discover
    q("field:0", 1400)
    q("close", 400)
    shot("p-03-field")

    # Double-tap on bare mud (center of portrait field) -> zooms in to ~2.4x
    pg.touchscreen.tap(PW * 0.5, PH * 0.45)
    pg.wait_for_timeout(120)
    pg.touchscreen.tap(PW * 0.5, PH * 0.45)
    pg.wait_for_timeout(450)
    q("fieldstate", 250)
    st_zoomed = last_tag("GETBEOL_FIELD ")
    double_tap_zoomed = float(st_zoomed.split()[-1]) >= 1.8 if st_zoomed else False
    print("portrait double-tap state:", st_zoomed)

    # Second double-tap resets zoom to 1.0x
    pg.touchscreen.tap(PW * 0.5, PH * 0.45)
    pg.wait_for_timeout(120)
    pg.touchscreen.tap(PW * 0.5, PH * 0.45)
    pg.wait_for_timeout(450)
    q("fieldstate", 250)
    st_reset = last_tag("GETBEOL_FIELD ")
    double_tap_reset = float(st_reset.split()[-1]) <= 1.05 if st_reset else False
    print("portrait double-tap reset:", st_reset)

    # Focus a creature & tap it for real in portrait
    q("focus:4", 350)
    q("where:4", 350)
    x, y, sh = map(int, last_tag("GETBEOL_WHERE ").split()[:3])
    pg.touchscreen.tap(x / DPR, (sh - y) / DPR)
    pg.wait_for_timeout(2000)
    shot("p-04-discovery")

    # Rotate mid-discovery-card (portrait -> landscape -> portrait) & verify card stays open and continues cleanly
    pg.set_viewport_size({"width": PH, "height": PW})
    pg.wait_for_timeout(900)
    shot("m-04-discovery-rotated")
    q("press:계속 탐험", 600)
    q("fieldstate", 250)
    st_after_rotate = last_tag("GETBEOL_FIELD ")
    rotation_preserved = st_after_rotate.startswith("1/6")
    print("after mid-expedition rotation state:", st_after_rotate)

    # --- 2. PHONE LANDSCAPE (844x390, DPR 2) ---
    shot("m-03-field")
    cx, cy = PH / 2, PW / 2 - 20
    touch("touchStart", [(cx - 40, cy), (cx + 40, cy)])
    for k in range(1, 11):
        pg.wait_for_timeout(25)
        touch("touchMove", [(cx - 40 - 12 * k, cy), (cx + 40 + 12 * k, cy)])
    touch("touchEnd", [])
    pg.wait_for_timeout(450)
    shot("m-03b-pinched")
    touch("touchStart", [(cx, cy)])
    for k in range(1, 8):
        pg.wait_for_timeout(25)
        touch("touchMove", [(cx + 15 * k, cy + 5 * k)])
    touch("touchEnd", [])
    pg.wait_for_timeout(400)

    # Back to portrait for Journal, Category filter, Result, Tide, Modals
    pg.set_viewport_size({"width": PW, "height": PH})
    pg.wait_for_timeout(900)
    q("collect:3", 200)
    q("journal:0", 1100)
    shot("p-05-journal")
    q("press:갑각류", 500)
    shot("p-05b-journal-category")
    q("audit", 1200)
    portrait_audit = last_tag("GETBEOL_AUDIT ")
    print("portrait journal audit:", portrait_audit)
    portrait_overflow_ok = "overflow=[]" in portrait_audit

    q("clear:0", 1200)
    pg.wait_for_timeout(2600)
    shot("p-06b-postcard-arrive")
    q("close", 600)
    shot("p-06-result")
    q("postcards", 800)
    shot("p-12-postcards")
    q("close", 300)
    q("tide", 1000)
    shot("p-07-tide")
    q("settings", 600)
    shot("p-08-settings")
    q("about", 600)
    shot("p-09-about")
    q("rewards", 600)
    shot("p-11-rewards")
    q("close", 300)

    # --- 3. TABLET PORTRAIT (768x1024) & TABLET LANDSCAPE (1024x768) ---
    pg.set_viewport_size({"width": 768, "height": 1024})
    pg.wait_for_timeout(900)
    q("title", 800)
    shot("tp-01-title")
    q("map", 800)
    shot("tp-02-map")
    q("journal:1", 900)
    shot("tp-05-journal")

    pg.set_viewport_size({"width": 1024, "height": 768})
    pg.wait_for_timeout(900)
    q("title", 800)
    shot("tl-01-title")
    q("field:2", 1100)
    q("close", 300)
    shot("tl-03-field")
    q("journal:2", 900)
    shot("tl-05-journal")

    fails += [l for l in logs if "GETBEOL_QA_FAIL" in l]
    b.close()

print("console errors:", len(errors))
for e in errors[:10]:
    print("  ", e[:200])
print("qa failures:", len(fails))
for f in fails:
    print("  ", f[:200])
print("double_tap_zoomed:", double_tap_zoomed, "double_tap_reset:", double_tap_reset)
print("rotation_preserved:", rotation_preserved, "portrait_overflow_ok:", portrait_overflow_ok)

ok = (
    len(errors) == 0
    and len(fails) == 0
    and double_tap_zoomed
    and double_tap_reset
    and rotation_preserved
    and portrait_overflow_ok
)
sys.exit(0 if ok else 1)
