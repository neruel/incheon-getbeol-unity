"""Render the game's UI kit (panels, buttons, ribbons, icons, logo, badges) from vector SVG.

Run from the project root:  python Tools/ui_kit/render_ui.py
Requires Playwright with Chromium (pip install playwright && playwright install chromium).
Every sprite is drawn at 2x its reference on-screen size so it stays crisp on large displays.
"""
from math import cos, sin, pi
from pathlib import Path
from playwright.sync_api import sync_playwright

ROOT = Path(__file__).resolve().parents[2]
OUT = ROOT / "Assets/Resources/Kit"
OUT.mkdir(parents=True, exist_ok=True)
JUA = (ROOT / "Assets/Fonts/Jua-Regular.ttf").as_uri()
PRET = (ROOT / "Assets/Fonts/Pretendard-Bold.ttf").as_uri()

SKY, OCEAN, GREEN, MUD = "#83C9E8", "#397F9D", "#438E80", "#C4A27F"
IVORY, GOLD, CORAL, NAVY = "#FFF3DB", "#EFC15A", "#D97558", "#274653"

ITEMS = {}  # name -> (width, height, svg body)


def svg(name, w, h, body):
    ITEMS[name] = (w, h, body)


def shade(hex_color, f):
    """Lighten (f>0) or darken (f<0) a hex colour."""
    c = [int(hex_color[i:i + 2], 16) for i in (1, 3, 5)]
    c = [round(v + (255 - v) * f) if f > 0 else round(v * (1 + f)) for v in c]
    return "#" + "".join(f"{max(0, min(255, v)):02X}" for v in c)


# ---------------------------------------------------------------- panels
svg("paper", 160, 160, f"""
<defs><linearGradient id="g" x1="0" y1="0" x2="0" y2="1">
<stop offset="0" stop-color="#FFF9EA"/><stop offset="1" stop-color="#FBEBCB"/></linearGradient></defs>
<rect x="6" y="8" width="148" height="148" rx="34" fill="#5A3B1E" opacity=".18"/>
<rect x="4" y="4" width="152" height="148" rx="34" fill="#A98058"/>
<rect x="8" y="8" width="144" height="140" rx="30" fill="url(#g)"/>
<rect x="17" y="17" width="126" height="122" rx="22" fill="none" stroke="#E2C99B" stroke-width="2.5"/>
""")
svg("card", 96, 96, f"""
<rect x="3" y="5" width="90" height="89" rx="22" fill="#6B4A2A" opacity=".16"/>
<rect x="3" y="3" width="90" height="88" rx="22" fill="#FFF8E9" stroke="#E0C79A" stroke-width="3"/>
""")
svg("glass", 96, 96, f"""
<rect x="2" y="2" width="92" height="92" rx="46" fill="{NAVY}" fill-opacity=".80" stroke="#FFF3DB" stroke-opacity=".28" stroke-width="3"/>
""")
svg("slot", 112, 112, f"""
<defs><radialGradient id="r" cx=".5" cy=".42" r=".6"><stop offset="0" stop-color="#FFFBF1"/><stop offset="1" stop-color="#EFDDB7"/></radialGradient></defs>
<circle cx="56" cy="58" r="52" fill="#3B2A16" opacity=".22"/>
<circle cx="56" cy="55" r="51" fill="#B48C5F"/>
<circle cx="56" cy="55" r="46" fill="url(#r)"/>
""")
svg("ring", 160, 160, """<circle cx="80" cy="80" r="70" fill="none" stroke="#fff" stroke-width="10"/>""")
svg("disc", 128, 128, """<circle cx="64" cy="64" r="62" fill="#fff"/>""")
svg("dot", 32, 32, """<rect x="0" y="0" width="32" height="32" rx="16" fill="#fff"/>""")
svg("bar", 48, 24, """<rect x="0" y="0" width="48" height="24" rx="12" fill="#fff"/>""")
svg("white", 8, 8, """<rect width="8" height="8" fill="#fff"/>""")
svg("shadow", 256, 96, """<defs><radialGradient id="s"><stop offset="0" stop-color="#000" stop-opacity=".55"/>
<stop offset="1" stop-color="#000" stop-opacity="0"/></radialGradient></defs><ellipse cx="128" cy="48" rx="126" ry="46" fill="url(#s)"/>""")
svg("glow", 256, 256, """<defs><radialGradient id="s"><stop offset="0" stop-color="#fff" stop-opacity="1"/>
<stop offset=".35" stop-color="#fff" stop-opacity=".55"/><stop offset="1" stop-color="#fff" stop-opacity="0"/></radialGradient></defs>
<circle cx="128" cy="128" r="128" fill="url(#s)"/>""")
svg("vignette", 256, 256, """<defs><radialGradient id="s" r=".75"><stop offset=".45" stop-color="#000" stop-opacity="0"/>
<stop offset="1" stop-color="#000" stop-opacity=".65"/></radialGradient></defs><rect width="256" height="256" fill="url(#s)"/>""")
svg("fade_top", 16, 256, """<defs><linearGradient id="s" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#000" stop-opacity=".75"/>
<stop offset="1" stop-color="#000" stop-opacity="0"/></linearGradient></defs><rect width="16" height="256" fill="url(#s)"/>""")
svg("fade_left", 256, 16, """<defs><linearGradient id="s" x1="0" y1="0" x2="1" y2="0"><stop offset="0" stop-color="#000" stop-opacity=".8"/>
<stop offset="1" stop-color="#000" stop-opacity="0"/></linearGradient></defs><rect width="256" height="16" fill="url(#s)"/>""")

# rays for discovery
rays = "".join(
    f'<path d="M256 256 L{256+300*cos(a-0.07):.1f} {256+300*sin(a-0.07):.1f} L{256+300*cos(a+0.07):.1f} {256+300*sin(a+0.07):.1f} Z"/>'
    for a in [i * 2 * pi / 18 for i in range(18)])
svg("rays", 512, 512, f"""<defs><radialGradient id="f"><stop offset="0" stop-color="#fff" stop-opacity="1"/>
<stop offset="1" stop-color="#fff" stop-opacity="0"/></radialGradient><mask id="m"><circle cx="256" cy="256" r="256" fill="url(#f)"/></mask></defs>
<g fill="#fff" mask="url(#m)">{rays}</g>""")
svg("sparkle", 64, 64, """<path d="M32 2 C35 24 40 29 62 32 C40 35 35 40 32 62 C29 40 24 35 2 32 C24 29 29 24 32 2Z" fill="#fff"/>""")

# ---------------------------------------------------------------- buttons
def pill(name, base, lip=None):
    lip = lip or shade(base, -.32)
    svg(name, 112, 112, f"""
<defs><linearGradient id="g" x1="0" y1="0" x2="0" y2="1">
<stop offset="0" stop-color="{shade(base, .22)}"/><stop offset=".55" stop-color="{base}"/><stop offset="1" stop-color="{shade(base, -.06)}"/></linearGradient></defs>
<rect x="4" y="12" width="104" height="96" rx="48" fill="#1B2E36" opacity=".22"/>
<rect x="4" y="8" width="104" height="96" rx="48" fill="{lip}"/>
<rect x="4" y="4" width="104" height="94" rx="47" fill="{shade(base, -.18)}"/>
<rect x="7" y="7" width="98" height="88" rx="44" fill="url(#g)"/>
<rect x="18" y="12" width="76" height="22" rx="11" fill="#fff" opacity=".22"/>
""")


pill("btn_gold", GOLD, "#B7832A")
pill("btn_green", GREEN)
pill("btn_ocean", OCEAN)
pill("btn_coral", CORAL)
pill("btn_navy", NAVY)
pill("btn_ivory", "#FFF6E2", "#C9A77A")

# ---------------------------------------------------------------- ribbons
def ribbon(name, base):
    dark, darker = shade(base, -.25), shade(base, -.45)
    svg(name, 560, 132, f"""
<defs><linearGradient id="g" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="{shade(base, .18)}"/>
<stop offset="1" stop-color="{shade(base, -.05)}"/></linearGradient></defs>
<path d="M8 38 L96 38 L96 118 L8 118 L34 78 Z" fill="{dark}"/>
<path d="M552 38 L464 38 L464 118 L552 118 L526 78 Z" fill="{dark}"/>
<path d="M70 98 L96 118 L96 98 Z" fill="{darker}"/><path d="M490 98 L464 118 L464 98 Z" fill="{darker}"/>
<rect x="70" y="14" width="420" height="86" rx="10" fill="{darker}" opacity=".35" transform="translate(0,6)"/>
<rect x="70" y="12" width="420" height="86" rx="10" fill="url(#g)"/>
<rect x="70" y="20" width="420" height="3" fill="#fff" opacity=".35"/>
<rect x="70" y="86" width="420" height="3" fill="{darker}" opacity=".35"/>
""")


ribbon("ribbon_coral", CORAL)
ribbon("ribbon_green", GREEN)
ribbon("ribbon_ocean", OCEAN)

svg("tag", 200, 80, f"""<path d="M4 6 H180 L196 40 L180 74 H4 Z" fill="#fff"/>""")

# ---------------------------------------------------------------- stars & laurels
def star_path(cx, cy, ro, ri, n=5):
    pts = []
    for i in range(n * 2):
        r = ro if i % 2 == 0 else ri
        a = i * pi / n - pi / 2
        pts.append(f"{cx + r * cos(a):.1f},{cy + r * sin(a):.1f}")
    return " ".join(pts)


svg("star_on", 128, 128, f"""
<defs><linearGradient id="g" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#FFE59A"/>
<stop offset=".6" stop-color="{GOLD}"/><stop offset="1" stop-color="#D99A2B"/></linearGradient></defs>
<polygon points="{star_path(64, 70, 60, 27)}" fill="#7A4B12" opacity=".25"/>
<polygon points="{star_path(64, 66, 60, 27)}" fill="#B57422" stroke="#B57422" stroke-width="6" stroke-linejoin="round"/>
<polygon points="{star_path(64, 66, 52, 23)}" fill="url(#g)" stroke="#FFF1C4" stroke-width="2" stroke-linejoin="round"/>
<polygon points="{star_path(64, 62, 22, 10)}" fill="#fff" opacity=".35"/>
""")
svg("star_off", 128, 128, f"""
<polygon points="{star_path(64, 66, 60, 27)}" fill="#000" fill-opacity=".22" stroke="#FFF3DB" stroke-opacity=".6" stroke-width="5" stroke-linejoin="round"/>
""")
svg("i_star", 96, 96, f"""<polygon points="{star_path(48, 51, 44, 20)}" fill="#fff" stroke="#fff" stroke-width="4" stroke-linejoin="round"/>""")

leaves = []
for i in range(7):
    t = i / 6
    x, y = 110 - 70 * sin(t * 1.25), 250 - 215 * t
    ang = -60 + 70 * t
    leaves.append(f'<ellipse cx="0" cy="-20" rx="15" ry="30" transform="translate({x - 16:.1f},{y:.1f}) rotate({ang - 35:.1f})"/>')
    leaves.append(f'<ellipse cx="0" cy="-20" rx="15" ry="30" transform="translate({x + 12:.1f},{y - 6:.1f}) rotate({ang + 40:.1f})"/>')
svg("laurel", 170, 280, f"""
<defs><linearGradient id="g" x1="0" y1="0" x2="1" y2="1"><stop offset="0" stop-color="#FFE7A0"/><stop offset="1" stop-color="#D3962E"/></linearGradient></defs>
<path d="M118 262 C 60 210 40 120 64 30" fill="none" stroke="#B57422" stroke-width="7" stroke-linecap="round"/>
<g fill="url(#g)" stroke="#B57422" stroke-width="3">{''.join(leaves)}</g>
""")

# ---------------------------------------------------------------- icons (white, 96x96, rounded strokes)
ST = 'fill="none" stroke="#fff" stroke-width="8" stroke-linecap="round" stroke-linejoin="round"'
gear_pts = []
for i in range(48):
    a = i * 2 * pi / 48
    r = 40 if (i // 3) % 2 == 0 else 31
    gear_pts.append(f"{48 + r * cos(a + pi / 16):.1f},{48 + r * sin(a + pi / 16):.1f}")
ICONS = {
    "compass": f'<circle cx="48" cy="48" r="38" {ST}/><path d="M66 30 L54 54 L30 66 L42 42 Z" fill="#fff"/><circle cx="48" cy="48" r="5" fill="{NAVY}" fill-opacity=".0"/>',
    "book": f'<path d="M48 26 C38 18 22 17 10 20 V76 C22 73 38 74 48 82 C58 74 74 73 86 76 V20 C74 17 58 18 48 26 Z M48 26 V82" {ST}/>',
    "gear": f'<polygon points="{" ".join(gear_pts)}" fill="#fff"/><circle cx="48" cy="48" r="13" fill="#000"/>',
    "map": f'<path d="M10 22 L34 12 L62 24 L86 14 V72 L62 82 L34 70 L10 80 Z M34 12 V70 M62 24 V82" {ST}/>',
    "home": f'<path d="M12 46 L48 16 L84 46 M22 38 V80 H40 V58 H56 V80 H74 V38" {ST}/>',
    "search": f'<circle cx="41" cy="41" r="25" {ST}/><path d="M60 60 L82 82" {ST} stroke-width="11"/>',
    "plus": f'<path d="M48 18 V78 M18 48 H78" {ST} stroke-width="10"/>',
    "minus": f'<path d="M18 48 H78" {ST} stroke-width="10"/>',
    "fit": f'<path d="M14 34 V14 H34 M62 14 H82 V34 M82 62 V82 H62 M34 82 H14 V62" {ST}/>',
    "close": f'<path d="M24 24 L72 72 M72 24 L24 72" {ST} stroke-width="10"/>',
    "wave": f'<path d="M8 38 C20 26 32 26 44 38 C56 50 68 50 88 36 M8 62 C20 50 32 50 44 62 C56 74 68 74 88 60" {ST}/>',
    "music": f'<path d="M36 70 V20 L78 12 V62" {ST}/><circle cx="26" cy="72" r="11" fill="#fff"/><circle cx="68" cy="64" r="11" fill="#fff"/>',
    "sound": f'<path d="M14 38 H30 L50 20 V76 L30 58 H14 Z" fill="#fff" stroke="#fff" stroke-width="4" stroke-linejoin="round"/><path d="M62 34 C70 42 70 54 62 62 M72 24 C86 38 86 58 72 72" {ST}/>',
    "motion": f'<path d="M14 66 C30 30 46 30 54 48 C62 66 74 66 84 34" {ST}/><circle cx="84" cy="34" r="6" fill="#fff"/>',
    "info": f'<circle cx="48" cy="48" r="38" {ST}/><path d="M48 44 V70" {ST} stroke-width="10"/><circle cx="48" cy="28" r="6" fill="#fff"/>',
    "download": f'<path d="M48 12 V60 M28 42 L48 62 L68 42 M14 70 V82 H82 V70" {ST}/>',
    "check": f'<path d="M18 50 L40 72 L80 26" {ST} stroke-width="11"/>',
    "lock": f'<rect x="20" y="42" width="56" height="42" rx="8" fill="#fff"/><path d="M32 42 V32 C32 14 64 14 64 32 V42" {ST}/>',
    "clock": f'<circle cx="48" cy="48" r="36" {ST}/><path d="M48 26 V50 L64 58" {ST}/>',
    "leaf": f'<path d="M18 80 C14 40 40 14 82 14 C82 56 58 82 18 80 Z M18 80 L58 40" {ST}/>',
    "back": f'<path d="M58 18 L28 48 L58 78" {ST} stroke-width="11"/>',
    "next": f'<path d="M38 18 L68 48 L38 78" {ST} stroke-width="11"/>',
    "link": f'<path d="M54 14 H82 V42 M82 14 L44 52 M70 56 V80 H16 V26 H40" {ST}/>',
    "pin": f'<path d="M48 88 C48 88 18 56 18 36 C18 18 32 8 48 8 C64 8 78 18 78 36 C78 56 48 88 48 88 Z" fill="#fff"/><circle cx="48" cy="36" r="12" fill="#000"/>',
    "tide": f'<path d="M30 14 V46 M18 26 L30 14 L42 26 M66 46 V14 M54 34 L66 46 L78 34" {ST}/><path d="M8 66 C20 56 32 56 44 66 C56 76 68 76 88 62" {ST}/>',
    "bird": f'<path d="M8 44 C22 30 36 32 48 50 C60 32 74 30 88 44" {ST} stroke-width="9"/>',
    "shell": f'<path d="M48 84 L14 44 C14 24 30 12 48 12 C66 12 82 24 82 44 Z" fill="#fff"/><path d="M48 80 L30 22 M48 80 L48 16 M48 80 L66 22" stroke="#000" stroke-width="5" stroke-linecap="round"/>',
    "medal": f'<path d="M30 8 L42 40 M66 8 L54 40" {ST}/><circle cx="48" cy="60" r="26" fill="#fff"/><polygon points="{star_path(48, 61, 14, 6)}" fill="#000"/>',
    "camera": f'<rect x="10" y="28" width="76" height="52" rx="10" fill="#fff"/><path d="M34 28 L40 16 H56 L62 28" fill="#fff"/><circle cx="48" cy="54" r="15" fill="#000"/>',
    "refresh": f'<path d="M78 46 C78 30 64 16 48 16 C32 16 18 30 18 48 C18 64 32 80 48 80 C58 80 68 74 74 66" {ST}/><path d="M80 18 V46 H54" {ST}/>',
    "habitat": f'<path d="M8 70 C24 62 36 62 48 70 C60 78 72 78 88 70" {ST}/><path d="M28 60 C28 40 34 28 40 18 M44 60 C44 44 52 34 62 28 M62 60 C64 50 70 44 78 42" {ST} stroke-width="6"/>',
    "food": f'<path d="M30 12 V40 C30 48 22 48 22 40 V12 M30 40 V86 M38 12 V40 C38 48 30 48 30 40" {ST} stroke-width="6"/><path d="M66 86 V12 C78 18 82 34 80 50 H66" {ST}/>',
    "feature": f'<circle cx="40" cy="40" r="24" {ST}/><path d="M58 58 L82 82" {ST} stroke-width="11"/><path d="M30 40 H50 M40 30 V50" {ST} stroke-width="6"/>',
}
for k, body in ICONS.items():
    # holes drawn in #000 are cut out with a mask so icons stay single-colour
    holes = 'fill="#000"' in body or 'stroke="#000"' in body
    svg("i_" + k, 96, 96, f'<defs><mask id="m"><rect width="96" height="96" fill="#fff"/>{body}</mask></defs>'
        f'<g mask="url(#m)">{body}</g>' if holes else body)

# ---------------------------------------------------------------- stage emblems (badge medallions)
EMBLEM = {
    "songdo": (OCEAN, '<g fill="#FFF3DB"><rect x="58" y="70" width="12" height="44"/><rect x="74" y="54" width="14" height="60"/>'
                      '<path d="M94 114 V40 L101 28 L108 40 V114 Z"/><rect x="114" y="62" width="12" height="52"/><rect x="130" y="76" width="12" height="38"/></g>'
                      '<path d="M40 118 C60 108 80 108 100 118 C120 128 140 128 160 118" fill="none" stroke="#FFF3DB" stroke-width="7" stroke-linecap="round"/>'
                      '<path d="M44 134 C62 126 78 126 96 134 C114 142 132 142 156 132" fill="none" stroke="#83C9E8" stroke-width="6" stroke-linecap="round"/>'),
    "ganghwa": (GREEN, '<path d="M30 92 L62 60 L84 80 L112 50 L170 102" fill="#FFF3DB" opacity=".9"/>'
                       '<path d="M40 112 C70 100 80 126 110 116 C140 106 150 128 168 120" fill="none" stroke="#83C9E8" stroke-width="7" stroke-linecap="round"/>'
                       '<path d="M34 134 C64 124 84 146 112 136 C136 128 150 144 166 138" fill="none" stroke="#FFF3DB" stroke-width="6" stroke-linecap="round"/>'),
    "yeongjong": (CORAL, '<path d="M28 116 C50 76 84 72 104 96 C118 80 150 82 172 116 Z" fill="#FFF3DB"/>'
                         '<path d="M58 54 C68 44 78 46 86 56 C94 46 104 44 114 54" fill="none" stroke="#FFF3DB" stroke-width="6" stroke-linecap="round"/>'
                         '<path d="M100 36 C106 30 112 31 116 37 C120 31 126 30 132 36" fill="none" stroke="#FFF3DB" stroke-width="5" stroke-linecap="round"/>'
                         '<path d="M36 134 C64 124 84 144 112 134 C138 126 150 142 166 136" fill="none" stroke="#83C9E8" stroke-width="6" stroke-linecap="round"/>'),
}
for k, (col, art) in EMBLEM.items():
    svg("badge_" + k, 200, 200, f"""
<defs><radialGradient id="r" cx=".45" cy=".35" r=".75"><stop offset="0" stop-color="{shade(col, .25)}"/><stop offset="1" stop-color="{shade(col, -.2)}"/></radialGradient>
<clipPath id="c"><circle cx="100" cy="100" r="74"/></clipPath></defs>
<circle cx="100" cy="106" r="94" fill="#3B2A16" opacity=".22"/>
<circle cx="100" cy="100" r="94" fill="#C08A2E"/>
<circle cx="100" cy="100" r="88" fill="{GOLD}"/>
<circle cx="100" cy="100" r="80" fill="#FFF3DB"/>
<circle cx="100" cy="100" r="74" fill="url(#r)"/>
<g clip-path="url(#c)">{art}</g>
<circle cx="100" cy="100" r="74" fill="none" stroke="#fff" stroke-opacity=".35" stroke-width="3"/>
""")

# map pin
svg("mappin", 120, 150, f"""
<ellipse cx="60" cy="140" rx="26" ry="8" fill="#000" opacity=".28"/>
<path d="M60 140 C60 140 14 92 14 56 C14 28 34 8 60 8 C86 8 106 28 106 56 C106 92 60 140 60 140 Z" fill="#B7832A"/>
<path d="M60 134 C60 134 19 90 19 56 C19 32 37 13 60 13 C83 13 101 32 101 56 C101 90 60 134 60 134 Z" fill="#fff"/>
<circle cx="60" cy="56" r="33" fill="{IVORY}"/>
""")

# ---------------------------------------------------------------- logo
svg("logo", 1200, 470, f"""
<defs>
<style>@font-face{{font-family:Jua;src:url('{JUA}')}}@font-face{{font-family:Pret;src:url('{PRET}')}}
.t{{font-family:Jua;font-size:160px;}}</style>
<linearGradient id="wood" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#C79A68"/><stop offset="1" stop-color="#9C6E44"/></linearGradient>
<linearGradient id="blue" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#4FA8D6"/><stop offset="1" stop-color="#2A6E96"/></linearGradient>
<linearGradient id="green" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#6DBE7A"/><stop offset="1" stop-color="#2F7C5F"/></linearGradient>
<linearGradient id="gold" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#FFE7A0"/><stop offset="1" stop-color="#E2A53A"/></linearGradient>
<filter id="ds" x="-10%" y="-10%" width="120%" height="130%"><feDropShadow dx="0" dy="8" stdDeviation="7" flood-color="#1E3640" flood-opacity=".45"/></filter>
</defs>
<!-- driftwood plaque -->
<g filter="url(#ds)">
<path d="M70 120 C70 70 110 52 170 52 L1030 46 C1092 46 1130 70 1130 120 L1124 270 C1122 312 1092 330 1040 330 L160 336 C108 336 76 312 74 270 Z" fill="#6F4826"/>
<path d="M82 124 C82 80 116 64 172 64 L1028 58 C1084 58 1118 80 1118 124 L1112 266 C1110 302 1084 318 1038 318 L162 324 C114 324 88 302 86 266 Z" fill="url(#wood)"/>
<path d="M130 110 C320 98 520 120 760 104 C900 96 1000 112 1080 106 M120 270 C340 282 560 258 800 274 C930 282 1010 268 1084 276" fill="none" stroke="#86592F" stroke-width="4" opacity=".45" stroke-linecap="round"/>
<path d="M110 190 C300 182 480 200 700 190 C860 184 980 198 1090 190" fill="none" stroke="#E2BE8E" stroke-width="3" opacity=".35" stroke-linecap="round"/>
</g>
<!-- title words -->
<g class="t" text-anchor="middle" paint-order="stroke" stroke-linejoin="round">
  <g stroke="#1F3A45" stroke-width="34">
    <text x="270" y="256">인천</text><text x="576" y="256">갯벌</text><text x="882" y="256">탐험</text></g>
  <g stroke="#FFF7E6" stroke-width="18">
    <text x="270" y="250" fill="url(#blue)">인천</text><text x="576" y="250" fill="url(#green)">갯벌</text><text x="882" y="250" fill="url(#blue)">탐험</text></g>
</g>
<!-- 2.0 coin -->
<g filter="url(#ds)" transform="translate(1112,74) rotate(8)">
<circle r="66" fill="#B7832A"/><circle r="59" fill="url(#gold)"/><circle r="50" fill="none" stroke="#FFF3C8" stroke-width="3"/>
<text y="24" text-anchor="middle" style="font-family:Jua;font-size:62px" fill="#7A4A14">2.0</text></g>
<!-- subtitle strip -->
<g filter="url(#ds)">
<rect x="300" y="352" width="600" height="72" rx="36" fill="#274653"/>
<rect x="306" y="358" width="588" height="60" rx="30" fill="none" stroke="#EFC15A" stroke-opacity=".7" stroke-width="2"/>
<text x="600" y="400" text-anchor="middle" style="font-family:Pret;font-size:27px;letter-spacing:4px" fill="#FFF3DB">INCHEON GETBEOL EXPLORER</text></g>
""")

# leading edge of the tide-wave screen transition (solid ocean on the left, foamy wave crest on the right)
_crest = "M0 0 H64 " + " ".join(f"C {108 if k % 2 == 0 else 28} {k * 64 + 22} {108 if k % 2 == 0 else 28} {k * 64 + 42} 64 {(k + 1) * 64}" for k in range(8)) + " H0 Z"
svg("wave_edge", 128, 512, f"""<defs><linearGradient id="w" x1="0" y1="0" x2="1" y2="0"><stop offset="0" stop-color="{OCEAN}"/><stop offset="1" stop-color="{shade(OCEAN, .18)}"/></linearGradient></defs>
<path d="{_crest}" fill="url(#w)"/>
<path d="{_crest.replace(' H0 Z', '').replace('M0 0 H64 ', 'M64 0 ')}" fill="none" stroke="#fff" stroke-opacity=".75" stroke-width="7" stroke-linecap="round"/>
<path d="{_crest.replace(' H0 Z', '').replace('M0 0 H64 ', 'M64 0 ')}" fill="none" stroke="{SKY}" stroke-opacity=".9" stroke-width="3" transform="translate(-12,0)"/>""")

# a soft cloud for the drifting sky layer
svg("cloud", 420, 170, """<defs><filter id="b"><feGaussianBlur stdDeviation="5"/></filter>
<linearGradient id="g" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#fff"/><stop offset="1" stop-color="#DCEBF2"/></linearGradient></defs>
<g filter="url(#b)" fill="url(#g)"><ellipse cx="120" cy="110" rx="90" ry="44"/><ellipse cx="200" cy="80" rx="90" ry="62"/>
<ellipse cx="290" cy="104" rx="100" ry="48"/><ellipse cx="210" cy="128" rx="170" ry="30"/></g>""")

# switch
svg("switch_on", 140, 76, f"""<rect x="2" y="4" width="136" height="70" rx="35" fill="{GREEN}"/><rect x="2" y="2" width="136" height="68" rx="34" fill="{shade(GREEN, .1)}"/>
<circle cx="102" cy="36" r="27" fill="#fff"/><path d="M90 36 L98 44 L114 28" fill="none" stroke="{GREEN}" stroke-width="6" stroke-linecap="round" stroke-linejoin="round"/>""")
svg("switch_off", 140, 76, f"""<rect x="2" y="4" width="136" height="70" rx="35" fill="#9E9381"/><rect x="2" y="2" width="136" height="68" rx="34" fill="#C9BEA8"/>
<circle cx="38" cy="36" r="27" fill="#fff"/><path d="M28 36 H48" stroke="#9E9381" stroke-width="6" stroke-linecap="round"/>""")


def main():
    with sync_playwright() as p:
        browser = p.chromium.launch(channel="msedge")
        page = browser.new_page(device_scale_factor=1)
        for name, (w, h, body) in ITEMS.items():
            if name == "logo":   # the illustrated logo now comes from Tools/mascot/extract.py
                continue
            html = (f'<html><body style="margin:0;background:transparent">'
                    f'<svg id="sprite" xmlns="http://www.w3.org/2000/svg" width="{w*2}" height="{h*2}" viewBox="0 0 {w} {h}">{body}</svg></body></html>')
            tmp = OUT.parent.parent.parent / "Temp" / "ui_kit.html"
            tmp.parent.mkdir(exist_ok=True)
            tmp.write_text(html, encoding="utf-8")
            page.goto(tmp.as_uri())
            page.wait_for_timeout(60 if name != "logo" else 600)
            page.locator("#sprite").screenshot(path=str(OUT / f"{name}.png"), omit_background=True)
        browser.close()
    # compressed web textures need dimensions in multiples of 4 (and ≤ 2048)
    from PIL import Image
    for f in OUT.glob("*.png"):
        im = Image.open(f)
        if im.width > 2048:
            im = im.resize((2048, round(im.height * 2048 / im.width)), Image.LANCZOS)
        w, h = (im.width + 3) // 4 * 4, (im.height + 3) // 4 * 4
        if (w, h) != Image.open(f).size:
            pad = Image.new("RGBA", (w, h)); pad.paste(im, ((w - im.width) // 2, (h - im.height) // 2)); im = pad
        im.save(f, optimize=True)
    print("rendered", len(ITEMS), "sprites to", OUT)


if __name__ == "__main__":
    main()
