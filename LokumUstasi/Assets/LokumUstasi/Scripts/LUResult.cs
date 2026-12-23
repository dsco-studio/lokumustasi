using UnityEngine;
using UnityEngine.UI;

// Bolum sonu penceresi: kazandin (odul) ya da hamlen bitti (+5 hamle / tekrar dene).
public class LUResult : LUScreen
{
    static int MoreMovesCost => LUBonus.MovesCost;

    RectTransform panel, winBox, loseBox, goalsRow;
    Text title, starText, coinText, bonusText, coinBtnText;
    RectTransform starTile, coinTile;
    Text almost;
    LUUI.ButtonParts repairBtn;
    LUStat stat;
    LUUI.ButtonParts adBtn, coinBtn;


    protected override void Build()
    {
        var dim = LUUI.Img(transform, "Karartma", null, LUUI.A(Color.black, 0.62f), true);
        LUUI.Stretch(dim.rectTransform);

        panel = LUUI.Panel(transform, "Pencere", LUUI.Cream, 56f, true).rectTransform;
        LUUI.Place(panel, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(940, 1150));
        LUUI.Outline(panel.GetComponent<Image>(), LUUI.Copper, 6f);

        // manzara: kazaninca bayrakli sabah dukkani, kaybedince aksam dukkani
        scene = LUUI.Img(panel, "Manzara", LUSkin.Art("Sonuc/sabah"), Color.white);
        scene.preserveAspect = false;
        var sr = scene.rectTransform;
        sr.anchorMin = new Vector2(0, 1); sr.anchorMax = new Vector2(1, 1); sr.pivot = new Vector2(0.5f, 1);
        sr.anchoredPosition = new Vector2(0, -60);
        var trim = LUUI.Panel(sr, "Altlik", LUUI.Gold, 8f).rectTransform;
        trim.anchorMin = new Vector2(0, 0); trim.anchorMax = new Vector2(1, 0); trim.pivot = new Vector2(0.5f, 0.5f);
        trim.sizeDelta = new Vector2(12, 18); trim.anchoredPosition = Vector2.zero;

        var ribbon = LUUI.Panel(panel, "Serit", LUUI.Rose, 40f).rectTransform;
        LUUI.Place(ribbon, new Vector2(0.5f, 1f), new Vector2(0, 50), new Vector2(760, 150), new Vector2(0.5f, 1f));
        LUUI.Ribbon(ribbon.GetComponent<Image>());
        LUUI.Place(ribbon, new Vector2(0.5f, 1f), new Vector2(0, 70), new Vector2(860, 190), new Vector2(0.5f, 1f));
        title = LUUI.Fancy(LUUI.Txt(ribbon, "Baslik", "", 74, Color.white, true));
        LUUI.Stretch(title.rectTransform, 150, 56, 150, 0);
        LUUI.DropShadow(title, LUUI.A(Color.black, 0.35f), 5f);

        // toplam altin: pencerenin hemen altinda, iki sonucta da
        LUUI.StatPill(panel, "ikon_coin", new Vector2(0.5f, 0f), new Vector2(0, -22), 330, out var pill);
        pill.pivot = new Vector2(0.5f, 1f);
        stat = pill.GetComponent<LUStat>();

        // ---- kazandi ----
        winBox = LUUI.Stretch(LUUI.Node(panel, "Kazandi"), 60, 92, 60, 160);
        winGuy = Guy(winBox, -238f, out winShadow);
        starTile = Tile(-190, "ikon_yildiz", LULoc.T("win.star"), out starText);
        coinTile = Tile(190, "ikon_altinlar", LULoc.T("win.coins"), out coinText);
        bonusText = LUUI.Txt(winBox, "Bonus", "", 36, LUUI.Ink, true);
        LUUI.Place(bonusText.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, -606), new Vector2(780, 50), new Vector2(0.5f, 1f));
        BuildChest();
        repairBtn = LUUI.Btn(winBox, "Onar", LULoc.T("win.repair"), LUUI.Gold, LUUI.GoldDark, LUUI.Ink, 48, () => LUApp.I.NextLevel(true), 50f, 12f);
        LUUI.Place(repairBtn.root, new Vector2(0.5f, 0f), new Vector2(0, 172), new Vector2(600, 134), new Vector2(0.5f, 0f));
        nextBtn = LUUI.Btn(winBox, "Devam", LULoc.T("win.next"), LUUI.Green, LUUI.GreenDark, Color.white, 66, () => LUApp.I.NextLevel(), 50f, 14f);
        LUUI.Place(nextBtn.root, new Vector2(0.5f, 0f), new Vector2(0, 0), new Vector2(600, 164), new Vector2(0.5f, 0f));

        // ---- kaybetti ----
        loseBox = LUUI.Stretch(LUUI.Node(panel, "Kaybetti"), 60, 96, 60, 160);
        loseGuy = Guy(loseBox, -222f, out loseShadow);
        loseShadow.anchoredPosition += new Vector2(-96, 0);
        almost = LUUI.Txt(loseBox, "AzKaldi", LULoc.T("lose.almost"), 48, LUUI.Ink, true);
        LUUI.Place(almost.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, -318), new Vector2(800, 62), new Vector2(0.5f, 1f));
        goalsRow = LUUI.Node(loseBox, "Kalanlar");
        LUUI.Place(goalsRow, new Vector2(0.5f, 1f), new Vector2(0, -386), new Vector2(760, 180), new Vector2(0.5f, 1f));

        // seri tehlikede
        var sp = LUUI.Img(loseBox, "Seri", null, Color.white);
        LUSkin.Use(sp, "UI/kapsul_sade", new Vector4(66, 59, 66, 59));
        streakPill = LUUI.Place(sp.rectTransform, new Vector2(0.5f, 1f), new Vector2(24, -586), new Vector2(520, 80), new Vector2(0.5f, 1f));
        var cup = LUUI.Img(streakPill, "Kupa", LUSkin.Icon("menu_kupa"), Color.white);
        LUUI.Place(cup.rectTransform, new Vector2(0, 0.5f), new Vector2(26, 4), new Vector2(108, 108), new Vector2(0.5f, 0.5f));
        streakText = LUUI.OneLine(LUUI.Txt(streakPill, "Yazi", "", 38, LUUI.Cream, true), 24);
        LUUI.Stretch(streakText.rectTransform, 86, 12, 34, 12);

        // iki teklif karti: reklam ya da altin karsiligi +5 hamle
        adBtn = Offer("Reklam", "Sonuc/kart_altin", LUUI.Gold, "ikon_film", OnAdMoves, out adLabel);
        adLabel.text = LULoc.T("lose.ad");
        coinBtn = Offer("Altin", "Sonuc/kart_bakir", LUUI.Copper, "ikon_coin", OnCoinMoves, out coinBtnText);
        // altin yetmiyorsa: yesil arti, dokununca Carsi
        var plus = LUUI.IconBtn(coinBtn.face.rectTransform, "AltinAl", LUSkin.Icon("ikon_arti"), LUUI.Emerald, LUUI.GreenDark, OnCoinMoves, 0.56f);
        buyPlus = LUUI.Place(plus.root, new Vector2(1f, 0f), new Vector2(0, 16), new Vector2(92, 92), new Vector2(0.5f, 0.5f));

        var home = LUUI.IconBtn(loseBox, "Menu", LUSkin.Icon("menu_ana"), LUUI.WalnutPanel, LUUI.DarkPill, () => Leave(false), 0.66f);
        LUUI.Place(home.root, new Vector2(0.5f, 0f), new Vector2(-290, 0), new Vector2(148, 148), new Vector2(0.5f, 0f));
        var retry = LUUI.Btn(loseBox, "Tekrar", LULoc.T("lose.retry"), LUUI.Green, LUUI.GreenDark, Color.white, 56, () => Leave(true), 44f, 12f);
        LUUI.Place(retry.root, new Vector2(0.5f, 0f), new Vector2(88, 0), new Vector2(570, 148), new Vector2(0.5f, 0f));

        BuildChestLayer();
    }

    Image scene;
    Text adLabel, streakText;
    RectTransform streakPill, buyPlus;
    LUUI.ButtonParts nextBtn;

    // dikey cini kart: oklu lokumlar, buyuk "+5", altta fiyat plakasi
    LUUI.ButtonParts Offer(string name, string art, Color fallback, string icon, UnityEngine.Events.UnityAction onTap, out Text price)
    {
        var b = LUUI.Btn(loseBox, name, "", fallback, LUUI.CopperDark, Color.white, 10, onTap, 40f, 0f);
        LUUI.Place(b.root, new Vector2(0.5f, 1f), Vector2.zero, new Vector2(264, 404), new Vector2(0.5f, 1f));
        var s = LUSkin.Art(art);
        if (s != null)
        {
            var fit = b.face.GetComponent<LUSkinFit>(); if (fit != null) fit.off = true;
            b.face.sprite = s; b.face.type = Image.Type.Simple; b.face.preserveAspect = false; b.face.color = Color.white;
        }
        var f = b.face.rectTransform;
        var ic = LUUI.Img(f, "Simge", LUSkin.Art("Sonuc/hamle"), Color.white);
        LUUI.Place(ic.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, -80), new Vector2(158, 128), new Vector2(0.5f, 1f));
        var five = LUUI.Txt(f, "Arti", "+5", 96, Color.white, true);
        LUUI.Place(five.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, -196), new Vector2(180, 96), new Vector2(0.5f, 1f));
        var mv = LUUI.Txt(f, "Hamle", LULoc.T("lose.moves"), 36, Color.white, true);
        LUUI.Place(mv.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, -280), new Vector2(180, 46), new Vector2(0.5f, 1f));
        foreach (var t in new[] { five, mv })
        {
            var o = t.gameObject.AddComponent<Outline>(); o.effectColor = LUUI.A(LUUI.Hex("4A1E0C"), 0.75f); o.effectDistance = new Vector2(3, -3);
            LUUI.DropShadow(t, LUUI.A(Color.black, 0.35f), 4f);
        }
        var tag = LUUI.Img(f, "Plaka", null, Color.white);
        LUSkin.Use(tag, "UI/etiket", new Vector4(96, 59, 96, 59));
        LUUI.Place(tag.rectTransform, new Vector2(0.5f, 0f), new Vector2(0, 14), new Vector2(292, 84), new Vector2(0.5f, 0.5f));
        var pi = LUUI.Img(tag.rectTransform, "Ikon", LUSkin.Icon(icon), Color.white);
        LUUI.Place(pi.rectTransform, new Vector2(0, 0.5f), new Vector2(68, 2), new Vector2(66, 66), new Vector2(0.5f, 0.5f));
        price = LUUI.OneLine(LUUI.Txt(tag.rectTransform, "Fiyat", "", 40, LUUI.Ink, true), 22);
        LUUI.Stretch(price.rectTransform, 104, 12, 46, 12);
        return b;
    }

    // ---------- Lokum sandigi ----------

    RectTransform chestRow, chestFill, chestPic;
    Text chestNum;
    RectTransform layer, bigChest, boostTile, goldTile, layerRibbon;
    Image bigChestImg, glow, boostIcon;
    Text goldText, boostText;
    LUUI.ButtonParts takeBtn;
    LUChest.Gain gain;

    void BuildChest()
    {
        chestRow = LUUI.Panel(winBox, "Sandik", LUUI.WalnutPanel, 36f).rectTransform;
        LUUI.Place(chestRow, new Vector2(0.5f, 1f), new Vector2(34, -672), new Vector2(728, 138), new Vector2(0.5f, 1f));
        var im = LUUI.Img(chestRow, "Resim", LUSkin.Art("Sonuc/sandik_kapali"), Color.white);
        chestPic = LUUI.Place(im.rectTransform, new Vector2(0, 0.5f), new Vector2(46, 6), new Vector2(186, 186), new Vector2(0.5f, 0.5f));
        var n = LUUI.Txt(chestRow, "Ad", LULoc.T("chest.name"), 38, LUUI.Cream, true, TextAnchor.MiddleLeft);
        LUUI.Place(n.rectTransform, new Vector2(0, 1), new Vector2(164, -18), new Vector2(520, 46), new Vector2(0, 1));
        var bar = LUUI.Panel(chestRow, "Yol", LUUI.DarkPill, 22f).rectTransform;
        LUUI.Place(bar, new Vector2(0, 0), new Vector2(156, 20), new Vector2(534, 50), new Vector2(0, 0));
        var fill = LUUI.Img(bar, "Dolu", null, Color.white);
        LUSkin.Use(fill, "UI/bar_mercan", new Vector4(29, 29, 29, 29));
        chestFill = fill.rectTransform;
        chestFill.anchorMin = Vector2.zero; chestFill.anchorMax = new Vector2(0, 1);
        chestFill.offsetMin = new Vector2(8, 8); chestFill.offsetMax = new Vector2(-8, -8);
        chestNum = LUUI.Txt(bar, "Sayi", "", 32, Color.white, true);
        LUUI.Stretch(chestNum.rectTransform);
        LUUI.DropShadow(chestNum, LUUI.A(Color.black, 0.6f), 3f);
    }

    void SetChest(float v)
    {
        float k = Mathf.Clamp01(v / LUChest.Need);
        chestFill.gameObject.SetActive(k > 0.01f);
        chestFill.anchorMax = new Vector2(Mathf.Max(0.12f, k), 1);
        chestNum.text = Mathf.RoundToInt(Mathf.Min(v, LUChest.Need)) + "/" + LUChest.Need;
    }

    void BuildChestLayer()
    {
        var dim = LUUI.Img(transform, "SandikAcilis", null, LUUI.A(new Color(0.05f, 0.03f, 0.08f), 0.9f), true);
        layer = LUUI.Stretch(dim.rectTransform);
        glow = LUUI.Img(layer, "Isik", LUUI.SoftCircle, new Color(1f, 0.8f, 0.35f, 0.55f));
        LUUI.Place(glow.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, 170), new Vector2(1100, 1100), new Vector2(0.5f, 0.5f));
        bigChestImg = LUUI.Img(layer, "Sandik", LUSkin.Art("Sonuc/sandik_kapali"), Color.white);
        bigChest = LUUI.Place(bigChestImg.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, -80), new Vector2(600, 600), new Vector2(0.5f, 0f));
        var rb = LUUI.Img(layer, "Serit", null, Color.white);
        LUUI.Ribbon(rb);
        layerRibbon = LUUI.Place(rb.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, 640), new Vector2(920, 214), new Vector2(0.5f, 0.5f));
        var t = LUUI.OneLine(LUUI.Fancy(LUUI.Txt(layerRibbon, "Baslik", LULoc.T("chest.open"), 78, Color.white, true)), 40);
        LUUI.Stretch(t.rectTransform, 160, 72, 160, 14);
        LUUI.DropShadow(t, LUUI.A(Color.black, 0.35f), 5f);
        goldTile = Prize(-200, out _, out goldText); boostTile = Prize(200, out boostIcon, out boostText);
        goldTile.GetChild(0).GetComponent<Image>().sprite = LUSkin.Icon("ikon_altinlar");
        takeBtn = LUUI.Btn(layer, "Topla", LULoc.T("chest.take"), LUUI.Green, LUUI.GreenDark, Color.white, 66, Take, 50f, 14f);
        LUUI.Place(takeBtn.root, new Vector2(0.5f, 0.5f), new Vector2(0, -640), new Vector2(600, 164), new Vector2(0.5f, 0.5f));
        layer.gameObject.SetActive(false);
    }

    RectTransform Prize(float x, out Image icon, out Text label)
    {
        var box = LUUI.Panel(layer, "Odul", LUUI.WalnutPanel, 36f).rectTransform;
        LUUI.Place(box, new Vector2(0.5f, 0.5f), new Vector2(x, -310), new Vector2(360, 300), new Vector2(0.5f, 0.5f));
        icon = LUUI.Img(box, "Ikon", null, Color.white);
        LUUI.Place(icon.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, -28), new Vector2(172, 172), new Vector2(0.5f, 1f));
        label = LUUI.OneLine(LUUI.Txt(box, "Yazi", "", 50, LUUI.Cream, true), 28);
        LUUI.Place(label.rectTransform, new Vector2(0.5f, 0f), new Vector2(0, 30), new Vector2(310, 72), new Vector2(0.5f, 0f));
        LUUI.DropShadow(label, LUUI.A(Color.black, 0.55f), 4f);
        return box;
    }

    // cubuk dolar; sandik dolduysa one gelir, sallanir, acilir
    System.Collections.IEnumerator FillChest()
    {
        yield return new WaitForSecondsRealtime(1.25f);
        int end = Mathf.Min(LUChest.Need, gain.from + gain.add);
        LUAudio.Coin();
        for (float t = 0; t < 0.55f; t += Time.unscaledDeltaTime) { SetChest(Mathf.Lerp(gain.from, end, LUUI.EaseOut(t / 0.55f))); yield return null; }
        SetChest(end);
        StartCoroutine(LUUI.Pop(chestPic, 0.4f, 1.3f));
        if (!gain.opened) yield break;
        yield return new WaitForSecondsRealtime(0.35f);
        bigChestImg.sprite = LUSkin.Art("Sonuc/sandik_kapali");
        goldTile.localScale = boostTile.localScale = takeBtn.root.localScale = layerRibbon.localScale = Vector3.zero;
        goldText.text = "+" + gain.coins;
        boostIcon.sprite = LUInfo.Boosters[gain.booster].pic(); boostText.text = "+1 " + LUInfo.Boosters[gain.booster].Name;
        layer.gameObject.SetActive(true); layer.SetAsLastSibling();
        glow.transform.localScale = Vector3.zero;
        yield return LUUI.Pop(bigChest, 0.4f, 0.3f);
        for (float t = 0; t < 0.75f; t += Time.unscaledDeltaTime)
        {
            float a = t / 0.75f;
            bigChest.localRotation = Quaternion.Euler(0, 0, Mathf.Sin(t * 46f) * 5f * a);
            bigChest.localScale = new Vector3(1f + 0.05f * a, 1f - 0.07f * a, 1f);
            yield return null;
        }
        bigChest.localRotation = Quaternion.identity;
        bigChestImg.sprite = LUSkin.Art("Sonuc/sandik_acik");
        LUAudio.Gift(); LUAudio.Vibe();
        StartCoroutine(LUUI.Pop(bigChest, 0.5f, 0.75f));
        StartCoroutine(LUUI.Pop(glow.transform, 0.6f, 0.1f));
        for (int i = 0; i < (LUSave.calm ? 0 : 26); i++) StartCoroutine(Spark(i));
        yield return LUUI.Pop(layerRibbon, 0.4f, 0.2f);
        LUAudio.Coin();
        yield return LUUI.Pop(goldTile, 0.35f, 0.3f);
        LUAudio.Star();
        yield return LUUI.Pop(boostTile, 0.35f, 0.3f);
        yield return LUUI.Pop(takeBtn.root, 0.35f, 0.3f);
    }

    public override bool Back() => true;   // bolum sonunda geri tusu bir sey yapmaz
    void Take()
    {
        if (!layer.gameObject.activeSelf || gain == null || !gain.opened) return;
        var at = goldTile.position;
        layer.gameObject.SetActive(false);
        stat.pending = 0;
        stat.FlyFrom((RectTransform)transform, at, LUSave.coins - gain.coins, 12);
        SetChest(LUSave.chest);
        nextBtn.button.interactable = repairBtn.button.interactable = true;
        gain = null;
    }
    public void TakeDebug() => Take();

    System.Collections.IEnumerator Spark(int i)
    {
        string[] art = { "Pieces/lokum_gul", "Pieces/lokum_fistik", "Pieces/akide_limon", "Icons/ikon_coin", "Icons/ikon_yildiz" };
        var im = LUUI.Img(layer, "Parilti", LUSkin.Art(art[i % art.Length]), Color.white);
        var rt = LUUI.Place(im.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, 260), Vector2.one * Random.Range(56f, 96f), new Vector2(0.5f, 0.5f));
        rt.SetSiblingIndex(bigChest.GetSiblingIndex());
        var vel = new Vector2(Random.Range(-760f, 760f), Random.Range(700f, 1500f));
        float spin = Random.Range(-320f, 320f), life = Random.Range(0.9f, 1.4f);
        for (float t = 0; t < life; t += Time.unscaledDeltaTime)
        {
            vel += new Vector2(0, -2300f) * Time.unscaledDeltaTime;
            rt.anchoredPosition += vel * Time.unscaledDeltaTime;
            rt.localRotation = Quaternion.Euler(0, 0, spin * t);
            im.color = new Color(1, 1, 1, Mathf.Clamp01((life - t) / 0.3f));
            yield return null;
        }
        Destroy(im.gameObject);
    }

    // teklif kartlari hafifce nefes alir, sandik isigi titrer
    void Update()
    {
        if (!Visible) return;
        float t = LUSave.calm ? 0f : Time.unscaledTime;
        if (loseBox.gameObject.activeSelf)
        {
            adBtn.root.localScale = Vector3.one * (1f + 0.018f * Mathf.Sin(t * 3f));
            coinBtn.root.localScale = Vector3.one * (1f + 0.018f * Mathf.Sin(t * 3f + 1.6f));
        }
        if (layer.gameObject.activeSelf) glow.color = new Color(1f, 0.8f, 0.35f, 0.5f + 0.12f * Mathf.Sin(t * 4f));
    }

    void SetScene(string art, float h)
    {
        var s = LUSkin.Art(art);
        scene.gameObject.SetActive(s != null);
        scene.sprite = s;
        scene.rectTransform.sizeDelta = new Vector2(-120, h);
    }

    // odul kutusu: buyuk ikon + "+1 yildiz"
    RectTransform Tile(float x, string icon, string unit, out Text val)
    {
        var box = LUUI.Panel(winBox, "Odul", LUUI.WalnutPanel, 36f).rectTransform;
        LUUI.Place(box, new Vector2(0.5f, 1f), new Vector2(x, -478), new Vector2(356, 236), new Vector2(0.5f, 0.5f));
        var ic = LUUI.Img(box, "Ikon", LUSkin.Icon(icon), Color.white);
        LUUI.Place(ic.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, -22), new Vector2(128, 128), new Vector2(0.5f, 1f));
        val = LUUI.Txt(box, "Sayi", "", 54, LUUI.Cream, true);
        LUUI.Place(LUUI.OneLine(val, 30).rectTransform, new Vector2(0.5f, 0f), new Vector2(0, 28), new Vector2(296, 76), new Vector2(0.5f, 0f));
        LUUI.DropShadow(val, LUUI.A(Color.black, 0.55f), 4f);
        val.name = unit;
        return box;
    }

    // kutular sirayla belirir, altin sayarak artar
    System.Collections.IEnumerator ShowRewards(int coins)
    {
        starTile.localScale = coinTile.localScale = Vector3.zero;
        starText.text = "+1 " + starText.name;
        coinText.text = "+0 " + coinText.name;
        yield return new WaitForSecondsRealtime(0.35f);
        StartCoroutine(LUUI.Pop(starTile, 0.4f, 0.3f));
        LUAudio.Star();
        yield return new WaitForSecondsRealtime(0.25f);
        StartCoroutine(LUUI.Pop(coinTile, 0.4f, 0.3f));
        LUAudio.Coin();
        for (float t = 0; t < 0.8f; t += Time.unscaledDeltaTime)
        {
            coinText.text = "+" + LULoc.N(Mathf.RoundToInt(coins * LUUI.EaseOut(t / 0.8f))) + " " + coinText.name;
            yield return null;
        }
        coinText.text = "+" + LULoc.N(coins) + " " + coinText.name;
    }

    public void OpenWin(int coins, int movesLeft, LUChest.Gain chest)
    {
        EnsureBuilt();
        gain = chest;
        bool canRepair = LUDukkanData.CanDoNext;
        repairBtn.root.gameObject.SetActive(canRepair);
        panel.sizeDelta = new Vector2(960, canRepair ? 1400 : 1250);

        title.text = LULoc.T("win.title");
        SetScene("Sonuc/sabah", 430);
        SetGuy(winGuy, "yildiz", 286f);
        bonusText.text = movesLeft > 0 ? LULoc.F("win.bonus", movesLeft, movesLeft * LUEkonomi.PerMove) : "";
        winBox.gameObject.SetActive(true);
        loseBox.gameObject.SetActive(false);
        layer.gameObject.SetActive(false);
        SetChest(chest.from);
        nextBtn.button.interactable = repairBtn.button.interactable = !chest.opened;   // sandik acilmadan gecilmesin
        Show(0.3f);
        StartCoroutine(LUUI.Pop(panel, 0.5f, 0.5f));
        StartCoroutine(Act(winGuy, winShadow, 0));
        stat.pending = chest.coins;
        stat.Hold(LUSave.coins - coins - chest.coins, 0.75f);
        StartCoroutine(ShowRewards(coins));
        StartCoroutine(FillChest());
    }

    // ---------- Lokum ciragi (ArtAI/cirak2.py) ----------

    Image winGuy, loseGuy;
    RectTransform winShadow, loseShadow;

    static Image Guy(RectTransform box, float footY, out RectTransform shadow)
    {
        var sh = LUUI.Img(box, "Golge", LUSkin.Art("Harita/cirak_golge"), new Color(0.35f, 0.18f, 0.08f, 0.45f));
        sh.preserveAspect = false;
        shadow = LUUI.Place(sh.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, footY + 6), new Vector2(360, 84), new Vector2(0.5f, 0.5f));
        var g = LUUI.Img(box, "Cirak", null, Color.white);
        LUUI.Place(g.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, footY), new Vector2(10, 10), new Vector2(0.5f, 0f));
        return g;
    }

    public static void SetGuy(Image g, string art, float height)
    {
        g.sprite = LUSkin.Art("Cirak/" + art);
        var r = g.sprite.rect;
        g.rectTransform.sizeDelta = new Vector2(height * r.width / r.height, height);
    }

    // sevinc: yildizi kaldirip ziplar · azim: yerinde yaylanir · uzgun: yavasca ic ceker
    System.Collections.IEnumerator Act(Image g, RectTransform shadow, int mood)
    {
        var rt = g.rectTransform;
        Vector2 home = new Vector2(shadow.anchoredPosition.x, shadow.anchoredPosition.y - 6);
        float t = 0f;
        while (g.gameObject.activeInHierarchy)
        {
            t += Time.unscaledDeltaTime;
            float grow = Mathf.Clamp01(t / 0.4f), lift = 0f, sy = 1f, rot = 0f;
            if (LUSave.calm) { }   // sakin hareket: cirak yerinde durur
            else if (mood == 0)
            {
                // ilk uc ziplayis art arda, sonra ara sira
                float span = t < 2.5f ? 0.72f : 2.6f, c = (t < 2.5f ? t - 0.34f : t - 2.5f) % span;
                if (c < 0f) c = span;
                if (c < 0.12f) sy = Mathf.Lerp(1f, 0.9f, c / 0.12f);
                else if (c < 0.5f) { float k = (c - 0.12f) / 0.38f; lift = 4f * 34f * k * (1f - k); sy = Mathf.Lerp(1.07f, 1.01f, k); }
                else if (c < 0.7f) { float k = (c - 0.5f) / 0.2f; sy = 1f - 0.09f * (1f - k) * Mathf.Cos(k * Mathf.PI * 1.5f); }
                else sy = 1f + 0.012f * Mathf.Sin(t * 3f);
                rot = Mathf.Sin(t * 2.2f) * 2f;
            }
            else if (mood == 1) { sy = 1f + 0.022f * Mathf.Sin(t * 5f); rot = Mathf.Sin(t * 2.5f) * 2.5f; }
            else { float s = Mathf.Sin(t * 1.5f); sy = 1f + 0.016f * s; rot = Mathf.Sin(t * 0.75f) * 1.2f; }
            float b = LUUI.BackOut(grow);
            rt.anchoredPosition = home + new Vector2(0, lift);
            rt.localScale = new Vector3((2f - sy) * b, sy * b, 1f);
            rt.localRotation = Quaternion.Euler(0, 0, rot);
            shadow.localScale = Vector3.one * (grow * (1f - lift / 120f));
            yield return null;
        }
    }

    public void OpenLose()
    {
        EnsureBuilt();
        streakOffered = false;
        layer.gameObject.SetActive(false);
        title.text = LULoc.T("lose.title");
        SetScene("Sonuc/aksam", 410);
        winBox.gameObject.SetActive(false);
        loseBox.gameObject.SetActive(true);
        foreach (Transform t in goalsRow) Destroy(t.gameObject);
        var goals = LUApp.I.Board.B.goals;
        int shown = 0, total = 0;
        foreach (var g in goals) if (!g.Met) total++;
        // "Az kaldi" yalnizca gercekten az kaldiysa
        int left = 0, need = 0;
        foreach (var g in goals) { left += g.Left; need += g.need; }
        bool close = left <= Mathf.Max(2, need * 0.3f);
        almost.text = LULoc.T(close ? "lose.almost" : "lose.left");
        // az kaldiysa "bir daha!" diyen, degilse bos tepsisiyle uzulen cirak
        SetGuy(loseGuy, close ? "azim" : "uzgun", close ? 278f : 254f);
        foreach (var g in goals)
        {
            if (g.Met) continue;
            var slot = LUUI.Panel(goalsRow, "Kalan", LUUI.WalnutPanel, 36f).rectTransform;
            LUUI.Place(slot, new Vector2(0.5f, 1f), new Vector2((shown - (total - 1) * 0.5f) * 196, 0), new Vector2(162, 152), new Vector2(0.5f, 1f));
            var ic = LUUI.Img(slot, "Ikon", LUHud.GoalSprite(g), Color.white);
            ic.preserveAspect = true;
            LUUI.Place(ic.rectTransform, new Vector2(0.5f, 0.56f), Vector2.zero, new Vector2(106, 106), new Vector2(0.5f, 0.5f));
            var tag = LUUI.Img(slot, "Plaka", null, Color.white);
            LUSkin.Use(tag, "UI/etiket", new Vector4(96, 59, 96, 59));
            LUUI.Place(tag.rectTransform, new Vector2(0.5f, 0f), new Vector2(0, -24), new Vector2(144, 56), new Vector2(0.5f, 0f));
            LUUI.Stretch(LUUI.Txt(tag.rectTransform, "Sayi", g.Left.ToString(), 42, LUUI.Ink, true).rectTransform);
            shown++;
        }
        // seri varsa uyari; reklam hakki bittiyse tek kart ortada
        bool streak = LUSave.winStreak > 0 && !LUGunData.Playing, ad = LUBonus.CanWatchMoves;   // gunun tepsisi seriyi bozmaz
        streakPill.gameObject.SetActive(streak);
        streakText.text = LULoc.F("lose.streakRisk", LUSave.winStreak);
        float y = streak ? -690f : -590f;
        adBtn.root.gameObject.SetActive(ad);
        adBtn.root.anchoredPosition = new Vector2(-172, y);
        coinBtn.root.anchoredPosition = new Vector2(ad ? 172 : 0, y);
        RefreshPrice();
        panel.sizeDelta = new Vector2(940, (streak ? 690 : 590) + 404 + 46 + 148 + 256);
        Show(0.3f);
        StartCoroutine(LUUI.Pop(panel, 0.5f, 0.5f));
        StartCoroutine(Act(loseGuy, loseShadow, close ? 1 : 2));
    }

    void OnAdMoves()
    {
        LUBonus.WatchMoves(Continue);
    }
    public void AdDebug() => OnAdMoves();

    // Tekrar dene / Ana sayfa: serisi olan oyuncuya kayip basina bir kez "serini koru" teklif edilir
    bool streakOffered;
    public void Leave(bool retry)
    {
        System.Action<bool> go = keep => { if (retry) LUApp.I.RetryLevel(keep); else LUApp.I.QuitLevel(keep); };
        if (!streakOffered && !LUGunData.Playing && LUBonus.CanSaveStreak) { streakOffered = true; LUBonus.OfferStreak(go); return; }
        go(false);
    }

    public void CoinDebug() => OnCoinMoves();
    RectTransform buyTag => (RectTransform)coinBtnText.transform.parent;
    void RefreshPrice()
    {
        bool rich = LUSave.coins >= MoreMovesCost;
        coinBtnText.text = LULoc.N(MoreMovesCost);
        coinBtnText.color = rich ? LUUI.Ink : LUUI.Hex("C23A4B");
        buyPlus.gameObject.SetActive(!rich);
    }

    void OnCoinMoves()
    {
        if (LUSave.coins < MoreMovesCost)
        {
            // altin takviyesi: Carsi bu pencerenin ustunde acilir, kapaninca buraya donulur
            LUAnalytics.Event("shop_from_lose", "missing", MoreMovesCost - LUSave.coins);
            LUApp.I.Carsi.OpenOver(() => { RefreshPrice(); if (LUSave.coins >= MoreMovesCost) StartCoroutine(LUUI.Pop(buyTag, 0.4f, 1.35f)); });
            LUApp.I.Toast(LULoc.F("lose.need", LULoc.N(MoreMovesCost - LUSave.coins)), 2.8f);
            return;
        }
        LUSave.coins -= MoreMovesCost;
        LUBonus.MovesBought();
        LUSave.Save();
        LUAudio.Coin();
        Continue();
    }

    void Continue()
    {
        Hide(0.2f);
        LUApp.I.ContinueWithMoves(5);
    }
}
