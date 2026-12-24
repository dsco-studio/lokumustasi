// Sahne surucusu: gercek oyunu Unity'siz oynatir ve istenen kareleri doker.
// dotnet lu.dll <cikis klasoru> w=1080 h=2340 us=0 as=0 dil=tr bolum=40 "is1; is2; ..."
// isler: bekle S · menu · harita · oyna N · gun · hamle [n] · tas X Y ozel · cevir 1|0 · dolu · kazan · kaybet · dil xx · kare AD · kod Tip.Metod(..) · ac EKRAN · kapat EKRAN · hedef0 · hamleSayi N
using System; using System.Collections.Generic; using System.Globalization; using System.IO; using System.Linq; using System.Reflection; using System.Text; using UnityEngine; using UnityEngine.UI;
public static class Surucu
{
    static readonly CultureInfo IC = CultureInfo.InvariantCulture; static string Cik; static float dt = 1 / 60f; static readonly Dictionary<Texture2D, string> uretilen = new Dictionary<Texture2D, string>(); static int hata; static bool kartYok; static (Vector3, Quaternion)? Kamera_;
    static LUApp A => LUApp.I; static LUBoardView V => LUApp.I.Board;
    public static int Main(string[] a)
    {
        CultureInfo.CurrentCulture = IC; Cik = a[0]; Directory.CreateDirectory(Cik); var sec = a.Skip(1).Where(x => x.Contains('=') && !x.Contains(' ')).ToDictionary(x => x.Split('=')[0], x => x.Split('=')[1]); string isler = a.Skip(1).FirstOrDefault(x => !x.Contains('=') || x.Contains(' ')) ?? "menu; bekle 1; kare a"; float F(string k, float v) => sec.TryGetValue(k, out var s) ? float.Parse(s, IC) : v;
        Resources.Kok = sec.TryGetValue("res", out var rk) ? rk : "/home/claude/lokumustasi/LokumUstasi/Assets/LokumUstasi/Resources"; Boy((int)F("w", 1080), (int)F("h", 2340), F("us", 0), F("as", 0)); UnityEngine.Random.r = new System.Random((int)F("toh", 3)); dt = 1 / F("fps", 60);
        if (F("kart", 0) == 0) { PlayerPrefs.SetInt("lu_tips", -1); } var kg = new GameObject("Main Camera"); kg.tag = "MainCamera"; Camera.main = kg.AddComponent<Camera>(); Directory.CreateDirectory("/tmp/lumini/Assets");
        Dongu.Yerlesim = Yerles.Hepsi; Dongu.Baslat(typeof(LUApp).Assembly); Kayit(sec, F); Dongu.Kare(dt); Dongu.Kare(dt); Kayit(sec, F); A.Menu.Refresh(); if (sec.TryGetValue("dil", out var dl) && dl != LUSave.lang) { LUSave.lang = dl; A.RebuildScreens(); Bekle(1f); }
        foreach (var isi in isler.Split(';').Select(x => x.Trim()).Where(x => x.Length > 0)) { try { Yap(isi); } catch (Exception e) { Console.WriteLine("HATA is '" + isi + "': " + e); hata++; } } return hata;
    }
    static void Boy(int w, int h, float us, float al) { Screen.width = w; Screen.height = h; float k = Math.Max(1920f, 1080f * h / w) / h; Screen.safeArea = new Rect(0, al / k, w, h - (us + al) / k); }
    static void Kayit(Dictionary<string, string> sec, Func<string, float, float> F)
    {
        LUSave.level = (int)F("bolum", 39); LUSave.mapLevel = (int)F("harita", LUSave.level); LUSave.coins = (int)F("altin", 1250); LUSave.stars = (int)F("yildiz", 5); LUSave.winStreak = (int)F("seri", 2); LUSave.tasksDone = (int)F("onarim", 9); LUSave.chest = 2; for (int i = 0; i < LUSave.boosters.Length; i++) LUSave.boosters[i] = (int)F("guc", 3); kartYok = F("kart", 0) == 0; if (kartYok) LUSave.tipsSeen = -1; LUSave.bigText = F("buyuk", 0) > 0; LUSave.calm = F("sakin", 0) > 0; LUApp.Touring = F("tur", 1) > 0;
    }
    static void Bekle(float s) { for (float t = 0; t < s - 1e-4f; t += dt) Dongu.Kare(dt); }
    static object Ozel(object o, string ad, params object[] p) { var m = o.GetType().GetMethods(BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public).First(q => q.Name == ad && q.GetParameters().Length == p.Length); return m.Invoke(o, p); }
    static void Yap(string isi)
    {
        var q = isi.Split(' ', StringSplitOptions.RemoveEmptyEntries); float S(int i, float v = 0) => q.Length > i ? float.Parse(q[i], IC) : v;
        switch (q[0])
        {
            case "bekle": Bekle(S(1, 1)); break;
            case "menu": A.Map.Hide(0); A.Result.Hide(0); A.Hud.Hide(0); if (V.Active) V.End(); A.Menu.Show(0); A.Menu.Refresh(); break;
            case "harita": A.Map.Show(0); break;
            case "oyna": if (kartYok) LUSave.tipsSeen = -1; LUSave.level = (int)S(1, 40) - 1; A.StartLevel(q.Length > 2 ? q.Skip(2).Select(x => (LUSpecial)int.Parse(x)).ToList() : null); Bekle(1.0f); break;
            case "gun": if (kartYok) LUSave.tipsSeen = -1; A.StartDaily(); Bekle(1.0f); break;
            case "hamle": for (int i = 0; i < (int)S(1, 1); i++) { var m = V.B.ValidMoves()[0]; var en = -1; foreach (var x in V.B.ValidMoves()) { var b = new LUBoard(V.Def, 1); b.Restore(V.B.Take()); int n0 = b.Take().nextId; if (!b.PlayHeadless(x.a, x.b)) continue; int s = b.Take().nextId - n0; if (s > en) { en = s; m = x; } } V.TryMove(m.a, m.b); if (q.Length > 2) Bekle(S(2)); else { Bekle(.1f); for (int k = 0; k < 1200 && V.Busy; k++) Dongu.Kare(dt); } } break;
            case "takas": V.TryMove(new Vector2Int((int)S(1), (int)S(2)), new Vector2Int((int)S(3), (int)S(4))); break;
            case "tas": { var c = V.B.c[(int)S(1), (int)S(2)]; if (c.p != null) { c.p.sp = (LUSpecial)(int)S(3); if (c.p.sp == LUSpecial.Rainbow) c.p.color = -1; if (q.Length > 4) c.p.color = (int)S(4); Ozel(V, "Rebuild"); } break; }
            case "dokun": { var c = new Vector2Int((int)S(1), (int)S(2)); Ozel(V, "Tap", c); break; }
            case "sec": Ozel(V, "Tap", new Vector2Int((int)S(1), (int)S(2))); break;
            case "dolu": V.B.rotateMeter = V.B.rotateMax; A.Hud.Refresh(); break;
            case "cevir": V.B.rotateMeter = V.B.rotateMax; V.Rotate(S(1, 1) > 0); break;
            case "hamleSayi": V.B.moves = (int)S(1); A.Hud.Refresh(); LUAtolye.I.Telas(V.B.moves <= 5); break;
            case "kazan": foreach (var g in V.B.goals) g.done = g.need; V.B.moves = (int)S(1, 6); V.StartCoroutine((System.Collections.IEnumerator)Ozel(V, "Settle")); break;
            case "bitir": foreach (var g in V.B.goals) g.done = g.need; V.InputEnabled = false; Ozel(A, "OnLevelEnded", true); break;
            case "kaybet": V.B.moves = 0; V.InputEnabled = false; Ozel(A, "OnLevelEnded", false); break;
            case "ac": Ekran(q[1]).Show(0); break;
            case "kapat": Ekran(q[1]).Hide(0); break;
            case "baslangic": A.StartPanel.Open((int)S(1, 41)); break;
            case "ayar": A.Settings.Open(S(1) > 0); break;
            case "dil": LUSave.lang = q[1]; A.RebuildScreens(); Bekle(1f); break;
            case "boy": Boy((int)S(1), (int)S(2), S(3), S(4)); Bekle(.1f); break;
            case "kod": Kod(isi.Substring(4)); break;
            case "sinir": Sinir(); break;
            case "acilis": A.Menu.Show(0); A.StartCoroutine((System.Collections.IEnumerator)Ozel(A, "BootCover")); break;
            case "poz": Poz(q); break;
            case "gizle": foreach (var g in GameObject.hepsi.ToArray()) if (g.name.StartsWith(q[1]) && g.transform.parent != null && g.transform.parent.gameObject.name == "Ev") g.SetActive(false); break;
            case "zemin": A.UIRoot.gameObject.SetActive(false); LUDunya.I.Kam.backgroundColor = LUUI.Hex(q[1]); break;
            case "bak": foreach (var c in GameObject.hepsi.SelectMany(g => g.par.OfType<LUCirak>()).ToArray()) { c.BakisVar = true; c.Bakis = Vector2.zero; typeof(LUCirak).GetField("kirpT", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(c, 9f); } Bekle(.6f); break;   // herkes oyuncuya bakar, goz kirpmaz
            case "arayuz": A.UIRoot.gameObject.SetActive(S(1) > 0); break;
            case "kamera": { var d = LUDunya.I; const BindingFlags Bf = BindingFlags.Instance | BindingFlags.NonPublic; Kamera_ = (new Vector3(S(5), S(2), -S(3)), Quaternion.Euler(S(1), 0, 0)); typeof(LUDunya).GetField("yer", Bf).SetValue(d, Kamera_.Value.Item1); typeof(LUDunya).GetField("bak", Bf).SetValue(d, Kamera_.Value.Item2); d.Kam.fieldOfView = 2 * Mathf.Atan(S(4)) * Mathf.Rad2Deg; break; }   // egim, goz yuksekligi, uzaklik, yari tan, x
            case "tikla": Tikla(isi.Substring(6).Trim()); break;
            case "kare": Dok(Cik + "/" + q[1]); break;
            default: Console.WriteLine("bilinmeyen is: " + isi); hata++; break;
        }
    }
    // atolyedeki her govdenin ekrandaki kutusu (piksel, ustten): panel, tepsi ve dugmelerle cakisma denetimi
    static void Sinir()
    {
        LUDuzen.Olc(); float P(float Y) => (10 - Y) / LUDuzen.PX; Console.WriteLine($"  panel alti {P(LUDuzen.HudAlt):0} tepsi {P(LUDuzen.TepsiUst):0}-{P(LUDuzen.TepsiAlt):0} dugme ustu {P(LUDuzen.GucUst):0} hucre {LUDuzen.C / LUDuzen.PX:0} px");
        foreach (var g in GameObject.hepsi) { var f = g.GetComponent<MeshFilter>(); var r = g.GetComponent<MeshRenderer>(); if (f == null || r == null || !g.activeInHierarchy || f.sharedMesh == null || f.sharedMesh.vb == null || f.sharedMesh.lv != null || g.name == "Zemin" || g.name == "Efekt") continue; var m = f.sharedMesh; var M = g.transform.localToWorldMatrix; float x0 = 1e9f, x1 = -1e9f, y0 = 1e9f, y1 = -1e9f; for (int i = 0; i < m.nv; i++) { var v = new Vector3(BitConverter.ToSingle(m.vb, i * m.adim), BitConverter.ToSingle(m.vb, i * m.adim + 4), BitConverter.ToSingle(m.vb, i * m.adim + 8)); var q = LUDunya.Ekrana(M.MultiplyPoint3x4(v)); x0 = Math.Min(x0, q.x); x1 = Math.Max(x1, q.x); y0 = Math.Min(y0, q.y); y1 = Math.Max(y1, q.y); }
            Console.WriteLine($"  {(g.name == "Govde" ? g.transform.parent.gameObject.name : g.name),-10} x {x0 / LUDuzen.PX + LUDuzen.CW / 2:0}..{x1 / LUDuzen.PX + LUDuzen.CW / 2:0} y {P(y1):0}..{P(y0):0}"); }
    }
    // tek govde, saydam zemin icin (lk_resim.py): poz model yaw egim olcek x y | cirak ise gov(4) yuz(4) bak(4) kol(4) alet(4) ayak(4) sap(4); cirak degilse yalniz model
    static readonly List<GameObject> pozlar = new List<GameObject>();
    static void Poz(string[] q)
    {
        float F(int i, float v = 0) => q.Length > i ? float.Parse(q[i], IC) : v; A.UIRoot.gameObject.SetActive(false); foreach (var g in pozlar) UnityEngine.Object.Destroy(g); pozlar.Clear(); foreach (var g in GameObject.hepsi.ToArray()) if (g.transform.parent != null && g.transform.parent.gameObject.name == "Dunya" && !g.name.StartsWith("Poz") && g.name != "Gunes") g.SetActive(false);
        var k = LUDunya.I.Kam; LUDunya.I.enabled = false; float eg = F(3); k.transform.rotation = Quaternion.Euler(eg, 0, 0); k.transform.position = new Vector3(F(5), F(6), 0) - k.transform.forward * 24f; k.fieldOfView = 2 * Mathf.Atan(1.6f / 24f) * Mathf.Rad2Deg; k.nearClipPlane = 14; k.farClipPlane = 34; k.cullingMask = ~0; LUDunya.I.Isik(new Vector3(-.46f, .66f, -.60f)); Shader.SetGlobalFloat(Shader.PropertyToID("uZaman"), 1f);
        if (q.Length > 7) { var c = LUCirak.Kur(LUDunya.I.transform, q[1], LUCirak.Is.Dur); c.enabled = false; pozlar.Add(c.gameObject); c.T.localPosition = Vector3.zero; c.T.localRotation = Quaternion.Euler(0, F(2), 0); c.T.localScale = Vector3.one * F(4, 1); var m = c.GetComponentsInChildren<MeshRenderer>()[0].sharedMaterial; string[] ad = { "uGov", "uYuz", "uBak", "uKol", "uAlet", "uAyak", "uSap" }; for (int i = 0; i < 7; i++) m.SetVector(Shader.PropertyToID(ad[i]), new Vector4(F(7 + i * 4), F(8 + i * 4), F(9 + i * 4), F(10 + i * 4))); }
        else { var t = LUModel.Koy(LUDunya.I.transform, q[1]); pozlar.Add(t.gameObject); t.localPosition = Vector3.zero; t.localRotation = Quaternion.Euler(0, F(2), 0); t.localScale = Vector3.one * F(4, 1); }
    }
    static LUScreen Ekran(string ad) => (LUScreen)typeof(LUApp).GetProperty(ad).GetValue(A);
    static void Kod(string s) { int i = s.IndexOf('('); string yol = s.Substring(0, i), arg = s.Substring(i + 1).TrimEnd(')'); var p = yol.Split('.'); object o = null; Type t = typeof(LUApp).Assembly.GetType(p[0]); if (t == null) throw new Exception("tip yok " + p[0]); for (int k = 1; k < p.Length - 1; k++) { const BindingFlags B = BindingFlags.Static | BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public; var f = t.GetField(p[k], B); if (f != null) o = f.GetValue(o); else o = t.GetProperty(p[k], B).GetValue(o); t = o.GetType(); } var ar = arg.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim()).ToArray(); var m = t.GetMethods(BindingFlags.Static | BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public).First(x => x.Name == p[^1] && x.GetParameters().Count(z => !z.HasDefaultValue) <= ar.Length && x.GetParameters().Length >= ar.Length); var pr = m.GetParameters(); var v = pr.Select((z, k) => k < ar.Length ? Cevir(ar[k], z.ParameterType) : z.DefaultValue).ToArray(); var r = m.Invoke(o, v); if (r is System.Collections.IEnumerator e) A.StartCoroutine(e); }
    static object Cevir(string s, Type t) => t == typeof(float) ? float.Parse(s, IC) : t == typeof(int) ? int.Parse(s) : t == typeof(bool) ? s == "1" || s == "true" : t.IsEnum ? Enum.Parse(t, s) : t == typeof(string) ? s : null;
    static void Tikla(string ad) { foreach (var b in GameObject.hepsi.SelectMany(g => g.par.OfType<Button>()).ToArray()) if (b.gameObject.activeInHierarchy && (b.gameObject.name == ad || b.GetComponentsInChildren<Text>().Any(t => t.text.Trim() == ad))) { b.onClick.Invoke(); return; } Console.WriteLine("HATA dugme yok: " + ad); hata++; }

    // ---------------- dokum ----------------
    static string N(float f) => float.IsFinite(f) ? f.ToString("0.#####", IC) : "0"; static string V4(Vector4 v) => $"[{N(v.x)},{N(v.y)},{N(v.z)},{N(v.w)}]"; static string V3(Vector3 v) => $"[{N(v.x)},{N(v.y)},{N(v.z)}]";
    static string Uret(Texture2D t) { if (uretilen.TryGetValue(t, out var y)) return y; y = Cik + "/uret" + uretilen.Count + ".rgba"; using var b = new BinaryWriter(File.Create(y)); b.Write(t.width); b.Write(t.height); for (int j = t.height - 1; j >= 0; j--) for (int i = 0; i < t.width; i++) { var c = t.px[j * t.width + i]; b.Write(c.r); b.Write(c.g); b.Write(c.b); b.Write(c.a); } return uretilen[t] = y; }
    static void Dok(string cik)
    {
        Directory.CreateDirectory(cik); foreach (var f in Directory.GetFiles(cik, "*.bin")) File.Delete(f); var s = new StringBuilder(); var k = Camera.main; s.Append("{\"w\":" + Screen.width + ",\"h\":" + Screen.height + ",\"goz\":" + V3(k.transform.position) + ",\"ileri\":" + V3(k.transform.forward) + ",\"ust\":" + V3(k.transform.up) + ",\"fov\":" + N(k.fieldOfView) + ",\"yakin\":" + N(k.nearClipPlane) + ",\"uzak\":" + N(k.farClipPlane) + ",\"arka\":" + V4((Vector4)k.backgroundColor) + ",\"g\":{" + string.Join(",", Shader.kv.Select(q => "\"" + q.Key + "\":" + V4(q.Value))) + "},\"n\":[");
        var no = new Dictionary<Mesh, int>(); int Orgu(Mesh m) { if (!no.TryGetValue(m, out int j)) { no[m] = j = no.Count; Yaz(cik + "/" + j + ".bin", m); } return j; } var L = new List<string>(); long uc = 0, gu = 0; int ciz = 0, gc = 0; string Mal(Material m) => "\"s\":\"" + m.shader?.name + "\",\"q\":" + (m.renderQueue > 0 ? m.renderQueue : m.shader?.name == "LKSeker" || m.shader?.name == "LKEfekt" || m.shader?.name == "LKCam" ? 3000 : 2000) + ",\"u\":{" + string.Join(",", m.kv.Select(q => "\"" + q.Key + "\":" + V4(q.Value))) + "},\"x\":{" + string.Join(",", m.tx.Where(q => q.Value != null).Select(q => "\"" + q.Key + "\":\"" + ((Texture2D)q.Value).yol + "\"")) + "}";
        if (k.cullingMask != 0) { foreach (var g in GameObject.hepsi) { var r = g.GetComponent<MeshRenderer>(); var f = g.GetComponent<MeshFilter>(); if (r == null || f == null || !r.enabled || !g.activeInHierarchy || f.sharedMesh == null || f.sharedMesh.ni == 0 || r.sharedMaterial == null) continue; var m = f.sharedMesh; bool go = r.shadowCastingMode == UnityEngine.Rendering.ShadowCastingMode.On; uc += m.ni / 3; ciz++; if (go) { gu += m.ni / 3; gc++; } L.Add("{\"m\":" + Orgu(m) + ",\"ad\":\"" + g.name + "\",\"gol\":" + (go ? 1 : 0) + ",\"mt\":[" + string.Join(",", g.transform.localToWorldMatrix.D().Select(N)) + "]," + Mal(r.sharedMaterial) + "}"); }
            if (Graphics.kare == Time.frameCount) foreach (var c in Graphics.l) { uc += c.m.ni / 3 * c.n; ciz++; string d = cik + "/o" + L.Count + ".bin"; using (var b = new BinaryWriter(File.Create(d))) for (int i = 0; i < c.n; i++) { foreach (float f in c.mt[i].D()) b.Write(f); foreach (var ad in new[] { "_Ek", "_Uv", "_Ay", "_Ke" }) { var v = c.rp.matProps != null && c.rp.matProps.d.TryGetValue(ad, out var y) ? y[i] : default; b.Write(v.x); b.Write(v.y); b.Write(v.z); b.Write(v.w); } } L.Add("{\"m\":" + Orgu(c.m) + ",\"ad\":\"ornekli\",\"gol\":0,\"or\":\"" + Path.GetFileName(d) + "\",\"on\":" + c.n + "," + Mal(c.rp.material) + "}"); } }
        s.Append(string.Join(",\n", L)); s.Append("],\"ui\":" + Yerles.Dok(Uret) + "}"); File.WriteAllText(cik + "/sahne.json", s.ToString()); Console.WriteLine($"{Path.GetFileName(cik)}: ucgen {uc} (+golge {gu}) cizim {ciz} (+golge {gc}) arayuz {s.ToString().Split("\"t\":\"").Length - 1}"); foreach (var t in Yerles.Tasma) Console.WriteLine("  TASMA " + t);
    }
    static void Yaz(string y, Mesh m)
    {
        using var b = new BinaryWriter(File.Create(y)); if (m.lv != null) { b.Write(m.nv); b.Write(m.ni); b.Write(28); for (int i = 0; i < m.nv; i++) { var p = m.lv[i]; b.Write(p.x); b.Write(p.y); b.Write(p.z); var c = m.lc[i]; b.Write(c.r); b.Write(c.g); b.Write(c.b); b.Write(c.a); var u = m.lu is List<Vector3> l3 ? l3[i] : (Vector3)((List<Vector2>)m.lu)[i]; b.Write(u.x); b.Write(u.y); b.Write(u.z); } } else { b.Write(m.nv); b.Write(m.ni); b.Write(m.adim); b.Write(m.vb, 0, m.nv * m.adim); } for (int i = 0; i < m.ni; i++) b.Write(m.ix[i]);
    }
}
