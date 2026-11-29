"""Split each painted coast into parallax layers (far sky band + near mudflat).

The near layer keeps the full painting but fades to transparent above the horizon,
so the far band can drift behind it without doubling the skyline.
Run from the project root: python Tools/ui_kit/split_layers.py
"""
from pathlib import Path
import numpy as np
from PIL import Image

ART = Path("Assets/Resources/Art")
OUT = Path("Assets/Resources/Scene")
OUT.mkdir(parents=True, exist_ok=True)
HORIZON = {"songdo": .315, "ganghwa": .285, "yeongjong": .305}  # fraction of image height

for stage, h in HORIZON.items():
    im = Image.open(ART / f"{stage}.jpg").convert("RGB")
    w, H = im.size
    y = np.arange(H)[:, None] / H
    alpha = np.clip((y - (h - .035)) / .05, 0, 1)            # near layer: fade in under the horizon
    near = np.dstack([np.asarray(im), (alpha * 255).astype(np.uint8).repeat(w, 1)])
    Image.fromarray(near, "RGBA").save(OUT / f"{stage}_near.png", optimize=True)
    far = im.crop((0, 0, w, int(H * (h + .06)) // 4 * 4))
    far.save(OUT / f"{stage}_far.jpg", quality=90)
    print(stage, far.size)
