using UnityEngine;
using UnityEngine.UI;

// Yaziyi kutusunun gozle gorulen ortasina oturtur. Sansita'nin harfleri satir kutusunun ortasindan
// yazi boyunun %9'u kadar asagida durur ("+" %18). Harfli yazilar bu pay kadar yukari alinir;
// yalniz rakam ya da isaret olanlar (1.250, +, !) gercek cizim sinirlarina gore tam ortalanir.
// LUUI.Txt her yaziya ekler; golge ve kenar efektlerinden once calisir.
public class LUOptical : BaseMeshEffect
{
    const float CapShift = 0.09f;

    public override void ModifyMesh(VertexHelper vh)
    {
        var t = graphic as Text;
        if (!IsActive() || t == null || vh.currentVertCount == 0) return;
        bool mid = t.alignment == TextAnchor.MiddleCenter;
        if (!mid && t.alignment != TextAnchor.MiddleLeft && t.alignment != TextAnchor.MiddleRight) return;

        bool letters = false;
        foreach (char ch in t.text) if (char.IsLetter(ch)) { letters = true; break; }
        Vector3 move;
        var v = new UIVertex();
        if (letters)
        {
            float size = t.resizeTextForBestFit ? t.cachedTextGenerator.fontSizeUsedForBestFit / Mathf.Max(0.01f, t.pixelsPerUnit) : t.fontSize;
            move = new Vector3(0, size * CapShift);
        }
        else
        {
            Vector2 lo = Vector2.one * float.MaxValue, hi = Vector2.one * float.MinValue;
            for (int i = 0; i + 3 < vh.currentVertCount; i += 4)
            {
                vh.PopulateUIVertex(ref v, i); Vector2 a = v.position;
                vh.PopulateUIVertex(ref v, i + 2); Vector2 b = v.position;
                if (Mathf.Abs(a.x - b.x) < 0.5f || Mathf.Abs(a.y - b.y) < 0.5f) continue;   // bosluk
                lo = Vector2.Min(lo, Vector2.Min(a, b)); hi = Vector2.Max(hi, Vector2.Max(a, b));
            }
            if (lo.x > hi.x) return;
            Vector2 d = t.rectTransform.rect.center - (lo + hi) * 0.5f;
            move = new Vector3(mid ? d.x : 0f, d.y);
        }
        for (int i = 0; i < vh.currentVertCount; i++)
        {
            vh.PopulateUIVertex(ref v, i);
            v.position += move;
            vh.SetUIVertex(v, i);
        }
    }
}
