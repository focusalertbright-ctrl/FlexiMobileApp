"""Regenerates every app icon / logo image of mobile/ from one logo PNG (on a white background).

    python tools/icons/make_app_icons.py "E:\\Utility2018\\Flexi Important Files\\logos\\Logo\\BillingAppLogo.png"

Each file keeps its size and kind; the mark is centred where the old mark was, at the share of the canvas given below.
  mark   - the mark alone on transparency (launch screens, adaptive foreground, in-app logo)
  mono   - the mark's silhouette in white on transparency (Android themed icon); its white details become holes
  plate  - the mark on the file's own white plate (its old alpha kept: round / rounded legacy and web icons)
  white  - the mark on solid white, no alpha (iOS app icons, maskable web icons)
The white around the logo turns transparent; white enclosed by the logo (a receipt, a page) stays white.
"""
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
    main(sys.argv[1])
