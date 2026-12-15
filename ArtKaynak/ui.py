import sys; sys.path.insert(0, '/home/claude/art')
from lu_render import *
from PIL import ImageFont, ImageDraw

WHITE = np.ones(3, np.float32)
FONT = "/home/claude/dedemindeposu/Dedemin Deposu/Assets/DedeminDeposu/Resources/Fonts/Baloo2-ExtraBold.ttf"

# ---------- dugmeler: 9 dilimli, parlak, alt dudakli ----------
def button(name, face, light, dark, W=256, H=192, radius=0.34):
    S = 2; w, h = W * S, H * S
    uu, vv = grid(w, h)          # -1..1 her eksende (en-boy farkli)
    ax = uu * (W / 2); ay = vv * (H / 2)      # piksel uzayi (cikti px)
    px = 1.0 / S
    R = H * radius
    lip = 14
    # alt dudak (gölge govde)
    d_body = sd_box(ax, ay + 2, W / 2 - 3, H / 2 - 5, R)
    d_face = sd_box(ax, ay - lip / 2 + 2, W / 2 - 3, H / 2 - lip / 2 - 5, R)
    body = np.dstack([np.broadcast_to(dark * 0.9, ax.shape + (3,)), cover(d_body, px)])
    # yuz: dikey gradyan + parlak bant
    t = clamp01((ay - (-H / 2 + lip)) / (H - lip))
    col = mix(face * 0.92, light, smooth(0.35, 1.0, t) * 0.55)
    col = mix(col, face, 0.0)
    band = smooth(0.0, 6.0, -sd_box(ax, ay - H * 0.2, W / 2 - R * 0.55, H * 0.13, H * 0.12))
    col = mix(col, WHITE, band * 0.28)
    # ic kenar parlakligi (ust) ve koyulugu (alt)
    edge = smooth(5, 0, -d_face)
    col = mix(col, mix(dark, light, (ay > 0).astype(np.float32) * 0.0 + t), edge * 0.5)
    facei = np.dstack([clamp01(col), cover(d_face, px)])
    img = over(facei, body)
    # dis cizgi
    outline = np.abs(d_body) - 1.6
    img = over(np.dstack([np.broadcast_to(dark * 0.55, ax.shape + (3,)), cover(outline, px) * 0.85]), img)
    img = over(img, drop_shadow(img[..., 3], 0, 6 * S, 9 * S, 0.35))
    return save(img, "UI/" + name, (W, H))

# ---------- paneller ----------
def panel_krem():
    W = H = 256; S = 2; uu, vv = grid(W * S); ax = uu * W / 2; ay = vv * H / 2; px = 1 / S
    d = sd_box(ax, ay, W / 2 - 6, H / 2 - 6, 56)
    t = clamp01((ay + H / 2) / H)
    col = mix(hexc("F6E6CC"), hexc("FFF8EC"), t)
    paper = fbm(W * S, H * S, 8, 5, 3)
    col = col * (0.97 + 0.05 * paper[..., None])
    img = np.dstack([col, cover(d, px)])
    # bakir cift cerceve
    b1 = np.abs(d + 7) - 6
    rim = shade(b1, px, hexc("C8743A"), hexc("FFD0A0"), hexc("5A2408"), bw=5, strength=1.5, gloss=0.8, spec_pow=25, outline=0.4)
    img = over(rim, img)
    b2 = np.abs(d + 22) - 1.4
    img = over(np.dstack([np.broadcast_to(hexc("E3A84A"), ax.shape + (3,)), cover(b2, px) * 0.8]), img)
    # kose susleri (kucuk elmas)
    for sx in (-1, 1):
        for sy in (-1, 1):
            ru, rv = rot(ax - sx * (W / 2 - 34), ay - sy * (H / 2 - 34), np.pi / 4)
            dm = sd_box(ru, rv, 7, 7, 1.5)
            img = over(shade(dm, px, hexc("F5B83D"), hexc("FFF0B0"), hexc("8A5A08"), bw=4, strength=1.2, outline=0.4), img)
    img = over(img, drop_shadow(img[..., 3], 0, 8 * S, 14 * S, 0.45))
    return save(img, "UI/panel_krem", (W, H))

def panel_koyu(name="panel_koyu", base="4A2238", top="5E2C48", border="D9A24A", alpha=0.97):
    W = H = 256; S = 2; uu, vv = grid(W * S); ax = uu * W / 2; ay = vv * H / 2; px = 1 / S
    d = sd_box(ax, ay, W / 2 - 6, H / 2 - 6, 48)
    t = clamp01((ay + H / 2) / H)
    col = mix(hexc(base), hexc(top), t)
    inner = smooth(0, 14, -d)
    col = mix(col * 0.75, col, inner)
    img = np.dstack([col, cover(d, px) * alpha])
    b = np.abs(d + 4) - 2.2
    img = over(np.dstack([np.broadcast_to(hexc(border), ax.shape + (3,)), cover(b, px) * 0.9]), img)
    # ust ince parlama
    img = over(img, drop_shadow(img[..., 3], 0, 6 * S, 12 * S, 0.4))
    return save(img, "UI/" + name, (W, H))

def panel_ic():
    W = H = 256; S = 2; uu, vv = grid(W * S); ax = uu * W / 2; ay = vv * H / 2; px = 1 / S
    d = sd_box(ax, ay, W / 2 - 4, H / 2 - 4, 40)
    col = mix(hexc("E9D3AE"), hexc("F3E2C4"), clamp01((ay + H / 2) / H))
    col = mix(col * 0.84, col, smooth(0, 14, -d))
    img = np.dstack([col, cover(d, px)])
    return save(img, "UI/panel_ic", (W, H))

def pill(name="pill", base="2A0F20", border="8A5A2A"):
    W, H = 256, 128; S = 2; uu, vv = grid(W * S, H * S); ax = uu * W / 2; ay = vv * H / 2; px = 1 / S
    d = sd_box(ax, ay, W / 2 - 4, H / 2 - 4, H / 2 - 4)
    col = mix(hexc(base) * 0.7, hexc(base) * 1.25, clamp01((-ay + H / 2) / H) * 0.0 + smooth(0, 18, -d))
    img = np.dstack([col, cover(d, px) * 0.95])
    b = np.abs(d + 2.5) - 2.0
    img = over(np.dstack([np.broadcast_to(hexc(border), ax.shape + (3,)), cover(b, px)]), img)
    return save(img, "UI/" + name, (W, H))

def bar_fill(name, face, light, dark):
    W, H = 256, 128; S = 2; uu, vv = grid(W * S, H * S); ax = uu * W / 2; ay = vv * H / 2; px = 1 / S
    d = sd_box(ax, ay, W / 2 - 4, H / 2 - 4, H / 2 - 4)
    t = clamp01((ay + H / 2) / H)
    col = mix(dark, face, smooth(0, 0.6, t)); col = mix(col, light, smooth(0.6, 1, t) * 0.7)
    band = smooth(0, 5, -sd_box(ax, ay - H * 0.18, W / 2 - H * 0.45, H * 0.08, H * 0.08))
    col = mix(col, WHITE, band * 0.45)
    img = np.dstack([clamp01(col), cover(d, px)])
    return save(img, "UI/" + name, (W, H))

def serit():
    """Baslik seridi: ortasi uzar (9 dilim, kenar 150 px)."""
    W, H = 512, 192; S = 2; uu, vv = grid(W * S, H * S); ax = uu * W / 2; ay = vv * H / 2; px = 1 / S
    main = sd_box(ax, ay + 6, W / 2 - 92, H / 2 - 30, 14)
    tails = []
    img = None
    for sx in (-1, 1):
        # arka kuyruk: kirlangic kuyrugu cokgen
        m = np.zeros((H * S, W * S), np.float32)
        cx = W * S / 2
        rel = [(140, 64), (248, 64), (214, 114), (248, 164), (140, 164)]
        pts = np.array([(cx + sx * x * S, y * S) for (x, y) in rel], np.int32)
        cv2.fillPoly(m, [pts], 1.0, cv2.LINE_AA)
        tail = mask_sdf(m) / S
        timg = shade(tail, px, hexc("B03C64"), hexc("E8608A"), hexc("4A0A20"), bw=8, strength=1.5, gloss=0.3, outline=0.6)
        img = timg if img is None else over(timg, img)
    face = shade(main, px, hexc("E8508A"), hexc("FFA8C8"), hexc("7A1440"), bw=10, strength=1.6, gloss=0.6, spec_pow=20, outline=0.6)
    t = clamp01((ay + H / 2) / H)
    img = over(face, img)
    for y0 in (-H / 2 + 44, H / 2 - 32):
        st = smooth(1.5, 0, np.abs(ay - y0 + 6)) * (main < -4)
        img[..., :3] = mix(img[..., :3], hexc("FFD0E0"), st * 0.8)
    img = over(img, drop_shadow(img[..., 3], 0, 6 * S, 10 * S, 0.4))
    return save(img, "UI/serit", (W, H))

def rozet():
    W = H = 128; S = 2; uu, vv = grid(W * S); ax = uu * W / 2; ay = vv * H / 2; px = 1 / S
    d = sd_circle(ax, ay, 0, 0, W / 2 - 6)
    img = shade(d, px, hexc("E8508A"), hexc("FFA8C8"), hexc("7A1440"), bw=12, strength=1.4, gloss=0.8, spec_pow=25, outline=0.3, u=uu, v=vv)
    b = np.abs(d + 1.5) - 3.5
    img = over(np.dstack([np.broadcast_to(WHITE, ax.shape + (3,)), cover(b, px)]), img)
    return save(img, "UI/rozet", (W, H))

# ---------- ikonlar ----------
def icon_shade(d, base, light, dark, px, uu, vv, bw=10, gloss=0.9, outline_px=5):
    img = shade(d, px, base, light, dark, bw=bw, strength=1.3, gloss=gloss, spec_pow=28, outline=0.0, u=uu, v=vv)
    ol = np.dstack([np.broadcast_to(hexc("3A1206"), d.shape + (3,)), cover(d - outline_px, px)])
    img = over(img, ol)
    return over(img, drop_shadow(img[..., 3], 0, 4, 8, 0.35))

def icon(name, dfun, base="FFF0D8", light="FFFFFF", dark="B08860", bw=10):
    W = 256; uu, vv = grid(W); ax = uu * W / 2; ay = vv * W / 2; px = 1.0
    d = dfun(ax, ay)
    img = icon_shade(d, hexc(base), hexc(light), hexc(dark), px, uu, vv, bw=bw)
    return save(img, "Icons/" + name, (128, 128))

def arc_arrow(ax, ay, r, w, a0, a1, cw=True):
    rr = np.sqrt(ax * ax + ay * ay); ang = np.arctan2(ay, ax)
    ring = np.abs(rr - r) - w
    lo, hi = min(a0, a1), max(a0, a1)
    inside = (ang >= lo) & (ang <= hi)
    d = np.where(inside, ring, 1e3)
    # uc: ok basi a1'de
    tip_a = a1
    tx, ty = np.cos(tip_a) * r, np.sin(tip_a) * r
    dirx, diry = -np.sin(tip_a), np.cos(tip_a)
    if (a1 < a0): dirx, diry = -dirx, -diry
    lx = (ax - tx) * dirx + (ay - ty) * diry
    ly = -(ax - tx) * diry + (ay - ty) * dirx
    tri = np.maximum(np.abs(ly) * 0.9 + lx - w * 2.6, -lx - w * 0.2)
    return np.minimum(d, tri)

def make_icons():
    def coin_d(ax, ay): return sd_circle(ax, ay, 0, 0, 108)
    W = 256; uu, vv = grid(W); ax = uu * W / 2; ay = vv * W / 2
    # altin: kabartma kenarli, ortada lokum kup
    d = sd_circle(ax, ay, 0, 0, 108)
    img = icon_shade(d, hexc("F5B83D"), hexc("FFF1A8"), hexc("8A5208"), 1.0, uu, vv, bw=22)
    ring = np.abs(sd_circle(ax, ay, 0, 0, 82)) - 4
    img = over(np.dstack([np.broadcast_to(hexc("B8780E"), ax.shape + (3,)), cover(ring, 1.0) * 0.7]), img)
    ru, rv = rot(ax, ay, 0)
    cube = sd_box(ax, ay, 40, 40, 12)
    cimg = shade(cube, 1.0, hexc("FFD45A"), hexc("FFF6C8"), hexc("A86A08"), bw=14, strength=1.2, gloss=1, outline=0.3, u=uu, v=vv)
    img = over(cimg, img)
    save(img, "Icons/ikon_coin", (128, 128))
    # yildiz
    ang = np.arctan2(ax, ay); rr = np.sqrt(ax * ax + ay * ay)
    pts = []
    for i in range(10):
        a = i * np.pi / 5; r = 112 if i % 2 == 0 else 50
        pts.append((128 + r * np.sin(a), 136 - r * np.cos(a)))
    m = np.zeros((256, 256), np.float32)
    cv2.fillPoly(m, [np.array(pts, np.int32)], 1.0, cv2.LINE_AA)
    sd = mask_sdf(m) - 6
    img = icon_shade(sd, hexc("FFC93D"), hexc("FFF6C0"), hexc("A86008"), 1.0, uu, vv, bw=26)
    save(img, "Icons/ikon_yildiz", (128, 128))
    # disli
    gear = rr - (82 + 16 * np.clip(np.sin(ang * 8) * 2.2, -1, 1))
    gear = np.maximum(gear, -(rr - 34))
    icon("ikon_disli", lambda x, y: gear)
    # kapat X
    icon("ikon_kapat", lambda x, y: np.minimum(sd_seg(x, y, -62, -62, 62, 62), sd_seg(x, y, -62, 62, 62, -62)) - 20)
    # geri ok (<)
    icon("ikon_geri", lambda x, y: np.minimum(sd_seg(x, y, 34, 70, -36, 0), sd_seg(x, y, -36, 0, 34, -70)) - 20)
    # onay
    icon("ikon_tik", lambda x, y: np.minimum(sd_seg(x, y, -70, 4, -22, -50), sd_seg(x, y, -22, -50, 72, 58)) - 20,
         base="FFFFFF", dark="9FBFA8")
    # geri al: kivrik ok
    icon("ikon_geri_al", lambda x, y: arc_arrow(x, y + 10, 66, 17, -0.3 * np.pi, 0.95 * np.pi, True))
    # cevir sol / sag
    icon("ikon_cevir_sag", lambda x, y: arc_arrow(-x, y, 70, 18, -0.85 * np.pi, 0.55 * np.pi))
    icon("ikon_cevir_sol", lambda x, y: arc_arrow(x, y, 70, 18, -0.85 * np.pi, 0.55 * np.pi))
    # merdane (oklava): egik silindir + kulplar
    def merdane(x, y):
        ru, rv = rot(x, y, np.pi / 5)
        body = sd_box(ru, rv, 70, 30, 26)
        h1 = sd_box(ru - 96, rv, 26, 12, 10); h2 = sd_box(ru + 96, rv, 26, 12, 10)
        return np.minimum(body, np.minimum(h1, h2))
    icon("ikon_merdane", merdane, base="E8B27A", light="FFE2B8", dark="7A4A1E")
    # kepce
    def kepce(x, y):
        bowl = np.maximum(sd_circle(x, y, -20, -30, 62), y + 30 - 4)
        bowl = smin(bowl, sd_box(x + 20, y + 30, 62, 8, 8), 6)
        handle = sd_seg(x, y, 30, -20, 90, 100) - 13
        return np.minimum(bowl, handle)
    icon("ikon_kepce", kepce, base="D9DEE8", light="FFFFFF", dark="5E6678")
    # karistir: iki capraz ok
    def kar(x, y):
        a = sd_seg(x, y, -80, -50, 50, 50) - 13
        b = sd_seg(x, y, -80, 50, 50, -50) - 13
        t1 = np.maximum(np.abs(rot(x - 62, y - 60, -np.pi / 4 + np.pi / 2)[0]) * 0.9 + rot(x - 62, y - 60, -np.pi / 4 + np.pi / 2)[1] * -1 - 30, 0)
        def head(cx, cy, ang):
            lx, ly = rot(x - cx, y - cy, -ang)
            return np.maximum(np.abs(ly) * 0.95 + lx - 6, -lx - 34)
        return np.minimum(np.minimum(a, b), np.minimum(head(78, 72, np.arctan2(100, 130)), head(78, -72, np.arctan2(-100, 130))))
    icon("ikon_karistir", kar)
    # carsi: tente + govde
    def carsi(x, y):
        body = sd_box(x, y + 30, 80, 56, 12)
        awn = sd_box(x, y - 54, 100, 32, 14)
        return np.minimum(body, awn)
    W2 = 256; d = carsi(ax, ay)
    img = icon_shade(d, hexc("FFF0D8"), WHITE, hexc("B08860"), 1.0, uu, vv)
    stripes = (np.mod(ax + 200, 40) < 20) & (sd_box(ax, ay - 54, 100, 32, 14) < -5)
    img[..., :3] = mix(img[..., :3], hexc("E8508A"), stripes.astype(np.float32) * 0.85)
    door = sd_box(ax, ay + 50, 24, 36, 8)
    img[..., :3] = mix(img[..., :3], hexc("8A4A1E"), cover(door, 1.0) * 0.9)
    save(img, "Icons/ikon_carsi", (128, 128))
    # kilit
    m = np.zeros((256, 256), np.float32)
    cv2.ellipse(m, (128, 104), (46, 46), 0, 180, 360, 1.0, 26, cv2.LINE_AA)
    cv2.line(m, (82, 104), (82, 130), 1.0, 26); cv2.line(m, (174, 104), (174, 130), 1.0, 26)
    cv2.rectangle(m, (58, 122), (198, 222), 1.0, -1)
    lock_d = mask_sdf(m) - 4
    icon("ikon_kilit", lambda x, y: lock_d, base="F5C13D", light="FFF0B0", dark="8A5A08")
    # oyna (ucgen)
    icon("ikon_oyna", lambda x, y: np.maximum(np.abs(y) * 1.3 + x - 70, -x - 60) - 6)

# ---------- arka planlar ----------
def star_pattern(ax, ay, cell):
    """Iznik esintili 8 koseli yildiz ag deseni (cizgi maskesi)."""
    fx = np.mod(ax, cell) - cell / 2; fy = np.mod(ay, cell) - cell / 2
    r = cell * 0.32
    s1 = sd_box(fx, fy, r, r, 0)
    s2 = sd_box(*rot(fx, fy, np.pi / 4), r, r, 0)
    star = np.maximum(s1, s2)
    star8 = np.minimum(s1, s2)
    lines = np.minimum(np.abs(star8), np.abs(star))
    cx = np.minimum(np.abs(fx), np.abs(fy))
    return lines, cx, star8

def background(name, top, bottom, pattern_alpha, glow_y, glow_a, bokeh=24, W=1080, H=2340):
    ys = np.linspace(0, 1, H, dtype=np.float32)[:, None]
    xs = np.linspace(0, 1, W, dtype=np.float32)[None, :]
    col = mix(np.broadcast_to(hexc(top), (H, W, 3)), np.broadcast_to(hexc(bottom), (H, W, 3)), np.broadcast_to(smooth(0, 1, ys), (H, W)))
    ax = (xs - 0.5) * W; ay = (ys - glow_y) * H
    g = np.exp(-(ax ** 2 + (ay * 0.8) ** 2) / (2 * (W * 0.45) ** 2))
    col = col + hexc("FF9AC8")[None, None, :] * (g * glow_a)[..., None]
    X = np.broadcast_to(xs * W, (H, W)); Y = np.broadcast_to(ys * H, (H, W))
    lines, cx, star8 = star_pattern(X, Y, 180)
    pl = smooth(3.0, 0.5, lines)
    col = mix(col, hexc("FFD27A"), pl * pattern_alpha)
    inner = smooth(2, -6, star8) * pattern_alpha * 0.35
    col = mix(col, hexc("E8508A"), inner)
    # bokeh
    rng = np.random.default_rng(4)
    bk = np.zeros((H, W), np.float32)
    for i in range(bokeh):
        x, y = rng.uniform(0, W), rng.uniform(0, H); r = rng.uniform(20, 90)
        cv2.circle(bk, (int(x), int(y)), int(r), float(rng.uniform(0.25, 0.6)), -1, cv2.LINE_AA)
    bk = cv2.GaussianBlur(bk, (0, 0), 6)
    col = col + hexc("FFD9A0")[None, None, :] * (bk * 0.18)[..., None]
    # vinyet
    vx = (xs - 0.5) * 2; vy = (ys - 0.5) * 2
    vig = smooth(0.6, 1.5, np.sqrt(vx ** 2 * 0.9 + vy ** 2 * 0.6))
    col = col * (1 - 0.45 * vig)[..., None]
    img = np.dstack([clamp01(col), np.ones((H, W), np.float32)])
    full = os.path.join(OUT, "Backgrounds/" + name + ".png")
    os.makedirs(os.path.dirname(full), exist_ok=True)
    Image.fromarray((clamp01(col) * 255).astype(np.uint8), "RGB").save(full.replace(".png", ".jpg"), quality=90)
    return full

# ---------- logo ----------
def logo(text, name, size=200):
    font = ImageFont.truetype(FONT, size)
    tmp = Image.new("L", (10, 10)); dr = ImageDraw.Draw(tmp)
    bb = dr.textbbox((0, 0), text, font=font)
    tw, th = bb[2] - bb[0], bb[3] - bb[1]
    pad = 60
    W, H = tw + pad * 2, th + pad * 2
    m = Image.new("L", (W, H), 0)
    ImageDraw.Draw(m).text((pad - bb[0], pad - bb[1]), text, font=font, fill=255)
    mask = np.asarray(m).astype(np.float32) / 255
    # dis kontur
    def dil(a, r):
        k = cv2.getStructuringElement(cv2.MORPH_ELLIPSE, (r * 2 + 1, r * 2 + 1))
        return cv2.dilate(a, k)
    o2 = cv2.GaussianBlur(dil(mask, 22), (5, 5), 0)
    o1 = cv2.GaussianBlur(dil(mask, 13), (3, 3), 0)
    ys = np.linspace(0, 1, H, dtype=np.float32)[:, None] * np.ones((1, W), np.float32)
    t = clamp01((ys * H - pad) / th)
    fill = mix(np.broadcast_to(hexc("FFF3A0"), (H, W, 3)), np.broadcast_to(hexc("F5A623"), (H, W, 3)), smooth(0.15, 0.7, t))
    fill = mix(fill, np.broadcast_to(hexc("D2700E"), (H, W, 3)), smooth(0.7, 1.0, t))
    # ust parlama
    er = cv2.erode(mask, cv2.getStructuringElement(cv2.MORPH_ELLIPSE, (9, 9)))
    shift = np.roll(er, 6, axis=0)
    hl = clamp01(er - shift) * (t < 0.55)
    fill = mix(fill, np.ones(3, np.float32), cv2.GaussianBlur(hl, (5, 5), 0) * 0.8)
    img = np.dstack([fill, mask])
    img = over(img, np.dstack([np.broadcast_to(hexc("8A2A10"), (H, W, 3)), o1]))
    img = over(img, np.dstack([np.broadcast_to(hexc("FFF2D0"), (H, W, 3)), o2]))
    img = over(img, drop_shadow(img[..., 3], 0, 14, 18, 0.55, (0.15, 0.02, 0.08)))
    return save(img, "UI/" + name)

if __name__ == "__main__":
    button("btn_yesil", hexc("4CC870"), hexc("B8FFB0"), hexc("1E7A3A"))
    button("btn_pembe", hexc("EC4F8C"), hexc("FFB0D0"), hexc("8A1446"))
    button("btn_altin", hexc("F7B731"), hexc("FFF0A0"), hexc("A86008"))
    button("btn_bakir", hexc("D27A3C"), hexc("FFC79A"), hexc("6A2A08"))
    button("btn_koyu", hexc("6A3554"), hexc("B07898"), hexc("2A0E20"))
    button("btn_gri", hexc("A9A09A"), hexc("E8E2DC"), hexc("5A524C"))
    button("btn_mavi", hexc("2EB7D9"), hexc("B0F0FF"), hexc("0A5A7A"))
    panel_krem(); panel_koyu(); panel_ic(); pill(); serit(); rozet()
    bar_fill("bar_altin", hexc("F7B731"), hexc("FFF3B0"), hexc("A86008"))
    bar_fill("bar_pembe", hexc("EC4F8C"), hexc("FFB8D4"), hexc("8A1446"))
    make_icons()
    background("arka_ana", "8A2A62", "2A0A22", 0.10, 0.18, 0.35)
    background("arka_oyun", "5A1E44", "1E0818", 0.07, 0.3, 0.12, bokeh=14)
    logo("Lokum Ustası", "logo_tr"); logo("Delight Master", "logo_en")
    print("ok")
