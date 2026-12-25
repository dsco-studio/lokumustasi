using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Tanitim karti: sancak baslik, resim, kisa aciklama. Birden cok sayfa olabilir (1/3, 2/3...).
public class LUCard : LUScreen
{
    public class Page
    {
        public string title, text, button;
        public Sprite pic, over;
        public string guy;      // dolu ise resim yerine lokum ciragi (Resources/Art/Cirak)
        public string no;       // dolu ise altta ikinci dugme (teklifi gec)
        public Action onNo;
        public static Page Of(LUInfo.Item i, string title = null, string button = null)
            => new Page { title = title ?? i.Name, text = i.Desc, pic = i.pic(), over = i.over?.Invoke(), button = button };
    }

    RectTransform card, plate;
    Text title, text, count;
    Image pic, over, guy, guyShadow;
    LUUI.ButtonParts ok, no;
    readonly List<Page> pages = new List<Page>();
    int at;
    Action done;

    protected override void Build()
    {
        var dim = LUUI.Img(transform, "Karartma", null, LUUI.A(Color.black, 0.62f), true);
        LUUI.Stretch(dim.rectTransform);
        card = LUUI.Panel(transform, "Kart", LUUI.Cream, 48f, true).rectTransform;
        LUUI.Place(card, new Vector2(0.5f, 0.5f), new Vector2(0, -20), new Vector2(920, 960));
        var ribbon = LUUI.Img(card, "Serit", null, Color.white);
        LUUI.Ribbon(ribbon);
        LUUI.Place(ribbon.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, 74), new Vector2(820, 190), new Vector2(0.5f, 1f));
        title = LUUI.Fancy(LUUI.Txt(ribbon.rectTransform, "Baslik", "", 64, Color.white, true));
        LUUI.Stretch(title.rectTransform, 130, 54, 130, 0);
        title.resizeTextForBestFit = true; title.resizeTextMinSize = 36; title.resizeTextMaxSize = 64;
        title.verticalOverflow = VerticalWrapMode.Truncate;
        LUUI.DropShadow(title, LUUI.A(Color.black, 0.35f), 4f);

        plate = LUUI.Panel(card, "ResimZemin", LUUI.WalnutPanel, 40f).rectTransform;
        LUUI.Place(plate, new Vector2(0.5f, 1f), new Vector2(0, -136), new Vector2(310, 292), new Vector2(0.5f, 1f));
        pic = LUUI.Img(plate, "Resim", null, Color.white);
        LUUI.Stretch(pic.rectTransform, 44, 38, 44, 38);
        over = LUUI.Img(pic.rectTransform, "Ust", null, Color.white);
        LUUI.Stretch(over.rectTransform);

        guyShadow = LUUI.Img(card, "Golge", LUSkin.Art("Harita/cirak_golge"), new Color(0.35f, 0.18f, 0.08f, 0.45f));
        guyShadow.preserveAspect = false;
        LUUI.Place(guyShadow.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, -438), new Vector2(310, 72), new Vector2(0.5f, 0.5f));
        guy = LUUI.Img(card, "Cirak", null, Color.white);
        LUUI.Place(guy.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, -444), new Vector2(10, 10), new Vector2(0.5f, 0f));

        text = LUUI.Txt(card, "Yazi", "", 46, LUUI.Ink, true);
        LUUI.Stretch(text.rectTransform, 92, 262, 92, 446);
        text.resizeTextForBestFit = true; text.resizeTextMinSize = 30; text.resizeTextMaxSize = 46;
        text.verticalOverflow = VerticalWrapMode.Truncate;
        ok = LUUI.Btn(card, "Tamam", "", LUUI.Green, LUUI.GreenDark, Color.white, 54, Next, 40f, 10f);
        LUUI.Place(ok.root, new Vector2(0.5f, 0f), new Vector2(0, 96), new Vector2(560, 144), new Vector2(0.5f, 0f));
        no = LUUI.Btn(card, "Gec", "", LUUI.WalnutPanel, LUUI.DarkPill, LUUI.Cream, 40, Skip, 40f, 10f);
        LUUI.Place(no.root, new Vector2(0.5f, 0f), new Vector2(0, 84), new Vector2(420, 112), new Vector2(0.5f, 0f));
        count = LUUI.Txt(card, "Sayfa", "", 30, LUUI.InkSoft, true);
        LUUI.Place(count.rectTransform, new Vector2(0.5f, 0f), new Vector2(0, 42), new Vector2(240, 50), new Vector2(0.5f, 0f));   // dugmenin altinda, ortada (kosede cicege degiyordu)
        count.alignment = TextAnchor.MiddleCenter;
    }

    public void Open(Page p, Action onDone = null) => Open(new List<Page> { p }, onDone);

    public void Open(List<Page> list, Action onDone = null)
    {
        EnsureBuilt();
        pages.Clear(); pages.AddRange(list);
        at = 0; done = onDone;
        transform.SetAsLastSibling();
        LUApp.I.KeepOverlaysOnTop();
        Show(0.15f);
        Fill();
        LUApp.I.RefreshInput();
    }

    void Fill()
    {
        var p = pages[at];
        title.text = p.title ?? LULoc.T("tip.title");
        text.text = p.text;
        bool g = p.guy != null;
        plate.gameObject.SetActive(!g); guy.gameObject.SetActive(g); guyShadow.gameObject.SetActive(g);
        if (g) LUResult.SetGuy(guy, p.guy, 322f);
        pic.sprite = p.pic; pic.preserveAspect = true;
        over.sprite = p.over; over.enabled = p.over != null; over.preserveAspect = true;
        bool two = p.no != null;
        card.sizeDelta = new Vector2(920, two ? 1090 : 960);
        no.root.gameObject.SetActive(two);
        if (two) no.label.text = p.no;
        ok.root.anchoredPosition = new Vector2(0, two ? 216 : 96);
        text.rectTransform.offsetMin = new Vector2(92, two ? 376 : 262);
        bool last = at == pages.Count - 1;
        ok.label.text = !string.IsNullOrEmpty(p.button) ? p.button : LULoc.T(last ? "tip.ok" : "tip.next");
        count.text = pages.Count > 1 ? (at + 1) + "/" + pages.Count : "";
        StartCoroutine(LUUI.Pop(card, 0.3f, at == 0 ? 0.65f : 0.94f));
    }

    // cirak hafifce sallanir
    void Update()
    {
        if (guy == null || LUSave.calm || !guy.gameObject.activeInHierarchy) return;
        float t = Time.unscaledTime, s = 1f + 0.018f * Mathf.Sin(t * 3f);
        guy.rectTransform.localScale = new Vector3(2f - s, s, 1f);
        guy.rectTransform.localRotation = Quaternion.Euler(0, 0, Mathf.Sin(t * 1.7f) * 2f);
    }

    void Next()
    {
        if (++at < pages.Count) { Fill(); return; }
        Close();
        var d = done; done = null;
        d?.Invoke();
    }

    void Skip()
    {
        var n = pages[at].onNo;
        done = null;
        Close();
        n?.Invoke();
    }

    public void PressDebug(bool yes) { if (yes) Next(); else Skip(); }

    // sonraki adimi calistirmadan kapat (ekran turu icin)
    public void CloseNow() { if (Visible) { done = null; Close(); } }

    public override bool Back() { if (pages[at].no != null) Skip(); else Next(); return true; }
    void Close()
    {
        Hide(0.15f);
        LUApp.I.RefreshInput();
    }
}
