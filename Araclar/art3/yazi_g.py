# -*- coding: utf-8 -*-
"""Sansita'nin buyuk G harfine orta kol ekler: kucuk puntoda 'Geri', 'Gizlilik', 'Gunluk' kelimeleri C ile karismasin (OFL degistirmeye izin verir, ayrilmis ad yok).
python3 yazi_g.py <Fonts klasoru>   (iki kez calistirilirsa ikinci seferde dokunmaz)"""
import sys
from fontTools.ttLib import TTFont
from fontTools.ttLib.tables.ttProgram import Program
from fontTools.ttLib.tables._g_l_y_f import GlyphCoordinates
# kalinlik: (govdenin sol ust kosesi) -> yerine gelen noktalar
KOL = {'Sansita-Bold.ttf': ((403, 303), [(405, 238), (306, 229), (306, 294)]), 'Sansita-ExtraBold.ttf': ((423, 303), [(426, 228), (322, 219), (322, 293)])}
for ad, (kose, yeni) in KOL.items():
    p = f'{sys.argv[1]}/{ad}'; t = TTFont(p); g = t['glyf']; n = 0
    for k in ('G', 'G.1'):
        if k not in g.keys(): continue
        G = g[k]; C = list(G.coordinates); Fl = list(G.flags)
        if kose not in C: continue
        i = C.index(kose); C[i:i + 1] = yeni; Fl[i:i + 1] = [1] * len(yeni); G.coordinates = GlyphCoordinates(C); G.flags = type(G.flags)(Fl); G.endPtsOfContours = [e + len(yeni) - 1 for e in G.endPtsOfContours]; G.program = Program(); G.program.fromBytecode(b''); G.recalcBounds(g); n += 1
    for k in ('Gbreve', 'Gcommaaccent', 'Gcircumflex', 'Gdotaccent'):
        if k in g.keys() and hasattr(g[k], 'program'): g[k].program.fromBytecode(b'')
    if n: t.save(p)
    print(ad, 'degisen', n)
