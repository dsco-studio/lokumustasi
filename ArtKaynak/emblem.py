import sys; sys.path.insert(0, '/home/claude/art')
from lu_render import *
W = 1024; uu, vv = grid(W); ax = uu * W / 2; ay = vv * W / 2
rr = np.sqrt(ax*ax + ay*ay); ang = np.arctan2(ax, ay)
# isin hüzmesi
rays = clamp01((np.cos(ang * 12) - 0.55) / 0.45) ** 1.2
fade = clamp01(1 - rr / 500) ** 1.6
rayc = np.dstack([np.broadcast_to(hexc("FFC94A"), ax.shape + (3,)), rays * fade * 0.9 * smooth(120, 200, rr)])
halo = np.dstack([np.broadcast_to(hexc("FFF2B0"), ax.shape + (3,)), clamp01(1 - rr / 380) ** 2 * 0.75])
img = over(rayc, halo)
# büyük yıldız
pts = []
for i in range(10):
    a = i * np.pi / 5; r = 330 if i % 2 == 0 else 150
    pts.append((512 + r * np.sin(a), 540 - r * np.cos(a)))
m = np.zeros((W, W), np.float32)
cv2.fillPoly(m, [np.array(pts, np.int32)], 1.0, cv2.LINE_AA)
sd = mask_sdf(m) - 22
sx, sy = ax, ay - 28
sa = np.arctan2(sx, -sy)  # 0 = yukari
seg = np.floor((sa + np.pi) / (np.pi / 5)).astype(np.int32)
mid = (seg + 0.5) * (np.pi / 5) - np.pi
# her yarim kolun yüzey yönü: kol ekseninden saga/sola bakar
arm = np.round(mid / (2*np.pi/5)) * (2*np.pi/5)
side = np.sign(mid - arm)
nd = arm + side * np.pi / 2 * 0.6
lig = np.cos(nd - (-0.7))  # isik sol-üstten
base = mix(hexc("F29A12"), hexc("FFE36A"), clamp01(0.5 + 0.5 * lig)[..., None])
base = mix(base, hexc("FFF8D0"), (clamp01(lig) ** 3 * 0.45)[..., None])
rim = smooth(26, 0, -sd)
base = mix(base, hexc("FFD040"), (rim * 0.5)[..., None])
ol = np.abs(sd) - 7
starimg = np.dstack([clamp01(base), cover(sd, 1.0)])
starimg = over(np.dstack([np.broadcast_to(hexc("B0560A"), ax.shape + (3,)), cover(np.maximum(sd - 0, -sd - 14), 1.0)]), starimg)
starimg = over(starimg, drop_shadow(starimg[..., 3], 0, 18, 24, 0.35))
img = over(starimg, img)
img = over(img, np.zeros_like(img))
# parıltılar
for (cx, cy, s) in [(180, 250, 60), (840, 230, 48), (860, 760, 40), (160, 790, 52), (512, 110, 34)]:
    d = np.minimum(sd_box(ax - (cx-512), ay - (cy-512), s, s*0.12, s*0.1), sd_box(ax - (cx-512), ay - (cy-512), s*0.12, s, s*0.1))
    sp = np.dstack([np.broadcast_to(hexc("FFFBE6"), ax.shape + (3,)), cover(d, 2.0)])
    sp = over(sp, np.dstack([np.broadcast_to(hexc("E3A21C"), ax.shape + (3,)), cover(d - 6, 2.0)]))
    g = np.dstack([np.broadcast_to(hexc("FFF1A0"), ax.shape + (3,)), clamp01(1 - np.sqrt((ax-(cx-512))**2 + (ay-(cy-512))**2) / (s*0.9)) ** 2 * 0.8])
    img = over(sp, over(g, img))
save(img, "UI/kazandi", (512, 512))
