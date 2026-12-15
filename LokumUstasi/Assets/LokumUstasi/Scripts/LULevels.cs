using System.Collections.Generic;
using UnityEngine;

// Bolum tanimi. Satirlar YUKARIDAN ASAGI yazilir. Karakterler:
//  .  normal hucre        _  bosluk (tahta disi)
//  1 2 3  karton kutu (katman)     j  kavanoz     k  kavanoz + serbet
//  s  serbet lekesi       o  bakir ocak         q  ocak + serbet
//  h  bal (yayilir)       p  baslangicta siparis paketi
public class LULevelDef
{
    public int number;
    public int n = 8;
    public string[] rows;
    public int colors = 4;
    public int moves = 20;
    public int rotateMax = 8;        // 0 = bu bolumde cevirme yok
    public int rotateStart = 0;
    public int startSpecials = 0;    // seri odulu (LUApp doldurur)
    public List<LUSpecial> startBoosters;   // bolum oncesi secilen guclendiriciler (LUApp doldurur)
    public int pkgOnBoard = 1;       // ayni anda tahtada en fazla kac paket
    public int tier;                 // 0 normal, 1 zor, 2 cok zor
    public bool hard => tier >= 1;
    public List<LUGoal> goals = new List<LUGoal>();

    public LULevelDef Goal(LUGoalKind kind, int need, int color = -1)
    {
        goals.Add(new LUGoal { kind = kind, need = need, color = color });
        return this;
    }

    public bool Has(char ch) { foreach (var r in rows) if (r.IndexOf(ch) >= 0) return true; return false; }
}

public static class LULevels
{
    public const int Count = 150;

    // Mekaniklerin ilk gorundugu bolumler (ipuclari ve uretici bunlara gore)
    public const int SyrupFrom = 3, RotateFrom = 4, BoxFrom = 5, OvenFrom = 6, JarFrom = 8, PackageFrom = 15, HoneyFrom = 25;

    // Zorluk botunun buldugu hamle sayilari (0 = elle/uretici degeri). LUBot (2026-12-15, bolum basina 50 oyun) ciktisindan.
    // Hedef bot kazanma orani: 6-10. bolum %95, 11-30 %85, sonrasi %72, zor %50, cok zor %35. 1-5 ogretici bolumler elle ve comert.
    static readonly int[] TunedMoves =
    {
        0, 0, 0, 0, 0, 0, 25, 20, 17, 21, 20, 28, 15, 15, 23,
        15, 39, 30, 15, 30, 17, 34, 33, 23, 33, 15, 16, 20, 24, 21,
        19, 23, 15, 18, 18, 20, 17, 34, 15, 25, 25, 23, 19, 22, 15,
        16, 27, 22, 34, 15, 16, 15, 17, 15, 18, 34, 18, 40, 16, 16,
        19, 22, 22, 16, 22, 23, 15, 32, 27, 27, 15, 35, 15, 30, 23,
        25, 18, 18, 25, 28, 19, 23, 15, 33, 15, 21, 45, 25, 24, 30,
        24, 25, 35, 15, 29, 32, 23, 33, 17, 28, 30, 24, 31, 17, 17,
        35, 33, 36, 35, 27, 28, 22, 22, 40, 22, 36, 18, 19, 31, 15,
        24, 22, 26, 15, 22, 15, 32, 39, 38, 20, 45, 20, 40, 34, 33,
        19, 32, 31, 30, 23, 19, 38, 33, 16, 29, 26, 30, 22, 44, 15,
        28,
    };

    public static LULevelDef Get(int number)
    {
        number = Mathf.Max(1, number);
        var def = Hand(number) ?? Generate(number);
        def.number = number;
        // yeni mekanigin tanitildigi bolumler elle ve comert kalir
        bool intro = number <= 5 || number == OvenFrom || number == JarFrom || number == PackageFrom || number == HoneyFrom;
        if (number <= Count && TunedMoves[number] > 0 && !intro) def.moves = TunedMoves[number];
        return def;
    }

    // ---------- Elle yapilan bolumler (ogretici akis) ----------

    static readonly string[] Full8 = { "........", "........", "........", "........", "........", "........", "........", "........" };

    static LULevelDef D(int moves, int colors, int rotate, params string[] rows)
        => new LULevelDef { rows = rows.Length == 0 ? Full8 : rows, moves = moves, colors = colors, rotateMax = rotate };

    static LULevelDef Hand(int n)
    {
        switch (n)
        {
            // 1-3: temel esleme, ozel taslar, serbet (4 renk)
            case 1: return D(20, 4, 0).Goal(LUGoalKind.Color, 24, 0);
            case 2: return D(22, 4, 0).Goal(LUGoalKind.Color, 25, 1).Goal(LUGoalKind.Color, 25, 2);
            case 3: return D(22, 4, 0, "........", "........", "..ssss..", "..ssss..", "..ssss..", "..ssss..", "........", "........").Goal(LUGoalKind.Syrup, 16);
            // 4: Tepsiyi Cevir tanitimi (gosterge dolu baslar)
            case 4: { var d = D(20, 4, 6).Goal(LUGoalKind.Color, 45, 3); d.rotateStart = 6; return d; }
            case 5: return D(22, 4, 8, "........", "........", "........", "1..11..1", "11....11", "..1111..", "........", "........").Goal(LUGoalKind.Box, 12);
            // 6: ocak tanitimi (5 renk baslar)
            case 6: return D(25, 5, 8, "........", "........", "........", "..o..o..", "........", "........", "........", "........").Goal(LUGoalKind.Baklava, 3);
            case 7: return D(24, 5, 8, "__....__", "_......_", "..ssss..", "..s..s..", "..s..s..", "..ssss..", "_......_", "__....__").Goal(LUGoalKind.Syrup, 12).Goal(LUGoalKind.Color, 30, 0);
            // 8: kavanoz tanitimi
            case 8: return D(22, 5, 8, "........", "........", ".j....j.", "...jj...", "........", ".j....j.", "........", "........").Goal(LUGoalKind.Jar, 6).Goal(LUGoalKind.Color, 28, 1);
            case 9: return D(26, 5, 8, "........", "........", "11....11", "..o..o..", "........", "11....11", "........", "........").Goal(LUGoalKind.Box, 8).Goal(LUGoalKind.Baklava, 2);
            case 10: { var d = D(26, 5, 8, "ssssssss", "ssssssss", "ssssssss", "ssssssss", "ssssssss", "ssssssss", "ssssssss", "ssssssss").Goal(LUGoalKind.Syrup, 64); d.tier = 1; return d; }
            case 11: return D(30, 5, 8, "...__...", "........", "o......o", "........", "........", "o......o", "........", "...__...").Goal(LUGoalKind.Baklava, 6);
            case 12: return D(24, 5, 8, "........", "........", "22.22.22", "........", "........", "1.1111.1", "........", "........").Goal(LUGoalKind.Box, 12);
            case 13: return D(25, 5, 8, "s......s", "ss....ss", "sss..sss", "........", "........", "sss..sss", "ss....ss", "s......s").Goal(LUGoalKind.Syrup, 24).Goal(LUGoalKind.Color, 30, 2);
            case 14: return D(26, 5, 8, "........", ".jj..jj.", ".jj..jj.", "........", "........", ".2....2.", ".22..22.", "........").Goal(LUGoalKind.Jar, 8).Goal(LUGoalKind.Box, 6);
            // 15: siparis paketi tanitimi (cevirmeyle en alta indir)
            case 15: { var d = D(22, 5, 6, "..p..p..", "........", "........", "........", "........", "........", "........", "........").Goal(LUGoalKind.Package, 2); d.pkgOnBoard = 2; d.rotateStart = 6; return d; }
            case 16: { var d = D(26, 5, 8, "..p..p..", "........", "........", "11....11", "........", "........", "........", "........").Goal(LUGoalKind.Package, 2).Goal(LUGoalKind.Box, 4); d.pkgOnBoard = 2; return d; }
            case 17: return D(26, 5, 8, "__....__", "_.o..o._", "........", "..ssss..", "..ssss..", "........", "_.o..o._", "__....__").Goal(LUGoalKind.Baklava, 6).Goal(LUGoalKind.Syrup, 8);
            case 18: return D(24, 5, 8, "........", "........", "........", "jjjjjjjj", "........", "........", "jj....jj", "........").Goal(LUGoalKind.Jar, 12);
            case 19: { var d = D(28, 5, 8, "..p..p..", "........", "........", "2..22..2", "........", "........", "........", "........").Goal(LUGoalKind.Package, 2).Goal(LUGoalKind.Box, 4); d.pkgOnBoard = 2; return d; }
            case 20: { var d = D(28, 5, 8, "........", ".oo..oo.", ".oo..oo.", "........", "........", "33....33", "........", "........").Goal(LUGoalKind.Baklava, 10).Goal(LUGoalKind.Box, 4); d.tier = 1; return d; }
            // 25: bal tanitimi
            case 25: return D(24, 5, 8, "........", "........", "........", "........", "........", "........", "h......h", "hh....hh").Goal(LUGoalKind.Honey, 6).Goal(LUGoalKind.Color, 25, 4);
        }
        return null;
    }

    // ---------- Uretilen bolumler ----------

    // tahta sekilleri; bir kismi asimetrik ki cevirme yonu onemli olsun
    static readonly string[][] Shapes8 =
    {
        new[] { "........", "........", "........", "........", "........", "........", "........", "........" },
        new[] { "__....__", "_......_", "........", "........", "........", "........", "_......_", "__....__" },
        new[] { "........", "........", "...__...", "..____..", "..____..", "...__...", "........", "........" },
        new[] { "_......_", "........", "........", "___..___", "........", "........", "........", "_......_" },
        new[] { "...__...", "........", "........", "_......_", "_......_", "........", "........", "...__..." },
        new[] { "........", ".______.", "........", "........", "........", "........", ".______.", "........" },
        new[] { "____....", "___.....", "__......", "_.......", "........", "........", "........", "........" },
        new[] { "........", "........", "...____.", "........", "........", ".____...", "........", "........" },
        new[] { "..____..", "........", "........", "........", "........", "........", "........", "..____.." },
    };

    static readonly string[][] Shapes9 =
    {
        new[] { ".........", ".........", ".........", ".........", ".........", ".........", ".........", ".........", "........." },
        new[] { "___...___", "__.....__", "_......._", ".........", ".........", ".........", "_......._", "__.....__", "___...___" },
        new[] { ".........", ".........", "...___...", "...___...", ".........", "...___...", "...___...", ".........", "........." },
        new[] { "....._...", ".........", ".........", ".........", "_......._", ".........", ".........", ".........", "..._....." },
        new[] { "_____....", "____.....", "___......", "__.......", "_........", ".........", ".........", ".........", "........." },
        new[] { ".........", "._______.", ".........", ".........", "....._...", ".........", ".........", "._______.", "........." },
        new[] { "...___...", "...___...", ".........", ".........", ".........", ".........", ".........", "...___...", "...___..." },
    };

    enum Mech { Color, Syrup, Box, Oven, Jar, Package, Honey }

    static List<Mech> Unlocked(int number)
    {
        var l = new List<Mech> { Mech.Color };
        if (number >= SyrupFrom) l.Add(Mech.Syrup);
        if (number >= BoxFrom) l.Add(Mech.Box);
        if (number >= OvenFrom) l.Add(Mech.Oven);
        if (number >= JarFrom) l.Add(Mech.Jar);
        if (number >= PackageFrom) l.Add(Mech.Package);
        if (number >= HoneyFrom) l.Add(Mech.Honey);
        return l;
    }

    static int FirstOf(Mech m)
    {
        switch (m)
        {
            case Mech.Syrup: return SyrupFrom;
            case Mech.Box: return BoxFrom;
            case Mech.Oven: return OvenFrom;
            case Mech.Jar: return JarFrom;
            case Mech.Package: return PackageFrom;
            case Mech.Honey: return HoneyFrom;
            default: return 1;
        }
    }

    static LULevelDef Generate(int number)
    {
        int lvl = (number - 1) % Count + 1;                       // 150 sonrasi: ayni kurallar, farkli tohum
        var r = number <= Count ? new LURng((uint)(number * 7919 + 17)) : new LURng((uint)(number * 104729 + 3));

        bool big = lvl > 30 && r.Value() < 0.55f;
        int n = big ? 9 : 8;
        var shapes = big ? Shapes9 : Shapes8;
        var shape = shapes[r.Range(0, shapes.Length)];
        var g = new char[n, n];
        for (int row = 0; row < n; row++)
            for (int col = 0; col < n; col++)
            {
                string s = shape[row];
                g[row, col] = col < s.Length ? s[col] : '.';
            }

        int tier = (lvl % 50 == 0) ? 2 : (lvl % 10 == 0 || lvl % 10 == 6) ? 1 : 0;
        int colors = 5;
        var def = new LULevelDef { n = n, colors = colors, rotateMax = lvl < 40 ? 8 : 9, tier = tier };

        // ana mekanik: acilan mekanikler arasinda doner; yeni acilan bir sure daha sik gelir
        var pool = Unlocked(lvl);
        Mech newest = pool[pool.Count - 1];
        Mech main = (lvl - FirstOf(newest) < 12 && r.Value() < 0.5f) ? newest : pool[(lvl * 3 + r.Range(0, 2)) % pool.Count];
        Mech? second = null;
        if (lvl > 20 && r.Value() < 0.65f)
        {
            var m2 = pool[r.Range(0, pool.Count)];
            // paket ikinci hedef olmaz; bal + ocak / bal + paket birlikte cok agir
            bool clash = m2 == Mech.Package || (m2 == Mech.Honey && (main == Mech.Package || main == Mech.Oven)) || (m2 == Mech.Oven && main == Mech.Honey);
            if (m2 != main && !clash) second = m2;
        }

        // yuk hedefi: bot olcumlerine gore bolum ~22-30 hamlelik olsun; azsa renk hedefi eklenir/buyutulur
        float want = 22f + Mathf.Min(8f, lvl / 20f) + (tier == 1 ? 3f : tier == 2 ? 5f : 0f);
        float est = Place(def, g, n, r, main, lvl, colors);
        // ikinci mekanik yalnizca yuk izin veriyorsa (agir birlesimler bolumu imkansiz yapiyordu)
        if (second.HasValue && est < want - 6f) est += Place(def, g, n, r, second.Value, lvl, colors);
        if (est < want - 3f)
        {
            int extra = Mathf.Clamp(Mathf.RoundToInt((want - est) / 0.46f), 12, 70);
            LUGoal existing = null;
            foreach (var go in def.goals) if (go.kind == LUGoalKind.Color) { existing = go; break; }
            if (existing != null) existing.need += extra;
            else def.Goal(LUGoalKind.Color, extra, r.Range(0, colors));
            est += extra * 0.46f;
        }

        // gecici hamle (LUBot olcumu TunedMoves ile bunu degistirir)
        int moves = Mathf.RoundToInt(est * 1.15f + 4f);
        if (tier == 1) moves -= 2;
        if (tier == 2) moves -= 4;
        def.moves = Mathf.Clamp(moves, 15, 45);

        def.rows = new string[n];
        for (int row = 0; row < n; row++)
        {
            var sb = new System.Text.StringBuilder(n);
            for (int col = 0; col < n; col++) sb.Append(g[row, col]);
            def.rows[row] = sb.ToString();
        }
        return def;
    }

    // mekanigi tahtaya yerlestirir, hedefi ekler, tahmini hamle yukunu dondurur
    static float Place(LULevelDef def, char[,] g, int n, LURng r, Mech m, int lvl, int colors)
    {
        switch (m)
        {
            case Mech.Color:
            {
                int a = r.Range(0, colors);
                int need = 28 + lvl / 4 + r.Range(0, 10);
                if (lvl > 12 && r.Value() < 0.5f)
                {
                    need = need * 3 / 4;
                    def.Goal(LUGoalKind.Color, need, a);
                    int b = (a + 1 + r.Range(0, colors - 1)) % colors;
                    def.Goal(LUGoalKind.Color, need, b);
                    return need * 2 * 0.31f;
                }
                def.Goal(LUGoalKind.Color, need, a);
                return need * 0.46f;
            }
            case Mech.Syrup:
            {
                int cnt = SyrupPattern(g, n, r.Range(0, 5), lvl);
                if (cnt == 0) return 0;
                def.Goal(LUGoalKind.Syrup, cnt);
                return cnt * 0.45f;
            }
            case Mech.Box:
            {
                int layers = lvl < 12 ? 1 : (lvl < 30 ? 1 + r.Range(0, 2) : (lvl < 70 ? 2 : 2 + r.Range(0, 2)));
                int cnt = BoxPattern(g, n, r, (char)('0' + layers), r.Range(0, 3));
                if (cnt == 0) return 0;
                def.Goal(LUGoalKind.Box, cnt);
                return cnt * layers * 0.9f;
            }
            case Mech.Oven:
            {
                int ov = 2 + Mathf.Min(4, lvl / 25);
                int cnt = Scatter(g, n, r, 'o', ov);
                if (cnt == 0) return 0;
                int baklava = cnt + cnt / 2 + (lvl > 50 && r.Value() < 0.5f ? cnt / 2 : 0);
                def.Goal(LUGoalKind.Baklava, baklava);
                return baklava * 2.3f;
            }
            case Mech.Jar:
            {
                int cnt = r.Value() < 0.5f ? Scatter(g, n, r, 'j', 6 + lvl / 15) : JarRow(g, n, r) + (lvl > 40 ? JarRow(g, n, r) : 0);
                if (cnt == 0) return 0;
                def.Goal(LUGoalKind.Jar, cnt);
                return cnt * 0.5f;
            }
            case Mech.Package:
            {
                int need = 2 + (lvl > 80 && r.Value() < 0.4f ? 1 : 0);
                // butun paketler en baştan ust sirada (beklemek sikici)
                int placed = 0;
                for (int k = 0; k < n * 2 && placed < need; k++)
                {
                    int col = 1 + (k * 3 + r.Range(0, 2)) % (n - 2);
                    for (int row = 0; row < 3; row++)
                        if (g[row, col] == '.') { g[row, col] = 'p'; placed++; break; }
                }
                def.Goal(LUGoalKind.Package, need);
                def.pkgOnBoard = need;
                return need * 14f;
            }
            case Mech.Honey:
            {
                int seeds = 4 + Mathf.Min(6, (lvl - HoneyFrom) / 15);
                int cnt = HoneyPattern(g, n, r, seeds);
                if (cnt == 0) return 0;
                def.Goal(LUGoalKind.Honey, cnt);
                return cnt * 0.9f;
            }
        }
        return 0;
    }

    static int SyrupPattern(char[,] g, int n, int kind, int lvl)
    {
        int cnt = 0;
        for (int row = 0; row < n; row++)
            for (int col = 0; col < n; col++)
            {
                if (g[row, col] != '.') continue;
                int cx = Mathf.Abs(col * 2 - (n - 1)), cy = Mathf.Abs(row * 2 - (n - 1));   // merkeze uzaklik (x2)
                bool on;
                switch (kind)
                {
                    case 0: on = cx <= n / 2 && cy <= n / 2; break;                 // ortada kare
                    case 1: on = row >= n - 3; break;                               // alt uc sira
                    case 2: on = (col + row) % 2 == 0 && cy <= n - 3; break;        // dama
                    case 3: on = cx >= n - 3 || cy >= n - 3; break;                 // cerceve
                    default: on = lvl < 30 ? row >= n - 2 : row < 3; break;          // ust uc sira (zor: az tas gelir)
                }
                if (on) { g[row, col] = 's'; cnt++; }
            }
        return cnt;
    }

    static int BoxPattern(char[,] g, int n, LURng r, char ch, int kind)
    {
        int cnt = 0;
        if (kind == 0)
        {
            // bosluklu bir iki sira (alttaki hucrelere taslar capraz kayarak ulasir)
            int rows = 1 + r.Range(0, 2);
            int start = 2 + r.Range(0, n / 2 - 2);
            for (int k = 0; k < rows; k++)
            {
                int row = Mathf.Min(n - 2, start + k * 2);
                int gap = n / 2 - 2 + k % 2;
                for (int col = 0; col < n; col++)
                {
                    if (g[row, col] != '.' || col == gap || col == n - 1 - gap) continue;
                    g[row, col] = ch; cnt++;
                }
            }
        }
        else if (kind == 1)
        {
            // iki yanda 2x2 kumeler
            int top = 1 + r.Range(0, 2);
            foreach (int c0 in new[] { 0, n - 2 })
                for (int row = top; row < top + 2; row++)
                    for (int col = c0; col < c0 + 2; col++)
                        if (g[row, col] == '.') { g[row, col] = ch; cnt++; }
        }
        else
        {
            // ortada blok
            int w = 2 + r.Range(0, 2);
            int left = (n - w) / 2, top = n / 2 - 1;
            for (int row = top; row < top + 2; row++)
                for (int col = left; col < left + w; col++)
                    if (g[row, col] == '.') { g[row, col] = ch; cnt++; }
        }
        return cnt;
    }

    static int JarRow(char[,] g, int n, LURng r)
    {
        int row = 2 + r.Range(0, n - 4);
        int cnt = 0;
        for (int col = 1; col < n - 1; col++) if (g[row, col] == '.') { g[row, col] = 'j'; cnt++; }
        return cnt;
    }

    static int HoneyPattern(char[,] g, int n, LURng r, int seeds)
    {
        int cnt = 0, guard = 0;
        while (cnt < seeds * 2 && guard++ < 200)
        {
            int row = n - 1 - r.Range(0, 3);
            int col = r.Range(0, n / 2);
            int mir = n - 1 - col;
            if (g[row, col] != '.' || g[row, mir] != '.') continue;
            g[row, col] = 'h'; g[row, mir] = 'h'; cnt += 2;
        }
        return cnt;
    }

    // simetrik cift cift dagit
    static int Scatter(char[,] g, int n, LURng r, char ch, int want)
    {
        int cnt = 0, guard = 0;
        while (cnt < want && guard++ < 200)
        {
            int row = 1 + r.Range(0, n - 2);
            int col = r.Range(0, n / 2);
            int mir = n - 1 - col;
            if (g[row, col] != '.' || g[row, mir] != '.') continue;
            g[row, col] = ch; cnt++;
            if (mir != col && cnt < want) { g[row, mir] = ch; cnt++; }
        }
        return cnt;
    }
}
