#!/usr/bin/env python3
# Hamle tablosunu bot olcumunden secer (24.12.2026). Kullanim:
#   cd Araclar/bot && bash derle.sh && dotnet out/bot.dll dag 1 500 400 dag.txt
#   python3 ../bolum/hamle_sec.py dag.txt [--yaz]     -> once/sonra tablosu; --yaz: Scripts/LULevelTable.cs icindeki Moves dizisini degistirir
# dag.txt: bolum, zorluk, tablodaki hamle, her oyunda kac hamlede bitti (-1 = 70 hamlede bitmedi)
# Hedef oranlar Scripts/LULevels.cs TargetRate ile AYNI olmali. Hamle yalniz azalir (ilk 5 bolume dokunulmaz).
import sys, re, os, statistics as st
KOK = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..', 'LokumUstasi', 'Assets', 'LokumUstasi', 'Scripts')
TANITIM = {6, 8, 15, 25, 37, 61, 97, 133, 181, 229, 289, 349}
def zorluk(n):
    if n == 500: return 2
    s = (n - 1) % 12
    if n <= 12: return 1 if n in (10, 12) else 0
    return 2 if s == 11 else 1 if s in (5, 8) else 0
def hedef(n):
    if n <= 2: return .90
    if n <= 5: return .80
    b = .58 if n <= 12 else .45 if n <= 36 else .38 if n <= 96 else .33 if n <= 240 else .29
    t = zorluk(n)
    if n in TANITIM: return .70 if n <= 25 else .55
    if t == 2: return b * .42
    if t == 1: return b * .62
    return min(.58, b * 1.25) if (n - 1) % 12 <= 1 and n > 12 else b
def oku(*dosyalar):
    D = {}
    for f in dosyalar:
        for l in open(f):
            n, t, m, r = l.rstrip('\n').split('\t'); D[int(n)] = (int(t), int(m), sorted(int(x) if int(x) >= 0 else 999 for x in r.split(',')))
    return D
oran = lambda u, m: sum(x <= m for x in u) / len(u)
def sec(D):
    M = {}
    for n, (t, m, u) in D.items():
        assert t == zorluk(n), n
        h = hedef(n); alt = 8 if n <= 5 else 9
        if n <= 5: M[n] = m; continue
        # hedefe en yakin hamle; esitlikte zor olan. Hamle artirilmaz
        k = min(range(alt, m + 1), key=lambda k: (abs(oran(u, k) - h), k)) if m > alt else m
        while k < m and oran(u, k) < .07: k += 1            # yalniz sansla gecilen bolum olmasin
        M[n] = k
    return M
A = [(1, 5), (6, 10), (11, 30), (31, 60), (61, 100), (101, 150), (151, 300), (301, 500), (1, 500)]
if __name__ == '__main__':
    D = oku(*[a for a in sys.argv[1:] if not a.startswith('--')]); M = sec(D)
    print('aralik     hamle          kazanma (bot)   | sonra: normal zor cok zor | en kolay, en zor')
    for a, b in A:
        X = [n for n in D if a <= n <= b]
        if not X: continue
        g = lambda k: (lambda v: f'{st.mean(v):.2f}' if v else ' -- ')([oran(D[n][2], M[n]) for n in X if D[n][0] == k]); y = [oran(D[n][2], M[n]) for n in X]
        print(f'{a:3d}-{b:3d}  {st.mean(D[n][1] for n in X):5.1f} -> {st.mean(M[n] for n in X):5.1f}   {st.mean(oran(D[n][2], D[n][1]) for n in X):.3f} -> {st.mean(y):.3f} | {g(0)} {g(1)} {g(2)} | {max(y):.2f} {min(y):.2f}')
    print('hamlesi azalan bolum', sum(M[n] < D[n][1] for n in D), ' toplam azalma', sum(D[n][1] - M[n] for n in D), ' en cok', max(D[n][1] - M[n] for n in D))
    if '--yaz' in sys.argv:
        assert len(D) == 500; p = os.path.join(KOK, 'LULevelTable.cs'); s = open(p, encoding='utf-8').read(); i = s.index('Moves'); a = s.index('{', i); b = s.index('}', a)
        eski = [int(x) for x in re.findall(r'\d+', s[a:b])]; assert len(eski) == 501 and all(eski[n] == D[n][1] for n in D if eski[n] > 0), 'olcum baska tabloyla yapilmis'
        t = '{\n        0,' + ''.join(('\n        ' if n % 12 == 1 else ' ') + str(M[n] if eski[n] > 0 else 0) + ',' for n in range(1, 501)) + '\n    '
        open(p, 'w', encoding='utf-8').write(s[:a] + t + s[b:]); print('yazildi', p)
