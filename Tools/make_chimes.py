"""Generate the three short, original interaction sounds with Python's standard library."""
import math, struct, wave
from pathlib import Path

rate = 22050
for name, notes in {"hint":[523,659],"found":[659,784,988],"clear":[523,659,784,1047]}.items():
    length = .32 + .11 * (len(notes)-1)
    with wave.open(str(Path("Assets/Resources/Audio")/(name+".wav")),"wb") as w:
        w.setparams((1,2,rate,0,"NONE","not compressed"))
        for i in range(int(length*rate)):
            sample = 0
            for index,hz in enumerate(notes):
                t = i/rate - index*.11
                if 0 <= t < .32:
                    envelope=min(1,t/.008)*math.exp(-13*t)*min(1,(.32-t)/.025)
                    sample += envelope*(math.sin(2*math.pi*hz*t)+.12*math.sin(4*math.pi*hz*t))
            w.writeframesraw(struct.pack("<h",round(sample*6500)))

