import sys; sys.path.insert(0, '/home/claude/art')
from lu_render import *

S = 512; PX = 2.0 / S; OUTSZ = (256, 256)
u, v = grid(S)

def finish(body_rgba, name, shadow=True):
    a = body_rgba[..., 3]
    img = body_rgba
    if shadow:
        img = over(img, drop_shadow(a, S * 0.0, S * 0.035, S * 0.06, 0.45))
    return save(img, "Pieces/" + name, OUTSZ)

def sugar(img, d, density, seed, strength=0.6, region=None):
    rng = np.random.default_rng(seed)
    spots = (rng.random((S, S)) > 1 - density).astype(np.float32)
    spots = cv2.GaussianBlur(spots, (3, 3), 0) * 2.2
    inside = clamp01(-d / 0.04)
    m = clamp01(spots) * inside * strength
    if region is not None: m = m * region
    img[..., :3] = mix(img[..., :3], np.array([1, 0.98, 0.97], np.float32), m)
    return img

# 1) Gul lokumu: dolgun, yumusak kup; ustte pudra seker
def lokum_gul():
    k = 0.86
    d = sd_box(u / k, v / k, 0.78, 0.78, 0.3) * k
    base, light, dark = hexc("F0508E"), hexc("FFB3CF"), hexc("8E1747")
    img = shade(d, PX, base, light, dark, bw=0.34, gloss=0.55, spec_pow=18, dome=0.35, u=u, v=v)
    # jelatinimsi ic isik
    core = clamp01(1 - (u * u + (v + 0.1) ** 2) / 0.5)
    img[..., :3] = mix(img[..., :3], hexc("FF7FAE"), core * 0.25 * img[..., 3])
    # pudra: ust kisimda yogun, tum yuzeyde hafif
    top = smooth(-0.2, 0.6, v)
    img = sugar(img, d, 0.09, 1, 0.6, 0.35 + 0.65 * top)
    haze = smooth(0.06, 0.0, -d) * 0.0 + smooth(-0.1, 0.8, v) * clamp01(-d / 0.05) * 0.18
    img[..., :3] = mix(img[..., :3], np.array([1, 0.95, 0.97], np.float32), haze)
    return finish(img, "lokum_gul")

# 2) Fistikli lokum: altigen, yesil, fistik parcali
def lokum_fistik():
    uu, vv = rot(u, v, np.pi / 6)
    d = sd_hex(uu, vv, 0.74) - 0.08
    base, light, dark = hexc("5CC04A"), hexc("C4F2A0"), hexc("1E6A22")
    img = shade(d, PX, base, light, dark, bw=0.3, gloss=0.6, spec_pow=22, dome=0.3, u=u, v=v)
    rng = np.random.default_rng(7)
    inside = clamp01(-d / 0.08)
    for i in range(22):
        cx, cy = rng.uniform(-0.55, 0.55, 2)
        rx, ry = rng.uniform(0.035, 0.065), rng.uniform(0.025, 0.04)
        a = rng.uniform(0, np.pi)
        pu, pv = rot(u - cx, v - cy, a)
        db = sd_ellipse(pu, pv, 0, 0, rx, ry)
        m = cover(db, PX) * inside
        col = hexc("B9E07A") if i % 4 else hexc("8A5A3A")   # ic yesil, kabuk kahve
        shade_b = clamp01(0.8 + pv / ry * 0.25)
        img[..., :3] = mix(img[..., :3], col * shade_b[..., None], m * 0.65)
    img = sugar(img, d, 0.035, 3, 0.45, smooth(-0.4, 0.7, v))
    return finish(img, "lokum_fistik")

# 3) Limon akidesi: faceteli parlak tas (yari saydam)
def akide_limon():
    ru, rv = rot(u, v, np.pi / 4)
    k = 0.9
    d = sd_box(ru / k, rv / k, 0.62, 0.62, 0.12) * k
    # facet normalleri: orta masa duz, dort yan egimli
    table = sd_box(ru, rv, 0.3, 0.3, 0.05)
    nx = np.zeros_like(u); ny = np.zeros_like(u); nz = np.ones_like(u)
    side = table > 0
    # en yakin kenar yonu (ru,rv eksenlerinde)
    big_u = np.abs(ru) > np.abs(rv)
    du = np.where(big_u, np.sign(ru), 0); dv = np.where(big_u, 0, np.sign(rv))
    # geri dondur
    c, s = np.cos(-np.pi / 4), np.sin(-np.pi / 4)
    wx = c * du - s * dv; wy = s * du + c * dv
    tilt = 0.85
    nx = np.where(side, wx * tilt, 0); ny = np.where(side, wy * tilt, 0)
    l = np.sqrt(nx * nx + ny * ny + 1); n = (nx / l, ny / l, 1 / l)
    base, light, dark = hexc("FFC21C"), hexc("FFF4A8"), hexc("B86A00")
    img = shade(d, PX, base, light, dark, n=n, gloss=1.2, spec_pow=60, rim=0.5, u=u, v=v, ao=0.1)
    # saydamlik hissi: icten parlak cekirdek ve ters yansima
    core = clamp01(1 - ((u + 0.05) ** 2 + (v + 0.15) ** 2) / 0.35)
    img[..., :3] = mix(img[..., :3], hexc("FFE86A"), core * 0.45)
    # facet kenar cizgileri
    edges = smooth(PX * 3, 0, np.abs(table)) * (d < -0.02)
    edges = np.maximum(edges, smooth(PX * 2.5, 0, np.abs(np.abs(ru) - np.abs(rv))) * (table > 0) * (d < -0.03))
    img[..., :3] = mix(img[..., :3], hexc("FFF8D0"), edges * 0.55)
    # parlak seritler
    st = smooth(0.05, 0.0, np.abs(u * 0.7 + v - 0.55)) * (table < 0) * 0.8
    img[..., :3] = mix(img[..., :3], np.ones(3, np.float32), st)
    return finish(img, "akide_limon")

# 4) Naneli akide: yuvarlak, cam gibi parlak, beyaz spiral seritli
def akide_nane():
    r = 0.8
    d = sd_circle(u, v, 0, 0, r)
    rr = np.sqrt(u * u + v * v) / r
    nz = np.sqrt(clamp01(1 - rr * rr)) + 1e-4
    n = (u / r, v / r, nz)
    l = np.sqrt(n[0] ** 2 + n[1] ** 2 + n[2] ** 2); n = (n[0] / l, n[1] / l, n[2] / l)
    base, light, dark = hexc("22C7C9"), hexc("BFFBF6"), hexc("0B5E6E")
    img = shade(d, PX, base, light, dark, n=n, gloss=1.3, spec_pow=70, rim=0.6, u=u, v=v, ao=0.15)
    ang = np.arctan2(v, u); rad = rr
    sw = np.sin(ang * 3 + rad * 7.0)
    stripe = smooth(0.35, 0.6, sw) * clamp01(-d / 0.05)
    # seritler de kurenin isigini alsin
    lit = clamp01(n[0] * LIGHT[0] + n[1] * LIGHT[1] + n[2] * LIGHT[2])
    scol = mix(np.array([0.78, 0.9, 0.92], np.float32), np.ones(3, np.float32), lit)
    img[..., :3] = mix(img[..., :3], scol, stripe * 0.85)
    # ikinci parlama (cam)
    hl = clamp01(1 - (((u + 0.32) / 0.22) ** 2 + ((v - 0.38) / 0.12) ** 2))
    img[..., :3] = mix(img[..., :3], np.ones(3, np.float32), hl * 0.9)
    return finish(img, "akide_nane")

# 5) Cezerye: dikey cubuk, turuncu-kahve, hindistan cevizi kaplamali
def cezerye():
    d = sd_box(u, v, 0.6, 0.86, 0.36)
    base, light, dark = hexc("FF8E2E"), hexc("FFD08A"), hexc("9A3E0C")
    img = shade(d, PX, base, light, dark, bw=0.3, gloss=0.35, spec_pow=14, dome=0.2, u=u, v=v)
    # hindistan cevizi lifleri
    rng = np.random.default_rng(11)
    flakes = np.zeros((S, S), np.float32)
    for i in range(1400):
        x, y = rng.integers(0, S, 2)
        L = rng.integers(3, 8); a = rng.uniform(0, np.pi)
        x2, y2 = int(x + np.cos(a) * L), int(y + np.sin(a) * L)
        cv2.line(flakes, (int(x), int(y)), (x2, y2), float(rng.uniform(0.5, 1.0)), 3, cv2.LINE_AA)
    flakes = cv2.GaussianBlur(flakes, (3, 3), 0)
    inside = clamp01(-d / 0.04)
    # kaplama daha cok ustte ve kenarda
    dens = 0.55 + 0.45 * smooth(-0.5, 0.7, v)
    lit = smooth(-0.6, 0.8, v * 0.6 - u * 0.4)
    fcol = mix(np.array([0.9, 0.8, 0.68], np.float32), np.array([1, 0.98, 0.94], np.float32), lit)
    img[..., :3] = mix(img[..., :3], fcol, clamp01(flakes) * inside * 0.55 * dens)
    # cevizli kesit: ustte kucuk kahve noktalar
    return finish(img, "cezerye")

# 6) Pismaniye: kabarik bulut, ince seker lifleri
def pismaniye():
    d = sd_circle(u, v, -0.42, -0.14, 0.4)
    d = smin(d, sd_circle(u, v, 0.42, -0.14, 0.4), 0.15)
    d = smin(d, sd_circle(u, v, 0.0, 0.22, 0.5), 0.15)
    d = smin(d, sd_circle(u, v, 0.0, -0.34, 0.44), 0.15)
    d = smin(d, sd_circle(u, v, -0.3, 0.3, 0.3), 0.12)
    d = smin(d, sd_circle(u, v, 0.32, 0.28, 0.3), 0.12)
    fib = fbm(S, S, 6, 21, 5)
    d2 = d + (fib - 0.5) * 0.06
    base, light, dark = hexc("F2E2C6"), hexc("FFFFFF"), hexc("A88660")
    img = shade(d2, PX, base, light, dark, bw=0.4, gloss=0.15, spec_pow=8, dome=0.45, u=u, v=v, outline=0.45)
    # lifli doku: yatay egik ince cizgiler
    rng = np.random.default_rng(5)
    lines = np.zeros((S, S), np.float32)
    for i in range(700):
        cx, cy = rng.integers(0, S, 2); R = rng.integers(14, 46)
        a0 = rng.uniform(0, 6.28); span = rng.uniform(0.6, 1.6)
        cv2.ellipse(lines, (int(cx), int(cy)), (int(R), int(R * 0.6)), float(np.degrees(a0)), 0, float(np.degrees(span)), 1.0, 1, cv2.LINE_AA)
    inside = clamp01(-d / 0.05)
    img[..., :3] = mix(img[..., :3], np.array([1, 1, 1], np.float32), lines * inside * 0.5)
    img[..., :3] = mix(img[..., :3], hexc("D9BE95"), (1 - lines) * inside * fib * 0.12)
    return finish(img, "pismaniye")

if __name__ == "__main__":
    for f in (lokum_gul, lokum_fistik, akide_limon, akide_nane, cezerye, pismaniye):
        print(f())
