# -*- coding: utf-8 -*-
"""2.0 magaza gorsellerinin bu oyuna ozgu basligi: pudra sekerli, icinde fistik gorunen lokum dilimi. Isik kabartmadan hesaplanir; resim ya da kredi kullanilmaz."""
import math, random
import numpy as np, cv2
RENK = dict(  # (ust, orta, alt, kenardan gecen isik, icindeki parcalar)
 gul=((255, 150, 182), (240, 84, 132), (206, 40, 96), (255, 132, 166), (128, 176, 72)),
 fistik=((186, 224, 112), (122, 186, 62), (74, 140, 40), (196, 236, 92), (84, 120, 40)),
 limon=((255, 226, 110), (250, 190, 44), (222, 140, 16), (255, 222, 92), (232, 150, 60)),
 nane=((132, 232, 222), (44, 190, 184), (14, 140, 146), (112, 236, 222), (240, 250, 250)),
 nar=((244, 110, 96), (214, 50, 48), (160, 20, 34), (255, 104, 78), (250, 214, 170)),
 mor=((206, 160, 240), (160, 100, 212), (112, 58, 170), (206, 152, 255), (250, 230, 200)))
def _gurultu(h, w, olcek, r):
    a = r.random((max(2, int(h / olcek) + 2), max(2, int(w / olcek) + 2)), np.float32); return cv2.resize(a, (w, h), interpolation=cv2.INTER_CUBIC)
def blok(w, h, renk='gul', tohum=1, pay=None):
    """w x h govdeli dilim; cevresinde 'pay' kadar bosluk (golge ve tasan seker icin). Donen: RGBA uint8, pay"""
    r = np.random.default_rng(tohum); rr = random.Random(tohum); pay = pay or int(h * .30); W, H = w + 2 * pay, h + 2 * pay; y, x = np.mgrid[0:H, 0:W].astype(np.float32); cx, cy = W / 2, H / 2
    dal = lambda t, f, p: math.sin(t * f + p); f1, f2 = rr.uniform(0, 6), rr.uniform(0, 6); egri = (np.sin(x / w * 7 + f1) * .010 + np.sin(x / w * 17 + f2) * .005 + np.sin(y / h * 5 + f2) * .006) * h      # elle kesilmis gibi hafif dalga
    k = h * .27; qx = np.abs(x - cx) - (w / 2 - k); qy = np.abs(y - cy) - (h / 2 - k); d = np.hypot(np.maximum(qx, 0), np.maximum(qy, 0)) + np.minimum(np.maximum(qx, qy), 0) - k + egri; ic = np.maximum(-d, 0); alfa = np.clip(.5 - d, 0, 1)
    R = h * .26; t = np.clip(ic / R, 0, 1); z = np.sqrt(np.clip(1 - (1 - t) ** 2, 0, 1)) * R * .74; z += (_gurultu(H, W, h * .30, r) - .5) * h * .030 * t; z = cv2.GaussianBlur(z, (0, 0), h * .016)
    gx = cv2.Sobel(z, cv2.CV_32F, 1, 0, ksize=3) / 8; gy = cv2.Sobel(z, cv2.CV_32F, 0, 1, ksize=3) / 8; n = np.dstack([-gx, -gy, np.full_like(z, .60)]); n /= np.linalg.norm(n, axis=2, keepdims=True)
    ust, orta, alt, gec, par = (np.array(c, np.float32) for c in RENK[renk]); v = np.clip((y - (cy - h / 2)) / h, 0, 1)[..., None]; ren = np.where(v < .45, ust + (orta - ust) * (v / .45), orta + (alt - orta) * ((v - .45) / .55))
    # icindeki fistik kiriklari: bulanik, derinde
    m = np.zeros((H, W), np.float32)
    for _ in range(int(w / h * 9)):
        px, py = rr.uniform(pay + h * .2, W - pay - h * .2), rr.uniform(pay + h * .22, H - pay - h * .16); a = rr.uniform(.030, .075) * h; g = rr.uniform(0, 180); P = cv2.ellipse2Poly((int(px), int(py)), (max(2, int(a * 1.5)), max(2, int(a))), int(g), 0, 360, 45); P = P + np.array([[rr.randint(-int(a * .4) - 1, int(a * .4) + 1), rr.randint(-int(a * .4) - 1, int(a * .4) + 1)] for _ in P]); cv2.fillPoly(m, [P.astype(np.int32)], rr.uniform(.35, .75), cv2.LINE_AA)
    m = cv2.GaussianBlur(m, (0, 0), h * .011)[..., None]; ren = ren * (1 - m * .72) + par * m * .72
    isik = np.array([-.35, -.70, .62], np.float32); isik /= np.linalg.norm(isik); yay = np.clip((n * isik).sum(2), 0, 1)[..., None]; ren = ren * (.70 + .42 * yay)
    der = np.clip(ic / (h * .20), 0, 1)[..., None]; altk = np.clip(n[..., 1] * 1.25 + .05, 0, 1)[..., None]; ren += (gec - ren) * altk * .66 * np.clip(ic / (h * .02), 0, 1)[..., None]            # alttan ve kenardan gecen isik (saydam jole)
    ren = ren * (.90 + .10 * der)
    hv = isik + np.array([0, 0, 1], np.float32); hv /= np.linalg.norm(hv); sp = np.clip((n * hv).sum(2), 0, 1); par_ = np.clip((sp - .965) / .03, 0, 1) ** 1.6 * .62 + sp ** 22 * .10; ren += np.array((255, 250, 246), np.float32) * cv2.GaussianBlur(par_, (0, 0), h * .008)[..., None] * .62
    # pudra sekeri: ustte ve omuzlarda kalin, govdede seyrek taneler
    ustu = np.clip(-n[..., 1] * 1.5 - .10, 0, 1); ustm = np.clip(1 - (y - (cy - h / 2)) / (h * .24), 0, 1); yig = np.maximum(ustu, ustm ** 1.6) * (.55 + .9 * _gurultu(H, W, h * .16, r)); tane = _gurultu(H, W, max(1.6, h * .012), r); s = np.clip((yig * 1.15 + (tane - .5) * .95 - .34) / .22, 0, 1); seyrek = np.clip((_gurultu(H, W, max(1.8, h * .011), r) - .90) / .06, 0, 1) * .75; s = np.maximum(s, seyrek * np.clip(ic / (h * .03), 0, 1))
    s = cv2.GaussianBlur(s, (0, 0), max(.5, h * .0035)); gz = cv2.Sobel(s, cv2.CV_32F, 0, 1, ksize=3) * .10; sek = np.array((255, 250, 246), np.float32) - np.clip(gz, 0, 1)[..., None] * np.array((40, 52, 44), np.float32); ren = ren * (1 - s[..., None] * .94) + sek * s[..., None] * .94
    im = np.dstack([np.clip(ren, 0, 255), alfa * 255]).astype(np.uint8)
    # golge
    g = cv2.GaussianBlur(np.roll(alfa, int(h * .085), 0), (0, 0), h * .07) * .50; g2 = cv2.GaussianBlur(np.roll(alfa, int(h * .025), 0), (0, 0), h * .018) * .42; ga = np.maximum(g, g2); a = alfa + ga * (1 - alfa); c = (im[..., :3] * alfa[..., None] + np.array((92, 26, 40), np.float32) * (ga * (1 - alfa))[..., None]) / np.maximum(a, 1e-4)[..., None]
    return np.dstack([np.clip(c, 0, 255), a * 255]).astype(np.uint8), pay
if __name__ == '__main__':
    import time; from PIL import Image; t = time.time(); z = Image.new('RGBA', (1290, 1250), (250, 214, 200, 255)); Y = 40
    for i, k in enumerate(RENK): b, p = blok(1040 if i % 2 else 760, 168 if i % 2 else 130, k, i + 3); q = Image.fromarray(b); z.alpha_composite(q, ((1290 - q.width) // 2, Y - p)); Y += 200
    z.convert('RGB').save('/tmp/blok.jpg', quality=92); print(round(time.time() - t, 1), 'sn')
