using UnityEngine;
using UnityEngine.UI;

// Sayfalarin ustundeki cizgili dukkan tentesi (Art/Harita/kornis, 9 dilim): centik payi kadar uzar, dilimli alt kenari ezilmez.
public class LUTente : MonoBehaviour
{
    public const float Bosluk = 70f;   // cizimin altindaki golge payi
    float boy; RectTransform rt; Canvas tuval;

    // boy: centigin altindan tentenin gorunen alt ucuna kadar
    public static RectTransform Ekle(Transform ust, float boy)
    {
        var im = LUUI.Img(ust, "Tente", LUSkin.Sliced("Harita/kornis", new Vector4(0, 110, 0, 44)), Color.white, true); im.type = Image.Type.Sliced; im.preserveAspect = false;
        var t = im.gameObject.AddComponent<LUTente>(); t.rt = im.rectTransform; t.boy = boy; t.rt.anchorMin = new Vector2(0, 1); t.rt.anchorMax = new Vector2(1, 1); t.rt.pivot = new Vector2(0.5f, 1); t.rt.anchoredPosition = Vector2.zero; t.Olc(); return t.rt;
    }
    void OnEnable() => Olc();
    void LateUpdate() => Olc();
    void Olc()
    {
        if (rt == null) return; if (tuval == null) tuval = GetComponentInParent<Canvas>(); float pay = tuval != null && tuval.scaleFactor > 0 ? (Screen.height - Screen.safeArea.yMax) / tuval.scaleFactor : 0; var b = new Vector2(0, boy + Bosluk + Mathf.Max(0, pay));
        if ((rt.sizeDelta - b).sqrMagnitude > 0.25f) rt.sizeDelta = b;
    }
}
