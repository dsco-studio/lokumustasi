# -*- coding: utf-8 -*-
"""Lokum Ustasi 2.0 Google Play one cikan gorseli (1024x500, 7 dil) ve yatay videonun kapanis zemini: oyunun genis penceredeki 3B atolyesi, tepeden zincirle sarkan tabela, altinda lokum dilimi.
Zemin: one_cikan_zemin.jpg (oyunun kendi goruntusu, 'arayuz 0' ile 3840x2160). python3 lk_onecikan.py <cikti klasoru>"""
import sys, os
import numpy as np
from PIL import Image, ImageFilter
K = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, K); import lk_magaza20 as M, lokum_blok as L
UI = K + '/../../LokumUstasi/Assets/LokumUstasi/Resources/Art/UI/'
def zemin(W, H, x0=360, en=2200, orta=1120, yer=.60):
    im = Image.open(K + '/one_cikan_zemin.jpg').convert('RGB'); b = en * H / W; y0 = orta - yer * b; return im.crop((round(x0), round(y0), round(x0 + en), round(y0 + b))).resize((W, H), Image.LANCZOS).convert('RGBA')
def tabela(dil, en):
    im = Image.open(UI + f'logo_{"tr" if dil == "tr" else "en"}.png').convert('RGBA'); return im.resize((en, round(im.height * en / im.width)), Image.LANCZOS)
def golge(z, im, x, y, r, dy, k, renk=(86, 34, 44)):
    p = r * 3; a = Image.new('L', (im.width + 2 * p, im.height + 2 * p + dy), 0); a.paste(im.getchannel('A'), (p, p + dy)); g = Image.new('RGBA', a.size, renk + (0,)); g.putalpha(a.filter(ImageFilter.GaussianBlur(r)).point(lambda v: int(v * k)))
    for q, X, Y in ((g, x - p, y - p), (im, x, y)): z.alpha_composite(q.crop((max(0, -X), max(0, -Y), min(q.width, z.width - X), min(q.height, z.height - Y))), (max(0, X), max(0, Y)))
def dilim(z, s, p, renk, cx, cy, toh, enaz=0):
    """tek dilim uzerinde tek satir; (cx, cy) dilimin ortasi"""
    h = int(p * 1.62); w = int(max(M.olc(s, p) + p * 1.2, enaz)); b, pay = L.blok(w, h, renk, toh); b = Image.fromarray(b); x, y = round(cx - w / 2), round(cy - h / 2); z.alpha_composite(b, (x - pay, y - pay)); im, (bx0, by0, bx1, by1), tb = M.yazi(s, p, renk); z.alpha_composite(im, (round(cx - (bx0 + bx1) / 2), round(y + h * .585 + p * .30 - tb))); return w, h
if __name__ == '__main__':
    cik = sys.argv[1]; os.makedirs(cik, exist_ok=True); W, H = 1024, 500; q = 2
    for d in M.YAZI:
        z = zemin(W * q, H * q, 430, 2060, 1120, .615); t = tabela(d, 452 * q); golge(z, t, (246 - 226) * q, round((176 - .823 * t.height / q) * q), 9 * q, 8 * q, .5)
        a, b = M.YAZI[d]['oyun']; p2 = M.sig(b, 45 * q, 372 * q); p1 = M.sig(a, min(37 * q, int(p2 * .86)), 340 * q); h2 = p2 * 1.62; h1 = p1 * 1.62; y2 = 424 * q; y1 = y2 - h2 / 2 - h1 / 2 + h1 * .10
        w2 = max(M.olc(b, p2) + p2 * 1.2, 330 * q); dilim(z, b, p2, 'gul', 246 * q, y2, 5, w2); dilim(z, a, p1, 'fistik', 246 * q - (w2 - M.olc(a, p1) - p1 * 1.2) * .22, y1, 8)
        z.convert('RGB').resize((W, H), Image.LANCZOS).save(f'{cik}/play_{d}_one_cikan_1024x500.jpg', quality=94, subsampling=0)
    print('tamam', len(M.YAZI))
