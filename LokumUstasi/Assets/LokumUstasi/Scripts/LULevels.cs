using System.Collections.Generic;
using UnityEngine;

// Bolum tanimi. Satirlar YUKARIDAN ASAGI yazilir. Karakterler:
//  .  normal hucre        _  bosluk (tahta disi)
//  1 2 3  karton kutu (katman)     j  kavanoz     k  kavanoz + serbet
//  s  serbet lekesi       o  bakir ocak         q  ocak + serbet
//  h  bal (yayilir)       p  baslangicta siparis paketi
//  z c  kilitli sandik (1-2 can, yalniz ozel tasla)     A-E  kumas topu (renk 0-4, yalniz o renkten eslemeyle)
//  m  semaver (geri sayar, tasar)     f  kahve degirmeni (cekirdek sacar)     g  guvercin (tasin ustunde, ucar)
//  v  hamam buhari (rengi gizler, yayilir)     > < ^ u  yuruyen tezgah (sag, sol, yukari, asagi)     x y  carsi gecidi (iki kapi)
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
    public const int Total = 500;   // oyundaki bolum sayisi: harita ve onarimlar buna gore (LUDukkanData.Costs toplami da 500)

    // Mekaniklerin ilk gorundugu bolumler (ipuclari ve tahtalar bunlara gore)
    public const int SyrupFrom = 3, RotateFrom = 4, BoxFrom = 5, OvenFrom = 6, JarFrom = 8, PackageFrom = 15, HoneyFrom = 25,
        ChestFrom = 37, FabricFrom = 61, SamovarFrom = 97, PigeonFrom = 133, MillFrom = 181, SteamFrom = 229, BeltFrom = 289, GateFrom = 349;
    static bool IsIntro(int n) => n == OvenFrom || n == JarFrom || n == PackageFrom || n == HoneyFrom || n == ChestFrom || n == FabricFrom || n == SamovarFrom || n == PigeonFrom || n == MillFrom || n == SteamFrom || n == BeltFrom || n == GateFrom;

    // Zorluk ritmi haritadaki 12'lik bolgelere gore: bolge basi nefes, 6. ve 9. durak zor, 12. durak (bulut kapisi) cok zor
    public static int TierOf(int number)
    {
        if (number == Total) return 2;
        int slot = (number - 1) % 12;
        if (number <= 12) return number == 10 || number == 12 ? 1 : 0;
        return slot == 11 ? 2 : slot == 5 || slot == 8 ? 1 : 0;
    }

    // LUBot'un bu bolumu kazanma orani hedefi (dusuk = zor). Hamle tablosu (LULevelTable) buna gore secilir.
    // 24.12.2026 (Serkan: "cok kolay olmasin"): 6. bolumden sonra butun hedefler indirildi (normal 0,68/0,58/0,50/0,43/0,37 idi).
    // Ayni sayilar Araclar/bolum/hamle_sec.py icinde de var; birlikte degistir.
    public static float TargetRate(int number)
    {
        if (number <= 2) return 0.9f;
        if (number <= 5) return 0.8f;
        float b = number <= 12 ? 0.58f : number <= 36 ? 0.45f : number <= 96 ? 0.38f : number <= 240 ? 0.33f : 0.29f;
        int tier = TierOf(number), slot = (number - 1) % 12;
        if (IsIntro(number)) return number <= HoneyFrom ? 0.70f : 0.55f;
        if (tier == 2) return b * 0.42f;
        if (tier == 1) return b * 0.62f;
        return slot <= 1 && number > 12 ? Mathf.Min(0.58f, b * 1.25f) : b;
    }

    // want: renk hedefinin tas sayisi (0 = tablodaki); bot ayar yaparken kendisi verir
    public static LULevelDef Get(int number, float want = 0f)
    {
        number = Mathf.Max(1, number);
        if (want <= 0f) want = number < LULevelTable.Load.Length && LULevelTable.Load[number] > 0 ? LULevelTable.Load[number] : 26f;
        var def = Hand(number) ?? Map(number, want) ?? Map(LULevelMaps.First + number % 400, want);
        def.number = number;
        def.tier = TierOf(number);
        foreach (var g in def.goals) if (g.need == All) g.need = CountOf(def, g.kind);
        if (number < LULevelTable.Moves.Length && LULevelTable.Moves[number] > 0) def.moves = LULevelTable.Moves[number];
        return def;
    }
    public static bool IsHand(int number) => Hand(number) != null;

    const int All = -1;   // hedef: tahtadakilerin hepsi
    static int CountOf(LULevelDef d, LUGoalKind k)
    {
        string set;
        switch (k)
        {
            case LUGoalKind.Box: set = "123"; break;
            case LUGoalKind.Syrup: set = "sqk"; break;
            case LUGoalKind.Jar: set = "jk"; break;
            case LUGoalKind.Honey: set = "h"; break;
            case LUGoalKind.Package: set = "p"; break;
            case LUGoalKind.Chest: set = "zc"; break;
            case LUGoalKind.Fabric: set = "ABCDE"; break;
            case LUGoalKind.Samovar: set = "m"; break;
            case LUGoalKind.Pigeon: set = "g"; break;
            case LUGoalKind.Mill: set = "f"; break;
            case LUGoalKind.Steam: set = "v"; break;
            default: return 0;
        }
        int c = 0;
        foreach (var r in d.rows) foreach (char ch in r) if (set.IndexOf(ch) >= 0) c++;
        return c;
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
            case 1: return D(20, 4, 0).Goal(LUGoalKind.Color, 40, 0);
            case 2: return D(22, 5, 0).Goal(LUGoalKind.Color, 26, 1).Goal(LUGoalKind.Color, 26, 2);
            case 3: return D(22, 5, 0, "........", ".ssssss.", ".ssssss.", ".ss..ss.", ".ss..ss.", ".ssssss.", ".ssssss.", "........").Goal(LUGoalKind.Syrup, All).Goal(LUGoalKind.Color, 25, 0);
            // 4: Tepsiyi Cevir tanitimi (gosterge dolu baslar)
            case 4: { var d = D(20, 5, 6).Goal(LUGoalKind.Color, 34, 3).Goal(LUGoalKind.Color, 34, 0); d.rotateStart = 6; return d; }
            case 5: return D(22, 5, 8, "........", "........", "1..22..1", "11.11.11", "2......2", "11.11.11", "........", "........").Goal(LUGoalKind.Box, All).Goal(LUGoalKind.Color, 30, 2);
            // 6: ocak tanitimi (5 renk baslar)
            case 6: return D(25, 5, 8, "........", "........", "........", "..o..o..", "........", "........", "........", "........").Goal(LUGoalKind.Baklava, 3);
            case 7: return D(24, 5, 8, "__....__", "_......_", "..ssss..", "..s..s..", "..s..s..", "..ssss..", "_......_", "__....__").Goal(LUGoalKind.Syrup, 12).Goal(LUGoalKind.Color, 30, 0);
            // 8: kavanoz tanitimi
            case 8: return D(22, 5, 8, "........", "........", ".j....j.", "...jj...", "........", ".j....j.", "........", "........").Goal(LUGoalKind.Jar, 6).Goal(LUGoalKind.Color, 50, 1);
            case 9: return D(26, 5, 8, "........", "........", "11....11", "..o..o..", "........", "11....11", "........", "........").Goal(LUGoalKind.Box, 8).Goal(LUGoalKind.Baklava, 2);
            case 10: { var d = D(26, 5, 8, "ssssssss", "ssssssss", "ssssssss", "ssssssss", "ssssssss", "ssssssss", "ssssssss", "ssssssss").Goal(LUGoalKind.Syrup, 64); d.tier = 1; return d; }
            case 11: return D(30, 5, 8, "...__...", "........", "o......o", "........", "........", "o......o", "........", "...__...").Goal(LUGoalKind.Baklava, 6);
            case 12: return D(24, 5, 8, "........", "........", "22.22.22", "........", "........", "2.2222.2", "........", "........").Goal(LUGoalKind.Box, 12).Goal(LUGoalKind.Color, 40, 3);
            case 13: return D(25, 5, 8, "s......s", "ss....ss", "sss..sss", "........", "........", "sss..sss", "ss....ss", "s......s").Goal(LUGoalKind.Syrup, 24).Goal(LUGoalKind.Color, 40, 2).Goal(LUGoalKind.Color, 40, 0);
            case 14: return D(26, 5, 8, "........", ".jj..jj.", ".jj..jj.", "........", "........", ".2....2.", ".22..22.", "........").Goal(LUGoalKind.Jar, 8).Goal(LUGoalKind.Box, 6);
            // 15: siparis paketi tanitimi (cevirmeyle en alta indir)
            case 15: { var d = D(22, 5, 6, "..p..p..", "........", "........", "........", "........", "........", "........", "........").Goal(LUGoalKind.Package, 2).Goal(LUGoalKind.Color, 40, 1); d.pkgOnBoard = 2; d.rotateStart = 6; return d; }
            case 16: { var d = D(26, 5, 8, "..p..p..", "........", "........", "11....11", "........", "........", "........", "........").Goal(LUGoalKind.Package, 2).Goal(LUGoalKind.Box, 4); d.pkgOnBoard = 2; return d; }
            case 17: return D(26, 5, 8, "__....__", "_.o..o._", "........", "..ssss..", "..ssss..", "........", "_.o..o._", "__....__").Goal(LUGoalKind.Baklava, 6).Goal(LUGoalKind.Syrup, 8);
            case 18: return D(24, 5, 8, "........", "........", "........", "jjjjjjjj", "........", "........", "jj....jj", "........").Goal(LUGoalKind.Jar, 12).Goal(LUGoalKind.Color, 45, 4).Goal(LUGoalKind.Color, 45, 2);
            case 19: { var d = D(28, 5, 8, "..p..p..", "........", "........", "2..22..2", "........", "........", "........", "........").Goal(LUGoalKind.Package, 2).Goal(LUGoalKind.Box, 4); d.pkgOnBoard = 2; return d; }
            case 20: { var d = D(28, 5, 8, "........", ".oo..oo.", ".oo..oo.", "........", "........", "33....33", "........", "........").Goal(LUGoalKind.Baklava, 10).Goal(LUGoalKind.Box, 4); d.tier = 1; return d; }
            // 25: bal tanitimi
            case 25: return D(24, 5, 8, "........", "........", "........", "........", "........", "........", "h......h", "hh....hh").Goal(LUGoalKind.Honey, 6).Goal(LUGoalKind.Color, 40, 4).Goal(LUGoalKind.Color, 30, 1);
        }
        return null;
    }

    // ---------- Elle cizilen tahtalar (21-500, LULevelMaps) ----------

    static string[] MapRow(int number)
    {
        int i = number - LULevelMaps.First;
        return i < 0 || i >= LULevelMaps.Rows.Length || LULevelMaps.Rows[i] == null ? null : LULevelMaps.Rows[i].Split(';');
    }

    // renk hedefinin sayisi ayarlanabilir mi (bot icin)
    public static bool HasColorGoal(int number) { var m = MapRow(number); return m != null && m[0].IndexOf('c') >= 0; }

    static LULevelDef Map(int number, float want)
    {
        var part = MapRow(number);
        if (part == null) return null;
        var rows = part[1].Split('|');
        var def = new LULevelDef { n = rows.Length, rows = rows, colors = 5, rotateMax = number < 40 ? 8 : 9 };
        string skip = "";
        int baklava = 0;
        var colors = new List<int>();
        foreach (var w in part[0].Split(' '))
        {
            if (w.Length < 2) continue;
            if (w[0] == 'c') foreach (var k in w.Substring(1).Split(',')) colors.Add(int.Parse(k));
            else if (w[0] == 'b') baklava = int.Parse(w.Substring(1));
            else if (w[0] == 'k') def.colors = int.Parse(w.Substring(1));
            else if (w[0] == '-') skip += w.Substring(1);
        }
        // tahtadaki her engel kendiliginden hedef olur
        void All(LUGoalKind kind, char key) { if (skip.IndexOf(key) >= 0) return; int c = CountOf(def, kind); if (c > 0) def.Goal(kind, c); }
        All(LUGoalKind.Package, 'p'); All(LUGoalKind.Chest, 'z'); All(LUGoalKind.Fabric, 'A'); All(LUGoalKind.Samovar, 'm'); All(LUGoalKind.Pigeon, 'g');
        All(LUGoalKind.Mill, 'f'); All(LUGoalKind.Steam, 'v'); All(LUGoalKind.Honey, 'h'); All(LUGoalKind.Syrup, 's'); All(LUGoalKind.Jar, 'j'); All(LUGoalKind.Box, 'b');
        if (baklava > 0) def.Goal(LUGoalKind.Baklava, baklava);
        foreach (int k in colors) def.Goal(LUGoalKind.Color, Mathf.Max(8, Mathf.RoundToInt(want)), k);
        foreach (var g in def.goals) if (g.kind == LUGoalKind.Package) def.pkgOnBoard = g.need;   // paketlerin hepsi bastan tahtada
        return def;
    }
}
