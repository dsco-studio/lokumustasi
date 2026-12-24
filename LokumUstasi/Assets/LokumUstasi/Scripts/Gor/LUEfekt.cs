using System.Collections.Generic;
using UnityEngine;

// 2.0 parcaciklari: tek dinamik orgu, atlas Resources/Doku/parca (Araclar/art3/lk_doku.py). Dunya konumunda dogar, kameraya bakar.
// Sakin hareket acikken sayilar yariya iner. Hicbir parcacik yokken cizim de yapilmaz.
public class LUEfekt : MonoBehaviour
{
    public static LUEfekt I;
    public enum Goz { Nokta, Halka, Toz, Pirilti, Kagit, Yildiz, Altin, Damla, Kalp, Kup, Yaprak, Cizgi, Isik, Buhar, Kirik, Fistik }
    public enum Tur { Kamera, Yer, Uzan }
    struct P { public Vector3 p, v, g; public float t, omur, boy, boy2, aci, don, sur, sal, taban; public Color c; public byte goz, tur; }
    readonly List<P> l = new List<P>(900); Mesh m; MeshRenderer cizer; Camera cam; bool bos = true;
    readonly List<Vector3> v1 = new List<Vector3>(3600); readonly List<Color32> c1 = new List<Color32>(3600); readonly List<Vector3> u1 = new List<Vector3>(3600); readonly List<int> i1 = new List<int>(5400);
    const int Cok = 900;

    public static void Kur(Transform ust, Camera k)
    {
        var t = LUModel.Bos("Parcaciklar", ust); I = t.gameObject.AddComponent<LUEfekt>(); I.cam = k; I.m = new Mesh { name = "Parca" }; I.m.MarkDynamic();
        var mal = LUModel.Malzeme("LKEfekt", 3100); mal.SetTexture("tParca", LUModel.Doku("parca")); I.cizer = LUModel.Koy(t, "Orgu", I.m, mal, false); I.cizer.receiveShadows = false; I.cizer.enabled = false;
    }
    static float R(float a, float b) => Random.Range(a, b);
    static int Say(int n) => LUSave.calm ? (n + 1) / 2 : n;
    public static void Temizle() { if (I != null) I.l.Clear(); }
    static Vector3 Yatay(float a, float h) => new Vector3(Mathf.Cos(a) * h, 0, Mathf.Sin(a) * h);

    public static void At(Vector3 p, Vector3 v, Goz g, float boy, float boy2, float omur, Color c, float agir = 0, float don = 0, float sur = 0, float sal = 0, Tur tur = Tur.Kamera, float aci = -999, float taban = -99)
    {
        if (I == null || I.l.Count >= Cok) return; I.l.Add(new P { p = p, v = v, g = new Vector3(0, -9.8f * agir, 0), goz = (byte)g, tur = (byte)tur, boy = boy, boy2 = boy2, omur = omur, c = c, don = don, sur = sur, sal = sal, taban = taban, aci = aci > -900 ? aci : don != 0 ? R(0, 360) : 0 });
    }

    // yumusak pudra bulutu
    public static void Pudra(Vector3 p, float o, int n, Color c) { n = Say(n); for (int i = 0; i < n; i++) { float a = (i + R(0, 1)) * 6.283f / n; At(p + Yatay(a, .22f * o), Yatay(a, R(.35f, 1.0f) * o) + Vector3.up * R(.15f, .7f) * o, Goz.Toz, .38f * o, R(.80f, 1.15f) * o, R(.38f, .62f), c, 0, R(-50, 50), 2.8f); } }
    // tas yere oturunca kenarlarindan kalkan ince toz
    public static void Konma(Vector3 p, float o) { int n = Say(4); for (int i = 0; i < n; i++) { float a = (i + R(0, 1)) * 6.283f / n; At(p + Yatay(a, .36f * o), Yatay(a, R(.4f, .8f) * o) + Vector3.up * .12f, Goz.Toz, .16f * o, .40f * o, R(.24f, .36f), new Color(1, .98f, .96f, .34f), 0, 0, 3f); } }
    // sekerleme patlayinca: pudra + kendi renginde kirinti + pirilti
    public static void Patla(Vector3 p, Color c, float o, int zincir)
    {
        Pudra(p, .80f * o, 3, new Color(1, .985f, .97f, .62f)); var a1 = Color.Lerp(c, Color.white, .22f); int n = Say(5 + Mathf.Min(zincir, 4));
        for (int i = 0; i < n; i++) { float a = (i + R(-.3f, .3f)) * 6.283f / n, h = R(1.3f, 2.9f) * o; At(p, Yatay(a, h) + Vector3.up * R(1.8f, 3.8f) * o, i % 4 == 3 ? Goz.Pirilti : Goz.Kirik, i % 4 == 3 ? .46f * o : R(.13f, .25f) * o, .05f * o, R(.42f, .72f), i % 4 == 3 ? Color.Lerp(a1, Color.white, .6f) : Color.Lerp(c, a1, R(0, 1)), .95f, R(-420, 420), .9f); }
        if (zincir > 1 || Random.value < .35f) { float a = R(0, 6.283f); At(p + Vector3.up * .2f * o, Yatay(a, R(1.4f, 2.6f) * o) + Vector3.up * R(2.6f, 3.8f) * o, Goz.Kup, .22f * o, .13f * o, .62f, Color.white, .95f, R(-420, 420), .6f); }
    }
    // kutu, sandik, semaver.. kirilinca
    public static void Kirik(Vector3 p, Color c, float o, int n) { n = Say(n); for (int i = 0; i < n; i++) { float a = R(0, 6.283f), h = R(.9f, 2.8f) * o; At(p + Vector3.up * .15f * o, Yatay(a, h) + Vector3.up * R(2.0f, 4.4f) * o, Goz.Kirik, R(.16f, .34f) * o, .10f * o, R(.5f, .85f), Color.Lerp(c, Color.white, R(-.1f, .35f)), 1.15f, R(-460, 460), .5f); } Pudra(p, o, 2, new Color(1, .97f, .92f, .40f)); }
    public static void Yildizlar(Vector3 p, float o, int n) { n = Say(n); for (int i = 0; i < n; i++) { float a = (i + R(-.3f, .3f)) * 6.283f / n; At(p, Yatay(a, R(1.4f, 2.8f) * o) + Vector3.up * R(1.6f, 3.4f) * o, i % 2 == 0 ? Goz.Yildiz : Goz.Pirilti, R(.26f, .42f) * o, .05f, R(.5f, .85f), Color.white, .8f, R(-280, 280), 1.2f); } }
    public static void Pirilti(Vector3 p, float o) => At(p, Vector3.zero, Goz.Pirilti, .05f * o, .62f * o, .55f, new Color(1, 1, .94f, .95f), 0, R(-90, 90), 0, 0, Tur.Kamera, R(0, 45));
    public static void Isik(Vector3 p, float boy, Color c, float omur) => At(p, Vector3.zero, Goz.Isik, boy * .55f, boy, omur, c);
    public static void Halka(Vector3 p, float boy, Color c, float omur) => At(p, Vector3.zero, Goz.Halka, boy * .25f, boy, omur, c, 0, 0, 0, 0, Tur.Yer);
    public static void Damla(Vector3 p, Vector3 v, float o, Color c) => At(p, v, Goz.Damla, .20f * o, .16f * o, R(.45f, .7f), c, .9f, 0, 0, 0, Tur.Uzan);
    public static void Buhar(Vector3 p, float o) => At(p + new Vector3(R(-.25f, .25f), 0, R(-.2f, .2f)) * o, new Vector3(R(-.10f, .10f), R(.55f, .85f), .12f) * o, Goz.Buhar, .55f * o, R(1.3f, 1.8f) * o, R(1.6f, 2.4f), new Color(1, 1, 1, .20f), 0, R(-18, 18), 0, .25f);
    public static void Kalp(Vector3 p, float o) => At(p, new Vector3(R(-.3f, .3f), R(.9f, 1.4f), 0) * o, Goz.Kalp, .14f * o, R(.28f, .40f) * o, R(.8f, 1.2f), LUUI.Hex("F2487F"), 0, 0, .5f, .5f, Tur.Kamera, R(-14, 14));
    static readonly string[] KR = { "F2487F", "FFC81F", "27C2B4", "7CCB2F", "F47A22", "FFFFFF", "5F93CC" };
    // kagit ve seker yagmuru: ekranin onunde, asagidan yukari firlar (merkez: dunyada nokta, k: birim boyu)
    public static void Konfeti(Vector3 merkez, float en, int n, float k)
    {
        if (I == null) return; if (LUSave.calm) n = Mathf.Max(8, n / 4); var y = I.cam.transform.up; var g = y * -9f * k;
        for (int i = 0; i < n && I.l.Count < Cok; i++) { float a = R(62, 118) * Mathf.Deg2Rad, h = R(8.5f, 17f) * k; var gz = i % 8 == 0 ? Goz.Yildiz : i % 9 == 0 ? Goz.Yaprak : i % 7 == 0 ? Goz.Kup : Goz.Kagit; I.l.Add(new P { p = merkez + (Vector3.right * R(-en, en) * .5f + y * R(-.4f, .4f)) * k, v = (Vector3.right * Mathf.Cos(a) * .7f + y * Mathf.Sin(a)) * h, g = g, goz = (byte)gz, boy = R(.24f, .42f) * k, boy2 = .24f * k, omur = R(1.8f, 3.0f), c = gz == Goz.Yildiz || gz == Goz.Kup ? Color.white : LUUI.Hex(KR[Random.Range(0, KR.Length)]), don = R(-460, 460), sur = .95f, aci = R(0, 360), taban = -99 }); }
    }

    void LateUpdate()
    {
        if (l.Count == 0) { if (!bos) { bos = true; m.Clear(true); cizer.enabled = false; } return; }
        float dt = Mathf.Min(Time.deltaTime, .05f); v1.Clear(); c1.Clear(); u1.Clear(); i1.Clear(); Vector3 X = cam.transform.right, Y = cam.transform.up;
        for (int i = l.Count - 1; i >= 0; i--)
        {
            var p = l[i]; p.t += dt; if (p.t >= p.omur) { l[i] = l[l.Count - 1]; l.RemoveAt(l.Count - 1); continue; }
            float k = p.t / p.omur; p.v += p.g * dt; if (p.sur > 0) p.v *= Mathf.Max(0, 1 - p.sur * dt); p.p += p.v * dt; if (p.taban > -90 && p.p.y < p.taban) { p.p.y = p.taban; p.v = Vector3.zero; } if (p.sal > 0) p.p.x += Mathf.Sin(p.t * 3.1f + i * 1.7f) * p.sal * dt; p.aci += p.don * dt; l[i] = p;
            bool isik = p.goz == (byte)Goz.Isik || p.goz == (byte)Goz.Halka, duman = p.goz == (byte)Goz.Toz || p.goz == (byte)Goz.Buhar; float b = Mathf.Lerp(p.boy, p.boy2, isik || duman ? 1 - (1 - k) * (1 - k) : k); var c = p.c;
            c.a *= p.goz == (byte)Goz.Pirilti && p.v == Vector3.zero ? Mathf.Sin(k * Mathf.PI) : isik ? 1 - k : Mathf.Clamp01((1 - k) * (duman ? 1.5f : 3.2f)) * Mathf.Clamp01(k * (p.goz == (byte)Goz.Buhar ? 4 : 14) + .05f);
            Vector3 x, y; if (p.tur == (byte)Tur.Yer) { x = Vector3.right; y = Vector3.forward * 1.1547f; }
            else if (p.tur == (byte)Tur.Uzan && p.v.sqrMagnitude > .01f) { var d = new Vector2(Vector3.Dot(p.v, X), Vector3.Dot(p.v, Y)); float h = d.magnitude; if (h < .01f) { x = X; y = Y; } else { d /= h; y = X * d.x + Y * d.y; x = X * d.y - Y * d.x; y *= 1 + Mathf.Min(h * .2f, 1.2f); } }
            else { float a = p.aci * Mathf.Deg2Rad, cs = Mathf.Cos(a), sn = Mathf.Sin(a); x = X * cs + Y * sn; y = Y * cs - X * sn; if (p.goz == (byte)Goz.Kagit) y *= Mathf.Abs(Mathf.Cos(p.t * 8 + i)) * .85f + .15f; else if (p.goz == (byte)Goz.Altin) x *= Mathf.Abs(Mathf.Cos(p.t * 9 + i)) * .8f + .2f; }
            x *= b * .5f; y *= b * .5f; int o = v1.Count; v1.Add(p.p - x - y); v1.Add(p.p + x - y); v1.Add(p.p + x + y); v1.Add(p.p - x + y); Color32 q = c; c1.Add(q); c1.Add(q); c1.Add(q); c1.Add(q);
            float ux = (p.goz % 4) / 4f, uy = 1 - (p.goz / 4 + 1) / 4f, ek = isik ? .75f : p.goz == (byte)Goz.Pirilti ? .6f : 0; const float e = .004f, w = .25f - 2 * e; u1.Add(new Vector3(ux + e, uy + e, ek)); u1.Add(new Vector3(ux + e + w, uy + e, ek)); u1.Add(new Vector3(ux + e + w, uy + e + w, ek)); u1.Add(new Vector3(ux + e, uy + e + w, ek)); i1.Add(o); i1.Add(o + 3); i1.Add(o + 2); i1.Add(o); i1.Add(o + 2); i1.Add(o + 1);
        }
        m.Clear(true); if (v1.Count > 0) { m.SetVertices(v1); m.SetColors(c1); m.SetUVs(0, u1); m.SetTriangles(i1, 0, false); } m.bounds = new Bounds(Vector3.zero, Vector3.one * 400); cizer.enabled = v1.Count > 0; bos = false;
    }
    void OnDestroy() { if (m != null) Destroy(m); if (I == this) I = null; }
}
