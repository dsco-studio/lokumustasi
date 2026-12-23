using UnityEngine;
using UnityEngine.UI;

// "Nasil oynanir?": oyundaki her seyin resmi ve ne ise yaradigi (LUInfo.Guide).
public class LUGuide : LUScreen
{
    ScrollRect scroll;

    protected override void Build()
    {
        LUUI.Backdrop(transform, "Backgrounds/arka_ana", LUUI.Hex("4A2536"));
        var safe = SafeArea();
        var back = LUUI.IconBtn(safe, "Geri", LUSkin.Icon("ikon_geri"), LUUI.WalnutPanel, LUUI.DarkPill, Close, 0.62f);
        LUUI.Place(back.root, new Vector2(0, 1), new Vector2(30, -30), new Vector2(130, 130), new Vector2(0, 1));
        var flag = LUUI.Img(safe, "Sancak", null, Color.white);
        LUUI.Ribbon(flag, true);
        LUUI.Place(flag.rectTransform, new Vector2(0.5f, 1), new Vector2(60, -22), new Vector2(760, 178), new Vector2(0.5f, 1));
        var title = LUUI.Fancy(LUUI.Txt(flag.rectTransform, "Baslik", LULoc.T("guide.title"), 60, LUUI.Cream, true));
        LUUI.Stretch(title.rectTransform, 110, 52, 110, 0);
        LUUI.DropShadow(title, LUUI.A(Color.black, 0.35f), 4f);

        var content = LUUI.ScrollList(safe, 268f, out scroll);
        Greeting(content);
        foreach (var sec in LUInfo.Guide)
        {
            var h = LUUI.Txt(content, "Bolum", LULoc.T(sec.title), 52, LUUI.Cream, true);
            LUUI.DropShadow(h, LUUI.A(Color.black, 0.6f), 4f);
            h.gameObject.AddComponent<LayoutElement>().preferredHeight = 88;
            foreach (var it in sec.items) Row(content, it);
        }
    }

    // en ustte cirak karsilar: yaninda konusma levhasi
    RectTransform guy;
    void Greeting(RectTransform content)
    {
        var row = LUUI.Node(content, "Karsilama");
        row.gameObject.AddComponent<LayoutElement>().preferredHeight = 330;
        var box = LUUI.Node(row, "Orta");
        LUUI.Place(box, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(960, 330), new Vector2(0.5f, 0.5f));
        var say = LUUI.Panel(box, "Levha", LUUI.WalnutPanel, 36f);
        LUUI.Place(say.rectTransform, new Vector2(0, 0.5f), new Vector2(316, 8), new Vector2(644, 236), new Vector2(0, 0.5f));
        var tx = LUUI.Txt(say.rectTransform, "Yazi", LULoc.T("guide.hello"), 38, LUUI.Cream, true);
        LUUI.Stretch(tx.rectTransform, 46, 34, 46, 34);
        tx.resizeTextForBestFit = true; tx.resizeTextMinSize = 26; tx.resizeTextMaxSize = 38; tx.verticalOverflow = VerticalWrapMode.Truncate;
        var sh = LUUI.Img(box, "Golge", LUSkin.Art("Harita/cirak_golge"), new Color(0, 0, 0, 0.55f));
        sh.preserveAspect = false;
        LUUI.Place(sh.rectTransform, new Vector2(0, 0), new Vector2(166, 14), new Vector2(290, 66), new Vector2(0.5f, 0.5f));
        var im = LUUI.Img(box, "Cirak", null, Color.white);
        guy = LUUI.Place(im.rectTransform, new Vector2(0, 0), new Vector2(170, 8), new Vector2(10, 10), new Vector2(0.5f, 0f));
        LUResult.SetGuy(im, "sunum", 312f);
    }

    void Update()
    {
        if (guy == null || LUSave.calm) return;
        float t = Time.unscaledTime, s = 1f + 0.018f * Mathf.Sin(t * 3f);
        guy.localScale = new Vector3(2f - s, s, 1f);
        guy.localRotation = Quaternion.Euler(0, 0, Mathf.Sin(t * 1.7f) * 2f);
    }

    void Row(RectTransform content, LUInfo.Item it)
    {
        var card = LUUI.Panel(content, "Satir", LUUI.Cream, 36f).rectTransform;
        card.gameObject.AddComponent<LayoutElement>().preferredHeight = 268;
        var ib = LUUI.Panel(card, "IkonZemin", LUUI.WalnutPanel, 30f).rectTransform;
        LUUI.Place(ib, new Vector2(0, 0.5f), new Vector2(88, 0), new Vector2(158, 150), new Vector2(0, 0.5f));
        var ic = LUUI.Img(ib, "Ikon", it.pic(), Color.white);
        LUUI.Stretch(ic.rectTransform, 18, 18, 18, 18);
        if (it.over != null) LUUI.Stretch(LUUI.Img(ic.rectTransform, "Ust", it.over(), Color.white).rectTransform);
        var n = LUUI.Txt(card, "Ad", it.Name, 42, LUUI.Ink, true, TextAnchor.MiddleLeft);
        LUUI.Place(n.rectTransform, new Vector2(0, 1), new Vector2(268, -40), new Vector2(620, 56), new Vector2(0, 1));
        n.resizeTextForBestFit = true; n.resizeTextMinSize = 30; n.resizeTextMaxSize = 42; n.verticalOverflow = VerticalWrapMode.Truncate;
        var d = LUUI.Txt(card, "Aciklama", it.Desc, 33, LUUI.Ink, false, TextAnchor.UpperLeft);
        LUUI.Stretch(d.rectTransform, 268, 38, 136, 102);
        d.resizeTextForBestFit = true; d.resizeTextMinSize = 24; d.resizeTextMaxSize = 33;
        d.verticalOverflow = VerticalWrapMode.Truncate;
    }

    protected override void OnShow() { scroll.verticalNormalizedPosition = 1f; LUApp.I.RefreshInput(); }
    public void ScrollTo(float k) { scroll.verticalNormalizedPosition = k; }

    public override bool Back() { Close(); return true; }
    void Close() { Hide(0.2f); LUApp.I.RefreshInput(); }
}
