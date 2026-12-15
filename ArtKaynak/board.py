import sys; sys.path.insert(0, '/home/claude/art')
from lu_render import *

S = 512; PX = 2.0 / S; SZ = (256, 256)
u, v = grid(S)
WHITE = np.ones(3, np.float32)

def put(img, name, shadow=True, size=SZ):
    if shadow:
        img = over(img, drop_shadow(img[..., 3], 0, S * 0.03, S * 0.05, 0.4))
    return save(img, name, size)

# ---------- ozel taslar ----------
def surahi():
    """Serbet Surahisi (renk patlatan): gokkusagi cam kure, altin halka, parilti."""
    r = 0.78
    d = sd_circle(u, v, 0, 0, r)
    rr = np.sqrt(u * u + v * v) / r
    nz = np.sqrt(clamp01(1 - rr * rr)) + 1e-4
    n = (u / r, v / r, nz); l = np.sqrt(n[0] ** 2 + n[1] ** 2 + n[2] ** 2); n = tuple(x / l for x in n)
    ang = np.arctan2(v, u) / (2 * np.pi) + 0.5
    hue = np.mod(ang + rr * 0.35, 1.0)
    hsv = np.dstack([hue * 179, np.full_like(hue, 190), np.full_like(hue, 255)]).astype(np.uint8)
    rgb = cv2.cvtColor(hsv, cv2.COLOR_HSV2RGB).astype(np.float32) / 255
    lit = clamp01(n[0] * LIGHT[0] + n[1] * LIGHT[1] + n[2] * LIGHT[2])
    col = rgb * (0.45 + 0.65 * lit[..., None])
    col = mix(col, WHITE, clamp01(1 - rr * 1.6) * 0.75)                 # parlak merkez
    spec = clamp01(n[0] * HALF[0] + n[1] * HALF[1] + n[2] * HALF[2]) ** 60
    col = col + spec[..., None] * 1.2
    hl = clamp01(1 - (((u + 0.3) / 0.24) ** 2 + ((v - 0.36) / 0.13) ** 2))
    col = mix(col, WHITE, hl * 0.9)
    body = np.dstack([clamp01(col), cover(d, PX)])
    # altin halka
    ring = np.abs(sd_circle(u, v, 0, 0, r)) - 0.05
    gold = shade(ring, PX, hexc("F5C13D"), hexc("FFF0B0"), hexc("8A5A08"), bw=0.05, gloss=1, spec_pow=30, outline=0.3)
    img = over(gold, body)
    # yildizciklar
    for (x, y, s) in [(-0.55, 0.62, 0.14), (0.62, -0.45, 0.1), (0.45, 0.6, 0.08)]:
        st = np.minimum(np.abs(u - x) * 6 + np.abs(v - y), np.abs(u - x) + np.abs(v - y) * 6) - s * 1.5
        img = over(np.dstack([np.broadcast_to(WHITE, u.shape + (3,)), cover(st, PX * 2)]), img)
    img = over(img, glow(cover(d, PX), S * 0.12, 0.55, (1.0, 0.85, 1.0)))
    return put(img, "Pieces/surahi")

def overlay_lines():
    """Cizgili ozel tas isareti: iki parlak serit + ok uclari (yatay)."""
    m = np.zeros_like(u)
    for y0 in (-0.2, 0.2):
        band = sd_box(u, v - y0, 0.6, 0.075, 0.075)
        m = np.maximum(m, cover(band, PX))
    for sx in (-1, 1):
        # ok ucu
        x = (u * sx - 0.62)
        tri = np.maximum(np.abs(v) * 0.9 + x - 0.26, -x)
        m = np.maximum(m, cover(tri, PX))
    g = cv2.GaussianBlur(m, (41, 41), 0)
    img = np.dstack([np.broadcast_to(WHITE, u.shape + (3,)), m])
    halo = solid(u.shape, hexc("FFF6C8"), clamp01(g * 1.2) * 0.8)
    edge = solid(u.shape, hexc("5A1430"), clamp01(cv2.GaussianBlur(m, (7, 7), 0) * 1.5 - m) * 0.6)
    return save(over(img, over(edge, halo)), "Pieces/ozel_cizgi", SZ)

def overlay_bomb():
    rr = np.sqrt(u * u + v * v)
    ring = np.abs(rr - 0.56) - 0.07
    ang = np.arctan2(v, u)
    star = rr - (0.16 + 0.12 * np.abs(np.cos(ang * 2.5)) ** 3)
    m = np.maximum(cover(ring, PX), cover(star, PX))
    g = cv2.GaussianBlur(m, (51, 51), 0)
    img = np.dstack([np.broadcast_to(WHITE, u.shape + (3,)), m])
    halo = solid(u.shape, hexc("FFE3A0"), clamp01(g * 1.4) * 0.85)
    edge = solid(u.shape, hexc("5A1430"), clamp01(cv2.GaussianBlur(m, (7, 7), 0) * 1.5 - m) * 0.6)
    return save(over(img, over(edge, halo)), "Pieces/ozel_bomba", SZ)

def overlay_spoon():
    ru, rv = rot(u / 1.25, v / 1.25, -np.pi / 4)
    bowl = sd_ellipse(ru, rv, 0, 0.26, 0.24, 0.32)
    handle = sd_box(ru, rv + 0.3, 0.075, 0.38, 0.075)
    d = smin(bowl, handle, 0.06)
    img = shade(d, PX, hexc("D9DEE8"), WHITE, hexc("5E6678"), bw=0.12, gloss=1.4, spec_pow=50, outline=0.6, u=u, v=v)
    g = cv2.GaussianBlur(img[..., 3], (41, 41), 0)
    img = over(img, solid(u.shape, hexc("FFF6D8"), clamp01(g * 1.2) * 0.7))
    return save(img, "Pieces/ozel_kasik", SZ)

# ---------- paket ve pisme ----------
def paket():
    body = sd_box(u, v + 0.1, 0.72, 0.6, 0.12)
    lid = sd_box(u, v - 0.48, 0.8, 0.17, 0.08)
    dB = body; dL = lid
    imgB = shade(dB, PX, hexc("FFF1F5"), WHITE, hexc("B37A8C"), bw=0.1, gloss=0.4, spec_pow=20, outline=0.6, u=u, v=v)
    stripes = smooth(0.42, 0.5, np.abs(np.mod(u * 2.6 + 10, 1.0) - 0.5) * 2)
    imgB[..., :3] = mix(imgB[..., :3], imgB[..., :3] * hexc("F26A9A") * 1.25, (1 - stripes) * 0.85)
    imgL = shade(dL, PX, hexc("E8508A"), hexc("FFA6C8"), hexc("80173F"), bw=0.08, gloss=0.6, spec_pow=25, outline=0.6, u=u, v=v)
    img = over(imgL, imgB)
    # kurdele
    rib = sd_box(u, v, 0.09, 0.72, 0.03)
    imgR = shade(rib, PX, hexc("F5B83D"), hexc("FFF0B0"), hexc("8A5A08"), bw=0.05, gloss=0.9, spec_pow=30, outline=0.4)
    img = over(imgR, img)
    for sx in (-1, 1):
        bw_ = sd_ellipse(*rot(u - sx * 0.2, v - 0.74, sx * 0.5), 0, 0, 0.2, 0.12)
        imgW = shade(bw_, PX, hexc("F5B83D"), hexc("FFF0B0"), hexc("8A5A08"), bw=0.08, gloss=0.9, spec_pow=30, outline=0.5)
        img = over(imgW, img)
    knot = sd_circle(u, v, 0, 0.72, 0.08)
    img = over(shade(knot, PX, hexc("F5B83D"), hexc("FFF0B0"), hexc("8A5A08"), bw=0.06, gloss=1, outline=0.5), img)
    return put(img, "Pieces/paket")

def hamur():
    d = smin(sd_circle(u, v, -0.18, -0.05, 0.42), sd_circle(u, v, 0.24, 0.02, 0.38), 0.25)
    img = shade(d, PX, hexc("F7E3B8"), hexc("FFF9EA"), hexc("B58B4E"), bw=0.35, gloss=0.3, spec_pow=12, dome=0.4, u=u, v=v)
    rng = np.random.default_rng(2)
    dots = (rng.random(u.shape) > 0.985).astype(np.float32)
    img[..., :3] = mix(img[..., :3], hexc("FFFFFF"), cv2.GaussianBlur(dots, (5, 5), 0) * 2 * clamp01(-d / 0.05))
    return put(img, "Board/hamur")

def yufka():
    img = None
    for i, y0 in enumerate([-0.3, -0.1, 0.1, 0.28]):
        d = sd_box(u, v - y0, 0.78 - i * 0.03, 0.13, 0.08)
        layer = shade(d, PX, hexc("F3D48C") if i % 2 else hexc("EEC56E"), hexc("FFF4CF"), hexc("A87828"), bw=0.08, gloss=0.4, spec_pow=18, outline=0.5)
        img = layer if img is None else over(layer, img)
    return put(img, "Board/yufka")

def baklava():
    ru, rv = rot(u, v, np.pi / 4)
    d = sd_box(ru, rv, 0.6, 0.6, 0.08)
    img = shade(d, PX, hexc("E9A93A"), hexc("FFE39A"), hexc("8A4E08"), bw=0.18, gloss=1.1, spec_pow=35, dome=0.3, u=u, v=v)
    lines = smooth(0.03, 0.0, np.abs(np.mod(ru * 3.2 + 10, 1.0) - 0.5) - 0.42) * clamp01(-d / 0.08)
    img[..., :3] = mix(img[..., :3], hexc("A86210"), lines * 0.5)
    pist = sd_circle(u, v, 0, 0, 0.2)
    pimg = shade(pist + (fbm(S, S, 20, 3) - 0.5) * 0.04, PX, hexc("6FBF4A"), hexc("C7EE9A"), hexc("2E6A20"), bw=0.12, gloss=0.4, outline=0.4)
    img = over(pimg, img)
    # serbet parlamasi
    img[..., :3] = mix(img[..., :3], WHITE, clamp01(1 - (((u + 0.25) / 0.2) ** 2 + ((v - 0.3) / 0.1) ** 2)) * 0.6)
    return put(img, "Board/baklava")

# ---------- engeller ve zemin ----------
def kutu(layers):
    d = sd_box(u, v, 0.9, 0.9, 0.14)
    base = [hexc("D9A86E"), hexc("C08A4E"), hexc("9C6A3A")][layers - 1]
    img = shade(d, PX, base, hexc("F4D3A0"), hexc("4E2E14"), bw=0.12, gloss=0.25, spec_pow=10, outline=0.7, u=u, v=v)
    fib = fbm(S, S, 30, 40 + layers, 3)
    img[..., :3] = img[..., :3] * (0.92 + 0.16 * fib[..., None])
    # kapak cizgisi
    flap = smooth(PX * 3, 0, np.abs(v - 0.3)) * clamp01(-d / 0.05)
    img[..., :3] = mix(img[..., :3], hexc("6E4422"), flap * 0.5)
    tape = sd_box(u, v - 0.3, 0.95, 0.12, 0.02)
    timg = shade(tape, PX, hexc("EAD9B0"), hexc("FFF6DC"), hexc("A08A60"), bw=0.04, gloss=0.6, spec_pow=25, outline=0.3)
    timg[..., 3] *= cover(d, PX)
    img = over(timg, img)
    if layers >= 2:
        tape2 = sd_box(u, v, 0.12, 0.95, 0.02)
        t2 = shade(tape2, PX, hexc("EAD9B0"), hexc("FFF6DC"), hexc("A08A60"), bw=0.04, gloss=0.6, spec_pow=25, outline=0.3)
        t2[..., 3] *= cover(d, PX)
        img = over(t2, img)
    if layers >= 3:
        for a in (np.pi / 4, -np.pi / 4):
            ru, rv = rot(u, v, a)
            rope = sd_box(ru, rv, 1.3, 0.045, 0.04)
            r_ = shade(rope, PX, hexc("C0392B"), hexc("FF8A70"), hexc("5A1008"), bw=0.04, gloss=0.5, outline=0.4)
            r_[..., 3] *= cover(d, PX)
            img = over(r_, img)
    return put(img, "Board/kutu%d" % layers)

def kavanoz():
    d = sd_box(u, v + 0.02, 0.86, 0.86, 0.3)
    rim = np.abs(d + 0.03) - 0.035
    glass = np.dstack([np.broadcast_to(hexc("D8F4FF"), u.shape + (3,)), cover(d, PX) * 0.18])
    edge = shade(rim, PX, hexc("CDEFFF"), WHITE, hexc("6A9AB0"), bw=0.03, gloss=1.2, spec_pow=40, outline=0.3)
    edge[..., 3] *= 0.85
    img = over(edge, glass)
    # parlak seritler
    for (x0, w) in [(-0.55, 0.07), (-0.38, 0.03)]:
        st = sd_box(u - x0 - (v * 0.12), v - 0.05, w, 0.55, w)
        img = over(np.dstack([np.broadcast_to(WHITE, u.shape + (3,)), cover(st, PX) * 0.55]), img)
    lid = sd_box(u, v - 0.84, 0.6, 0.12, 0.06)
    img = over(shade(lid, PX, hexc("C8743A"), hexc("FFC089"), hexc("5A2A0C"), bw=0.06, gloss=1, spec_pow=30, outline=0.5), img)
    return save(img, "Board/kavanoz", SZ)

def serbet():
    d = sd_box(u, v, 0.9, 0.9, 0.3) + (fbm(S, S, 6, 9) - 0.5) * 0.12
    img = shade(d, PX, hexc("E08A28"), hexc("FFD27A"), hexc("8A4608"), bw=0.1, gloss=1.3, spec_pow=45, dome=0.0, outline=0.3, u=u, v=v)
    img[..., 3] *= 0.9
    return save(img, "Board/serbet", SZ)

def ocak():
    rr = np.sqrt(u * u + v * v)
    d = rr - 0.92
    img = shade(d, PX, hexc("C8743A"), hexc("FFC28A"), hexc("4E200A"), bw=0.16, gloss=1.0, spec_pow=30, outline=0.5, u=u, v=v)
    rings = smooth(0.06, 0.0, np.abs(np.mod(rr * 7, 1.0) - 0.5) - 0.38) * (rr < 0.74)
    img[..., :3] = mix(img[..., :3], hexc("7A3A12"), rings * 0.45)
    hot = smooth(0.75, 0.0, rr)
    img[..., :3] = mix(img[..., :3], hexc("FF7A2A"), hot * 0.35)
    # alev halkasi
    ang = np.arctan2(v, u)
    flame = smooth(0.08, 0.0, np.abs(rr - 0.82)) * (0.5 + 0.5 * np.sin(ang * 12)) ** 2
    img[..., :3] = mix(img[..., :3], hexc("FFD36A"), flame * 0.6)
    return save(img, "Board/ocak", SZ)

def bal():
    d = sd_box(u, v - 0.06, 0.86, 0.78, 0.32)
    d = smin(d, sd_circle(u, v, -0.42, -0.8, 0.12), 0.12)
    d = smin(d, sd_circle(u, v, 0.3, -0.84, 0.08), 0.1)
    d = d + (fbm(S, S, 5, 33) - 0.5) * 0.05
    img = shade(d, PX, hexc("F2A41C"), hexc("FFE58A"), hexc("8A4A04"), bw=0.25, gloss=1.4, spec_pow=50, dome=0.35, u=u, v=v)
    # petek deseni
    cell = 0.26
    hu = u / cell; hv = v / (cell * 0.866)
    row = np.floor(hv); hu2 = hu + 0.5 * np.mod(row, 2)
    fu = np.mod(hu2, 1.0) - 0.5; fv = np.mod(hv, 1.0) - 0.5
    hx = sd_hex(fu * cell, fv * cell * 0.866, cell * 0.42)
    lines = smooth(PX * 3, 0, np.abs(hx)) * clamp01(-d / 0.1)
    img[..., :3] = mix(img[..., :3], hexc("B86A08"), lines * 0.35)
    img[..., 3] *= 0.97
    return put(img, "Board/bal")

def karo(name, c1, c2):
    d = sd_box(u, v, 0.94, 0.94, 0.16)
    # ice gomulu: ustte koyu golge, altta acik kenar
    inner = clamp01(-d / 0.2)
    col = mix(c1, c2, smooth(-1, 1, -v) * 0.6)
    col = mix(col * 0.6, col, smooth(0.0, 0.25, -d - (v - 0.9) * 0.08))
    col = mix(col, col * 1.35, smooth(0.04, 0.0, np.abs(d + 0.02)) * smooth(0, -0.8, v) * 0.6)
    img = np.dstack([clamp01(col), cover(d, PX)])
    return save(img, "Board/" + name, SZ)

def secim():
    d = np.abs(sd_box(u, v, 0.9, 0.9, 0.22)) - 0.06
    img = np.dstack([np.broadcast_to(hexc("FFF2B0"), u.shape + (3,)), cover(d, PX)])
    g = cv2.GaussianBlur(img[..., 3], (41, 41), 0)
    img = over(img, solid(u.shape, hexc("FFD36A"), clamp01(g * 1.5)))
    return save(img, "Board/secim", SZ)

def tepsi():
    """Bakir tepsi cercevesi (9-dilim, 512px, kenar 128px)."""
    W = 1024; uu, vv = grid(W); px = 2.0 / W
    d = sd_box(uu, vv, 0.98, 0.98, 0.22)
    inner = sd_box(uu, vv, 0.76, 0.76, 0.1)
    ring = np.maximum(d, -inner)
    img = shade(ring, px, hexc("C8743A"), hexc("FFD0A0"), hexc("4A1C06"), bw=0.1, gloss=1.1, spec_pow=28, outline=0.6, u=uu, v=vv, strength=W * 0.12)
    # oyma cizgisi
    groove = smooth(px * 3, 0, np.abs(sd_box(uu, vv, 0.87, 0.87, 0.16))) * clamp01(-ring / 0.02)
    img[..., :3] = mix(img[..., :3], hexc("5A2408"), groove * 0.6)
    # perçinler
    for (x, y) in [(-0.87, -0.87), (0.87, -0.87), (-0.87, 0.87), (0.87, 0.87)]:
        rv_ = sd_circle(uu, vv, x, y, 0.045)
        img = over(shade(rv_, px, hexc("F5C13D"), hexc("FFF2B8"), hexc("6A4004"), bw=0.04, gloss=1.2, outline=0.4, strength=W * 0.1), img)
    img = over(img, drop_shadow(img[..., 3], 0, W * 0.015, W * 0.03, 0.5))
    return save(img, "Board/tepsi", (512, 512))

if __name__ == "__main__":
    for f in (surahi, overlay_lines, overlay_bomb, overlay_spoon, paket, hamur, yufka, baklava, kavanoz, serbet, ocak, bal, secim, tepsi):
        f()
    for k in (1, 2, 3): kutu(k)
    karo("karo_a", hexc("5A2E44"), hexc("4A2236"))
    karo("karo_b", hexc("66364F"), hexc("55293F"))
    print("ok")
