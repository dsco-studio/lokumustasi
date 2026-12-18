#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;

// Tanitim videosu ve magaza goruntuleri icin cekim (yalniz Editor). Play'de V: oyunu kendi kendine oynatir, her sahneyi
// kare kare Build/cekim/<dil>/<sahne>/ altina yazar (000000.jpg..., kareler.txt = saniyeler, ses.txt = calan sesler).
// Kayit dondurulur; cekim bitince Play'i kapat. Kurgu: magaza/araclar/.
public class LUCekim : MonoBehaviour
{
    const int W = 1080, H = 2340;
    LUApp A => LUApp.I;
    LUBoardView V => LUApp.I.Board;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot() { DontDestroyOnLoad(new GameObject("Cekim").AddComponent<LUCekim>().gameObject); }

    bool running;
    void Update()
    {
        var k = UnityEngine.InputSystem.Keyboard.current;
        if (k != null && k.vKey.wasPressedThisFrame && !running && A != null) StartCoroutine(Run());
    }

    // ---------- Kayit ----------
    static string Root => Path.Combine(Application.dataPath, "../Build/cekim");
    string lang, dir; bool rec; int frame, waiting, dropped; float t0;
    readonly List<string> times = new List<string>(), sounds = new List<string>();
    RenderTexture rt;
    static string F(float f) => f.ToString("0.0000", CultureInfo.InvariantCulture);

    void Heard(string clip, float vol, float pitch) { if (rec) sounds.Add(F(Time.realtimeSinceStartup - t0) + "|" + clip + "|" + F(vol) + "|" + F(pitch)); }

    void Begin(string scene)
    {
        dir = Path.Combine(Root, lang, scene);
        Directory.CreateDirectory(dir);
        foreach (var f in Directory.GetFiles(dir)) File.Delete(f);
        times.Clear(); sounds.Clear(); frame = 0; t0 = Time.realtimeSinceStartup; rec = true;
    }
    IEnumerator Cut()
    {
        rec = false;
        while (waiting > 0) yield return null;
        File.WriteAllLines(Path.Combine(dir, "kareler.txt"), times);
        File.WriteAllLines(Path.Combine(dir, "ses.txt"), sounds);
    }
    IEnumerator Recorder()
    {
        var eof = new WaitForEndOfFrame();
        while (running)
        {
            yield return eof;
            if (!rec) continue;
            if (waiting > 45) { dropped++; continue; }
            if (rt == null) rt = new RenderTexture(W, H, 0, GraphicsFormat.R8G8B8A8_SRGB);
            ScreenCapture.CaptureScreenshotIntoRenderTexture(rt);
            string file = Path.Combine(dir, (frame++).ToString("000000") + ".jpg");
            times.Add(F(Time.realtimeSinceStartup - t0));
            Interlocked.Increment(ref waiting);
            AsyncGPUReadback.Request(rt, 0, GraphicsFormat.R8G8B8A8_SRGB, r =>
            {
                if (r.hasError) { Interlocked.Decrement(ref waiting); return; }
                var raw = r.GetData<byte>().ToArray();
                ThreadPool.QueueUserWorkItem(_ =>
                {
                    try { File.WriteAllBytes(file, ImageConversion.EncodeArrayToJPG(raw, GraphicsFormat.R8G8B8A8_SRGB, W, H, 0, 90)); }
                    finally { Interlocked.Decrement(ref waiting); }
                });
            });
        }
    }

    // ---------- Oynatma ----------
    LUBoard sim;
    static int NextId(LUBoard b) => b.Take().nextId;

    // en cok patlama getiren hamle
    (Vector2Int a, Vector2Int b, int score) Best(LUBoard from, LULevelDef def, bool wantSpecial)
    {
        var snap = from.Take();
        if (sim == null || sim.N != from.N) sim = new LUBoard(def, 1);
        (Vector2Int, Vector2Int, int) best = (default, default, -1);
        foreach (var m in from.ValidMoves())
        {
            sim.Restore(snap);
            bool sp = from.c[m.a.x, m.a.y].p.sp != LUSpecial.None && from.c[m.b.x, m.b.y].p.sp != LUSpecial.None;
            if (!sim.PlayHeadless(m.a, m.b)) continue;
            int s = NextId(sim) - snap.nextId;
            if (wantSpecial && sp) s += 60;
            if (s > best.Item3) best = (m.a, m.b, s);
        }
        return best;
    }

    // bir cok tohum denenir, hamleleri en gosterisli olan secilir
    uint Seed(Func<LULevelDef> make, int moves, bool wantSpecial, int tries)
    {
        uint bestSeed = 1; int bestScore = -1; sim = null;
        for (uint i = 1; i <= tries; i++)
        {
            var def = make(); var b = new LUBoard(def, i * 7919u); int sum = 0;
            for (int m = 0; m < moves; m++)
            {
                var mv = Best(b, def, wantSpecial); if (mv.score < 0) break;
                int before = NextId(b); b.PlayHeadless(mv.a, mv.b); sum += Mathf.Min(70, NextId(b) - before);
            }
            if (sum > bestScore) { bestScore = sum; bestSeed = i * 7919u; }
        }
        sim = null;
        return bestSeed;
    }

    LULevelDef Def(int level, int moves, LUSpecial[] sp, params int[] needs)
    {
        var d = LULevels.Get(level); d.moves = moves; d.startSpecials = 0; d.startBoosters = sp == null ? null : new List<LUSpecial>(sp);
        for (int i = 0; i < d.goals.Count && i < needs.Length; i++) if (needs[i] > 0) d.goals[i].need = needs[i];
        return d;
    }

    void Open(LULevelDef d, uint seed)
    {
        A.Menu.Hide(0); A.Map.Hide(0); A.Dukkan.Hide(0); A.Result.Hide(0); A.Gift.Hide(0);
        if (V.Active) V.End();
        V.Begin(d, seed); A.Hud.Show(0); A.Hud.SetupLevel(); A.RefreshInput(); sim = null;
    }
    void Close() { A.Result.Hide(0); A.Hud.Hide(0); if (V.Active) V.End(); }

    IEnumerator Settle(float extra = 0.12f)
    {
        yield return null;
        for (float w = 0; w < 14f && V.Busy; w += Time.unscaledDeltaTime) yield return null;
        yield return new WaitForSecondsRealtime(extra);
    }
    IEnumerator Moves(LULevelDef d, int n, bool wantSpecial)
    {
        for (int i = 0; i < n && V.Active && V.B.moves > 0; i++)
        {
            var m = Best(V.B, d, wantSpecial); if (m.score < 0) yield break;
            V.TryMove(m.a, m.b); yield return Settle();
        }
    }

    IEnumerator Scene(string name, int level, LUSpecial[] sp, int moves, bool wantSpecial, int tries, params int[] needs)
    {
        Func<LULevelDef> make = () => Def(level, 24, sp, needs);
        uint seed = Seed(make, moves, wantSpecial, tries);
        var d = make(); Open(d, seed); yield return new WaitForSecondsRealtime(0.8f);
        Begin(name); yield return new WaitForSecondsRealtime(0.35f);
        yield return Moves(d, moves, wantSpecial);
        yield return new WaitForSecondsRealtime(0.3f); yield return Cut(); Close();
    }

    IEnumerator Spin(string name, int level, uint salt, LUSpecial[] sp, params int[] needs)
    {
        // hangi tohumda cevirince en cok tatli patliyor?
        uint bestSeed = 1; int best = -1; bool cw = true;
        for (uint i = 1; i <= 160; i++)
        {
            var dd = Def(level, 24, sp, needs); var b = new LUBoard(dd, i * salt); var snap = b.Take();
            for (int k = 0; k < 2; k++) { b.Restore(snap); int n0 = NextId(b); b.RotateHeadless(k == 0); int s = NextId(b) - n0; if (s > best && s < 110) { best = s; bestSeed = i * salt; cw = k == 0; } }
        }
        var d = Def(level, 24, sp, needs); Open(d, bestSeed); V.B.rotateMeter = V.B.rotateMax; A.Hud.Refresh();
        yield return new WaitForSecondsRealtime(1.2f);
        Begin(name); yield return new WaitForSecondsRealtime(0.5f);
        A.Hud.ShowRotatePopupDebug(); yield return new WaitForSecondsRealtime(0.9f);
        V.Rotate(cw); A.Hud.Refresh(); yield return Settle(0.5f);
        yield return Cut(); Close();
    }

    IEnumerator Run()
    {
        running = true; LUApp.Touring = true; LUSave.Freeze(); LUSave.tipsSeen = -1; LUSave.winStreak = 0;
        QualitySettings.vSyncCount = 0; Application.targetFrameRate = 30;
        UnityEditor.PlayModeWindow.SetCustomRenderingResolution(W, H, "LU test");
        LUAudio.Heard += Heard; StartCoroutine(Recorder());
        string home = LUSave.lang;
        const LUSpecial LH = LUSpecial.LineH, LV = LUSpecial.LineV, BO = LUSpecial.Bomb, SP = LUSpecial.Spoon, RA = LUSpecial.Rainbow;
        // Build/cekim/diller.txt varsa yalniz oradaki diller cekilir (or. "en"); yoksa tr ve en
        string[] langs = { "tr", "en" };
        string dl = Path.Combine(Root, "diller.txt");
        if (File.Exists(dl)) langs = File.ReadAllText(dl).Split(new[] { ',', ' ', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
        foreach (var l in langs)
        {
            lang = l;
            if (LUSave.lang != l) { LUSave.lang = l; A.RebuildScreens(); yield return new WaitForSecondsRealtime(1.5f); }
            LUSave.coins = 1250; LUSave.stars = 5; LUSave.chest = 2;
            for (int i = 0; i < LUSave.boosters.Length; i++) LUSave.boosters[i] = 3;

            yield return Scene("a_patlama", 40, new[] { LH, LV, BO, SP, SP, BO, RA }, 6, false, 50, 88, 76, 64);
            yield return Scene("b_birlesim", 30, new[] { LH, LV, BO, BO, SP, SP, RA, RA, LH, LV, BO, RA }, 5, true, 50, 96, 88, 72);
            yield return Spin("c_cevir", 40, 104729u, new[] { LH, BO, SP, LV }, 88, 76, 64);
            yield return Spin("c_cevir2", 77, 15485863u, new[] { LH, BO, SP }, 88, 76, 64);
            foreach (int lv in new[] { 6, 37, 61, 97, 133, 181, 229, 289, 349 })
                yield return Scene("d_" + lv.ToString("000"), lv, new[] { LH, BO, SP }, 3, false, 24);

            // harita
            LUSave.level = LUSave.mapLevel = 500; LUSave.tasksDone = 48; A.Menu.Show(0); A.Map.Show(0); A.Map.ScrollDebug(0.085f);
            yield return new WaitForSecondsRealtime(1.5f); Begin("e_harita");
            for (float t = 0; t < 6f; t += Time.unscaledDeltaTime) { A.Map.ScrollDebug(Mathf.Lerp(0.085f, 0.185f, Mathf.SmoothStep(0, 1, t / 6f))); yield return null; }
            yield return Cut();
            LUSave.level = 79; LUSave.mapLevel = 78; LUSave.stars = 4; LUSave.tasksDone = LUDukkanData.DoneBy(76); A.Map.Show(0);
            Begin("e_yuru"); yield return new WaitForSecondsRealtime(4.5f); yield return Cut(); A.Map.Hide(0);

            // dukkan: her bolge bostan doluya
            foreach (int a in new[] { 0, 1, 2, 3, 6, 7 })
            {
                LUSave.tasksDone = a * LUDukkanData.TasksPerArea; LUSave.stars = 120; A.Dukkan.Show(0); yield return new WaitForSecondsRealtime(1f);
                Begin("f_dukkan" + a); yield return new WaitForSecondsRealtime(0.3f);
                for (int i = 0; i < LUDukkanData.TasksPerArea; i++) { A.Dukkan.TapNextDebug(); yield return new WaitForSecondsRealtime(i == 5 ? 3.2f : 0.95f); }
                yield return Cut(); A.Dukkan.Hide(0); yield return new WaitForSecondsRealtime(0.2f);
            }

            // solen ve odul
            LUSave.level = LUSave.mapLevel = 15; LUSave.coins = 1250; LUSave.stars = 4; LUSave.chest = 5; LUSave.winStreak = 2;
            { var d = Def(16, 12, new[] { LH, BO }); Open(d, 4242u); yield return new WaitForSecondsRealtime(0.8f); Begin("g_solen"); yield return new WaitForSecondsRealtime(0.4f); V.FinishDebug();
              for (float t = 0; t < 16f && !A.Result.Visible; t += Time.unscaledDeltaTime) yield return null;
              yield return new WaitForSecondsRealtime(6.5f); yield return Cut(); Close(); }

            LUSave.level = 8; LUSave.mapLevel = 8; LUSave.tasksDone = 5; LUSave.stars = 5; LUSave.winStreak = 3; A.Menu.Show(0); A.Menu.Refresh(); yield return new WaitForSecondsRealtime(0.8f);
            Begin("h_menu"); yield return new WaitForSecondsRealtime(3f); yield return Cut();
            LUSave.giftDay = 0; LUSave.giftCount = 6; A.Gift.Show(0); yield return new WaitForSecondsRealtime(0.8f);
            Begin("i_hediye"); yield return new WaitForSecondsRealtime(0.8f); A.Gift.ClaimDebug(); yield return new WaitForSecondsRealtime(3f); yield return Cut(); A.Gift.Hide(0);
        }
        LUSave.lang = home; LUAudio.Heard -= Heard; running = false;
        File.WriteAllText(Path.Combine(Root, "bitti.txt"), DateTime.Now + "  atlanan kare " + dropped);
        A.Toast("Çekim bitti, Play'i kapat", 30f);
    }
}
#endif
