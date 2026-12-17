using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Arayuz kaplamasi: Resources/Art/UI altindaki cizimleri (dugme, panel, kapsul...) 9 dilimli olarak kullanir.
// LUUI.Panel ve LUUI.Btn renge gore buradan gorsel ister; gorsel yoksa eski duz renkli cizim kalir.
public static class LUSkin
{
    struct Def { public string path; public Vector4 border; }   // border: sol, alt, sag, ust (piksel)

    static readonly Dictionary<string, Sprite> cache = new Dictionary<string, Sprite>();
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetCache() { cache.Clear(); }

    static bool Same(Color a, Color b) => Mathf.Abs(a.r - b.r) < 0.02f && Mathf.Abs(a.g - b.g) < 0.02f && Mathf.Abs(a.b - b.b) < 0.02f;

    // Iznik Sarayi seti: genis dugme = UI/btn_<ad>, kareye yakin dugme = UI/plaka_<ad> ya da UI/yuvar_<ad>
    static string BtnKey(Color c)
    {
        if (Same(c, LUUI.Green)) return "turkuaz";
        if (Same(c, LUUI.Emerald)) return "yesil";
        if (Same(c, LUUI.Rose)) return "pembe";
        if (Same(c, LUUI.Gold)) return "altin";
        if (Same(c, LUUI.Copper)) return "bakir";
        if (Same(c, LUUI.WalnutPanel) || Same(c, LUUI.DarkPill)) return "mavi";
        if (Same(c, LUUI.Cream)) return "fildisi";
        if (Same(c, LUUI.Disabled)) return "gri";
        return null;
    }
    public static readonly Vector4 RowBorder = new Vector4(190, 109, 190, 109);
    static readonly Vector4 WideBorder = new Vector4(172, 103, 172, 103);

    static Def? PanelDef(Color c)
    {
        if (Same(c, LUUI.Cream)) return new Def { path = "UI/pencere", border = new Vector4(156, 156, 156, 156) };
        if (Same(c, LUUI.CreamDark)) return new Def { path = "UI/kutu", border = new Vector4(64, 64, 64, 64) };
        if (Same(c, LUUI.DarkPill)) return new Def { path = "UI/kapsul", border = new Vector4(112, 59, 112, 59) };
        if (Same(c, LUUI.WalnutPanel)) return new Def { path = "UI/tepsi_mavi", border = new Vector4(44, 44, 44, 44) };
        if (Same(c, LUUI.Rose)) return new Def { path = "UI/btn_pembe", border = WideBorder };
        if (Same(c, LUUI.Gold)) return new Def { path = "UI/bar_altin", border = new Vector4(29, 29, 29, 29) };
        return null;
    }

    public static Sprite Sliced(string path, Vector4 border)
    {
        string key = path + border;
        if (cache.TryGetValue(key, out var s) && s != null) return s;
        if (!LUArt.Exists(path)) { cache[key] = null; return null; }
        var t = LUArt.Tex(path);
        if (t == null) return null;
        s = Sprite.Create(t, new Rect(0, 0, t.width, t.height), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, border);
        cache[key] = s;
        return s;
    }

    // panel rengine karsilik gelen gorseli uygular; uygulandiysa true
    public static bool ApplyPanel(Image img, Color c)
    {
        var d = PanelDef(c);
        if (!d.HasValue) return false;
        var s = Sliced(d.Value.path, d.Value.border);
        if (s == null) return false;
        Apply(img, s, d.Value.border, 1f);
        var f = img.GetComponent<LUSkinFit>(); f.panel = true; f.Fit();
        return true;
    }

    public static bool ApplyButton(Image img, Color c)
    {
        string k = BtnKey(c);
        if (k == null) return false;
        var s = Sliced("UI/btn_" + k, WideBorder);
        if (s == null) return false;
        Apply(img, s, WideBorder, 1f);
        return true;
    }

    public static bool HasButton(Color c)
    {
        string k = BtnKey(c);
        return k != null && Sliced("UI/btn_" + k, WideBorder) != null;
    }

    // yatay dilimli herhangi bir cizim (gorev seridi, etiket, alt menu...)
    public static void Use(Image img, string path, Vector4 border)
    {
        var s = Sliced(path, border);
        if (s != null) Apply(img, s, border, 1f);
    }

    // kutunun oranina gore uygun parca: kare dugme -> plaka, ince koyu kapsul -> ilerleme yolu
    static readonly string[] SquareOf = { "btn_turkuaz", "plaka_turkuaz", "btn_altin", "plaka_altin", "btn_bakir", "plaka_bakir", "btn_mavi", "plaka_mavi",
        "btn_fildisi", "plaka_fildisi", "btn_yesil", "yuvar_yesil", "btn_pembe", "yuvar_pembe", "btn_gri", "yuvar_gri" };
    public static Sprite Variant(Sprite wide, float w, float h, out Vector4 border, out bool simple, bool panel = false)
    {
        border = Vector4.zero; simple = false;
        if (wide == null || wide.texture == null) return null;
        string n = wide.texture.name;
        if (n == "pencere")
        {
            if (h <= 270f) { border = RowBorder; return Sliced("UI/satir", border); }
            border = new Vector4(156, 156, 156, 156);
            return h > w * 1.12f ? Sliced("UI/pencere_uzun", border) : w > h * 1.35f ? Sliced("UI/pencere_yatay", border) : null;
        }
        if (panel && n == "btn_pembe" && w < h * 1.45f) { simple = true; return Art("UI/rozet_pembe"); }
        if (w < h * 1.45f)
            for (int i = 0; i < SquareOf.Length; i += 2)
                if (SquareOf[i] == n) { simple = true; return Art("UI/" + SquareOf[i + 1]); }
        if (n == "kapsul")
        {
            if (h <= 66f) { border = new Vector4(36, 35, 36, 35); return Sliced("UI/bar_yol", border); }
            if (w < h * 1.8f) { border = new Vector4(44, 44, 44, 44); return Sliced("UI/tepsi_mavi", border); }
        }
        return null;
    }

    static void Apply(Image img, Sprite s, Vector4 border, float alpha)
    {
        img.sprite = s;
        img.type = Image.Type.Sliced;
        img.color = new Color(1, 1, 1, alpha);
        var fit = img.GetComponent<LUSkinFit>() ?? img.gameObject.AddComponent<LUSkinFit>();
        fit.border = border;
        fit.wide = s;
        fit.Fit();
    }

    // ikon: Resources/Art/Icons/<ad>, yoksa yedek
    public static Sprite Icon(string name, Sprite fallback = null)
    {
        string p = "Icons/" + name;
        return LUArt.Exists(p) ? LUArt.Get(p) : fallback;
    }

    public static Sprite Art(string path) => LUArt.Exists(path) ? LUArt.Get(path) : null;
}

// 9 dilimli gorselin koseleri kutudan buyuk olmasin: kucuk kutularda koseleri kucultur
[ExecuteAlways]
public class LUSkinFit : MonoBehaviour
{
    public Vector4 border;
    public bool panel, off;  // panel: dugme degil zemin/rozet; off: hazir (kavisli) cizim, dokunma
    public Sprite wide;      // genis (asil) cizim; kutu kareyse LUSkin.Variant baska parca secer
    Image img;

    void OnEnable() => Fit();
    void OnRectTransformDimensionsChange() => Fit();

    public void Fit()
    {
        if (img == null) img = GetComponent<Image>();
        var rt = transform as RectTransform;
        if (img == null || rt == null || off) return;
        float w = Mathf.Max(1f, rt.rect.width), h = Mathf.Max(1f, rt.rect.height);
        var b = border;
        if (wide != null)
        {
            var v = LUSkin.Variant(wide, w, h, out var vb, out bool simple, panel);
            img.sprite = v != null ? v : wide;
            img.type = v != null && simple ? Image.Type.Simple : Image.Type.Sliced;
            img.preserveAspect = v != null && simple;   // yuvarlak/kare plakalar ezilmesin
            if (v != null) b = vb;
            if (img.type == Image.Type.Simple) return;
        }
        float needH = (b.y + b.w) / (h * 0.98f);
        float needW = (b.x + b.z) / (w * 0.98f);
        img.pixelsPerUnitMultiplier = Mathf.Max(1f, Mathf.Max(needH, needW));
    }
}
