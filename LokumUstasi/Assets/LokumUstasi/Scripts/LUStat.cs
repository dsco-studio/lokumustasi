using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

// Altin / yildiz gostergesi: LUSave'deki degeri surekli izler. Deger hangi ekranda degisirse degissin
// gorunen butun gostergeler aninda sayarak guncellenir, ikon hafifce ziplar.
public class LUStat : MonoBehaviour
{
    const float Dur = 0.6f;
    public Text label;
    public RectTransform icon;
    public Func<int> get;
    int from, shown, target;
    float t0 = -10f, hold;
    public int pending;      // kazanildi ama henuz gosterilmiyor (sandik acilana kadar)

    void OnEnable() => Snap();

    public void Snap()
    {
        if (get == null || label == null) return;
        pending = 0;
        from = shown = target = get();
        t0 = -10f; hold = 0f;
        label.text = LULoc.Short(shown);
        if (icon != null) icon.localScale = Vector3.one;
    }

    // bir sure eski degeri goster, sonra saymaya basla (ucan altinlar yetissin)
    public void Hold(int value, float seconds)
    {
        from = shown = target = value;
        hold = Time.unscaledTime + seconds;
        label.text = LULoc.Short(shown);
    }

    void Update()
    {
        if (get == null || Time.unscaledTime < hold) return;
        int v = get() - pending;
        if (v != target) { from = shown; target = v; t0 = Time.unscaledTime; }
        float k = (Time.unscaledTime - t0) / Dur;
        if (shown != target)
        {
            shown = k >= 1f ? target : Mathf.RoundToInt(Mathf.Lerp(from, target, LUUI.EaseOut(Mathf.Clamp01(k))));
            label.text = LULoc.Short(shown);
        }
        if (icon != null) icon.localScale = Vector3.one * (k < 1f ? 1f + 0.22f * Mathf.Sin(Mathf.Clamp01(k) * Mathf.PI) : 1f);
    }

    // altinlar from noktasindan bu gostergeye ucar, sayi onlar varinca artar
    public void FlyFrom(RectTransform layer, Vector3 fromWorld, int oldValue, int n = 8)
    {
        if (!isActiveAndEnabled) return;
        Hold(oldValue, 0.6f);
        for (int i = 0; i < n; i++) StartCoroutine(Fly(layer, fromWorld, i));
    }

    IEnumerator Fly(RectTransform layer, Vector3 a, int i)
    {
        yield return new WaitForSecondsRealtime(i * 0.05f);
        var im = LUUI.Img(layer, "UcanAltin", LUSkin.Icon("ikon_coin"), Color.white);
        var rt = im.rectTransform;
        rt.sizeDelta = new Vector2(64, 64);
        float u = layer.lossyScale.x;
        Vector3 bend = new Vector3(UnityEngine.Random.Range(-190f, 190f), UnityEngine.Random.Range(-150f, 60f)) * u;
        for (float t = 0; t < 0.55f; t += Time.unscaledDeltaTime)
        {
            float k = LUUI.EaseInOut(t / 0.55f);
            Vector3 b = icon != null ? icon.position : transform.position;
            rt.position = Vector3.Lerp(a, b, k) + bend * Mathf.Sin(k * Mathf.PI);
            rt.localScale = Vector3.one * Mathf.Lerp(1.15f, 0.8f, k);
            yield return null;
        }
        Destroy(im.gameObject);
    }
}
