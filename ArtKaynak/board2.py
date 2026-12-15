import sys; sys.path.insert(0, '/home/claude/art')
from lu_render import *
from board import put, S, PX, SZ, u, v, WHITE

def outline_of(mask, px_w, col="3A1206", a=0.85):
    d = mask_sdf(mask)
    return np.dstack([np.broadcast_to(hexc(col), mask.shape + (3,)), cover(d - px_w, 1.0) * cover(-d + 1.5, 1.0) * a])

def serbet():
    # zemin: hucreyi kenarina kadar dolduran parlak amber serbet, kalin altin kenar, kabarciklar
    wob = (fbm(S, S, 7, 9) - 0.5) * 0.05
    d = sd_box(u, v, 0.97, 0.97, 0.22) + wob
    img = shade(d, PX, hexc("FFA81E"), hexc("FFE89A"), hexc("A85206"), bw=0.16, gloss=1.4, spec_pow=40, dome=0.05, outline=0.5, u=u, v=v)
    # ic: daha koyu bal rengi gol
    inner = sd_box(u, v, 0.74, 0.74, 0.22) + wob
    img[..., :3] = mix(img[..., :3], hexc("E07A10"), clamp01(-inner / 0.12)[..., None] * 0.45)
    rng = np.random.default_rng(3)
    for i in range(9):
        x, y = rng.uniform(-0.8, 0.8, 2); r = rng.uniform(0.04, 0.08)
        if abs(x) < 0.55 and abs(y) < 0.55: continue
        b = sd_circle(u, v, x, y, r)
        img[..., :3] = mix(img[..., :3], hexc("FFF4C8"), (cover(np.abs(b) - 0.008, PX) * 0.9)[..., None])
    return save(img, "Board/serbet", SZ)

def serbet_ust():
    # tasin ustune binen ince serbet tabakasi: kenarda parlak halka + parlak cizgi
    d = sd_box(u, v, 0.97, 0.97, 0.22)
    ring = clamp01(smooth(0.14, 0.0, -d)) * cover(d, PX)
    film = cover(d, PX) * 0.22
    a = np.maximum(ring * 0.95, film)
    col = mix(np.broadcast_to(hexc("FFB22E"), u.shape + (3,)), np.broadcast_to(hexc("FFE9A6"), u.shape + (3,)), smooth(0.14, 0.0, -d)[..., None] * 0.5)
    img = np.dstack([col, a])
    # parlak kosegen cizgiler
    ru, rv = rot(u, v, -0.7)
    for off, w in [(0.62, 0.05), (0.48, 0.022)]:
        st = sd_box(ru, rv - off, 0.5, w, w)
        img = over(np.dstack([np.broadcast_to(WHITE, u.shape + (3,)), cover(st, PX) * 0.75 * cover(d, PX)]), img)
    return save(img, "Board/serbet_ust", SZ)

def kavanoz():
    d = sd_box(u, v + 0.04, 0.84, 0.8, 0.28)
    neck = sd_box(u, v - 0.72, 0.62, 0.1, 0.05)
    body = np.minimum(d, neck)
    gl = np.dstack([mix(np.broadcast_to(hexc("E6FAFF"), u.shape + (3,)), np.broadcast_to(hexc("9AD8F2"), u.shape + (3,)), smooth(0.8, -0.9, v)[..., None]), cover(body, PX) * 0.22])
    rimw = np.abs(body + 0.035) - 0.045
    edge = shade(rimw, PX, hexc("DDF6FF"), WHITE, hexc("3E86A8"), bw=0.03, gloss=1.4, spec_pow=40, outline=0.0)
    img = over(edge, gl)
    img = over(outline_of(cover(body, PX), 4, "1E4A62", 0.9), img)
    for (x0, w, a) in [(-0.58, 0.075, 0.8), (-0.42, 0.03, 0.6), (0.62, 0.03, 0.4)]:
        st = sd_box(u - x0 - (v * 0.1), v - 0.02, w, 0.52, w)
        img = over(np.dstack([np.broadcast_to(WHITE, u.shape + (3,)), cover(st, PX) * a]), img)
    lid = sd_box(u, v - 0.86, 0.72, 0.12, 0.07)
    img = over(shade(lid, PX, hexc("D8843E"), hexc("FFC890"), hexc("5A2A0C"), bw=0.06, gloss=1.2, spec_pow=30, outline=0.7), img)
    rope = sd_box(u, v - 0.7, 0.66, 0.035, 0.03)
    img = over(shade(rope, PX, hexc("E84A6A"), hexc("FFB0C0"), hexc("7A0A24"), bw=0.03, gloss=0.8, outline=0.6), img)
    return save(img, "Board/kavanoz", SZ)

def kutu(layers):
    d = sd_box(u, v, 0.92, 0.92, 0.12)
    base = [hexc("E2A764"), hexc("C9853F"), hexc("A86A30")][layers - 1]
    img = shade(d, PX, base, hexc("FFE0A8"), hexc("4A2408"), bw=0.1, gloss=0.4, spec_pow=14, outline=0.9, u=u, v=v)
    # tahtalar: 3 yatay
    inside = clamp01(-d / 0.03)
    for y in (-0.31, 0.31):
        gap = smooth(PX * 4, 0, np.abs(v - y) - 0.012)
        img[..., :3] = mix(img[..., :3], hexc("4A2408"), (gap * inside * 0.85)[..., None])
        hl = smooth(PX * 6, 0, np.abs(v - y - 0.04) - 0.01)
        img[..., :3] = mix(img[..., :3], hexc("FFE6B8"), (hl * inside * 0.35)[..., None])
    grain = fbm(S, S, 5, 17 + layers, 3)
    streak = np.sin(v * 46 + grain * 7 + u * 2) * 0.5 + 0.5
    img[..., :3] = img[..., :3] * (0.93 + 0.1 * streak[..., None] * inside[..., None])
    # cerceve kenar (cita)
    frame = clamp01(smooth(PX * 2, 0, np.abs(d + 0.09) - 0.012))
    img[..., :3] = mix(img[..., :3], hexc("5A2E0C"), frame[..., None] * 0.7)
    # civiler
    for (x, y) in [(-0.76, -0.76), (0.76, -0.76), (-0.76, 0.76), (0.76, 0.76)]:
        n = sd_circle(u, v, x, y, 0.055)
        img = over(shade(n, PX, hexc("B8B8C0"), WHITE, hexc("3A3A44"), bw=0.04, gloss=1.4, outline=0.5), img)
    if layers >= 2:
        for a in (np.pi / 4, -np.pi / 4):
            ru, rv = rot(u, v, a)
            band = sd_box(ru, rv, 1.4, 0.07, 0.02)
            b = shade(band, PX, hexc("8A8F9C"), hexc("E8EEF8"), hexc("2A2E38"), bw=0.04, gloss=1.2, outline=0.6)
            b[..., 3] *= cover(d + 0.02, PX)
            img = over(b, img)
    if layers >= 3:
        lock = sd_box(u, v - 0.0, 0.2, 0.16, 0.05)
        shk = np.abs(sd_circle(u, v, 0, 0.18, 0.12)) - 0.035
        shk = np.maximum(shk, -(v - 0.16))
        img = over(shade(shk, PX, hexc("C8CCD6"), WHITE, hexc("3A3E48"), bw=0.03, gloss=1.2, outline=0.6), img)
        img = over(shade(lock, PX, hexc("F5B83D"), hexc("FFF1A8"), hexc("8A5208"), bw=0.06, gloss=1.4, outline=0.7), img)
        kh = sd_circle(u, v, 0, 0.02, 0.035)
        img = over(np.dstack([np.broadcast_to(hexc("3A1206"), u.shape + (3,)), cover(kh, PX)]), img)
    return put(img, "Board/kutu%d" % layers)

def overlay_lines():
    m = np.zeros_like(u)
    for y0 in (-0.22, 0.22):
        m = np.maximum(m, cover(sd_box(u, v - y0, 0.56, 0.1, 0.1), PX))
    for sx in (-1, 1):
        x = (u * sx - 0.6)
        tri = np.maximum(np.abs(v) * 0.85 + x - 0.36, -x)
        m = np.maximum(m, cover(tri, PX))
    body = np.dstack([mix(np.broadcast_to(WHITE, u.shape + (3,)), np.broadcast_to(hexc("FFE89A"), u.shape + (3,)), smooth(0.3, -0.3, v)[..., None]), m])
    ol = outline_of(m, 9, "3A0A20", 0.95)
    g = cv2.GaussianBlur(m, (61, 61), 0)
    halo = solid(u.shape, hexc("FFF2A0"), clamp01(g * 1.6) * 0.9)
    return save(over(body, over(ol, halo)), "Pieces/ozel_cizgi", SZ)

def overlay_bomb():
    rr = np.sqrt(u * u + v * v); ang = np.arctan2(v, u)
    ring = cover(np.abs(rr - 0.56) - 0.075, PX)
    star = cover(rr - (0.2 + 0.17 * np.abs(np.cos(ang * 2.5)) ** 3), PX)
    m = np.maximum(ring, star)
    body = np.dstack([np.broadcast_to(WHITE, u.shape + (3,)), ring])
    sb = np.dstack([np.broadcast_to(hexc("FFD84A"), u.shape + (3,)), star])
    ol = outline_of(m, 9, "3A0A20", 0.95)
    g = cv2.GaussianBlur(m, (71, 71), 0)
    halo = solid(u.shape, hexc("FFE3A0"), clamp01(g * 1.7) * 0.9)
    return save(over(sb, over(body, over(ol, halo))), "Pieces/ozel_bomba", SZ)

if __name__ == "__main__":
    serbet(); serbet_ust(); kavanoz(); overlay_lines(); overlay_bomb()
    for k in (1, 2, 3): kutu(k)
    print("ok")

def ocak():
    # zemin: kor dolu bakir tepsi
    d = sd_box(u, v, 0.97, 0.97, 0.24)
    img = shade(d, PX, hexc("8A3A12"), hexc("D8743A"), hexc("3A1406"), bw=0.1, gloss=0.4, outline=0.6, u=u, v=v)
    n = fbm(S, S, 9, 71, 4)
    coal = clamp01((n - 0.45) * 3)
    inside = clamp01(-d / 0.05)
    glowc = mix(np.broadcast_to(hexc("5A1606"), u.shape + (3,)), np.broadcast_to(hexc("FF8A1E"), u.shape + (3,)), coal[..., None])
    glowc = mix(glowc, hexc("FFE07A"), (coal ** 3)[..., None] * 0.8)
    img[..., :3] = mix(img[..., :3], glowc, inside[..., None] * 0.9)
    return save(img, "Board/ocak", SZ)

def ocak_ust():
    # tasin ustunde: bakir cerceve + perçinler + koselerde alev
    d = sd_box(u, v, 0.97, 0.97, 0.24)
    band = np.maximum(d, -(d + 0.13))
    img = shade(band, PX, hexc("D27A3C"), hexc("FFD0A0"), hexc("5A2008"), bw=0.05, gloss=1.2, spec_pow=30, outline=0.8, u=u, v=v)
    for (x, y) in [(-0.78, 0), (0.78, 0), (0, 0.78), (0, -0.78)]:
        r = sd_circle(u, v, x, y, 0.045)
        img = over(shade(r, PX, hexc("F5C13D"), hexc("FFF2B8"), hexc("6A4004"), bw=0.03, gloss=1.4, outline=0.5), img)
    # alev dilleri
    for (x, y, s) in [(-0.8, -0.8, 1), (0.8, -0.8, 1), (-0.8, 0.8, 1), (0.8, 0.8, 1)]:
        fu = (u - x) / 0.2; fv = (v - y) / 0.2
        fl = np.sqrt(np.maximum(fu * fu * np.maximum(1.6 + 0.9 * fv, 0.2) + (fv - 0.1) ** 2, 0)) - 0.75 + 0.3 * fv
        fm = cover(fl * 0.2, PX)
        inner = cover((fl + 0.35) * 0.2, PX)
        img = over(np.dstack([mix(np.broadcast_to(hexc("FF5A1A"), u.shape + (3,)), np.broadcast_to(hexc("FFE26A"), u.shape + (3,)), inner[..., None]), fm]), img)
    g = cv2.GaussianBlur(img[..., 3], (31, 31), 0)
    img = over(img, solid(u.shape, hexc("FF9A3A"), clamp01(g) * 0.35))
    return save(img, "Board/ocak_ust", SZ)

if __name__ == "__main__":
    ocak(); ocak_ust()
