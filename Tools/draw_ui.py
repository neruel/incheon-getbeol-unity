"""Rebuild the interface sprites. Run from the project root with Pillow installed."""
from pathlib import Path
from PIL import Image, ImageDraw
from math import cos, sin, pi

dest = Path("Assets/Resources/UI")
dest.mkdir(parents=True, exist_ok=True)
def sprite(name, painter, size=96):
    im = Image.new("RGBA", (size*3, size*3))
    d = ImageDraw.Draw(im)
    painter(d)
    im.resize((size,size), Image.Resampling.LANCZOS).save(dest/(name+".png"))
def rect(d):
    d.rounded_rectangle((1,1,286,286),radius=44,fill="white")
sprite("panel",rect)
def ring(d):
    d.ellipse((14,14,274,274),outline="white",width=8)
sprite("ring",ring)
def star(d):
    pts = [(144+(127 if i%2==0 else 56)*cos(i*pi/5-pi/2),144+(127 if i%2==0 else 56)*sin(i*pi/5-pi/2)) for i in range(10)]
    d.polygon(pts,fill="white")
sprite("star",star)
def compass(d):
    d.ellipse((19,19,269,269),outline="white",width=10)
    d.ellipse((36,36,252,252),outline="white",width=3)
    d.polygon([(198,60),(159,162),(86,225),(126,122)],fill="white")
    d.polygon([(198,60),(148,147),(127,123)],fill=(0,0,0,0))
sprite("compass",compass)
def book(d):
    d.line([(23,64),(77,57),(127,66),(144,78),(160,65),(211,57),(265,65),(265,224),(213,215),(164,223),(144,236),(124,223),(76,214),(23,224),(23,64)], fill="white",width=13,joint="curve")
    d.line([(144,78),(144,231)],fill="white",width=8)
sprite("book",book)
def pin(d):
    d.ellipse((54,18,234,197),fill="white")
    d.polygon([(68,153),(220,153),(144,273)],fill="white")
    d.ellipse((108,70,180,142),fill=(0,0,0,0))
sprite("pin",pin)
def wave(d):
    for y in (96,158):
        pts=[(x,y+int(19*sin(x*pi/60))) for x in range(18,272)]
        d.line(pts,fill="white",width=12)
sprite("wave",wave)
gradient=Image.new("RGBA",(256,4))
for x in range(256):
    for y in range(4):
        gradient.putpixel((x,y),(16,46,54,round(249*(1-x/255)**1.45)))
gradient.save(dest/"wash.png")

