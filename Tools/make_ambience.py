"""Synthesize the coastal ambience loop and extra interaction sounds (original, no samples).

Run from the project root: python Tools/make_ambience.py   (needs numpy)
- ambience.wav      24 s seamless loop: lapping waves + distant shorebird calls
- miss.wav          soft water plip for taps that hit only mud
- page.wav          paper page flip for the field journal
- voice_*.wav       short creature cues played on discovery
"""
import wave
from pathlib import Path
import numpy as np

RATE = 22050
OUT = Path("Assets/Resources/Audio")
rng = np.random.default_rng(11)


def save(name, x, gain=.9):
    x = np.asarray(x, dtype=np.float64)
    x = x / (np.max(np.abs(x)) + 1e-9) * gain
    with wave.open(str(OUT / f"{name}.wav"), "wb") as w:
        w.setparams((1, 2, RATE, 0, "NONE", "not compressed"))
        w.writeframes((x * 32767).astype("<i2").tobytes())


def lowpass(x, k):
    """Cheap one-pole low-pass, k in (0,1): smaller = darker."""
    y = np.empty_like(x); acc = 0.0
    for i, v in enumerate(x):
        acc += k * (v - acc); y[i] = acc
    return y


def env(n, attack, release):
    e = np.ones(n)
    a, r = int(attack * RATE), int(release * RATE)
    if a: e[:a] = np.linspace(0, 1, a)
    if r: e[-r:] *= np.linspace(1, 0, r) ** 2
    return e


def chirp(f0, f1, dur, wobble=0.0):
    t = np.arange(int(dur * RATE)) / RATE
    f = np.linspace(f0, f1, t.size) * (1 + wobble * np.sin(2 * np.pi * 28 * t))
    return np.sin(2 * np.pi * np.cumsum(f) / RATE)


# ---------------------------------------------------------------- ambience loop
L = 24
n = L * RATE
t = np.arange(n) / RATE
noise = lowpass(rng.standard_normal(n), .035)
swell = .55 + .45 * np.sin(2 * np.pi * t / 6.0) ** 2          # 4 swells per loop → seamless
foam = lowpass(rng.standard_normal(n), .25) * (np.sin(2 * np.pi * t / 6.0 + .6) ** 8) * .35
amb = noise * swell + foam
for start, (f0, f1) in zip([2.5, 3.0, 9.8, 15.2, 15.6, 20.4], [(2600, 1900), (2500, 1800), (3100, 2400), (2200, 2900), (2300, 3000), (2800, 2100)]):
    c = chirp(f0, f1, .16, .04) * env(int(.16 * RATE), .01, .08) * .18
    s = int(start * RATE); amb[s:s + c.size] += c
fade = int(.5 * RATE)                                           # crossfade the seam
amb[:fade] = amb[:fade] * np.linspace(0, 1, fade) + amb[-fade:] * np.linspace(1, 0, fade)
save("ambience", amb[:-fade], .55)

# ---------------------------------------------------------------- one-shots
d = int(.32 * RATE); tt = np.arange(d) / RATE
plip = np.sin(2 * np.pi * (520 + 900 * np.exp(-tt * 30)) * tt) * np.exp(-tt * 18)
plip += lowpass(rng.standard_normal(d), .3) * np.exp(-tt * 40) * .4
save("miss", plip, .5)

d = int(.28 * RATE); tt = np.arange(d) / RATE
page = lowpass(rng.standard_normal(d), .5) * (np.sin(np.pi * tt / tt[-1]) ** 2) * (1 + .5 * np.sin(2 * np.pi * 40 * tt))
save("page", page, .45)

bird = np.concatenate([chirp(2400, 3200, .09, .05) * env(int(.09 * RATE), .005, .04), np.zeros(int(.05 * RATE)),
                       chirp(2600, 3500, .11, .05) * env(int(.11 * RATE), .005, .05)])
save("voice_bird", bird, .45)

d = int(.035 * RATE); tick = lowpass(rng.standard_normal(d), .7) * np.exp(-np.arange(d) / RATE * 140)
crab = np.concatenate([tick, np.zeros(int(.07 * RATE)), tick * .8, np.zeros(int(.06 * RATE)), tick * .6])
save("voice_crab", crab, .5)

shell = np.zeros(int(.4 * RATE))
for k, start in enumerate([0, .09, .2]):
    d = int(.12 * RATE); tt = np.arange(d) / RATE
    b = np.sin(2 * np.pi * (300 + 500 * tt / tt[-1] + k * 60) * tt) * np.sin(np.pi * tt / tt[-1])
    s = int(start * RATE); shell[s:s + d] += b * (.9 - k * .2)
save("voice_shell", shell, .45)

d = int(.3 * RATE); tt = np.arange(d) / RATE
splash = lowpass(rng.standard_normal(d), .4) * np.exp(-tt * 14) + np.sin(2 * np.pi * 380 * tt) * np.exp(-tt * 25) * .5
save("voice_splash", splash, .5)

d = int(.45 * RATE); tt = np.arange(d) / RATE
rustle = lowpass(rng.standard_normal(d), .6) * (np.abs(np.sin(2 * np.pi * 7 * tt)) ** 3) * np.sin(np.pi * tt / tt[-1])
save("voice_rustle", rustle, .4)
print("ok")
