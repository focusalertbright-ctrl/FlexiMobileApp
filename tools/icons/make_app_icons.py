"""Regenerates every app icon / logo image of mobile/ from one logo PNG (on a white background).

    python tools/icons/make_app_icons.py "E:\\Utility2018\\Flexi Important Files\\logos\\Logo\\BillingAppLogo.png"

Each file keeps its size and kind; the mark is centred where the old mark was, at the share of the canvas given below.
  mark   - the mark alone on transparency (launch screens, adaptive foreground, in-app logo)
  mono   - the mark's silhouette in white on transparency (Android themed icon); its white details become holes
  plate  - the mark on the file's own white plate (its old alpha kept: round / rounded legacy and web icons)
  white  - the mark on solid white, no alpha (iOS app icons, maskable web icons)
The white around the logo turns transparent; white enclosed by the logo (a receipt, a page) stays white.

A logo drawn on a dark background (with its name under the mark) is used whole instead, with --dark:

    python tools/icons/make_app_icons.py --dark "E:\\Utility2018\\Flexi Important Files\\logos\\Logo\\FlexiMobileApp.png"

The picture is lifted off its dark background onto white (light letters recoloured so they read on white), larger
than a bare mark so its text stays readable. The launch screens and the in-app logo show it whole; the app icons
leave out the tagline under the name. logo_background, icon_background and the iOS launch screen become white.
"""
import re
import sys
from collections import deque
from pathlib import Path

from PIL import Image

ROOT = Path(__file__).resolve().parents[2] / 'mobile'
RES = 'android/app/src/main/res'
IOS = 'ios/Runner/Assets.xcassets'

# (glob, kind, mark side as a share of the canvas)
TARGETS = [
    (f'{RES}/drawable-*/splash_icon.png', 'mark', .46),        # Android 12+ splash: inside its 2/3 circle
    (f'{RES}/drawable-*/splash_logo.png', 'mark', .96),
    (f'{RES}/mipmap-*/ic_launcher_foreground.png', 'mark', .50),  # adaptive icon: inside the mask's safe zone
    (f'{RES}/mipmap-*/ic_launcher_monochrome.png', 'mono', .50),
    (f'{RES}/mipmap-*/ic_launcher.png', 'plate', .60),
    ('assets/images/app_logo.png', 'mark', .96),
    (f'{IOS}/AppIcon.appiconset/*.png', 'white', .64),
    (f'{IOS}/LaunchImage.imageset/*.png', 'mark', .96),
    ('web/favicon.png', 'plate', .64),
    ('web/icons/Icon-192.png', 'plate', .62),
    ('web/icons/Icon-512.png', 'plate', .62),
    ('web/icons/Icon-maskable-*.png', 'white', .50),
]


def extract(path):
    """The logo as (colour mark, white silhouette), both RGBA and trimmed."""
    src = Image.open(path).convert('RGB')
    w, h = src.size
    px = src.load()
    # The background: near-white pixels reached from the border.
    outside = bytearray(w * h)
    q = deque((x, y) for x in range(w) for y in (0, h - 1))
    q.extend((x, y) for y in range(h) for x in (0, w - 1))
    while q:
        x, y = q.popleft()
        if not (0 <= x < w and 0 <= y < h) or outside[y * w + x] or min(px[x, y]) <= 235:
            continue
        outside[y * w + x] = 1
        q.extend(((x + 1, y), (x - 1, y), (x, y + 1), (x, y - 1)))

    def near_outside(x, y):
        return any(0 <= x + dx < w and 0 <= y + dy < h and outside[(y + dy) * w + x + dx]
                   for dx in (-2, -1, 0, 1, 2) for dy in (-2, -1, 0, 1, 2))

    mark = Image.new('RGBA', (w, h))
    mono = Image.new('RGBA', (w, h))
    mp, sp = mark.load(), mono.load()
    for y in range(h):
        for x in range(w):
            r, g, b = px[x, y]
            dark = max(0.0, min(1.0, (255 - min(r, g, b)) / 253))  # the blue's darkest channel is ~2
            sp[x, y] = (255, 255, 255, 0 if outside[y * w + x] else round(dark * 255))
            if outside[y * w + x]:
                continue
            if near_outside(x, y):
                # An edge pixel blended with the white around it: unmix the colour, its whiteness becomes transparency.
                if dark < .04:
                    continue
                un = tuple(max(0, min(255, round((c - (1 - dark) * 255) / dark))) for c in (r, g, b))
                mp[x, y] = (*un, round(dark * 255))
            else:
                mp[x, y] = (r, g, b, 255)
    box = mark.getchannel('A').getbbox()
    return mark.crop(box), mono.crop(box)


def fitted(mark, side):
    s = side / max(mark.size)
    return mark.resize((max(1, round(mark.width * s)), max(1, round(mark.height * s))), Image.LANCZOS)


def old_centre(im, silhouette=False):
    """The centre of the old mark (its coloured pixels; a silhouette's opaque ones); the canvas centre when none is found."""
    rgba = im.convert('RGBA')
    if silhouette:
        box = rgba.getchannel('A').getbbox()
    else:
        m = Image.new('L', rgba.size)
        m.putdata([255 if a > 0 and min(r, g, b) < 230 else 0 for r, g, b, a in rgba.getdata()])
        box = m.getbbox()
    if not box or box == (0, 0, *rgba.size):
        return rgba.width / 2, rgba.height / 2
    return (box[0] + box[2]) / 2, (box[1] + box[3]) / 2


# (glob, kind, picture side as a share of the canvas) for --dark: 'mark' (launch screens, in-app logo) is the whole
# picture on transparency over white; 'lmark' (adaptive foreground), plate, white and mono are the app icon, without
# the tagline.
DARK_TARGETS = [
    (f'{RES}/drawable-*/splash_icon.png', 'mark', .62),
    (f'{RES}/drawable-*/splash_logo.png', 'mark', .96),
    (f'{RES}/mipmap-*/ic_launcher_foreground.png', 'lmark', .54),
    (f'{RES}/mipmap-*/ic_launcher_monochrome.png', 'mono', .54),
    (f'{RES}/mipmap-*/ic_launcher.png', 'plate', .76),
    ('assets/images/app_logo.png', 'mark', .96),
    (f'{IOS}/AppIcon.appiconset/*.png', 'white', .76),
    (f'{IOS}/LaunchImage.imageset/*.png', 'mark', .96),
    ('web/favicon.png', 'plate', .86),
    ('web/icons/Icon-192.png', 'plate', .76),
    ('web/icons/Icon-512.png', 'plate', .76),
    ('web/icons/Icon-maskable-*.png', 'white', .60),
]


def on_white(pic, bg, tagline=True):
    """The dark picture lifted onto transparency for a white background: the mark keeps its colours; in the name under
    it the light first word turns dark slate and the second word cyan (light letters vanish on white), the glow is
    dropped; the tagline keeps its colour, or is left out (trimmed)."""
    w, h = pic.size
    px = pic.load()
    lit = lambda x, y: max(px[x, y][:3]) > 120
    rows = [sum(1 for x in range(w) if lit(x, y)) for y in range(h)]
    # The name: the first lit row after the empty band under the mark; the tagline after the next empty band.
    band = [y for y in range(int(h * .55), int(h * .85)) if rows[y] == 0]
    name_top = band[-1] + 1 if band else int(h * .75)
    tag_top = next((y for y in range(name_top + 20, h) if rows[y] == 0), h)
    cols = [sum(1 for y in range(name_top, tag_top) if lit(x, y)) for x in range(w)]
    runs, start = [], None
    for x in range(w + 1):
        empty = x < w and cols[x] == 0
        if empty and start is None:
            start = x
        if not empty and start is not None:
            if start > 0 and x < w:
                runs.append((x - start, (start + x) // 2))
            start = None
    split = max(runs)[1] if runs else w // 2
    out = Image.new('RGBA', (w, h))
    op = out.load()
    for y in range(h):
        for x in range(w):
            r, g, b = px[x, y][:3]
            d = max(r - bg[0], g - bg[1], b - bg[2])
            if not tagline and y >= tag_top:
                break
            first, second = name_top <= y < tag_top and x < split, name_top <= y < tag_top and x >= split
            a = max(0, min(255, round((d - (70 if second else 25)) * 3)))
            if a == 0:
                continue
            if first:
                c = (30, 41, 59)
            elif second:
                c = (8, 145, 178)
            else:
                k = min(1, d / 200)
                c = tuple(max(0, min(255, round((v - (1 - k) * bv) / k))) for v, bv in zip((r, g, b), bg))
            op[x, y] = (*c, a)
    return out.crop(out.getchannel('A').getbbox())


def main_dark(logo):
    """The whole dark logo (mark and name) in every file: app icons on white, launch screens on its own colour."""
    src = Image.open(logo).convert('RGBA')
    bg = src.getpixel((2, 2))[:3]
    # Trim the background around the picture, keeping a small margin.
    m = Image.new('L', src.size)
    m.putdata([255 if max(abs(c - b) for c, b in zip(px[:3], bg)) > 40 else 0 for px in src.getdata()])
    x0, y0, x1, y1 = m.getbbox()
    pad = round(.03 * max(x1 - x0, y1 - y0))
    pic = Image.new('RGBA', (x1 - x0 + 2 * pad, y1 - y0 + 2 * pad), (*bg, 255))
    pic.paste(src.crop((x0, y0, x1, y1)), (pad, pad))
    light, icon = on_white(pic, bg), on_white(pic, bg, tagline=False)
    # Themed icon: the icon's shape in white.
    mono = Image.new('RGBA', icon.size, (255, 255, 255, 0))
    mono.putalpha(icon.getchannel('A'))
    done = 0
    for pattern, kind, share in DARK_TARGETS:
        for path in sorted(ROOT.glob(pattern)):
            old = Image.open(path)
            w, h = old.size
            piece = fitted(mono if kind == 'mono' else icon if kind in ('lmark', 'plate', 'white') else light, min(w, h) * share)
            at = (round(w / 2 - piece.width / 2), round(h / 2 - piece.height / 2))
            if kind == 'plate':
                canvas = Image.new('RGBA', (w, h), (255, 255, 255, 255))
                canvas.putalpha(old.convert('RGBA').getchannel('A'))
            elif kind == 'white':
                canvas = Image.new('RGBA', (w, h), (255, 255, 255, 255))
            else:
                canvas = Image.new('RGBA', (w, h), (0, 0, 0, 0))
            layer = Image.new('RGBA', (w, h), (0, 0, 0, 0))
            layer.paste(piece, at)
            out = Image.alpha_composite(canvas, layer)
            if kind == 'white' and old.mode == 'RGB':
                out = out.convert('RGB')
            out.save(path, optimize=True)
            done += 1
            print(f'{kind:5} {w}x{h}  {path.relative_to(ROOT)}')
    colors = ROOT / RES / 'values/colors.xml'
    colors.write_text(re.sub(r'(<color name="(?:logo|icon)_background">)#[0-9A-Fa-f]{6}(</color>)', r'\g<1>#FFFFFF\g<2>',
                             colors.read_text(encoding='utf-8')), encoding='utf-8')
    board = ROOT / 'ios/Runner/Base.lproj/LaunchScreen.storyboard'
    board.write_text(re.sub(r'<color key="backgroundColor" red="[^"]*" green="[^"]*" blue="[^"]*"',
                            '<color key="backgroundColor" red="1" green="1" blue="1"', board.read_text(encoding='utf-8')),
                     encoding='utf-8')
    print(f'{done} files; launch screens and icons on white')


def main(logo):
    mark, mono = extract(logo)
    done = 0
    for pattern, kind, share in TARGETS:
        for path in sorted(ROOT.glob(pattern)):
            old = Image.open(path)
            w, h = old.size
            cx, cy = (w / 2, h / 2) if kind in ('plate', 'white') else old_centre(old, silhouette=kind == 'mono')
            piece = fitted(mono if kind == 'mono' else mark, min(w, h) * share)
            at = (round(cx - piece.width / 2), round(cy - piece.height / 2))
            if kind == 'plate':
                canvas = Image.new('RGBA', (w, h), (255, 255, 255, 255))
                canvas.putalpha(old.convert('RGBA').getchannel('A'))
            elif kind == 'white':
                canvas = Image.new('RGBA', (w, h), (255, 255, 255, 255))
            else:
                canvas = Image.new('RGBA', (w, h), (0, 0, 0, 0))
            layer = Image.new('RGBA', (w, h), (0, 0, 0, 0))
            layer.paste(piece, at)
            out = Image.alpha_composite(canvas, layer)
            if kind == 'white' and old.mode == 'RGB':
                out = out.convert('RGB')
            out.save(path, optimize=True)
            done += 1
            print(f'{kind:5} {w}x{h}  {path.relative_to(ROOT)}')
    print(f'{done} files')


if __name__ == '__main__':
    if sys.argv[1] == '--dark':
        main_dark(sys.argv[2])
    else:
        main(sys.argv[1])
