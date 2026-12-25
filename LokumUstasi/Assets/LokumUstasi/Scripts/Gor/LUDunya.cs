using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

// 2.0: tek kamera, tek gunes, seker atolyesi. Iki bakis: Tahta (tepsiye 60 derece yukaridan, neredeyse paralel) ve Ev (ana sayfa: atolyenin ici).
// Tahta bakisinda ekran 20 birim yuksek sayilir; Ekr(X, Y, h) ekrandaki noktanin dunyada h yuksekligindeki yerini verir.
public class LUDunya : MonoBehaviour
{
    public static LUDunya I { get; private set; }
    public Camera Kam; public Light Gunes; public LUAtolye Atolye; public LUTahtaG Tahta; public LUEv Ev; Transform gunesT; Material zemin; Transform yerT;
    public enum Bakis { Yok, Tahta, Ev } public Bakis Simdi { get; private set; } = Bakis.Yok;
    public const float SE = .8660254f, CE = .5f, Uzak = 90f;
    static readonly int gY = Shader.PropertyToID("uGunY"), gG = Shader.PropertyToID("uGun"), gK = Shader.PropertyToID("uGok"), gYe = Shader.PropertyToID("uYer"), gZ = Shader.PropertyToID("uZaman"), iPen = Shader.PropertyToID("uPen");

    public static LUDunya Kur(Transform ust, Camera k) { var g = new GameObject("Dunya"); g.transform.SetParent(ust, false); I = g.AddComponent<LUDunya>(); I.Kam = k; I.Hazirla(); return I; }
    void Hazirla()
    {
        // sahnedeki eski 2B isiklar kapanir: butun isik golgelendiricilerde
        foreach (var b in FindObjectsByType<Behaviour>(FindObjectsSortMode.None)) if (b is Light l0) l0.enabled = false; else if (b.GetType().Name == "Light2D") b.enabled = false;
        Kam.clearFlags = CameraClearFlags.SolidColor; Kam.cullingMask = ~0; Kam.orthographic = false; Kam.allowHDR = false; Kam.allowMSAA = true; Kam.useOcclusionCulling = false; Kam.backgroundColor = LUUI.Hex("F6CDB9");
        var ek = Kam.GetUniversalAdditionalCameraData(); if (ek != null) { ek.renderPostProcessing = false; ek.renderShadows = true; ek.antialiasing = AntialiasingMode.None; ek.requiresDepthOption = CameraOverrideOption.Off; ek.requiresColorOption = CameraOverrideOption.Off; }
        // Android'de sahne hep ara dokuya cizilir (.94, gozle ayirt edilmez): dogrudan ekrana cizimde sanal telefonun Vulkan surucusu renkleri koyu gosterdi
        if (Application.platform == RuntimePlatform.Android && GraphicsSettings.currentRenderPipeline is UniversalRenderPipelineAsset ra) ra.renderScale = .94f;
        var gg = new GameObject("Gunes"); gg.transform.SetParent(transform, false); gunesT = gg.transform; Gunes = gg.AddComponent<Light>(); Gunes.type = LightType.Directional; Gunes.shadows = LightShadows.Soft; Gunes.shadowStrength = 1; Gunes.shadowBias = .02f; Gunes.shadowNormalBias = .25f; RenderSettings.sun = Gunes;
        Shader.SetGlobalTexture("tGur", LUModel.Doku("gurultu")); Shader.SetGlobalTexture("tOrtam", LUModel.Doku("ortam")); Shader.SetGlobalTexture("tDov", LUModel.Doku("dovme"));
        zemin = LUModel.Malzeme("LKZemin"); zemin.SetTexture("tZem", LUModel.Doku("zemin")); zemin.SetVector("uTon", Vector4.one); var yr = LUModel.Koy(transform, "Zemin", LUModel.Orgu("yer"), zemin, false); yerT = yr.transform; yerT.localScale = new Vector3(60, 1, 70);
        LUEfekt.Kur(transform, Kam); Tahta = LUTahtaG.Kur(transform); Atolye = LUAtolye.Kur(transform); Ev = LUEv.Kur(transform); Isik(new Vector3(-.50f, .78f, -.16f));
    }
    public void Isik(Vector3 y)
    {
        y = y.normalized; Shader.SetGlobalVector(gY, y); gunesT.rotation = Quaternion.LookRotation(-y);
        Shader.SetGlobalVector(gG, new Vector3(1.30f, 1.16f, .96f)); Shader.SetGlobalVector(gK, new Vector3(.46f, .44f, .47f)); Shader.SetGlobalVector(gYe, new Vector3(.42f, .32f, .28f));
    }

    // ---------------- tahta bakisi: ekran <-> dunya ----------------
    public static float Derin(Vector3 w) => Uzak - SE * w.y + CE * w.z;
    public static Vector3 Ekr(float X, float Y, float h = 0) { float z = (Y * (Uzak - SE * h) - CE * h * Uzak) / (SE * Uzak - Y * CE); return new Vector3(X * (Uzak - SE * h + CE * z) / Uzak, h, z); }
    public static Vector2 Ekrana(Vector3 w) { float d = Derin(w); return new Vector2(w.x, CE * w.y + SE * w.z) * (Uzak / d); }
    // kameranin hemen onunde, ekranin (X, Y) noktasinda (iki bakista da): kagit yagmuru icin. olcek: orada 1 ekran biriminin dunya boyu
    public Vector3 EkranNoktasi(float X, float Y, out float olcek) { var t = Kam.transform; float D = Kam.nearClipPlane + 1.5f; olcek = D * Mathf.Tan(Kam.fieldOfView * .5f * Mathf.Deg2Rad) / 10f; return t.position + t.forward * D + (t.right * X + t.up * Y) * olcek; }
    public static void Konfeti(int n) { if (I == null || I.Simdi == Bakis.Yok) return; var p = I.EkranNoktasi(0, -9.5f, out float k); LUEfekt.Konfeti(p, LUDuzen.VW, n, k); }

    Vector3 yer; Quaternion bak;
    public void Git(Bakis b)
    {
        bool degisti = Simdi != b; Simdi = b; Tahta.gameObject.SetActive(b == Bakis.Tahta); Atolye.gameObject.SetActive(b == Bakis.Tahta); Ev.gameObject.SetActive(b == Bakis.Ev); if (degisti) LUEfekt.Temizle(); Kam.cullingMask = b == Bakis.Yok ? 0 : ~0; if (b == Bakis.Yok) return;
        if (b == Bakis.Tahta) { bak = Quaternion.LookRotation(new Vector3(0, -SE, CE), new Vector3(0, CE, SE)); yer = -(bak * Vector3.forward) * Uzak; Kam.fieldOfView = 2 * Mathf.Atan(10f / Uzak) * Mathf.Rad2Deg; Kam.nearClipPlane = 77; Kam.farClipPlane = 101; Isik(new Vector3(-.50f, .78f, -.16f)); }
        else { Ev.Kamera(Kam, out yer, out bak); Isik(new Vector3(-.46f, .66f, -.60f)); } Kam.transform.SetPositionAndRotation(yer, bak);
    }
    public void EvBakisi(float acilis) { Ev.Acilis = Mathf.Clamp01(acilis); if (Simdi == Bakis.Ev) Ev.Kamera(Kam, out yer, out bak); }
    // ekrani butunuyle kaplayan sayfa acikken (harita, dukkan, carsi) 3B cizilmez: pil ve isi
    bool ortulu; public void Ort(bool o) { if (o == ortulu) return; ortulu = o; Kam.cullingMask = o || Simdi == Bakis.Yok ? 0 : ~0; }

    float sars, sarsT = 1, sarsG; public void Sars(float guc, float sure = .25f) { if (LUSave.calm) return; sars = sarsT = sure; sarsG = guc; }
    int sonW, sonH; Rect sonS;
    void Update()
    {
        float t = Time.time % 3600f; Shader.SetGlobalFloat(gZ, t); float s = LUSave.calm ? 0 : 1; zemin.SetVector(iPen, new Vector4(1.4f + s * Mathf.Sin(t * .11f) * .25f, -1f, 1, .40f)); LUDuzen.Olc();
        if (Screen.width != sonW || Screen.height != sonH || Screen.safeArea != sonS) { sonW = Screen.width; sonH = Screen.height; sonS = Screen.safeArea; if (Simdi == Bakis.Ev) Ev.Kamera(Kam, out yer, out bak); }
        Vector3 ek = Vector3.zero; if (Simdi == Bakis.Ev) ek = bak * new Vector3(Mathf.Sin(t * .27f) * .16f, Mathf.Sin(t * .21f) * .06f, 0) * s;
        if (sars > 0) { sars -= Time.deltaTime; float k = Mathf.Clamp01(sars / sarsT); ek += bak * new Vector3(Mathf.Sin(sars * 71f), Mathf.Cos(sars * 53f), 0) * (sarsG * k * k); }
        Kam.transform.SetPositionAndRotation(yer + ek, bak);
    }
    void OnDestroy() { if (I == this) I = null; }
}
