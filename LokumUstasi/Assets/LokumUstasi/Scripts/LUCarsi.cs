using UnityEngine;
using UnityEngine.UI;

// Carsi: altin paketleri ve reklamsiz oyun (gercek para), guclendiriciler (altinla).
public class LUCarsi : LUScreen
{
    // altinla satilan guclendiriciler: LUSave.boosters yeri, 3'lu paket fiyati
    static readonly int[] BoosterSlot = { 0, 1, 2, 3, 4, 5 };
    static readonly int[] BoosterPrice = { 1500, 1800, 900, 900, 1200, 1800 };
    static readonly string[] BoosterKey = { "hud.hammer", "hud.ladle", "hud.shuffle", "start.line", "start.bomb", "start.rainbow" };

    RectTransform content;
    Text coinText;
    ScrollRect scroll;

    protected override void Build()
    {
        LUUI.Backdrop(transform, "Backgrounds/arka_ana", LUUI.Hex("4A2536"));
        var safe = SafeArea();

        var back = LUSkin.Icon("ikon_geri") != null
            ? LUUI.IconBtn(safe, "Geri", LUSkin.Icon("ikon_geri"), LUUI.WalnutPanel, LUUI.DarkPill, Close, 0.62f)
            : LUUI.Btn(safe, "Geri", "<", LUUI.WalnutPanel, LUUI.DarkPill, LUUI.Cream, 70, Close, 30, 8);
        LUUI.Place(back.root, new Vector2(0, 1), new Vector2(30, -30), new Vector2(130, 130), new Vector2(0, 1));
        var title = LUUI.Txt(safe, "Baslik", LULoc.T("shop.title"), 84, LUUI.Gold, true);
        LUUI.Place(title.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -36), new Vector2(560, 110), new Vector2(0.5f, 1));
        LUUI.Outline(title, LUUI.CopperDark, 5f);
        coinText = LUUI.CoinPill(safe, new Vector2(1, 1), new Vector2(-30, -40), out var coinRoot);
        coinRoot.pivot = new Vector2(1, 1);

        var view = LUUI.Node(safe, "Liste");
        view.anchorMin = Vector2.zero; view.anchorMax = Vector2.one;
        view.offsetMin = new Vector2(0, 20); view.offsetMax = new Vector2(0, -180);
        view.gameObject.AddComponent<RectMask2D>();
        var hit = view.gameObject.AddComponent<Image>();
        hit.color = new Color(0, 0, 0, 0);
        scroll = view.gameObject.AddComponent<ScrollRect>();
        scroll.horizontal = false;
        scroll.scrollSensitivity = 30;
        content = LUUI.Node(view, "Kartlar");
        content.anchorMin = new Vector2(0, 1); content.anchorMax = new Vector2(1, 1);
        content.pivot = new Vector2(0.5f, 1);
        content.offsetMin = content.offsetMax = Vector2.zero;
        var vl = content.gameObject.AddComponent<VerticalLayoutGroup>();
        vl.spacing = 24;
        vl.padding = new RectOffset(40, 40, 10, 160);
        vl.childControlWidth = true; vl.childControlHeight = true;
        vl.childForceExpandWidth = true; vl.childForceExpandHeight = false;
        content.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        scroll.content = content;
        scroll.viewport = view;
        LUIAP.Changed += () => { if (Visible) Fill(); };
    }

    protected override void OnShow()
    {
        Fill();
        scroll.verticalNormalizedPosition = 1f;
    }

    void Fill()
    {
        foreach (Transform t in content) Destroy(t.gameObject);
        coinText.text = LUSave.coins.ToString("N0");

        // gercek para
        if (LUIAP.Available)
        {
            Header(LULoc.T("shop.sectionPacks"));
            foreach (var it in LUIAP.Items)
            {
                if (LUIAP.RemoveAdsOwnedSkip(it)) continue;
                bool owned = LUIAP.Owned(it);
                Sprite icon = it.removesAds && it.coins > 0 ? LUSprites.Package
                            : it.removesAds ? LUSkin.Icon("magaza_reklamsiz", LUSprites.Jar)
                            : it.coins >= 9000 ? LUSkin.Icon("magaza_hazine", LUSprites.Pastry(3))
                            : it.coins >= 3000 ? LUSkin.Icon("magaza_sandik", LUSprites.Pastry(3))
                            : LUSkin.Icon("magaza_kese", LUSprites.Pastry(3));
                string desc = it.descKey == "iap.coins.desc" ? LULoc.F(it.descKey, it.coins.ToString("N0")) : LULoc.T(it.descKey);
                var item = it;
                Card(icon, null, false, LULoc.T(it.nameKey), desc, owned ? LULoc.T("shop.owned") : LUIAP.Price(it), !owned,
                     it.id == "lu_master_pack" ? LUUI.Rose : LUUI.Green, () => LUIAP.Buy(item));
            }
        }

        // altinla guclendiriciler
        Header(LULoc.T("shop.sectionBoosters"));
        for (int i = 0; i < BoosterSlot.Length; i++)
        {
            int k = i;
            Sprite icon = i == 0 ? LUSkin.Icon("ikon_merdane", LUSprites.BombMark) : i == 1 ? LUSkin.Icon("ikon_kepce", LUSprites.Stripes)
                        : i == 2 ? LUSkin.Icon("ikon_karistir", LUSprites.Ring) : i == 5 ? LUSprites.Rainbow : LUSprites.Piece(0);
            Sprite over = i == 3 ? LUSprites.Stripes : i == 4 ? LUSprites.BombMark : null;
            string desc = LULoc.F("shop.have", LUSave.boosters[BoosterSlot[i]]);
            Card(icon, over, i <= 2, "3 × " + LULoc.T(BoosterKey[i]), desc, LUUI_Coins(BoosterPrice[i]), true, LUUI.Copper, () => BuyBooster(k), true);
        }

        if (LUIAP.Available)
        {
            var restore = LUUI.Btn(content, "GeriYukle", LULoc.T("set.restore"), LUUI.WalnutPanel, LUUI.DarkPill, LUUI.Cream, 38, () => LUIAP.Restore(), 34, 8);
            restore.root.gameObject.AddComponent<LayoutElement>().preferredHeight = 110;
        }
    }

    static string LUUI_Coins(int n) => n.ToString("N0");

    void Header(string text)
    {
        var t = LUUI.Txt(content, "Bolum", text, 48, LUUI.Gold, true, TextAnchor.MiddleLeft);
        t.gameObject.AddComponent<LayoutElement>().preferredHeight = 80;
    }

    void Card(Sprite icon, Sprite overlay, bool darkBg, string name, string desc, string price, bool enabled, Color btnColor, UnityEngine.Events.UnityAction onBuy, bool coinPrice = false)
    {
        var card = LUUI.Panel(content, "Kart", LUUI.Cream, 36f).rectTransform;
        card.gameObject.AddComponent<LayoutElement>().preferredHeight = 220;
        var ib = LUUI.Panel(card, "IkonZemin", darkBg ? LUUI.WalnutPanel : LUUI.CreamDark, 30f).rectTransform;
        LUUI.Place(ib, new Vector2(0, 0.5f), new Vector2(24, 0), new Vector2(168, 168), new Vector2(0, 0.5f));
        var ic0 = LUUI.Img(ib, "Ikon", icon, Color.white);
        ic0.preserveAspect = true;
        LUUI.Stretch(ic0.rectTransform, darkBg ? 26 : 10, darkBg ? 26 : 10, darkBg ? 26 : 10, darkBg ? 26 : 10);
        if (overlay != null)
        {
            var ic = LUUI.Img(ic0.rectTransform, "Isaret", overlay, Color.white);
            LUUI.Stretch(ic.rectTransform);
        }

        var n = LUUI.Txt(card, "Ad", name, 44, LUUI.Ink, true, TextAnchor.LowerLeft);
        LUUI.Stretch(n.rectTransform, 214, 112, 326, 22);
        n.resizeTextForBestFit = true; n.resizeTextMinSize = 28; n.resizeTextMaxSize = 44;
        var d = LUUI.Txt(card, "Aciklama", desc, 30, LUUI.InkSoft, false, TextAnchor.UpperLeft);
        LUUI.Stretch(d.rectTransform, 214, 14, 326, 112);
        d.resizeTextForBestFit = true; d.resizeTextMinSize = 18; d.resizeTextMaxSize = 28;

        var b = LUUI.Btn(card, "Al", price, enabled ? btnColor : LUUI.Disabled, LUUI.A(Color.black, 0.25f), Color.white, 40, onBuy, 30f, 8f);
        b.root.anchorMin = b.root.anchorMax = new Vector2(1, 0.5f);
        b.root.pivot = new Vector2(1, 0.5f);
        b.root.anchoredPosition = new Vector2(-24, 0);
        b.root.sizeDelta = new Vector2(280, 120);
        b.button.interactable = enabled;
        if (coinPrice)
        {
            var coin = LUUI.Img(b.face.rectTransform, "Altin", LUSkin.Icon("ikon_coin", LUUI.Circle), LUSkin.Icon("ikon_coin") != null ? Color.white : LUUI.Gold);
            LUUI.Place(coin.rectTransform, new Vector2(0, 0.5f), new Vector2(24, 4), new Vector2(46, 46), new Vector2(0, 0.5f));
            b.label.rectTransform.offsetMin = new Vector2(60, b.label.rectTransform.offsetMin.y);
        }
    }

    void BuyBooster(int i)
    {
        int price = BoosterPrice[i];
        if (LUSave.coins < price) { LUApp.I.Toast(LULoc.T("lose.noCoins")); return; }
        LUSave.coins -= price;
        LUSave.boosters[BoosterSlot[i]] += 3;
        LUSave.Save();
        LUCloud.SaveSoon();
        LUAudio.Coin();
        LUAnalytics.Event("booster_buy", "kind", i);
        LUApp.I.Toast(LULoc.T("shop.bought"));
        Fill();
    }

    void Close()
    {
        Hide(0.2f);
        LUApp.I.Menu.Refresh();
        LUApp.I.RefreshInput();
    }
}
