from kit import *
S = 2
# ----- arka plan: dükkân içi -----
W, H = 980 * S, 440 * S
c = C(W, H)
yy, xx = np.mgrid[0:H, 0:W].astype(np.float32)
wall = mix(np.broadcast_to(hexc("F4DDB8"), (H, W, 3)), np.broadcast_to(hexc("D9B48A"), (H, W, 3)), (yy / H)[..., None])
# sıva dokusu
n = fbm(W, H, 12, 3)
wall = wall * (0.94 + 0.08 * n)[..., None]
img = np.dstack([wall, np.ones((H, W), np.float32)])
# çini bandı (üst)
band_y0, band_y1 = 40 * S, 96 * S
cell = 56 * S
lines, cx, star8 = __import__('ui').star_pattern(xx, yy - band_y0, cell) if False else (None, None, None)
tile = c.rect(0, band_y0, W, band_y1)
tcol = np.broadcast_to(hexc("2A7BB8"), (H, W, 3)).copy()
# basit çini motifi: dama + yıldız
gx = (xx % cell) - cell / 2; gy = ((yy - band_y0) % cell) - cell / 2
st = sd_star(gx / (cell / 2), gy / (cell / 2), 0.62, 0.32, 8) if 'sd_star' in dir() else np.sqrt(gx**2+gy**2) - cell*0.3
motif = clamp01(0.5 - st * cell / 2)
tcol = mix(tcol, hexc("F6F2E8"), motif * 0.95)
tcol = mix(tcol, hexc("D84A6A"), clamp01(0.5 - (np.sqrt(gx**2 + gy**2) - cell * 0.09)) )
grout = clamp01(1 - np.minimum(np.abs(gx) - cell / 2 + 2 * S, 0) * -1) * 0
img = over(np.dstack([tcol, tile]), img)
img = over(c.flat(c.rect(0, band_y0 - 6 * S, W, band_y0) + c.rect(0, band_y1, W, band_y1 + 6 * S), "B86A34"), img)
# kemerli pencere (orta-sol arka)
win = clamp01(c.rect(250 * S, 150 * S, 400 * S, 300 * S) + c.ell(325 * S, 150 * S, 75 * S, 60 * S))
sky = np.dstack([mix(np.broadcast_to(hexc("FFD9A8"), (H, W, 3)), np.broadcast_to(hexc("8FD0F0"), (H, W, 3)), clamp01((300 * S - yy) / (180 * S))[..., None]), win])
img = over(sky, img)
fr = clamp01(c.rect(242 * S, 150 * S, 408 * S, 304 * S) + c.ell(325 * S, 150 * S, 83 * S, 68 * S)) - win
img = over(c.part(clamp01(fr + c.rect(321 * S, 80 * S, 329 * S, 300 * S) * win), *WOOD, bw=6 * S, ol=3 * S), img)
# ikinci pencere sağ
win2 = clamp01(c.rect(580 * S, 150 * S, 730 * S, 300 * S) + c.ell(655 * S, 150 * S, 75 * S, 60 * S))
img = over(np.dstack([mix(np.broadcast_to(hexc("FFD9A8"), (H, W, 3)), np.broadcast_to(hexc("8FD0F0"), (H, W, 3)), clamp01((300 * S - yy) / (180 * S))[..., None]), win2]), img)
fr2 = clamp01(c.rect(572 * S, 150 * S, 738 * S, 304 * S) + c.ell(655 * S, 150 * S, 83 * S, 68 * S)) - win2
img = over(c.part(clamp01(fr2 + c.rect(651 * S, 80 * S, 659 * S, 300 * S) * win2), *WOOD, bw=6 * S, ol=3 * S), img)
# ahşap zemin
fl = c.rect(0, 330 * S, W, H)
planks = (np.floor(xx / (90 * S) + np.floor((yy - 330 * S) / (36 * S)) * 0.5) % 2)
fcol = mix(np.broadcast_to(hexc("9A5428"), (H, W, 3)), np.broadcast_to(hexc("8A4820"), (H, W, 3)), planks[..., None])
fcol = fcol * (0.9 + 0.12 * fbm(W, H, 40, 7))[..., None]
seam = clamp01(1 - np.abs(((yy - 330 * S) % (36 * S)) - 0.5) / 1.5)
fcol = mix(fcol, hexc("4A1C06"), seam * 0.5)
img = over(np.dstack([fcol, fl]), img)
img = over(c.flat(c.rect(0, 324 * S, W, 334 * S), "6A2A08"), img)
# vinyet + çerçeve maske
vx = (xx / W - 0.5) * 2; vy = (yy / H - 0.5) * 2
vig = smooth(0.5, 1.6, np.sqrt(vx ** 2 * 0.7 + vy ** 2))
img[..., :3] = img[..., :3] * (1 - 0.35 * vig)[..., None]
img[..., 3] = c.rect(0, 0, W, H, 40 * S)
c.img = img
c.save("Dukkan/sahne", (980, 440))

# ----- tozlu katman (onarılmamış) — örümcek ağı ve toz -----
# (Unity'de sahne bitmeden önce hafif kararır; ayrı görsel gerekmiyor)

# ----- eşyalar (bölge 1: Tezgâh) -----
def item(name, w, h, draw):
    c = C(w * S, h * S); draw(c); c.shadow(0.35, 6 * S, 10 * S); c.save("Dukkan/" + name, (w, h))

def tezgah(c):  # 620x150
    W = c.W
    c.add(c.part(c.rect(20 * S, 40 * S, 600 * S, 140 * S, 10 * S), *WOOD, bw=14 * S))
    for x in range(60, 600, 110):
        c.add(c.part(c.rect((x) * S, 58 * S, (x + 90) * S, 128 * S, 8 * S), "8A4820", "C8885A", "3A1406", bw=8 * S, ol=3 * S))
    c.add(c.part(c.rect(4 * S, 20 * S, 616 * S, 50 * S, 8 * S), "EDE4D8", "FFFFFF", "9A8A7A", bw=8 * S))  # mermer üst
item("t1_tezgah", 620, 150, tezgah)

def terazi(c):  # 180x170
    cx = 90 * S
    c.add(c.part(c.rect(60 * S, 145 * S, 120 * S, 162 * S, 6 * S), *GOLD, bw=6 * S))
    c.add(c.part(c.rect(84 * S, 40 * S, 96 * S, 150 * S, 4 * S), *GOLD, bw=5 * S))
    c.add(c.part(c.rect(14 * S, 44 * S, 166 * S, 54 * S, 4 * S), *GOLD, bw=4 * S))
    for x in (30, 150):
        c.add(c.part(c.line(x * S, 52 * S, (x - 20) * S, 104 * S, 3 * S) + c.line(x * S, 52 * S, (x + 20) * S, 104 * S, 3 * S), *GOLD, bw=2 * S, ol=1 * S))
        c.add(c.part(c.ell(x * S, 104 * S, 30 * S, 12 * S, 0, 180), *COPPER, bw=6 * S))
    c.add(c.part(c.rect(10 * S, 84 * S, 38 * S, 104 * S, 6 * S), "EC4F8C", "FFB0D0", "8A1446", bw=6 * S, ol=3 * S))
    c.add(c.part(c.ell(cx, 38 * S, 12 * S, 12 * S), *GOLD, bw=6 * S))
item("t2_terazi", 180, 170, terazi)

def kasa(c):  # 170x160
    c.add(c.part(c.poly([(20 * S, 150 * S), (150 * S, 150 * S), (140 * S, 70 * S), (30 * S, 70 * S)]), *COPPER, bw=12 * S))
    c.add(c.part(c.rect(46 * S, 20 * S, 124 * S, 74 * S, 8 * S), *GOLD, bw=10 * S))
    c.add(c.part(c.rect(58 * S, 30 * S, 112 * S, 54 * S, 4 * S), "2A0E20", "6A3554", "1A0610", bw=3 * S, ol=2 * S, gloss=0.3))
    c.add(c.text("7.50", 85 * S, 42 * S, 18 * S, "7CF0A0"))
    for i in range(3):
        for j in range(2):
            c.add(c.part(c.rect((44 + i * 30) * S, (86 + j * 26) * S, (66 + i * 30) * S, (104 + j * 26) * S, 5 * S), "FFF0D8", "FFFFFF", "B08860", bw=4 * S, ol=2 * S))
item("t3_kasa", 170, 160, kasa)

def tepsiler(c):  # 220x140 raf + lokum tepsileri
    c.add(c.part(c.rect(4 * S, 116 * S, 216 * S, 132 * S, 4 * S), *WOOD, bw=6 * S))
    cols = [("EC4F8C", "FFB0D0", "8A1446"), ("4CC870", "C8FFC0", "1E7A3A"), ("F7B731", "FFF0A0", "A86008")]
    for k, y in enumerate((78, 44, 10)):
        x0 = 20 + k * 8
        c.add(c.part(c.ell(110 * S, (y + 30) * S, (90 - k * 6) * S, 14 * S), *COPPER, bw=6 * S, ol=3 * S))
        for i in range(5 - k):
            x = (110 - (4 - k) * 16 + i * 32) * S
            c.add(c.part(c.rect(x - 13 * S, (y + 10) * S, x + 13 * S, (y + 28) * S, 6 * S), *cols[(i + k) % 3], bw=6 * S, ol=2 * S, gloss=1.0))
item("t4_tepsiler", 220, 140, tepsiler)

def kepceler(c):  # 200x200: duvar çubuğu + asılı 3 kepçe
    c.add(c.part(c.rect(10 * S, 16 * S, 190 * S, 28 * S, 6 * S), *WOOD, bw=5 * S))
    for i, x in enumerate((50, 100, 150)):
        L = 110 + (i % 2) * 20
        c.add(c.part(c.rect((x - 5) * S, 22 * S, (x + 5) * S, L * S, 4 * S), *COPPER, bw=4 * S, ol=3 * S))
        c.add(c.part(c.ell(x * S, (L + 16) * S, 26 * S, 22 * S), *COPPER, bw=10 * S, ol=3 * S, gloss=1.2))
        c.add(c.part(c.ell(x * S, 22 * S, 8 * S, 8 * S), *GOLD, bw=4 * S, ol=2 * S))
item("t5_kepceler", 200, 180, kepceler)

def tabela(c):  # 360x120
    c.add(c.part(c.line(70 * S, 0, 90 * S, 30 * S, 4 * S) + c.line(290 * S, 0, 270 * S, 30 * S, 4 * S), *GOLD, bw=2 * S, ol=1 * S))
    c.add(c.part(c.rect(20 * S, 26 * S, 340 * S, 112 * S, 22 * S), "8A1446", "EC4F8C", "4A0620", bw=14 * S))
    c.add(c.part(clamp01(c.rect(28 * S, 34 * S, 332 * S, 104 * S, 16 * S) - c.rect(36 * S, 42 * S, 324 * S, 96 * S, 12 * S)), *GOLD, bw=4 * S, ol=1 * S))
    t = c.text("LOKUMCU", 180 * S, 66 * S, 52 * S, "FFE7A0")
    c.add(over(t, drop_shadow(t[..., 3], 0, 3 * S, 3 * S, 0.5)))
item("t6_tabela", 360, 120, tabela)
print("ok")
