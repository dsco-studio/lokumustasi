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

    static Def? BtnDef(Color c)
    {
        string n = null;
        if (Same(c, LUUI.Green)) n = "btn_yesil";
        else if (Same(c, LUUI.Rose)) n = "btn_pembe";
        else if (Same(c, LUUI.Gold)) n = "btn_altin";
        else if (Same(c, LUUI.Copper)) n = "btn_bakir";
        else if (Same(c, LUUI.WalnutPanel) || Same(c, LUUI.DarkPill)) n = "btn_koyu";
        else if (Same(c, LUUI.Disabled)) n = "btn_gri";
        if (n == null) return null;
        return new Def { path = "UI/" + n, border = new Vector4(76, 84, 76, 70) };
    }

    static Def? PanelDef(Color c)
    {
        if (Same(c, LUUI.Cream)) return new Def { path = "UI/panel_krem", border = new Vector4(86, 86, 86, 86) };
        if (Same(c, LUUI.CreamDark)) return new Def { path = "UI/panel_ic", border = new Vector4(56, 56, 56, 56) };
        if (Same(c, LUUI.DarkPill)) return new Def { path = "UI/pill", border = new Vector4(62, 62, 62, 62) };
        if (Same(c, LUUI.WalnutPanel)) return new Def { path = "UI/panel_koyu", border = new Vector4(72, 72, 72, 72) };
        if (Same(c, LUUI.Rose)) return new Def { path = "UI/rozet", border = new Vector4(62, 62, 62, 62) };
        if (Same(c, LUUI.Gold)) return new Def { path = "UI/bar_altin", border = new Vector4(62, 62, 62, 62) };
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
        Apply(img, s, d.Value.border, c.a);
        return true;
    }

    public static bool ApplyButton(Image img, Color c)
    {
        var d = BtnDef(c);
        if (!d.HasValue) return false;
        var s = Sliced(d.Value.path, d.Value.border);
        if (s == null) return false;
        Apply(img, s, d.Value.border, 1f);
        return true;
    }

    public static bool HasButton(Color c)
    {
        var d = BtnDef(c);
        return d.HasValue && Sliced(d.Value.path, d.Value.border) != null;
    }

    static void Apply(Image img, Sprite s, Vector4 border, float alpha)
    {
        img.sprite = s;
        img.type = Image.Type.Sliced;
        img.color = new Color(1, 1, 1, alpha);
        var fit = img.GetComponent<LUSkinFit>() ?? img.gameObject.AddComponent<LUSkinFit>();
        fit.border = border;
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
    Image img;

    void OnEnable() => Fit();
    void OnRectTransformDimensionsChange() => Fit();

    public void Fit()
    {
        if (img == null) img = GetComponent<Image>();
        var rt = transform as RectTransform;
        if (img == null || rt == null) return;
        float w = Mathf.Max(1f, rt.rect.width), h = Mathf.Max(1f, rt.rect.height);
        float needH = (border.y + border.w) / (h * 0.98f);
        float needW = (border.x + border.z) / (w * 0.98f);
        img.pixelsPerUnitMultiplier = Mathf.Max(1f, Mathf.Max(needH, needW));
    }
}
