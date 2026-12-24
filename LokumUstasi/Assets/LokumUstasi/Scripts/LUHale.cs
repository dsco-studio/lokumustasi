using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Yazinin cevresine kalin ve yuvarlak kenar (uGUI Outline yalniz 4 kopya cizer, kalin kenarda koseleri deler). 12 kopya + istenirse altta golge.
public sealed class LUHale : BaseMeshEffect
{
    public Color renk = Color.white, golgeRenk = new Color(.27f, .09f, .04f, .35f); public float kal = 6f, golge = 0f;
    static readonly List<UIVertex> a = new List<UIVertex>(), b = new List<UIVertex>();

    public static Text Ekle(Text t, Color renk, float kal, float golge = 0f)
    {
        var h = t.gameObject.AddComponent<LUHale>(); h.renk = renk; h.kal = kal; h.golge = golge; return t;
    }

    public override void ModifyMesh(VertexHelper vh)
    {
        if (!IsActive() || vh.currentVertCount == 0) return;
        a.Clear(); vh.GetUIVertexStream(a); b.Clear(); int n = a.Count;
        if (golge > 0) for (int k = 0; k < 6; k++) Kopya(n, k * Mathf.PI / 3f, kal, -golge, golgeRenk);
        for (int k = 0; k < 12; k++) Kopya(n, k * Mathf.PI / 6f, kal, 0, renk);
        b.AddRange(a); vh.Clear(); vh.AddUIVertexTriangleStream(b);
    }

    void Kopya(int n, float aci, float r, float y, Color c)
    {
        var d = new Vector3(Mathf.Cos(aci) * r, Mathf.Sin(aci) * r + y);
        for (int i = 0; i < n; i++) { var v = a[i]; v.position += d; Color32 q = c; q.a = (byte)(q.a * v.color.a / 255); v.color = q; b.Add(v); }
    }
}
