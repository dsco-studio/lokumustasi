# -*- coding: utf-8 -*-
# Magaza gorselleri icin yuksek ayrintili usta pozlari (yerel cizim, kredi yok): usta/*.png. Pozlar lk_resim.cirak() ile ayni.
import sys, os
K = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, K + '/../art3'); import lk_resim as L
class Yeter(Exception): pass
R = {}; asil = L.saydam
def yakala(Q, boy=1500): R.update(asil(Q, 1500)); raise Yeter
L.saydam = yakala
try: L.cirak()
except Yeter: pass
os.makedirs(K + '/usta', exist_ok=True)
for ad, im in R.items(): b = im.getchannel('A').point(lambda v: 255 if v > 12 else 0).getbbox(); im = im.crop(b); im.thumbnail((720, 720)); im.save(f'{K}/usta/{ad}.png'); print(ad, im.size)
