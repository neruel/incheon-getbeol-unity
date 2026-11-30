"""Cut the otter mascot poses out of the design sheet and the logo out of its white background.

Usage (from the project root):
    python Tools/mascot/extract.py <mascot_sheet.webp> <logo.webp>
Outputs Assets/Resources/Mascot/*.png (pose stickers, upscaled 3x) and Assets/Resources/Kit/logo.png.
Source art: the creator's own mascot sheet and logo (generative AI, see ASSETS.md).
"""
import sys
from pathlib import Path
import numpy as np
from PIL import Image, ImageFilter
import cv2

ROOT = Path(__file__).resolve().parents[2]
OUT = ROOT / "Assets/Resources/Mascot"
OUT.mkdir(parents=True, exist_ok=True)

# Pose names per sheet row, left to right (labels printed on the sheet).
ROWS = {
    "emotion": ["smile", "laugh", "excited", "surprised", "curious", "worried", "sad"],
    "situation": ["greet", "point", "discover", "hint", "success", "cheer", "oops"],
    "action": ["walk1", "walk2", "run", "jump", "observe", "write", "photo", "item"],
    "rest": ["sit", "sleep", "snack"],
}


def pad4(im):
    w, h = (im.width + 3) // 4 * 4, (im.height + 3) // 4 * 4
    if (w, h) == im.size: return im
    c = Image.new("RGBA", (w, h)); c.paste(im, ((w - im.width) // 2, (h - im.height) // 2)); return c


def clean_alpha(rgba):
    """Snap the noisy webp alpha: near-transparent -> 0, near-opaque -> 255, smooth in between."""
    a = rgba[:, :, 3].astype(np.float32) / 255
    a = np.clip((a - .16) / .7, 0, 1)
    a = a * a * (3 - 2 * a)
    rgba[:, :, 3] = (a * 255).astype(np.uint8)
    return rgba


# Poses the game actually uses (the rest of the sheet is skipped to keep the web download small).
KEEP = {"greet", "point", "hint", "discover", "smile", "success", "cheer", "curious", "worried", "write", "walk2",
        "observe", "photo", "run", "jump", "excited", "oops", "sleep", "snack", "item"}


def save_pose(sheet, box, name, scale=3):
    if name not in KEEP: return None
    crop = sheet[box[1]:box[3], box[0]:box[2]].copy()
    crop = clean_alpha(crop)
    # drop stray pieces: header pills, fragments of neighbouring poses cut by the crop edge
    mask = (crop[:, :, 3] > 20).astype(np.uint8)
    n, lab, st, _ = cv2.connectedComponentsWithStats(mask, connectivity=8)
    main = 1 + int(np.argmax(st[1:, 4]))
    keep = np.zeros(n, bool); keep[main] = True
    H, W = mask.shape
    for i in range(1, n):
        x, y, w, h, area = st[i]
        if i == main: continue
        header = h <= 36 and w >= 60
        edge_fragment = (x == 0 or x + w >= W or y == 0) and area < st[main, 4] * .25
        keep[i] = not header and not edge_fragment and area > 6
    crop[~keep[lab], 3] = 0
    ys, xs = np.nonzero(crop[:, :, 3] > 8)
    crop = crop[ys.min():ys.max() + 1, xs.min():xs.max() + 1]
    im = Image.fromarray(crop, "RGBA")
    # premultiply-safe upscale: scale colour and alpha separately to avoid dark fringes
    rgb = Image.fromarray(crop[:, :, :3]).resize((im.width * scale, im.height * scale), Image.LANCZOS)
    alpha = Image.fromarray(crop[:, :, 3]).resize(rgb.size, Image.LANCZOS)
    rgb = rgb.filter(ImageFilter.UnsharpMask(radius=2, percent=60, threshold=2))
    out = rgb.convert("RGBA"); out.putalpha(alpha)
    pad4(out).save(OUT / f"{name}.png", optimize=True)
    return out.size


def extract_sheet(path):
    sheet = np.asarray(Image.open(path).convert("RGBA")).copy()
    solid = (sheet[:, :, 3] > 128).astype(np.uint8)
    n, _, stats, _ = cv2.connectedComponentsWithStats(solid, connectivity=8)
    pills = []   # label pills: wide, short, flat components under each pose
    for x, y, w, h, area in stats[1:]:
        if 14 <= h <= 30 and 50 <= w <= 100 and x > 200:   # section headers are wider
            pills.append((int(y), int(x + w // 2)))
    pills.sort()
    rows, cur = [], []
    for p in pills:
        if cur and abs(p[0] - cur[0][0]) > 12: rows.append(cur); cur = []
        cur.append(p)
    rows.append(cur)
    rows = [sorted(r, key=lambda p: p[1]) for r in rows]
    sizes = {}
    # rows 1-3 are full-width; the bottom row holds the turnaround (skipped) and rest poses
    plan = [("emotion", rows[0]), ("situation", rows[1]), ("action", rows[2]), ("rest", rows[3][-3:])]
    tops = {"emotion": 18, "situation": 185, "action": 410, "rest": 612}
    for key, row in plan:
        names = ROWS[key]
        assert len(row) == len(names), (key, len(row))
        xs = [p[1] for p in row]
        for j, (y, x) in enumerate(row):
            left = (xs[j - 1] + x) // 2 if j else x - 70
            right = (xs[j + 1] + x) // 2 if j + 1 < len(xs) else x + 70
            sizes[names[j]] = save_pose(sheet, (max(0, left), tops[key], min(sheet.shape[1], right), y - 2), names[j])
    # the big hero pose on the left (below the wooden title sign, above its caption card)
    return sizes


def extract_logo(path):
    im = np.asarray(Image.open(path).convert("RGB")).astype(np.int16)
    near_white = (im.min(axis=2) > 236)
    # background = near-white pixels connected to the border
    _, lab = cv2.connectedComponents(near_white.astype(np.uint8), connectivity=4)
    border = set(np.unique(np.concatenate([lab[0], lab[-1], lab[:, 0], lab[:, -1]]))) - {0}
    bg = np.isin(lab, list(border))
    k = np.ones((3, 3), np.uint8)
    bg = cv2.dilate(bg.astype(np.uint8), k, iterations=1).astype(bool) & (im.min(axis=2) > 200)
    alpha = np.where(bg, 0, 255).astype(np.float32)
    # soft edge: one pixel of antialiasing from whiteness on the boundary
    edge = cv2.dilate(bg.astype(np.uint8), k, iterations=2).astype(bool) & ~bg
    w = np.clip((255 - im.min(axis=2)) / 55.0, 0, 1)
    alpha[edge] = np.minimum(alpha[edge], w[edge] * 255)
    alpha = cv2.GaussianBlur(alpha, (3, 3), .6)
    rgba = np.dstack([im.astype(np.uint8), alpha.clip(0, 255).astype(np.uint8)])
    ys, xs = np.nonzero(rgba[:, :, 3] > 10)
    rgba = rgba[ys.min():ys.max() + 1, xs.min():xs.max() + 1]
    out = Image.fromarray(rgba, "RGBA")
    if out.width > 2048: out = out.resize((2048, round(out.height * 2048 / out.width)), Image.LANCZOS)
    pad4(out).save(ROOT / "Assets/Resources/Kit/logo.png", optimize=True)
    return out.size


if __name__ == "__main__":
    print(extract_sheet(sys.argv[1]))
    print("logo", extract_logo(sys.argv[2]))
