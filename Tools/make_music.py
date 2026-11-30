"""Synthesize the game's background music (original compositions, no samples).

Run from the project root:  python Tools/make_music.py [--preview DIR]   (needs numpy)

bgm_title.wav     116 BPM, C major  - bouncy explorer theme (title, map, journal, tide)
bgm_songdo.wav    124 BPM, F major  - city synth-pop (송도)
bgm_ganghwa.wav   102 BPM, D dorian - tidal funk groove (강화 남단)
bgm_yeongjong.wav 136 BPM, G major  - wide open island run (영종 · 장봉)
fanfare.wav       short victory fanfare for the result screen

Loops are 16 bars and wrap seamlessly (the release tail is folded back onto the start).
"""
import sys, wave
from pathlib import Path
import numpy as np

SR = 22050
OUT = Path("Assets/Resources/Audio")
rng = np.random.default_rng(7)

MAJOR = [0, 2, 4, 5, 7, 9, 11]
DORIAN = [0, 2, 3, 5, 7, 9, 10]


# ------------------------------------------------------------------ dsp helpers
def lp(x, fc, order=1):
    """Low-pass via FFT (one-pole magnitude response, applied `order` times)."""
    n = len(x)
    if n < 4: return x
    X = np.fft.rfft(x)
    f = np.fft.rfftfreq(n, 1 / SR)
    X *= (1 / np.sqrt(1 + (f / fc) ** 2)) ** order
    return np.fft.irfft(X, n)


def hp(x, fc): return x - lp(x, fc, 2)


def env(n, a=.005, d=.3, s=0.0, r=None):
    t = np.arange(n) / SR
    e = np.minimum(1, t / max(a, 1e-4)) * (s + (1 - s) * np.exp(-np.maximum(0, t - a) / max(d, 1e-4)))
    if r:   # release fade at the end of the note
        k = int(r * SR); k = min(k, n)
        e[n - k:] *= np.linspace(1, 0, k)
    return e


def hz(m): return 440 * 2 ** ((m - 69) / 12)


def osc(kind, f, n, detune=(1.0,), vib=0.0):
    t = np.arange(n) / SR
    ph_mod = vib * np.sin(2 * np.pi * 5.5 * t) * np.minimum(1, t / .25)
    out = np.zeros(n)
    for d in detune:
        ph = (f * d * t + ph_mod * f / 200) % 1.0 + rng.random()
        if kind == "saw": out += 2 * (ph % 1) - 1
        elif kind == "square": out += np.sign(np.sin(2 * np.pi * ph)) * .8
        elif kind == "tri": out += 2 * np.abs(2 * (ph % 1) - 1) - 1
        else: out += np.sin(2 * np.pi * ph)
    return out / len(detune)


def place(buf, x, t, g=1.0):
    s = int(round(t * SR))
    if s >= len(buf) or s < 0: return
    e = min(len(buf), s + len(x)); buf[s:e] += x[:e - s] * g


# ------------------------------------------------------------------ instruments
def kick(punch=1.0):
    n = int(.3 * SR); t = np.arange(n) / SR
    f = 46 + 120 * np.exp(-t * 34)
    body = np.sin(2 * np.pi * np.cumsum(f) / SR) * env(n, .001, .14) * .62
    click = hp(rng.standard_normal(n), 2500) * env(n, .0005, .004) * .25 * punch   # audible on small speakers
    return body + click


def snare():
    n = int(.22 * SR); t = np.arange(n) / SR
    body = np.sin(2 * np.pi * 190 * t) * env(n, .001, .05) * .5
    noise = lp(hp(rng.standard_normal(n), 1200), 7000) * env(n, .001, .09) * .7
    return body + noise


def clap():
    n = int(.24 * SR); x = hp(rng.standard_normal(n), 900); e = np.zeros(n)
    for o in (0, .01, .021):
        s = int(o * SR); e[s:] += env(n - s, .0008, .025 if o < .02 else .12)
    return lp(x * e, 6500) * .6


def rim():
    n = int(.08 * SR); t = np.arange(n) / SR
    return (np.sin(2 * np.pi * 820 * t) + .5 * np.sin(2 * np.pi * 1640 * t)) * env(n, .0005, .018) * .5


def hat(open_=False, amp=1.0):
    n = int((.2 if open_ else .05) * SR)
    return hp(rng.standard_normal(n), 7000) * env(n, .0005, .08 if open_ else .018) * .22 * amp


def shaker(amp=1.0):
    n = int(.07 * SR)
    return lp(hp(rng.standard_normal(n), 4500), 9000) * env(n, .012, .025) * .16 * amp


def bass(m, dur, kind="saw", cut=700, pluck=.18):
    n = int(dur * SR); f = hz(m)
    x = osc(kind, f, n) * .55 + osc("sine", f, n) * .7
    x = lp(x, cut, 2) * env(n, .004, pluck, .45, r=.02)
    return hp(x, 45) * .62 + lp(hp(x, 300), 2000) * .5   # less sub, more upper harmonics so phones hear it


def marimba(m, dur=.35):
    n = int(dur * SR); f = hz(m); t = np.arange(n) / SR
    x = np.sin(2 * np.pi * f * t) * env(n, .002, .22) + .35 * np.sin(2 * np.pi * f * 4 * t) * env(n, .001, .03)
    return x * .55


def bell(m, dur=.9):
    n = int(dur * SR); f = hz(m); t = np.arange(n) / SR
    mod = np.sin(2 * np.pi * f * 3.5 * t) * 1.6 * np.exp(-t * 6)
    return np.sin(2 * np.pi * f * t + mod) * env(n, .002, .5) * .42


def pluck(m, dur=.25, cut=3200):
    n = int(dur * SR); f = hz(m)
    return lp(osc("square", f, n, (1, 1.004)) * .5 + osc("saw", f, n) * .5, cut) * env(n, .002, .09) * .32


def lead(m, dur, kind="square", cut=3000, vib=.6):
    n = int(dur * SR); f = hz(m)
    x = osc(kind, f, n, (1, 1.006), vib=vib)
    return lp(x, cut, 2) * env(n, .01, .4, .6, r=.04) * .3


def whistle(m, dur):
    n = int(dur * SR); f = hz(m)
    x = osc("sine", f, n, vib=.8) + .18 * osc("tri", f * 2, n)
    return x * env(n, .015, .5, .75, r=.05) * .34


def stab(ms, dur, cut=2400):
    n = int(dur * SR)
    x = sum(osc("saw", hz(m), n, (.994, 1, 1.007)) for m in ms) / len(ms)
    return lp(x, cut, 2) * env(n, .003, .12, .2, r=.02) * .36


def pad(ms, dur, cut=1400):
    n = int(dur * SR)
    x = sum(osc("saw", hz(m), n, (.992, 1, 1.009)) for m in ms) / len(ms)
    return lp(x, cut, 2) * env(n, .35, 2.0, .8, r=.3) * .26


def organ(ms, dur):
    n = int(dur * SR)
    x = sum(osc("sine", hz(m), n) + .4 * osc("sine", hz(m) * 2, n) for m in ms) / len(ms)
    return x * env(n, .003, .08, .3, r=.02) * .3


# ------------------------------------------------------------------ composition helpers
class Key:
    def __init__(self, root, scale): self.root, self.scale = root, scale
    def note(self, degree, octave=0):
        d = degree - 1
        return self.root + 12 * (d // 7 + octave) + self.scale[d % 7]
    def chord(self, degree, octave=0, size=3):
        return [self.note(degree + 2 * i, octave) for i in range(size)]


def melody(key, rows, steps_per_bar, step, t0=0.0, octave=0):
    """rows: one string per bar, tokens split by spaces: degree, '.' hold, '-' rest. Returns [(time, midi, duration)]."""
    notes, cur = [], None
    for b, row in enumerate(rows):
        toks = row.split()
        assert len(toks) == steps_per_bar, (row, len(toks))
        for i, tok in enumerate(toks):
            t = t0 + (b * steps_per_bar + i) * step
            if tok == ".":
                if cur: cur[2] += step
                continue
            if cur: notes.append(tuple(cur)); cur = None
            if tok != "-": cur = [t, key.note(int(tok), octave), step]
    if cur: notes.append(tuple(cur))
    return notes


def render_loop(bpm, bars, parts, tail=2.5):
    beat = 60 / bpm; total = int(round(bars * 4 * beat * SR))
    buf = np.zeros(total + int(tail * SR))
    for fn in parts: fn(buf, beat)
    out = buf[:total].copy()
    out[:len(buf) - total] += buf[total:]          # fold the tail onto the start: seamless loop
    return out


def master(x, drive=1.25, peak=.89):
    x = np.tanh(x * drive)
    return x / max(1e-6, np.abs(x).max()) * peak


def save(name, x):
    OUT.mkdir(parents=True, exist_ok=True)
    with wave.open(str(OUT / f"{name}.wav"), "wb") as w:
        w.setparams((1, 2, SR, 0, "NONE", "not compressed")); w.writeframes((np.clip(x, -1, 1) * 32767).astype("<i2").tobytes())
    print(f"{name}.wav  {len(x) / SR:.1f}s")


def drums(buf, beat, bars, pattern, fills=(7, 15), swing=0.0):
    """pattern: dict instrument -> 16-step string ('x' hit, 'o' soft, '.' none) per bar."""
    lib = {"k": kick, "s": snare, "c": clap, "r": rim, "h": lambda: hat(), "H": lambda: hat(True), "z": shaker}
    for b in range(bars):
        for inst, steps in pattern.items():
            for i, ch in enumerate(steps):
                if ch == ".": continue
                if b in fills and inst in ("s", "c") and i >= 12: continue
                t = (b * 16 + i) * beat / 4 + (swing * beat / 4 if i % 2 else 0)
                place(buf, lib[inst](), t, 1.0 if ch == "x" else .45)
        if b in fills:   # snare roll into the next phrase
            for i in range(12, 16):
                place(buf, snare(), (b * 16 + i) * beat / 4, .35 + .12 * (i - 12))


# ================================================================== tracks
def title():
    k = Key(72, MAJOR); bpm = 116; bars = 16
    prog = [1, 5, 6, 4, 1, 5, 4, 5, 6, 4, 1, 5, 6, 4, 5, 1]
    mel = ["5 . 3 5 6 5 3 .", "2 . 5 . 7 6 5 .", "6 . 8 . 6 5 3 5", "4 . 6 . 5 4 3 .",
           "5 . 3 5 6 5 8 .", "9 . 8 7 6 . 5 .", "6 . 8 . 6 5 4 6", "5 . . . 2 3 4 5",
           "8 . 8 7 8 . 10 .", "9 . 8 . 6 . 4 .", "5 . 8 . 10 . 9 8", "7 . 5 . 9 . . .",
           "8 . 8 7 8 . 10 .", "11 . 10 . 9 . 8 .", "9 . 8 . 7 . 9 .", "8 . . . - 5 6 7"]

    def p_drums(buf, beat):
        drums(buf, beat, bars, {"k": "x.....x.x.......", "s": "....x.......x...", "h": "x.o.x.o.x.o.x.o.", "z": ".o.o.o.o.o.o.o.o"}, swing=.12)

    def p_bass(buf, beat):
        for b, d in enumerate(prog):
            r = k.note(d, -3)
            for i, m in enumerate([r, r + 12, r, r + 7, r, r + 12, r + 7, r + 12]):
                place(buf, bass(m, beat * .45, "square", 650, .12), (b * 8 + i) * beat / 2, .9)

    def p_skank(buf, beat):   # off-beat marimba chords, ukulele-style bounce
        for b, d in enumerate(prog):
            for i in range(4):
                for m in k.chord(d, -1): place(buf, marimba(m, .25), b * 4 * beat + i * beat + beat / 2, .42)

    def p_lead(buf, beat):
        for t, m, dur in melody(k, mel, 8, beat / 2):
            place(buf, whistle(m, dur * .95), t, 1.35)
            place(buf, bell(m + 12, .5), t, .12)

    return master(render_loop(bpm, bars, [p_drums, p_bass, p_skank, p_lead]))


def songdo():
    k = Key(65, MAJOR); bpm = 124; bars = 16
    prog = [1, 5, 6, 4, 1, 5, 6, 4, 2, 4, 1, 5, 2, 4, 5, 5]
    mel = ["5 5 6 5 8 . 5 .", "7 . 5 . 2 . 5 .", "6 6 5 6 8 . 6 .", "4 . 6 . 8 . 7 6",
           "5 5 6 5 8 . 10 .", "9 . 7 . 5 . 9 .", "8 . 6 . 8 9 10 .", "11 . 10 . 9 . . -",
           "6 . . 5 6 . 8 .", "8 . 6 . 4 . . .", "5 . . 3 5 . 8 .", "7 . 9 . 7 . 5 .",
           "6 . . 5 6 . 8 .", "10 . 9 . 8 . 6 .", "7 . 9 . 10 . 11 .", "12 . . . . . - -"]
    duck = None

    def p_drums(buf, beat):
        drums(buf, beat, bars, {"k": "x...x...x...x...", "c": "....x.......x...", "h": "..x...x...x...x.", "H": "..o...o...o...o."})

    def sidechain(n, beat):
        d = np.ones(n); m = int(beat * .5 * SR)
        for i in range(int(n / (beat * SR)) + 1):
            s = int(i * beat * SR); e = min(n, s + m)
            if s < n: d[s:e] = .3 + .7 * np.linspace(0, 1, e - s) ** .7
        return d

    def p_music(buf, beat):
        mus = np.zeros_like(buf)
        for b, d in enumerate(prog):
            ch = k.chord(d, -1, 4 if b % 2 else 3)
            for i in range(8):
                if i % 2: place(mus, stab(ch, beat * .4), (b * 8 + i) * beat / 2, .9)
            arp = ch + [ch[0] + 12]
            for i in range(16): place(mus, pluck(arp[[0, 1, 2, 3, 2, 1, 2, 3][i % 8]] + 12, .2), (b * 16 + i) * beat / 4, .5)
            r = k.note(d, -3)
            for i in range(8): place(mus, bass(r + (12 if i % 4 == 3 else 0), beat * .45, "saw", 900, .14), (b * 8 + i) * beat / 2, 1.0)
        buf += mus * sidechain(len(buf), beat)

    def p_lead(buf, beat):
        for t, m, dur in melody(k, mel, 8, beat / 2):
            place(buf, lead(m, dur * .92, "square", 3400), t, 1.6)
            place(buf, bell(m + 12, .4), t, .18)

    return master(render_loop(bpm, bars, [p_drums, p_music, p_lead]), 1.35)


def ganghwa():
    k = Key(62, DORIAN); bpm = 102; bars = 16
    prog = [1, 4, 1, 4, 5, 4, 7, 5, 1, 4, 1, 4, 5, 4, 7, 5]
    mel = ["1 - 3 . 5 - 4 3", "4 . - 5 6 - 5 4", "3 - 1 . 3 5 - 8", "7 . 6 - 5 . - -",
           "5 - 8 . 7 - 5 4", "4 . 5 - 6 . 7 .", "8 - 7 . 5 - 3 5", "5 . . . - 8 7 5",
           "8 - 10 . 8 - 7 8", "11 . - 10 8 - 7 6", "8 - 10 . 12 - 10 8", "10 . 8 - 7 . - -",
           "5 - 8 . 7 - 5 4", "4 . 5 - 6 . 7 .", "8 - 7 . 5 - 7 8", "8 . . . - - 3 4"]
    bass_rhythm = [(0, 0, 3), (3, 12, 1), (4, 0, 2), (6, 7, 1), (8, 0, 2), (10, 10, 1), (11, 12, 2), (14, 7, 2)]  # (16th, semis, len)

    def p_drums(buf, beat):
        drums(buf, beat, bars, {"k": "x.....x...x.....", "s": "....x..o.o..x..o", "h": "xoxoxoxoxoxoxoxo", "r": "..........o....."}, swing=.18)

    def p_bass(buf, beat):
        for b, d in enumerate(prog):
            r = k.note(d, -2)
            for st, semi, ln in bass_rhythm:
                t = (b * 16 + st) * beat / 4 + (.18 * beat / 4 if st % 2 else 0)
                place(buf, bass(r + semi, ln * beat / 4 * .9, "square", 900, .1), t, 1.0)

    def p_clav(buf, beat):   # funky off-beat organ stabs
        for b, d in enumerate(prog):
            ch = k.chord(d, 0, 4)
            for st in (2, 7, 10, 15):
                place(buf, organ(ch, beat * .18), (b * 16 + st) * beat / 4 + (.18 * beat / 4 if st % 2 else 0), .55)

    def p_lead(buf, beat):
        for t, m, dur in melody(k, mel, 8, beat / 2, octave=1):
            place(buf, marimba(m, max(.3, dur)), t, 1.4)
            place(buf, marimba(m - 12, .25), t, .35)

    return master(render_loop(bpm, bars, [p_drums, p_bass, p_clav, p_lead]), 1.3)


def yeongjong():
    k = Key(67, MAJOR); bpm = 136; bars = 16
    prog = [1, 5, 6, 4, 1, 5, 4, 5, 6, 4, 1, 5, 6, 4, 5, 5]
    mel = ["3 . . . 5 . 6 .", "5 . . . 2 . 3 .", "3 . . . 7 . 6 5", "5 . . . 4 3 2 .",
           "3 . . . 5 . 8 .", "9 . . . 7 . 5 .", "6 . . . 8 . 10 .", "9 . . . . . 9 10",
           "10 . . . 9 8 7 .", "8 . . . 5 . 6 .", "8 . . . 10 . 12 .", "12 . 11 . 9 . . .",
           "10 . . . 9 8 7 .", "8 . . . 10 . 11 .", "12 . 11 . 10 . 9 .", "9 . . . - 5 6 7"]

    def p_drums(buf, beat):
        drums(buf, beat, bars, {"k": "x.......x.x.....", "s": "....x.......x...", "z": "xoxoxoxoxoxoxoxo", "H": "..o...o...o...o."})

    def p_bass(buf, beat):
        for b, d in enumerate(prog):
            r = k.note(d, -3)
            for i in range(8): place(buf, bass(r + (7 if i in (3, 7) else 0), beat * .42, "saw", 800, .12), (b * 8 + i) * beat / 2, .95)

    def p_pad(buf, beat):
        for b, d in enumerate(prog):
            place(buf, hp(pad(k.chord(d, -1, 3), 4 * beat * 1.05), 180), b * 4 * beat, .8)
            for i in range(8):   # rolling counter-arpeggio
                place(buf, pluck(k.chord(d, 0)[[0, 1, 2, 1][i % 4]], .22, 2600), (b * 8 + i) * beat / 2, .38)

    def p_lead(buf, beat):
        for t, m, dur in melody(k, mel, 8, beat / 2):
            place(buf, bell(m, max(.6, dur)), t, 1.3)
            place(buf, lead(m, dur * .95, "saw", 2600, .9), t, .85)

    return master(render_loop(bpm, bars, [p_drums, p_bass, p_pad, p_lead]), 1.3)


def fanfare():
    k = Key(72, MAJOR); beat = 60 / 128
    buf = np.zeros(int(3.6 * SR))
    for i, d in enumerate([1, 3, 5, 8, 10]):
        place(buf, pluck(k.note(d), .3), i * beat / 4, .8); place(buf, bell(k.note(d), .6), i * beat / 4, .5)
    t1 = 5 * beat / 4
    place(buf, kick(), t1); place(buf, clap(), t1, .8); place(buf, hat(True), t1, 1.0)
    for m in k.chord(1, 0) + [k.note(8)]:
        place(buf, lead(m, 2.0, "saw", 3800, .8), t1, .5); place(buf, bell(m + 12, 1.6), t1, .25)
    place(buf, bass(k.note(1, -3), 1.8, "saw", 800, .6), t1, 1.0)
    buf[-int(.4 * SR):] *= np.linspace(1, 0, int(.4 * SR))
    return master(buf, 1.2, .85)


if __name__ == "__main__":
    if "--preview" in sys.argv: OUT = Path(sys.argv[sys.argv.index("--preview") + 1])
    for name, fn in [("bgm_title", title), ("bgm_songdo", songdo), ("bgm_ganghwa", ganghwa), ("bgm_yeongjong", yeongjong), ("fanfare", fanfare)]:
        save(name, fn())
