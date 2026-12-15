using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

// Zorluk botu: her bolumu animasyonsuz olarak defalarca oynar, kac hamlede kazanildigini olcer
// ve hedef kazanma oranina gore onerilen hamle sayisini yazar.
//
// Calistirmak icin: Build/bot_istek.txt dosyasina "ilk son oyunSayisi" yaz (orn. "1 150 30")
// ya da menu: Lokum Ustasi > Zorluk Botu. Editor Play modunda degilken calisir, arayuzu kilitlemez.
// Ciktilar (Unity proje klasoru/Build):
//   bot_durum.txt  : ilerleme
//   bot_sonuc.txt  : bolum bolum sonuc tablosu
//   bot_tablo.txt  : LULevels.TunedMoves icin hazir C# dizisi
[InitializeOnLoad]
public static class LUBot
{
    static string Dir => Path.Combine(Directory.GetCurrentDirectory(), "Build");
    static double nextPoll;

    // calisan is
    static int from, to, games, current;
    static bool running, verbose;
    static StringBuilder trace = new StringBuilder();
    static readonly List<string> rows = new List<string>();
    static readonly SortedDictionary<int, int> tuned = new SortedDictionary<int, int>();
    static Stopwatch watch;

    static LUBot()
    {
        EditorApplication.update += Tick;
    }

    [MenuItem("Lokum Ustasi/Zorluk Botu (1-150, 30 oyun)")]
    static void MenuRun() => Begin(1, LULevels.Count, 30);

    [MenuItem("Lokum Ustasi/Zorluk Botu Durdur")]
    static void MenuStop() { running = false; Status("Durduruldu."); }

    static void Begin(int a, int b, int g)
    {
        from = Mathf.Max(1, a); to = Mathf.Max(from, b); games = Mathf.Clamp(g, 4, 400);
        current = from;
        rows.Clear();
        tuned.Clear();
        rows.Add("bolum\tzorluk\thedefler\tsimdiki_hamle\tsimdiki_kazanma\tmedyan\thedef_oran\toneri\tnot");
        watch = Stopwatch.StartNew();
        running = true;
        Status("Basladi: " + from + "-" + to + ", bolum basina " + games + " oyun");
    }

    static void Tick()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling) return;
        if (!running)
        {
            if (EditorApplication.timeSinceStartup < nextPoll) return;
            nextPoll = EditorApplication.timeSinceStartup + 1.5;
            string req = Path.Combine(Dir, "bot_istek.txt");
            if (!File.Exists(req)) return;
            string txt = File.ReadAllText(req).Trim();
            try { File.Delete(req); } catch { }
            var parts = txt.Split(new[] { ' ', '\t', '-', ',' }, StringSplitOptions.RemoveEmptyEntries);
            int a = 1, b = LULevels.Count, g = 30;
            if (parts.Length > 0) int.TryParse(parts[0], out a);
            if (parts.Length > 1) int.TryParse(parts[1], out b);
            if (parts.Length > 2) int.TryParse(parts[2], out g);
            verbose = parts.Length > 3 && parts[3] == "v";
            trace.Clear();
            Begin(a, b, g);
            return;
        }
        // her karede ~150 ms calis
        var sw = Stopwatch.StartNew();
        while (running && sw.ElapsedMilliseconds < 150)
        {
            RunLevel(current);
            current++;
            if (current > to) { Finish(); break; }
        }
        if (running) Status("Calisiyor: bolum " + current + " / " + to + "  (" + (int)watch.Elapsed.TotalSeconds + " sn)");
    }

    public static float TargetRate(LULevelDef d)
    {
        if (d.number <= 10) return 0.95f;
        if (d.tier >= 2) return 0.35f;
        if (d.tier == 1) return 0.5f;
        if (d.number <= 30) return 0.85f;
        return 0.72f;
    }

    static void RunLevel(int number)
    {
        var def = LULevels.Get(number);
        int realMoves = def.moves;
        var used = new List<int>();
        int capped = 0;
        for (int gi = 0; gi < games; gi++)
        {
            var d = LULevels.Get(number);
            d.moves = 99;
            var b = new LUBoard(d, (uint)(number * 1000003 + gi * 7919 + 1));
            traceOn = verbose && gi == 0;
            if (traceOn) trace.AppendLine("=== Bolum " + number + " hedef " + GoalsText(d) + " cevir " + d.rotateMax);
            int n = PlayGame(b, 99, (uint)(gi * 31 + number));
            traceOn = false;
            if (n < 0) capped++; else used.Add(n);
        }
        used.Sort();
        float target = TargetRate(def);
        int need = Quantile(used, games, target);
        int winAtReal = 0;
        foreach (int u in used) if (u <= realMoves) winAtReal++;
        int median = Quantile(used, games, 0.5f);
        string note = need < 0 ? "BOT YETISEMEDI (" + capped + "/" + games + ")" : "";
        int rec = need < 0 ? 0 : Mathf.Clamp(need, 15, 50);
        if (need > 50) note = "COK AGIR (" + need + ")";
        if (rec > 0) tuned[number] = rec;
        rows.Add(number + "\t" + def.tier + "\t" + GoalsText(def) + "\t" + realMoves + "\t" +
                 Mathf.RoundToInt(winAtReal * 100f / games) + "%\t" + median + "\t" + Mathf.RoundToInt(target * 100) + "%\t" + rec + "\t" + note);
    }

    static int Quantile(List<int> sortedWins, int total, float rate)
    {
        int k = Mathf.CeilToInt(rate * total);   // en az k oyun kazanilmali
        if (k <= 0) return 1;
        if (sortedWins.Count < k) return -1;
        return sortedWins[k - 1];
    }

    static string GoalsText(LULevelDef d)
    {
        var sb = new StringBuilder();
        foreach (var g in d.goals)
        {
            if (sb.Length > 0) sb.Append('+');
            sb.Append(g.kind == LUGoalKind.Color ? "renk" + g.color : g.kind.ToString().ToLowerInvariant()).Append(g.need);
        }
        return sb.ToString();
    }

    // Kazanana kadar oynar, harcanan hamleyi dondurur (kazanamazsa -1)
    static bool traceOn;

    static string State(LUBoard b)
    {
        var sb = new StringBuilder();
        foreach (var g in b.goals) sb.Append(g.done).Append('/').Append(g.need).Append(' ');
        sb.Append(" hamle=").Append(b.moves).Append(" gosterge=").Append(b.rotateMeter);
        return sb.ToString();
    }

    public static int PlayGame(LUBoard b, int maxMoves, uint seed)
    {
        var rng = new LURng(seed * 2654435761u + 7);
        int spent = 0, stalls = 0;
        while (!b.Won && spent < maxMoves)
        {
            if (b.Stuck) return -1;   // hic hamle kalmadi (or. bal her yeri kapladi)
            if (b.CanRotate) { RotateBest(b); if (traceOn) trace.AppendLine("  cevir  " + State(b)); }
            if (b.Won) break;
            var moves = b.ValidMoves();
            if (moves.Count == 0)
            {
                b.EnsureMoves(out _);
                if (++stalls > 3) return -1;
                continue;
            }
            stalls = 0;
            // hiz icin en fazla 24 aday
            while (moves.Count > 24) moves.RemoveAt(rng.Range(0, moves.Count));
            float best = float.MinValue;
            int pick = 0;
            for (int i = 0; i < moves.Count; i++)
            {
                // yalnizca hamlenin hemen gorunen etkisi (yukaridan gelecek taslari bilmeden, insan gibi)
                var snap = b.Take();
                var ma = moves[i].a; var mb = moves[i].b;
                b.TrySwap(ma, mb);
                b.SpendMove();
                if (b.c[ma.x, ma.y].p.sp != LUSpecial.None || b.c[mb.x, mb.y].p.sp != LUSpecial.None) b.ActivateSwap(ma, mb);
                else b.ResolveMatches(mb, ma);
                float score = Score(b) + rng.Value() * 25f;   // insan gibi kusursuz olmasin
                b.Restore(snap);
                if (score > best) { best = score; pick = i; }
            }
            b.PlayHeadless(moves[pick].a, moves[pick].b);
            spent++;
            if (traceOn) trace.AppendLine("  " + spent + ": " + moves[pick].a + "->" + moves[pick].b + " aday=" + moves.Count + "  " + State(b));
        }
        return b.Won ? spent : -1;
    }

    // iki yonu de dener (yalnizca dokulme etkisine bakarak), iyi olani uygular
    static void RotateBest(LUBoard b)
    {
        var snap = b.Take();
        b.Rotate(true); b.SpillBottom();
        float s1 = Score(b);
        b.Restore(snap);
        b.Rotate(false); b.SpillBottom();
        float s2 = Score(b);
        b.Restore(snap);
        b.RotateHeadless(s1 > s2);
    }

    static float Score(LUBoard b)
    {
        if (b.Won) return 1e6f;
        float s = b.Progress() * 1000f;
        int specials = 0;
        foreach (var cell in b.c)
            if (cell.on && cell.box == 0 && cell.p != null && cell.p.sp != LUSpecial.None) specials++;
        s += specials * 12f;
        s += b.rotateMeter * 4f;
        // paketler: en alta yakinlik
        foreach (var g in b.goals)
            if (g.kind == LUGoalKind.Package && !g.Met)
                for (int y = 0; y < b.N; y++)
                    for (int x = 0; x < b.N; x++)
                        if (b.c[x, y].p != null && b.c[x, y].p.pkg) s += (b.N - y) * 30f;   // oyuncu paketin altini temizler
        return s;
    }

    static void Finish()
    {
        running = false;
        Directory.CreateDirectory(Dir);
        File.WriteAllText(Path.Combine(Dir, "bot_sonuc.txt"), string.Join("\n", rows) + "\n", Encoding.UTF8);
        if (verbose) File.WriteAllText(Path.Combine(Dir, "bot_iz.txt"), trace.ToString(), Encoding.UTF8);
        var sb = new StringBuilder();
        sb.AppendLine("// " + DateTime.Now.ToString("yyyy-MM-dd HH:mm") + " LUBot, bolum basina " + games + " oyun");
        foreach (var kv in tuned) sb.AppendLine(kv.Key + "=" + kv.Value);
        File.WriteAllText(Path.Combine(Dir, "bot_tablo.txt"), sb.ToString(), Encoding.UTF8);
        Status("Bitti: " + from + "-" + to + " (" + (int)watch.Elapsed.TotalSeconds + " sn)");
        UnityEngine.Debug.Log("Lokum Ustasi bot bitti: Build/bot_sonuc.txt");
    }

    static void Status(string msg)
    {
        try
        {
            Directory.CreateDirectory(Dir);
            File.WriteAllText(Path.Combine(Dir, "bot_durum.txt"), DateTime.Now.ToString("HH:mm:ss") + " " + msg + "\n", Encoding.UTF8);
        }
        catch { }
    }
}
