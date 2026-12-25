# -*- coding: utf-8 -*-
"""Lokum Ustasi 2.0 magaza kareleri: oyunun kendi 3B sahnesi tam ekran; baslik ust uste duran iki lokum dilimi (lokum_blok.py), ustunde 3B usta (usta/*.png, usta_uret.py).
Ham kareler cekimde 'kenar' ile ustte bos yer birakilarak alinir. python3 lk_magaza20.py <ham klasoru> <cikti> [diller]"""
import sys, os
import numpy as np
from PIL import Image, ImageDraw, ImageFont, ImageFilter
K = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, K); import lokum_blok as L
F = K + '/../../LokumUstasi/Assets/LokumUstasi/Resources/Fonts/SansitaSwashed-ExtraBold.ttf'
BOY = {"ios69": (1290, 2796), "play": (1080, 1920), "tab": (1440, 2560)}
ALAN = {"ios69": (.012, .156), "play": (.010, .146), "tab": (.010, .146)}      # basligin ust ve alt siniri (yukseklik orani)
# sahne: ad, ust dilim, alt dilim, usta pozu (None: yok), ustanin yani (1 sag, -1 sol), tohum
SAHNE = [("oyun", "fistik", "gul", "azim", 1, 3), ("patlama", "limon", "nar", "zipla", -1, 7), ("ev", "nane", "gul", None, 1, 11), ("dukkan", "gul", "nane", "yildiz", 1, 15), ("harita", "limon", "fistik", "sunum", -1, 19), ("gunluk", "gul", "mor", "sevin", 1, 23), ("hediye", "nane", "nar", "in", -1, 27), ("zor", "fistik", "limon", "dur", 1, 31)]
YAZI = {
 'tr': dict(oyun=('Tatlıları eşleştir,', 'tepsiyi çevir!'), patlama=('Birleştir,', 'tepsi şenlensin!'), ev=('Lokum atölyesine', 'hoş geldin usta!'), dukkan=('Eski lokumcuyu', 'yeniden kur!'), harita=('Çarşıdan sahile', 'yüzlerce bölüm'), gunluk=('Her gün yepyeni', 'Günün Tepsisi'), hediye=('Her gün uğra,', 'hediyeni al!'), zor=('Kolay sanma,', 'çetin ceviz!')),
 'en': dict(oyun=('Match the sweets,', 'spin the tray!'), patlama=('Combine them,', 'light up the tray!'), ev=('Welcome to', 'the delight kitchen!'), dukkan=('Bring back', 'the old sweet shop!'), harita=('Bazaar to seaside:', 'hundreds of levels'), gunluk=('Brand new daily:', 'Tray of the Day'), hediye=('Drop by daily,', 'grab your gift!'), zor=('Looks easy?', 'Think again!')),
 'de': dict(oyun=('Süßes kombinieren,', 'Tablett drehen!'), patlama=('Clever verbinden,', 'groß abräumen!'), ev=('Willkommen in der', 'Lokum-Werkstatt!'), dukkan=('Bring den alten', 'Laden zum Glänzen!'), harita=('Vom Basar ans Meer:', 'Hunderte Level'), gunluk=('Täglich neu:', 'Tablett des Tages'), hediye=('Schau täglich rein,', 'hol dein Geschenk!'), zor=('Sieht leicht aus?', 'Von wegen!')),
 'es': dict(oyun=('Combina dulces', '¡y gira la bandeja!'), patlama=('Une los especiales', '¡y a celebrar!'), ev=('Te damos la bienvenida', 'al taller de dulces'), dukkan=('Dale nueva vida', '¡a la vieja tienda!'), harita=('Del bazar a la costa:', 'cientos de niveles'), gunluk=('Cada día una nueva:', 'Bandeja del día'), hediye=('Pásate cada día', '¡por tu regalo!'), zor=('¿Parece fácil?', '¡Ya verás!')),
 'fr': dict(oyun=('Associe les douceurs,', 'tourne le plateau !'), patlama=('Combine-les,', 'fais tout valser !'), ev=('Bienvenue à', "l'atelier des loukoums"), dukkan=('Redonne vie à', 'la vieille boutique !'), harita=('Du bazar à la mer :', 'des centaines de niveaux'), gunluk=('Chaque jour un nouveau', 'Plateau du jour'), hediye=('Passe chaque jour,', 'prends ton cadeau !'), zor=('Ça a l’air facile ?', 'Attends de voir !')),
 'it': dict(oyun=('Abbina i dolci,', 'gira il vassoio!'), patlama=('Uniscili bene', 'e fai festa!'), ev=('Ecco a te', 'il laboratorio dei dolci'), dukkan=('Rimetti a nuovo', 'la vecchia bottega!'), harita=('Dal bazar al mare:', 'centinaia di livelli'), gunluk=('Ogni giorno nuovo:', 'Vassoio del giorno'), hediye=('Passa ogni giorno,', 'prendi il regalo!'), zor=('Sembra facile?', 'Aspetta e vedrai!')),
 'pt': dict(oyun=('Combine os doces,', 'gire a bandeja!'), patlama=('Junte os especiais', 'e faça a festa!'), ev=('Boas-vindas à', 'oficina de doces!'), dukkan=('Dê vida nova', 'à velha loja!'), harita=('Do bazar ao mar:', 'centenas de fases'), gunluk=('Todo dia uma nova:', 'Bandeja do dia'), hediye=('Passe todo dia,', 'pegue seu presente!'), zor=('Parece fácil?', 'Espere só!')),
}
KOYU = dict(gul=(122, 14, 52), fistik=(38, 78, 14), limon=(130, 66, 0), nane=(2, 78, 88), nar=(104, 8, 18), mor=(66, 24, 112))
def yazi(s, p, renk):
    q = 2; f = ImageFont.truetype(F, p * q); c = max(3, round(p * .080)) * q; g = max(2, round(p * .050)) * q; l, t, r, b = f.getbbox(s, stroke_width=c); a, d = f.getmetrics(); w, h = r - l + 40, a + d + 2 * c + 40
    def m(k): i = Image.new('L', (w, h), 0); ImageDraw.Draw(i).text((20 - l, 20 + c), s, font=f, fill=255, stroke_width=k, stroke_fill=255); return i
    ma, mb = m(0), m(c); bb = ma.getbbox(); G = Image.new('RGB', (1, h))
    for y in range(h): k = min(1, max(0, (y - bb[1]) / max(1, bb[3] - bb[1]))); G.putpixel((0, y), tuple(round(u + (v - u) * k) for u, v in zip((255, 255, 255), (255, 238, 214))))
    al = np.maximum(np.array(mb), np.roll(np.array(mb), g, 0)); im = Image.new('RGBA', (w, h), KOYU[renk] + (0,)); im.putalpha(Image.fromarray(al)); d_ = G.resize((w, h)).convert('RGBA'); d_.putalpha(ma); im.alpha_composite(d_); im = im.resize((w // q, h // q), Image.LANCZOS); x0, y0, x1, y1 = [v / q for v in bb]
    return im, (x0, y0, x1, y1), (20 + c + a) / q      # resim, yazinin govdesi, taban cizgisi
def olc(s, p): return ImageFont.truetype(F, p).getlength(s)
def sig(s, p, w):
    while olc(s, p) > w and p > 16: p -= 1
    return p
def baslik(z, boy, n, dil):
    W, H = z.size; ad, ra, rb, poz, yan, toh = SAHNE[n]; a, b = YAZI[dil][ad]; u, l = ALAN[boy]; y0, y1 = int(H * u), int(H * l); alan = y1 - y0; B = min(1, W / 1290 * 1.0)
    oy = W * (.215 if boy == 'ios69' else .185) if poz else 0                                   # ustanin eni
    p2 = sig(b, int(min(W * .100, alan * .300)), W * .80); hb = int(max(p2 * 1.52, alan * .36)); p1 = sig(a, int(min(p2 * .86, alan * .235)), W * .84 - oy - W * .06); ha = int(max(p1 * 1.50, alan * .28))
    wb = int(max(olc(b, p2) + p2 * 1.15, W * .66)); wa = int(olc(a, p1) + p1 * 1.15); top = wa + (oy * .92 if poz else 0); wb = max(wb, int(top + W * .01)); bin_ = int(ha * .10)
    yb = y1 - hb; ya = yb - ha + bin_; xb = (W - wb) // 2; sol = xb + (wb - top) / 2; xa = int(sol if yan > 0 or not poz else sol + oy * .92)
    if poz:
        k = Image.open(f'{K}/usta/{poz}.png').convert('RGBA'); en = {'yildiz': .74, 'dur': .92, 'sunum': 1.06, 'in': 1.10}.get(poz, 1) * oy; q = min(en / k.width, (yb + hb * .16 - y0) / k.height); k = k.resize((round(k.width * q), round(k.height * q)), Image.LANCZOS); xk = int((xa + wa + (xb + wb - xa - wa) / 2 if yan > 0 else xb + (xa - xb) / 2) - k.width / 2); xk = max(int(W * .012), min(W - k.width - int(W * .012), xk)); yk = int(yb + hb * .15 - k.height)
    s, p = L.blok(wb, hb, rb, toh); s = Image.fromarray(s); sa, pa = L.blok(wa, ha, ra, toh + 1); sa = Image.fromarray(sa)
    def koy(im, x, y): z.alpha_composite(im.crop((max(0, -x), max(0, -y), min(im.width, W - x), im.height)), (max(0, x), max(0, y)))
    koy(s, xb - p, yb - p); koy(sa, xa - pa, ya - pa)
    if poz:
        g = Image.new('L', (k.width + 80, k.height + 80), 0); g.paste(k.getchannel('A').point(lambda v: v * 130 // 255), (40, 52)); g = g.filter(ImageFilter.GaussianBlur(max(6, W // 110))); gz = Image.new('RGBA', g.size, (80, 14, 30, 255)); gz.putalpha(g); koy(gz, xk - 40, yk - 40); koy(k, xk, yk)
    for t, pt, rk, x, y, w, h in ((a, p1, ra, xa, ya, wa, ha), (b, p2, rb, xb, yb, wb, hb)):
        im, (bx0, by0, bx1, by1), tb = yazi(t, pt, rk); koy(im, int(round(x + w / 2 - (bx0 + bx1) / 2)), int(round(y + h * .585 + pt * .30 - tb)))      # taban cizgisi sabit: g, y, p kuyrugu yazinin yerini oynatmasin
    return z
def kare(a):
    ham, cik, boy, dil, n = a; f = f'{ham}/{boy}_{dil}_{SAHNE[n][0]}.jpg'; e = f'{ham}/{boy}ev_{dil}_{SAHNE[n][0]}.jpg'; W, H = BOY[boy]
    if os.path.exists(e): f = e      # ana sayfa ve hediye takvimi kisa pencerede cekilir (tabela ve kurdele basligin altinda kalmasin): kare alta oturur, ustteki bosluk duvarla dolar
    if not os.path.exists(f): return 'YOK ' + f
    im = Image.open(f).convert('RGBA')
    if f == e:
        if im.width != W: im = im.resize((W, round(im.height * W / im.width)), Image.LANCZOS)
        ust = H - im.height; assert 0 < ust < H * ALAN[boy][1], (f, im.size); z = Image.new('RGBA', (W, H)); z.paste(im.crop((0, 0, W, 4)).resize((W, ust + 2), Image.BILINEAR), (0, 0)); z.paste(im, (0, ust)); im = z
    elif im.size != (W, H): im = im.resize((W, H), Image.LANCZOS)
    baslik(im, boy, n, dil).convert('RGB').save(f'{cik}/{boy}_{dil}_{n + 1}.jpg', quality=92, subsampling=0); return None
if __name__ == '__main__':
    if sys.argv[1] == 'dene':       # hizli deneme: tur goruntuleri altta, baslik ustte
        dil = sys.argv[2]; o = Image.new('RGB', (4 * 640, 2 * 700), 'white')
        for n in range(8):
            ad = SAHNE[n][0]; ad = {'patlama': 'oyun', 'zor': 'oyun'}.get(ad, ad); f = f'/home/claude/m3/lk_tur/tel/tel_tr_{ad}.jpg'; im = Image.open(f).convert('RGBA'); im = im.resize((1290, round(im.height * 1290 / im.width)), Image.LANCZOS); z = Image.new('RGBA', (1290, 2796), (252, 226, 214, 255)); z.paste(im, (0, 426)); baslik(z, 'ios69', n, dil); o.paste(z.convert('RGB').crop((0, 0, 1290, 1400)).resize((632, 686), Image.LANCZOS), ((n % 4) * 640, n // 4 * 700))
        o.save('/tmp/lkd1.jpg', quality=88); sys.exit()
    ham, cik = sys.argv[1:3]; diller = sys.argv[3].split(',') if len(sys.argv) > 3 else list(YAZI); os.makedirs(cik, exist_ok=True)
    from concurrent.futures import ProcessPoolExecutor
    with ProcessPoolExecutor(2) as h: S = [x for x in h.map(kare, [(ham, cik, b, d, n) for b in BOY for d in diller for n in range(len(SAHNE))]) if x]
    print('tamam', len(os.listdir(cik)), 'eksik', len(S), S[:4])
