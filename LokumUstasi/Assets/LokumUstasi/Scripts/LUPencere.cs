using UnityEngine;
using UnityEngine.UI;

// Ana sayfadan acilan pencerelerin ortak iskeleti: karartma, krem kart, sancak baslik, kapat dugmesi (Gunluk Hediye ile ayni olculer).
public abstract class LUPencere : LUScreen
{
    protected RectTransform card;
    protected Text head;

    protected void Cerceve(float boy, string baslik)
    {
        var dim = LUUI.Img(transform, "Karartma", null, LUUI.A(Color.black, 0.62f), true);
        LUUI.Stretch(dim.rectTransform);
        card = LUUI.Panel(transform, "Pencere", LUUI.Cream, 56f, true).rectTransform;
        LUUI.Place(card, new Vector2(0.5f, 0.5f), new Vector2(0, -20), new Vector2(980, boy));
        var rb = LUUI.Img(card, "Serit", null, Color.white);
        LUUI.Ribbon(rb);
        LUUI.Place(rb.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, 74), new Vector2(820, 190), new Vector2(0.5f, 1f));
        head = LUUI.OneLine(LUUI.Fancy(LUUI.Txt(rb.rectTransform, "Baslik", baslik, 68, Color.white, true)), 34);
        LUUI.Stretch(head.rectTransform, 140, 60, 140, 12);
        LUUI.DropShadow(head, LUUI.A(Color.black, 0.35f), 5f);
        var close = LUUI.IconBtn(card, "Kapat", LUSkin.Icon("ikon_kapat", LUUI.Circle), LUUI.Rose, LUUI.RoseDark, Kapat, 0.55f);
        LUUI.Place(close.root, new Vector2(1, 1), new Vector2(14, 34), new Vector2(104, 104), new Vector2(1, 1));
    }

    // kutuya sigan yazi: ustten y kadar asagida, genislik x yukseklik
    protected Text Yazi(Transform ust, string ad, int punto, Color renk, float y, float en, float boy, int enAz = 24)
    {
        var t = LUUI.Txt(ust, ad, "", punto, renk, true);
        LUUI.Place(t.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, y), new Vector2(en, boy), new Vector2(0.5f, 1f));
        t.resizeTextForBestFit = true; t.resizeTextMinSize = enAz; t.resizeTextMaxSize = punto; t.verticalOverflow = VerticalWrapMode.Truncate;
        return t;
    }

    protected override void OnShow() => StartCoroutine(LUUI.Pop(card, 0.35f, 0.78f));
    protected virtual void Kapat() { Hide(0.2f); LUApp.I.Menu.Refresh(); }
    public override bool Back() { Kapat(); return true; }
}
