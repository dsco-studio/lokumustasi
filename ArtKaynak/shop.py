import sys; sys.path.insert(0, '/home/claude/art')
from lu_render import *
from PIL import ImageFont, ImageDraw, Image
FONT = "/home/claude/dedemindeposu/Dedemin Deposu/Assets/DedeminDeposu/Resources/Fonts/Baloo2-ExtraBold.ttf"
W = 512; uu, vv = grid(W); ax = uu * W / 2; ay = vv * W / 2

def M(): return np.zeros((W, W), np.float32)
def poly(pts):
    m = M(); cv2.fillPoly(m, [np.array(pts, np.int32)], 1.0, cv2.LINE_AA); return m
def ell(cx, cy, rx, ry, ang=0):
    m = M(); cv2.ellipse(m, (int(cx), int(cy)), (int(rx), int(ry)), ang, 0, 360, 1.0, -1, cv2.LINE_AA); return m
def rrect(x0, y0, x1, y1, r):
    m = M(); cx, cy = (x0 + x1) / 2 - W / 2, (y0 + y1) / 2 - W / 2
    d = sd_box(ax - cx, -ay - cy, (x1 - x0) / 2, (y1 - y0) / 2, r)
    return clamp01(0.5 - d)
def part(mask, base, light, dark, bw=18, ol=6, gloss=0.8, strength=1.4):
    d = mask_sdf(mask)
    img = shade(d, 1.0, hexc(base), hexc(light), hexc(dark), bw=bw, strength=strength, gloss=gloss, spec_pow=26, outline=0.0, u=uu, v=vv)
    o = np.dstack([np.broadcast_to(hexc("3A1206"), d.shape + (3,)), cover(d - ol, 1.0)])
    return over(img, o)
GOLD = ("F5B83D", "FFF1A8", "8A5208")
def coin(cx, cy, r, tilt=1.0):
    img = part(ell(cx, cy, r, r * tilt), *GOLD, bw=r * 0.22, ol=5)
    ring = ell(cx, cy, r * 0.72, r * 0.72 * tilt) - ell(cx, cy, r * 0.62, r * 0.62 * tilt)
    return over(np.dstack([np.broadcast_to(hexc("B8780E"), ring.shape + (3,)), clamp01(ring) * 0.75]), img)
def gem(cx, cy, r, base, light, dark):
    pts = [(cx, cy - r), (cx + r * 0.9, cy - r * 0.2), (cx + r * 0.55, cy + r * 0.85), (cx - r * 0.55, cy + r * 0.85), (cx - r * 0.9, cy - r * 0.2)]
    return part(poly(pts), base, light, dark, bw=r * 0.35, ol=4, gloss=1.4)
def finish(img, name):
    img = over(img, drop_shadow(img[..., 3], 0, 10, 16, 0.35))
    save(img, "Icons/" + name, (192, 192))
def stack(layers):
    img = layers[0]
    for l in layers[1:]: img = over(l, img)
    return img

# ---- kese (pouch) ----
body = clamp01(ell(256, 330, 150, 140) + poly([(180, 200), (332, 200), (380, 290), (132, 290)]))
frill = poly([(150, 150), (200, 175), (230, 140), (256, 172), (282, 140), (312, 175), (362, 150), (330, 215), (182, 215)])
L = [coin(214, 150, 46), coin(296, 140, 46), coin(256, 124, 46)]
L += [part(frill, "D8A060", "FFE0B0", "7A4418", bw=16), part(body, "C98A4B", "FFD8A0", "6A3410", bw=40)]
rope = rrect(170, 205, 342, 238, 16)
L += [part(rope, "E8C26A", "FFF4C0", "8A5A10", bw=10, ol=5)]
L += [coin(256, 340, 62)]
finish(stack([np.zeros((W, W, 4), np.float32)] + L), "magaza_kese")

# ---- sandik (chest closed) ----
def chest(open_):
    L = [np.zeros((W, W, 4), np.float32)]
    yy = W / 2 - ay
    if open_:
        lid = poly([(110, 90), (402, 90), (426, 240), (86, 240)])
        L.append(part(lid, "6A3010", "B07040", "2A0A02", bw=26))
        L.append(part(poly([(150, 116), (362, 116), (380, 236), (132, 236)]), "3A1406", "5A2A10", "1A0600", bw=8, ol=2, gloss=0.1))
        L.append(glow(clamp01(ell(256, 220, 190, 110)), 30, 0.7, hexc("FFE68A")))
        pile = clamp01(ell(256, 262, 168, 84))
        L.append(part(pile, "F5B83D", "FFF6C0", "9A5E08", bw=40, gloss=1.2))
        for (x, y, r) in [(170, 236, 38), (240, 206, 40), (320, 222, 38), (372, 250, 32), (136, 262, 28), (292, 186, 32)]:
            L.append(coin(x, y, r, 0.9))
        L.append(gem(200, 186, 40, "E8306A", "FFB0C8", "7A0A30"))
        L.append(gem(352, 192, 34, "2EB7D9", "C0F4FF", "0A5A7A"))
        L.append(gem(262, 146, 32, "4CC870", "C8FFC0", "1E7A3A"))
        top = 262
    else:
        lid = clamp01(ell(256, 262, 170, 112) * (yy < 262)) + rrect(86, 220, 426, 270, 6)
        L.append(part(clamp01(lid), "B86A34", "F4B888", "4A1C06", bw=34))
        top = 150
    L.append(part(rrect(86, 262, 426, 432, 24), "A0582A", "E8A070", "4A1C06", bw=30))
    for x in (130, 382):
        L.append(part(rrect(x - 20, max(top, 262 if open_ else 160), x + 20, 434, 8), *GOLD, bw=10, ol=5))
    L.append(part(rrect(84, 254, 428, 284, 8), *GOLD, bw=10, ol=5))
    L.append(part(rrect(220, 268, 292, 352, 14), *GOLD, bw=14, ol=5))
    L.append(part(ell(256, 304, 11, 16), "3A1206", "6A3A20", "1A0600", bw=4, ol=2, gloss=0.2))
    return stack(L)
finish(chest(False), "magaza_sandik")
finish(chest(True), "magaza_hazine")

# ---- reklamsiz ----
L = [np.zeros((W, W, 4), np.float32)]
L.append(part(rrect(76, 120, 436, 380, 40), "6A3554", "B07898", "2A0E20", bw=26))
L.append(part(rrect(104, 148, 408, 352, 22), "2EB7D9", "C0F4FF", "0A5A7A", bw=14, ol=3, gloss=0.6))
L.append(part(rrect(206, 380, 306, 420, 12), "6A3554", "B07898", "2A0E20", bw=10))
img = stack(L)
# AD yazisi
t = Image.new("L", (W, W), 0); dr = ImageDraw.Draw(t)
f = ImageFont.truetype(FONT, 150); dr.text((256, 262), "AD", font=f, fill=255, anchor="mm")
ta = np.asarray(t, np.float32) / 255
img = over(np.dstack([np.ones((W, W, 3), np.float32), ta]), img)
ring = clamp01(ell(256, 256, 200, 200) - ell(256, 256, 160, 160))
slash = clamp01(poly([(130, 360), (360, 130), (382, 152), (152, 382)]) * ell(256, 256, 180, 180))
img = over(part(clamp01(ring + slash), "E83A4A", "FFB0B8", "7A0A14", bw=14, ol=5), img)
finish(img, "magaza_reklamsiz")
print("ok")
