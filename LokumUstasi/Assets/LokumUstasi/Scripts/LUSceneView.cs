using UnityEngine;
using UnityEngine.UI;

// Oyuncunun dukkan sahnesi (bos oda + yapilmis gorevler), ana sayfadaki kemerin icinde gosterilir.
// Kap (parent) neyse ona gore olceklenir: alta yapisik, yukseklik payi "fill".
public class LUSceneView : MonoBehaviour
{
    const float W = 980f, H = 553f;
    public float fill = 0.885f;
    RectTransform root;
    Image bg, ceiling;
    readonly Image[] parts = new Image[LUDukkanData.TasksPerArea];
    int area = -1, next = -1;
    float pulse;

    public static LUSceneView Make(RectTransform parent)
    {
        var v = parent.gameObject.AddComponent<LUSceneView>();
        v.root = LUUI.Node(parent, "DukkanSahnesi");
        v.root.anchorMin = v.root.anchorMax = new Vector2(0.5f, 0f);
        v.root.pivot = new Vector2(0.5f, 0f);
        v.root.sizeDelta = new Vector2(W, H);
        v.ceiling = LUUI.Img(v.root, "Tavan", null, new Color(0.5f, 0.42f, 0.4f));
        LUUI.Place(v.ceiling.rectTransform, new Vector2(0.5f, 1f), Vector2.zero, new Vector2(W, H), new Vector2(0.5f, 0f));
        v.ceiling.rectTransform.pivot = new Vector2(0.5f, 1f);
        v.ceiling.rectTransform.localScale = new Vector3(1f, -1f, 1f);   // tavan yansimasi: kemerin ucu bos kalmasin
        v.bg = LUUI.Img(v.root, "Oda", null, Color.white);
        LUUI.Stretch(v.bg.rectTransform);
        for (int i = 0; i < v.parts.Length; i++) v.parts[i] = LUUI.Img(v.root, "Parca" + i, null, Color.white);
        return v;
    }

    public void Refresh(int a, int done)
    {
        if (area != a)
        {
            area = a;
            var s = LUSkin.Art("Dukkan/" + LUDukkan.AreaBg[a]);
            bg.sprite = ceiling.sprite = s;
            bg.preserveAspect = ceiling.preserveAspect = false;
            for (int k = 0; k < parts.Length; k++)
            {
                int i = LUDukkan.AreaOrder[a][k];
                var img = parts[i];
                var sp = LUSkin.Art("Dukkan/" + LUDukkan.AreaArt[a][i]);
                img.sprite = sp;
                img.transform.SetSiblingIndex(2 + k);
                var size = sp != null ? sp.rect.size * (100f / sp.pixelsPerUnit) * 0.5f : Vector2.zero;
                LUUI.Place(img.rectTransform, new Vector2(0, 1), new Vector2(LUDukkan.AreaPos[a][i].x, -LUDukkan.AreaPos[a][i].y), size, new Vector2(0, 1));
            }
        }
        next = done < parts.Length ? done : -1;
        for (int i = 0; i < parts.Length; i++) parts[i].color = new Color(1, 1, 1, i < done ? 1f : 0f);
    }

    void LateUpdate()
    {
        var p = (RectTransform)transform;
        float s = Mathf.Max(0.01f, p.rect.height * fill / H);
        root.localScale = new Vector3(s, s, 1f);
        if (next < 0) return;
        pulse += Time.unscaledDeltaTime;
        parts[next].color = new Color(1, 1, 1, Mathf.Lerp(0.15f, 0.45f, 0.5f + 0.5f * Mathf.Sin(pulse * 2.6f)));
    }
}
