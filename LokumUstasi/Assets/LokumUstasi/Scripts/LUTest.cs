using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// WebGL sinama kancasi: yalniz adreste ?test=1 varken kurulur. Disaridaki betik SendMessage("Sinama", "Komut", "bolum 24") ile istedigi
// ekrani acar, oyunu kendi kendine oynatir (diger D&S oyunlariyla ayni duzen). Oyuncu surumunde hic calismaz.
public class LUTest : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot() { if ((Application.absoluteURL ?? "").Contains("test=1")) DontDestroyOnLoad(new GameObject("Sinama").AddComponent<LUTest>().gameObject); }
    static LUApp A => LUApp.I; static LUBoardView V => LUApp.I.Board; LUBoard sim;

    public void Komut(string k)
    {
        var p = k.Split(' '); int n = p.Length > 1 && int.TryParse(p[1], out int q) ? q : 0, m = p.Length > 2 && int.TryParse(p[2], out int r) ? r : 0; string s = p.Length > 1 ? p[1] : "";
        try
        {
            switch (p[0])
            {
                case "temiz": LUApp.Touring = true; LUSave.tipsSeen = -1; Kapat(); break;
                case "seviye": LUSave.level = LUSave.mapLevel = n; A.Menu.Refresh(); break;
                case "altin": LUSave.coins = n; A.Menu.Refresh(); break;
                case "dukkanis": LUSave.tasksDone = n; LUSave.stars = m; break;          // tamamlanan dukkan isi, yildiz
                case "guc": for (int i = 0; i < LUSave.boosters.Length; i++) LUSave.boosters[i] = n; if (V.Active) A.Hud.Refresh(); break;
                case "kapat": Kapat(); break;
                case "ev": Kapat(); A.Hud.Hide(0); if (V.Active) V.End(); A.Menu.Show(0); A.Menu.Refresh(); break;
                case "bolum": Ac(n, (uint)(p.Length > 2 ? m : 7919), p.Length > 3 && p[3] == "1"); break;                                        // bolum <no> [tohum] [1: baslangicta ozel taslar]
                case "oyna": StartCoroutine(Oyna(Mathf.Max(1, n))); break;
#if UNITY_EDITOR || UNITY_WEBGL
                case "bitir": V.FinishDebug(); break;
#endif
                case "pencere": Pencere(s, n); break;
                case "dil": LUSave.lang = s; A.RebuildScreens(); break;
                case "buyuk": LUSave.bigText = n == 1; A.RebuildScreens(); break;
                case "kenar": LUKenar.DenemeUst = n / 1000f; LUKenar.DenemeAlt = m / 1000f; break;                                                // centik ve alt cizgi payi (binde)
                case "arayuz": foreach (var c in FindObjectsByType<Canvas>(FindObjectsInactive.Include, FindObjectsSortMode.None)) if (c.isRootCanvas) c.enabled = n == 1; break;
                case "durum": Debug.Log("DURUM|" + (V.Active ? "bolum hamle " + V.B.moves + " mesgul " + V.Busy : "ev")); break;
                case "say": Say(); break;
                case "tasma": LUDenet.Yap(s); break;                                      // tasma <ekran adi>: yazi tasmasi ve ust uste binen yazi (konsola TASMA| / BINME|)
                default: Debug.Log("KOMUT?|" + k); break;
            }
        }
        catch (Exception e) { Debug.Log("KOMUT_HATA|" + k + "|" + e); }
    }
    static void Kapat() { A.Map.Hide(0); A.Dukkan.Hide(0); A.Carsi.Hide(0); A.Result.Hide(0); A.StartPanel.Hide(0); A.Settings.Hide(0); A.Gift.Hide(0); A.Gunluk.Hide(0); A.Senlik.Hide(0); A.Rozet.Hide(0); A.Card.CloseNow(); }
    void Ac(int no, uint tohum, bool ozel)
    {
        Kapat(); A.Menu.Hide(0); if (V.Active) V.End(); var d = LULevels.Get(no); d.startSpecials = 0; d.startBoosters = ozel ? new List<LUSpecial> { LUSpecial.LineH, LUSpecial.LineV, LUSpecial.Bomb, LUSpecial.Spoon, LUSpecial.Rainbow } : null; LUBonus.AttemptStarted(); V.Begin(d, tohum); A.Hud.Show(0); A.Hud.SetupLevel(); A.RefreshInput(); sim = null;
    }
    static void Pencere(string ad, int n)
    {
        switch (ad)
        {
            case "harita": A.Map.Show(0); break; case "dukkan": A.Dukkan.Show(0); break; case "carsi": A.Carsi.Show(0); break; case "baslangic": A.StartPanel.Open(LUSave.level + 1); break; case "ayarlar": A.Settings.Open(false); break; case "mola": A.Settings.Open(true); break;
            case "hediye": A.Gift.Show(0); break; case "gunluk": A.Gunluk.Ac(); break; case "senlik": A.Senlik.Show(0); break; case "rozet": A.Rozet.Show(0); break; case "kaybetti": V.B.moves = 0; A.Result.OpenLose(); break;
            default: Debug.Log("KOMUT?|pencere " + ad); break;
        }
    }
    // en cok tatli patlatan hamle
    IEnumerator Oyna(int adet)
    {
        for (int i = 0; i < adet && V.Active && V.B.moves > 0; i++)
        {
            for (float w = 0; w < 14f && V.Busy; w += Time.unscaledDeltaTime) yield return null;
            var snap = V.B.Take(); if (sim == null || sim.N != V.B.N) sim = new LUBoard(LULevels.Get(LUSave.level + 1), 1); int en = -1; Vector2Int a = default, b = default;
            foreach (var m in V.B.ValidMoves()) { sim.Restore(snap); if (!sim.PlayHeadless(m.a, m.b)) continue; int s = sim.Take().nextId - snap.nextId; if (s > en) { en = s; a = m.a; b = m.b; } }
            if (en < 0) yield break; V.TryMove(a, b); yield return null;
        }
    }
    static void Say() { long u = 0; int r = 0; foreach (var m in FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None)) { if (!m.enabled || !m.gameObject.activeInHierarchy) continue; var f = m.GetComponent<MeshFilter>(); if (f == null || f.sharedMesh == null) continue; r++; u += f.sharedMesh.GetIndexCount(0) / 3; } Debug.Log("SAY|cizici " + r + "|ucgen " + u + "|orgu " + Resources.FindObjectsOfTypeAll<Mesh>().Length + "|doku " + Resources.FindObjectsOfTypeAll<Texture2D>().Length); }
}

// Centik ve ev cubugu: butun ekranlar olcuyu buradan okur. Deneme: LUTest "kenar 69 40"; oyuncu surumunde hep gercek guvenli alan.
public static class LUKenar
{
    public static float DenemeUst, DenemeAlt;
    public static Rect Alan => DenemeUst <= 0 && DenemeAlt <= 0 ? Screen.safeArea : new Rect(0, DenemeAlt * Screen.height, Screen.width, Screen.height * (1 - DenemeUst - DenemeAlt));
}

// Yazi denetimi: kutusuna sigmayan (TASMA) ve birbirinin uzerine binen (BINME) yazilari konsola yazar. Diger D&S oyunlariyla ayni olcut.
public static class LUDenet
{
    static readonly HashSet<string> gorulen = new HashSet<string>();
    static string Yol(Transform t) { string p = t.name; for (int i = 0; i < 4 && t.parent != null; i++) { t = t.parent; p = t.name + "/" + p; } return p; }
    static Transform Kok(Transform t) { var s = t.GetComponentInParent<LUScreen>(); return s != null ? s.transform : t.root; }
    static bool Gorunur(Text t)
    {
        if (!t.isActiveAndEnabled || string.IsNullOrEmpty(t.text) || t.color.a < .05f || t.canvasRenderer.cull) return false;
        foreach (var g in t.GetComponentsInParent<CanvasGroup>()) if (g.alpha < .05f) return false; return true;
    }
    public static void Yap(string ekran)
    {
        string dil = LUSave.lang + (LUSave.bigText ? "B" : ""); var L = new List<KeyValuePair<Text, Rect>>(); var gen = new TextGenerator(); int say = 0;
        foreach (var t in UnityEngine.Object.FindObjectsByType<Text>(FindObjectsSortMode.None))
        {
            if (!Gorunur(t)) continue; var r = t.rectTransform.rect; if (r.width < 4) continue; string neden = null; float pp = Mathf.Max(.0001f, t.pixelsPerUnit);
            if (t.resizeTextForBestFit)
            {
                gen.Populate(t.text, t.GetGenerationSettings(r.size)); int g = 0, ge = 0; foreach (char c in t.text) if (c != ' ' && c != '\n') ge++; for (int i = 0; i < gen.characterCountVisible && i < t.text.Length; i++) if (t.text[i] != ' ' && t.text[i] != '\n') g++; if (g < ge) neden = "kesik " + g + "/" + ge;
            }
            else
            {
                var s = t.GetGenerationSettings(r.size); s.verticalOverflow = VerticalWrapMode.Overflow; bool tek = t.horizontalOverflow == HorizontalWrapMode.Overflow;
                if (tek) { float w = gen.GetPreferredWidth(t.text, s) / pp; if (w > r.width * 1.06f + 6) neden = "en " + Mathf.RoundToInt(w); }
                else
                {
                    s.horizontalOverflow = HorizontalWrapMode.Wrap; gen.Populate(t.text, s); float lh = t.fontSize * t.lineSpacing * 1.32f; int kap = Mathf.Max(1, Mathf.FloorToInt((r.height + t.fontSize * .45f) / lh)); if (gen.lineCount > kap) neden = gen.lineCount + "/" + kap;
                    else { var o = t.GetGenerationSettings(r.size); o.horizontalOverflow = HorizontalWrapMode.Overflow; foreach (var k in t.text.Split(' ', '\n')) { if (k.Length < 2) continue; if (gen.GetPreferredWidth(k, o) / pp > r.width * 1.02f) { neden = "kelime:" + k; break; } } }
                }
            }
            if (neden != null && gorulen.Add(dil + "|" + Yol(t.transform) + "|" + t.text)) { say++; Debug.Log("TASMA|" + dil + "|" + ekran + "|" + Yol(t.transform) + "|" + neden + "|" + t.fontSize + "|" + Mathf.RoundToInt(r.width) + "x" + Mathf.RoundToInt(r.height) + "|" + t.text.Replace("\n", "/")); }
            var v = t.cachedTextGenerator.verts; if (v == null || v.Count < 4) continue; float x0 = 1e9f, y0 = 1e9f, x1 = -1e9f, y1 = -1e9f;
            for (int i = 0; i < v.Count; i++) { var w = t.transform.TransformPoint(v[i].position / pp); x0 = Mathf.Min(x0, w.x); x1 = Mathf.Max(x1, w.x); y0 = Mathf.Min(y0, w.y); y1 = Mathf.Max(y1, w.y); }
            if (x1 - x0 > .5f && y1 - y0 > .5f) L.Add(new KeyValuePair<Text, Rect>(t, Rect.MinMaxRect(x0, y0, x1, y1)));
        }
        for (int a = 0; a < L.Count; a++) for (int b = a + 1; b < L.Count; b++)
        {
            Rect A = L[a].Value, B = L[b].Value; float ix = Mathf.Min(A.xMax, B.xMax) - Mathf.Max(A.xMin, B.xMin), iy = Mathf.Min(A.yMax, B.yMax) - Mathf.Max(A.yMin, B.yMin); if (ix <= 0 || iy <= 0 || ix * iy < Mathf.Min(A.width * A.height, B.width * B.height) * .12f || Kok(L[a].Key.transform) != Kok(L[b].Key.transform)) continue;
            if (gorulen.Add("B|" + dil + "|" + Yol(L[a].Key.transform) + "|" + Yol(L[b].Key.transform))) { say++; Debug.Log("BINME|" + dil + "|" + ekran + "|" + L[a].Key.text.Replace("\n", " ") + " <> " + L[b].Key.text.Replace("\n", " ") + "|" + Yol(L[a].Key.transform)); }
        }
        Debug.Log("DENET|" + dil + "|" + ekran + "|" + say);
    }
}
