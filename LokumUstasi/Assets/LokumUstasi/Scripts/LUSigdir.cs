using UnityEngine;
using UnityEngine.UI;

// Uzun kelimeli dillerde (de, es, fr, it, pt) yazi kutusuna sigmazsa punto kuculur (en cok %58'ine kadar).
// Kirpma ve gizleme yapmaz: kutu ne kadar kucuk olursa olsun yazi gorunur kalir. BestFit kullanan yazilara dokunmaz.
[RequireComponent(typeof(Text))]
public class LUSigdir : MonoBehaviour
{
    Text t; string son; Vector2 boy; int ilk, konan;

    void LateUpdate()
    {
        if (t == null) { t = GetComponent<Text>(); ilk = konan = t.fontSize; }
        if (t.resizeTextForBestFit || t.horizontalOverflow != HorizontalWrapMode.Wrap) return;
        if (t.fontSize != konan) { ilk = konan = t.fontSize; son = null; }   // baska kod puntoyu degistirdi: yeni taban
        var b = t.rectTransform.rect.size;
        if (b.x < 8f || t.text == son && b == boy) return;
        son = t.text; boy = b; int p = ilk, enAz = Mathf.CeilToInt(ilk * 0.58f);
        while (p > enAz && !Sigar(p, b)) p--;
        konan = p; if (t.fontSize != p) t.fontSize = p;
    }

    bool Sigar(int punto, Vector2 b)
    {
        var g = t.cachedTextGeneratorForLayout; float k = Mathf.Max(0.01f, t.pixelsPerUnit);
        var s = t.GetGenerationSettings(new Vector2(b.x, 0)); s.fontSize = punto;
        float h = g.GetPreferredHeight(t.text, s) / k, satir = punto * t.lineSpacing * 1.32f;
        if (h > Mathf.Max(b.y, satir) * 1.02f) return false;
        foreach (var w in t.text.Split(' ', '\n'))   // en uzun kelime ortadan bolunmesin
        {
            if (w.Length < 6 || w.IndexOf('<') >= 0) continue;
            var q = t.GetGenerationSettings(Vector2.zero); q.fontSize = punto;
            if (g.GetPreferredWidth(w, q) / k > b.x) return false;
        }
        return true;
    }
}
