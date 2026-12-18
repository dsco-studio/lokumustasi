using UnityEngine;
using UnityEngine.UI;

// Carsi: altin paketleri ve reklamsiz oyun (gercek para), guclendiriciler (altinla).
public class LUCarsi : LUScreen
{
    // altinla satilan guclendiriciler: LUSave.boosters yeri, 3'lu paket fiyati
    static readonly int[] BoosterSlot = { 0, 1, 2, 3, 4, 5 };
    static int[] BoosterPrice => LUEkonomi.BoosterPrice;
    static readonly string[] BoosterKey = { "hud.hammer", "hud.ladle", "hud.shuffle", "start.line", "start.bomb", "start.rainbow" };

    RectTransform content;
    int freeShown = -1; float nextCheck;
    ScrollRect scroll;

    protected override void Build()
    {
        LUUI.Backdrop(transform, "Backgrounds/arka_ana", LUUI.Hex("4A2536"));
        var safe = SafeArea();

        var back = LUSkin.Icon("ikon_geri") != null
            ? LUUI.IconBtn(safe, "Geri", LUSkin.Icon("ikon_geri"), LUUI.WalnutPanel, LUUI.DarkPill, Close, 0.62f)
            : LUUI.Btn(safe, "Geri", "<", LUUI.WalnutPanel, LUUI.DarkPill, LUUI.Cream, 70, Close, 30, 8);
        LUUI.Place(back.root, new Vector2(0, 1), new Vector2(30, -30), new Vector2(130, 130), new Vector2(0, 1));
        var flag = LUUI.Img(safe, "Sancak", null, Color.white);
        LUUI.Ribbon(flag, true);
        LUUI.Place(flag.rectTransform, new Vector2(0.5f, 1), new Vector2(-62, -26), new Vector2(540, 127), new Vector2(0.5f, 1));
        var title = LUUI.Txt(flag.rectTransform, "Baslik", LULoc.T("shop.title"), 58, LUUI.Cream, true);
        LUUI.Fancy(title);
        LUUI.Stretch(title.rectTransform, 90, 38, 90, 0);
        LUUI.StatPill(safe, "ikon_coin", new Vector2(1, 1), new Vector2(-30, -46), 300, out _);

        content = LUUI.ScrollList(safe, 268f, out scroll);
        LUIAP.Changed += () => { if (Visible) Fill(); };
    }

    protected override void OnShow()
    {
        Fill();
        scroll.verticalNormalizedPosition = 1f;
    }

    public void ScrollTo(float k) { Canvas.ForceUpdateCanvases(); scroll.verticalNormalizedPosition = k; }

    void Fill()
    {
        foreach (Transform t in content) Destroy(t.gameObject);

        // reklamla bedava altin
        int left = freeShown = LUBonus.CoinAdsLeft;
        Header(LULoc.T("shop.sectionFree"));
        Card(LUSkin.Icon("ikon_altinlar", LUSprites.Pastry(3)), null, false, LULoc.F("iap.coins.desc", LUBonus.CoinAmount),
             left > 0 ? LULoc.F("shop.free.d", left) : LULoc.T("shop.free.none"), LULoc.T(left > 0 ? "shop.watch" : "shop.tomorrow"), left > 0,
             LUUI.Green, WatchFree);

        // gercek para
        if (LUIAP.Available)
        {
            Header(LULoc.T("shop.sectionPacks"));
            foreach (var it in LUIAP.Items)
            {
                if (LUIAP.RemoveAdsOwnedSkip(it)) continue;
                bool owned = LUIAP.Owned(it);
                Sprite icon = it.removesAds && it.coins > 0 ? LUSkin.Icon("magaza_paket", LUSprites.Package)
                            : it.removesAds ? LUSkin.Icon("magaza_reklamsiz", LUSprites.Jar)
                            : it.coins >= LUEkonomi.PackLarge ? LUSkin.Icon("magaza_hazine", LUSprites.Pastry(3))
                            : it.coins >= LUEkonomi.PackMedium ? LUSkin.Icon("magaza_sandik", LUSprites.Pastry(3))
                            : LUSkin.Icon("magaza_kese", LUSprites.Pastry(3));
                string desc = it.descKey == "iap.coins.desc" ? LULoc.F(it.descKey, LULoc.N(it.coins)) : LULoc.T(it.descKey);
                var item = it;
                Card(icon, null, false, LULoc.T(it.nameKey), desc, owned ? LULoc.T("shop.owned") : LUIAP.Price(it), !owned,
                     it.id == "lu_master_pack" ? LUUI.Rose : LUUI.Green, () => LUIAP.Buy(item));
            }
        }

        // altinla guclendiriciler
        boosterHead = Header(LULoc.T("shop.sectionBoosters"));
        for (int i = 0; i < BoosterSlot.Length; i++)
        {
            int k = i;
            var it = LUInfo.Boosters[BoosterSlot[i]];
            Card(it.pic(), null, false, "3 × " + it.Name, BoosterSlot[i] >= 3 ? it.StartDesc : it.Desc, LUUI_Coins(BoosterPrice[i]), true, LUUI.Copper, () => BuyBooster(k), true, LULoc.F("shop.have", LUSave.boosters[BoosterSlot[i]]));
        }

        if (LUIAP.Available)
        {
            var restore = LUUI.Btn(content, "GeriYukle", LULoc.T("set.restore"), LUUI.WalnutPanel, LUUI.DarkPill, LUUI.Cream, 38, () => LUIAP.Restore(), 34, 8);
            restore.root.gameObject.AddComponent<LayoutElement>().preferredHeight = 110;
        }
    }

    public void WatchFree() => LUBonus.WatchCoins(() => { if (Visible) Fill(); });

    static string LUUI_Coins(int n) => LULoc.N(n);

    RectTransform boosterHead;
    RectTransform Header(string text)
    {
        var t = LUUI.Txt(content, "Bolum", text, 50, LUUI.Cream, true, TextAnchor.MiddleCenter);
        LUUI.DropShadow(t, LUUI.A(Color.black, 0.6f), 4f);
        t.gameObject.AddComponent<LayoutElement>().preferredHeight = 80;
        return t.rectTransform;
    }

    void Card(Sprite icon, Sprite overlay, bool darkBg, string name, string desc, string price, bool enabled, Color btnColor, UnityEngine.Events.UnityAction onBuy, bool coinPrice = false, string have = null)
    {
        var card = LUUI.Panel(content, "Kart", LUUI.Cream, 36f).rectTransform;
        card.gameObject.AddComponent<LayoutElement>().preferredHeight = have != null ? 264 : 224;
        var ib = LUUI.Panel(card, "IkonZemin", LUUI.WalnutPanel, 30f).rectTransform;
        LUUI.Place(ib, new Vector2(0, 0.5f), new Vector2(88, 0), new Vector2(150, 142), new Vector2(0, 0.5f));
        var ic0 = LUUI.Img(ib, "Ikon", icon, Color.white);
        ic0.preserveAspect = true;
        { float m = darkBg ? 22 : 13; LUUI.Stretch(ic0.rectTransform, m, m, m, m); }
        if (overlay != null)
        {
            var ic = LUUI.Img(ic0.rectTransform, "Isaret", overlay, Color.white);
            LUUI.Stretch(ic.rectTransform);
        }

        var n = LUUI.Txt(card, "Ad", name, 44, LUUI.Ink, true, TextAnchor.LowerLeft);
        LUUI.Place(n.rectTransform, new Vector2(0, 1), new Vector2(258, -34), new Vector2(430, 60), new Vector2(0, 1));
        n.verticalOverflow = VerticalWrapMode.Truncate;
        n.resizeTextForBestFit = true; n.resizeTextMinSize = 28; n.resizeTextMaxSize = 44;
        var d = LUUI.Txt(card, "Aciklama", desc, 30, LUUI.Ink, false, TextAnchor.UpperLeft);
        LUUI.Stretch(d.rectTransform, 258, 36, 356, 98);
        d.resizeTextForBestFit = true; d.resizeTextMinSize = 18; d.resizeTextMaxSize = 28; d.verticalOverflow = VerticalWrapMode.Truncate;

        var b = LUUI.Btn(card, "Al", price, enabled ? btnColor : LUUI.Disabled, LUUI.A(Color.black, 0.25f), Color.white, 40, onBuy, 30f, 8f);
        b.root.anchorMin = b.root.anchorMax = new Vector2(1, 0.5f);
        b.root.pivot = new Vector2(1, 0.5f);
        b.root.anchoredPosition = new Vector2(-84, 0);
        b.root.sizeDelta = new Vector2(270, 112);
        if (have != null)
        {
            b.root.anchoredPosition = new Vector2(-84, 22);
            var h = LUUI.OneLine(LUUI.Txt(card, "Elinde", have, 32, LUUI.Ink, true));
            LUUI.Place(h.rectTransform, new Vector2(1, 0.5f), new Vector2(-118, -62), new Vector2(206, 44), new Vector2(1, 0.5f));
        }
        // yazi, dugmenin iki yanindaki lale suslerine binmesin
        LUUI.OneLine(b.label, 22);
        LUUI.Stretch(b.label.rectTransform, 69, 20, 69, 20);
        b.button.interactable = enabled;
        if (coinPrice)
        {
            var coin = LUUI.Img(b.face.rectTransform, "Altin", LUSkin.Icon("ikon_coin", LUUI.Circle), LUSkin.Icon("ikon_coin") != null ? Color.white : LUUI.Gold);
            LUUI.Place(coin.rectTransform, new Vector2(0, 0.5f), new Vector2(52, 0), new Vector2(46, 46), new Vector2(0, 0.5f));
            b.label.rectTransform.offsetMin = new Vector2(102, b.label.rectTransform.offsetMin.y);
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

    // gece yarisi gecince bedava altin haklari ekran acikken de yenilenir
    void Update()
    {
        if (!Visible || Time.unscaledTime < nextCheck) return;
        nextCheck = Time.unscaledTime + 1f;
        if (LUBonus.CoinAdsLeft != freeShown) Fill();
    }

    // baska bir pencerenin ustunde acilir (Hamlen bitti); kapaninca oraya doner
    System.Action onClose;
    System.Collections.IEnumerator ToBoosters()
    {
        yield return null;   // eski satirlar silinsin, yerlesim otursun
        Canvas.ForceUpdateCanvases();
        float max = Mathf.Max(0, content.rect.height - scroll.viewport.rect.height);
        scroll.StopMovement();
        content.anchoredPosition = new Vector2(content.anchoredPosition.x, Mathf.Clamp(-boosterHead.anchoredPosition.y - 60f, 0, max));
    }

    public void OpenOver(System.Action done, bool boosters = false)
    {
        onClose = done;
        transform.SetAsLastSibling();
        LUApp.I.KeepOverlaysOnTop();
        Show(0.2f);
        LUApp.I.RefreshInput();   // alttaki tahtaya dokunus gecmesin
        if (boosters) StartCoroutine(ToBoosters());
    }
    public void CloseDebug() => Close();

    public override bool Back() { Close(); return true; }
    void Close()
    {
        Hide(0.2f);
        var d = onClose; onClose = null;
        d?.Invoke();
        LUApp.I.Menu.Refresh();
        LUApp.I.RefreshInput();
    }
}
