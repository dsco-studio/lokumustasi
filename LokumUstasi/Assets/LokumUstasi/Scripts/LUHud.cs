using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Oyun ekrani (2.0 seker atolyesi): ustte krem levha (gul rozette hamle, hedefler, disli, bolum kurdelesi), altta bes lokum dugme.
// Boylar LUDuzen.HudBoy / GucBoy ile birlikte degisir: atolye ve tepsi o sayilara gore yerlesir.
public class LUHud : LUScreen
{
    static readonly Color Kahve = LUUI.Hex("5C2818"), Krem = LUUI.Hex("FFF6E6"), Cizgi = LUUI.Hex("F0B79A");
    Text movesText, levelText, undoSub;
    RectTransform goalsRow, rotatePopup, undoTag, hamle;
    Image dolgu;
    LUUI.ButtonParts rotateBtn, undoBtn;
    readonly List<(Image icon, Text count, Image check)> goalSlots = new List<(Image, Text, Image)>();
    readonly Text[] boosterCounts = new Text[3];
    readonly LUUI.ButtonParts[] boosterBtns = new LUUI.ButtonParts[3];
    static readonly string[] GucRenk = { "hb_fistik", "hb_nane", "hb_cezerye" };
    RectTransform quitPanel;
    float meterShown;
    bool rotateTipShown, hazir;

    LUBoardView V => LUApp.I.Board;

    static Sprite S(string ad) => LUSkin.Art("UI/" + ad);

    protected override void Build()
    {
        var safe = SafeArea();

        // ---------- ust levha ----------
        var top = LUUI.Img(safe, "UstPanel", S("hud_panel"), Color.white, true).rectTransform;
        LUUI.Place(top, new Vector2(0.5f, 1f), new Vector2(0, -8), new Vector2(1040, 216), new Vector2(0.5f, 1f));
        foreach (float x in new[] { 252f, 802f })
            LUUI.Place(LUUI.Img(top, "Cizgi", null, Cizgi).rectTransform, new Vector2(0, 1), new Vector2(x, -46), new Vector2(3, 108), new Vector2(0.5f, 1f));

        // hedefler
        goalsRow = LUUI.Place(LUUI.Node(top, "Hedefler"), new Vector2(0, 1), new Vector2(264, -14), new Vector2(526, 184), new Vector2(0, 1));

        // hamle rozeti
        hamle = LUUI.Place(LUUI.Img(top, "Hamle", S("hud_hamle"), Color.white).rectTransform, new Vector2(0, 1), new Vector2(126, -104), new Vector2(236, 236), new Vector2(0.5f, 0.5f));
        var ml = LUUI.OneLine(LUUI.Fancy(LUUI.Txt(hamle, "Baslik", LULoc.T("hud.moves"), 37, Krem, true)), 20);
        LUUI.Place(ml.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, 38), new Vector2(150, 56));
        LUUI.DropShadow(ml, LUUI.A(LUUI.Hex("8E1238"), 0.55f), 3f);
        movesText = LUUI.Txt(hamle, "Sayi", "0", 86, Color.white, true);
        LUUI.Place(LUUI.OneLine(movesText, 50).rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, -20), new Vector2(150, 106));
        LUUI.DropShadow(movesText, LUUI.A(LUUI.Hex("8E1238"), 0.55f), 5f);

        // bolum kurdelesi + ayarlar
        var lvTag = LUUI.Place(LUUI.Img(top, "BolumEtiketi", S("hud_serit"), Color.white).rectTransform, new Vector2(0.5f, 0f), new Vector2(0, 1), new Vector2(384, 92), new Vector2(0.5f, 0.5f));
        levelText = LUUI.OneLine(LUUI.Fancy(LUUI.Txt(lvTag, "Bolum", "", 38, Krem, true)), 22);
        LUUI.Stretch(levelText.rectTransform, 62, 24, 62, 8);
        LUUI.DropShadow(levelText, LUUI.A(LUUI.Hex("8E1238"), 0.55f), 3f);
        var gear = LUUI.IconBtn(top, "Ayarlar", LUSkin.Icon("ikon_disli", LUUI.Gear), LUUI.WalnutPanel, LUUI.DarkPill, OpenSettings, 0.56f);
        LUUI.Place(gear.root, new Vector2(0, 1), new Vector2(914, -101), new Vector2(136, 144), new Vector2(0.5f, 0.5f));

        // ---------- alt dugmeler ----------
        var bar = LUUI.Node(safe, "AltCubuk");
        LUUI.Band(bar, 0f, 14f, 240f, 0f, 0f);

        undoBtn = Jole(bar, "GeriAl", LULoc.T("hud.undo"), "hb_gul", "ikon_geri_al", 118, OnUndo);
        // ustte kucuk etiket: Bedava / Reklam
        undoTag = LUUI.Place(LUUI.Img(undoBtn.root, "Etiket", S("hud_etiket"), Color.white).rectTransform, new Vector2(0.5f, 1f), new Vector2(30, -14), new Vector2(158, 51), new Vector2(0.5f, 0.5f));
        undoSub = LUUI.OneLine(LUUI.Txt(undoTag, "Alt", "", 29, Color.white, true), 16);
        LUUI.Stretch(undoSub.rectTransform, 16, 6, 16, 4);

        boosterBtns[0] = Jole(bar, "Merdane", LULoc.T("hud.hammer"), GucRenk[0], "guc_tokmak", 142, () => OnBooster(0));
        boosterBtns[1] = Jole(bar, "Kepce", LULoc.T("hud.ladle"), GucRenk[1], "guc_kepce", 142, () => OnBooster(1));
        boosterBtns[2] = Jole(bar, "Karistir", LULoc.T("hud.shuffle"), GucRenk[2], "guc_karistir", 142, () => OnBooster(2));
        for (int i = 0; i < 3; i++)
        {
            boosterCounts[i] = LUUI.Badge(boosterBtns[i].root, "Sayac", "0", 40, 72, out var badge);
            LUUI.Place(badge, new Vector2(0.5f, 0.5f), new Vector2(68, 74), new Vector2(72, 72), new Vector2(0.5f, 0.5f));
        }

        // Tepsiyi Cevir: ortada buyuk limon; gosterge doldukca jole alttan yukselir, dolunca nabiz gibi atar
        rotateBtn = Jole(bar, "Cevir", LULoc.T("hud.rotate"), "hb_kapali", "ikon_cevir_sag", 128, OnRotate, 1.09f);
        dolgu = LUUI.Img(rotateBtn.face.rectTransform, "Dolgu", S("hb_limon"), Color.white);
        LUUI.Stretch(dolgu.rectTransform); dolgu.type = Image.Type.Filled; dolgu.fillMethod = Image.FillMethod.Vertical; dolgu.fillOrigin = (int)Image.OriginVertical.Bottom; dolgu.fillAmount = 0;
        dolgu.transform.SetAsFirstSibling();

        // yon secimi
        rotatePopup = LUUI.Node(bar, "YonSecimi");
        LUUI.Place(rotatePopup, new Vector2(0.5f, 1f), new Vector2(0, 26), new Vector2(700, 150), new Vector2(0.5f, 0f));
        Yon(rotatePopup, "Sola", LULoc.T("hud.rotateLeft"), "ikon_cevir_sol", false);
        Yon(rotatePopup, "Saga", LULoc.T("hud.rotateRight"), "ikon_cevir_sag", true);
        rotatePopup.gameObject.SetActive(false);

        BuildQuit();
    }

    // lokum dugme: jole govde, ustunde simge, altinda krem kenarli yazi
    LUUI.ButtonParts Jole(RectTransform parent, string ad, string yazi, string govde, string simge, float simgeBoy, UnityEngine.Events.UnityAction f, float k = 1f)
    {
        const float derin = 8f;
        var p = new LUUI.ButtonParts { root = LUUI.Node(parent, ad) };
        LUUI.Place(p.root, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(192 * k, 220 * k + derin));
        p.face = LUUI.Img(p.root, "Yuz", S(govde), Color.white, true); p.shadow = p.face;
        LUUI.Stretch(p.face.rectTransform, 0, derin, 0, 0);
        p.icon = LUUI.Img(p.face.rectTransform, "Ikon", LUSkin.Icon(simge, LUUI.Circle), Color.white); p.icon.preserveAspect = true;
        LUUI.Place(p.icon.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, 26 * k), new Vector2(simgeBoy, simgeBoy));
        p.label = LUHale.Ekle(LUUI.OneLine(LUUI.Txt(p.face.rectTransform, "Yazi", yazi, 38, Kahve, true), 22), Krem, 6f, 3f);
        LUUI.Place(p.label.rectTransform, new Vector2(0.5f, 0f), new Vector2(0, 52 * k), new Vector2(184 * k, 56), new Vector2(0.5f, 0.5f));
        p.button = p.root.gameObject.AddComponent<Button>(); p.button.targetGraphic = p.face; p.button.transition = Selectable.Transition.None; p.button.navigation = new Navigation { mode = Navigation.Mode.None };
        p.button.onClick.AddListener(f); p.button.onClick.AddListener(() => LUAudio.Click());
        var press = p.root.gameObject.AddComponent<LUPress>(); press.face = p.face.rectTransform; press.depth = derin;
        return p;
    }

    void Yon(RectTransform kutu, string ad, string yazi, string simge, bool sag)
    {
        var b = LUUI.Btn(kutu, ad, yazi, LUUI.Gold, LUUI.GoldDark, LUUI.Ink, 46, () => DoRotate(sag), 40f, 10f); float x = sag ? 1f : 0f;
        LUUI.Place(b.root, new Vector2(x, 0.5f), Vector2.zero, new Vector2(340, 138), new Vector2(x, 0.5f));
        LUUI.OneLine(b.label, 24); LUUI.Stretch(b.label.rectTransform, sag ? 26 : 112, 26, sag ? 112 : 26, 26);
        var i = LUUI.Img(b.face.rectTransform, "Ikon", LUSkin.Icon(simge, LUUI.Circle), Color.white);
        LUUI.Place(i.rectTransform, new Vector2(x, 0.54f), new Vector2(sag ? -30 : 30, 0), new Vector2(82, 82), new Vector2(x, 0.5f));
    }

    static void Boya(LUUI.ButtonParts b, string govde) { var s = S(govde); if (s != null && b.face.sprite != s) b.face.sprite = s; }

    // dugme yazisini alttaki fildisi plakaya alir (alt menuyle ayni dil)
    public static void Plaque(LUUI.ButtonParts b, float w, float h, float y)
    {
        var tag = LUUI.Img(b.face.rectTransform, "Plaka", null, Color.white);
        LUSkin.Use(tag, "UI/etiket", new Vector4(96, 59, 96, 59));
        LUUI.Place(tag.rectTransform, new Vector2(0.5f, 0f), new Vector2(0, y - h * 0.5f), new Vector2(w, h), new Vector2(0.5f, 0f));
        foreach (var fx in b.label.GetComponents<Shadow>()) fx.enabled = false;   // Outline da Shadow'dan turer
        b.label.transform.SetParent(tag.rectTransform, false);
        b.label.color = LUUI.Ink;
        b.label.alignment = TextAnchor.MiddleCenter;
        b.label.resizeTextForBestFit = true; b.label.resizeTextMinSize = 20; b.label.resizeTextMaxSize = 29;
        b.label.verticalOverflow = VerticalWrapMode.Truncate;
        LUUI.Stretch(b.label.rectTransform, 22, 3, 22, 3);
    }

    void BuildQuit()
    {
        var dim = LUUI.Img(transform, "CikisKarartma", null, LUUI.A(Color.black, 0.6f), true);
        LUUI.Stretch(dim.rectTransform);
        quitPanel = dim.rectTransform;
        var p = LUUI.Panel(dim.rectTransform, "Pencere", LUUI.Cream, 48f).rectTransform;
        LUUI.Place(p, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(900, 500));
        var t = LUUI.Txt(p, "Baslik", LULoc.T("quit.title"), 58, LUUI.Ink, true);
        LUUI.Place(t.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, -92), new Vector2(740, 130), new Vector2(0.5f, 1f));
        var yes = LUUI.Btn(p, "Evet", LULoc.T("quit.yes"), LUUI.Rose, LUUI.RoseDark, Color.white, 50, () => { quitPanel.gameObject.SetActive(false); LUApp.I.QuitLevel(); }, 40f, 10f);
        LUUI.Place(yes.root, new Vector2(0.3f, 0f), new Vector2(0, 96), new Vector2(330, 132), new Vector2(0.5f, 0f));
        var no = LUUI.Btn(p, "Hayir", LULoc.T("quit.no"), LUUI.Green, LUUI.GreenDark, Color.white, 50, () => { quitPanel.gameObject.SetActive(false); LUApp.I.RefreshInput(); }, 40f, 10f);
        LUUI.Place(no.root, new Vector2(0.7f, 0f), new Vector2(0, 96), new Vector2(330, 132), new Vector2(0.5f, 0f));
        quitPanel.gameObject.SetActive(false);
    }

    public override bool Back()
    {
        if (Blocking) { quitPanel.gameObject.SetActive(false); LUApp.I.RefreshInput(); }
        else OpenQuit();
        return true;
    }

    public bool Blocking => (quitPanel != null && quitPanel.gameObject.activeSelf);

    void OpenSettings()
    {
        if (V.Busy) return;
        LUApp.I.Settings.Open(true);
        LUApp.I.RefreshInput();
    }

    public void AskQuit() => OpenQuit();

    void OpenQuit()
    {
        if (V.Busy) return;
        quitPanel.gameObject.SetActive(true);
        quitPanel.SetAsLastSibling();
        LUApp.I.RefreshInput();
    }

    public void ShowTip(string text, Sprite pic = null, Sprite overPic = null, string title = null)
        => LUApp.I.Card.Open(new LUCard.Page { title = title, text = text, pic = pic, over = overPic });

    public void CloseTipDebug() => LUApp.I.Card.CloseNow();
    public void ShowRotatePopupDebug() { EnsureBuilt(); rotatePopup.gameObject.SetActive(true); }

    // ---------- Bolum basinda ----------

    public void SetupLevel()
    {
        EnsureBuilt();
        foreach (Transform t in goalsRow) Destroy(t.gameObject);
        goalSlots.Clear();
        goalsMet = -1; movesShown = -1; movesOverride = -1;
        if (feast != null) feast.gameObject.SetActive(false);
        var goals = V.B.goals;
        int n = goals.Count;
        for (int i = 0; i < n; i++)
        {
            var slot = LUUI.Node(goalsRow, "Hedef" + i);
            float w = 1f / n;
            slot.anchorMin = new Vector2(w * i, 0); slot.anchorMax = new Vector2(w * (i + 1), 1);
            slot.offsetMin = slot.offsetMax = Vector2.zero;
            var icon = LUUI.Img(slot, "Ikon", GoalSprite(goals[i]), Color.white);
            icon.preserveAspect = true; float ik = n > 3 ? 90 : 102;
            LUUI.Place(icon.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, -66), new Vector2(ik, ik), new Vector2(0.5f, 0.5f));
            var cnt = LUUI.OneLine(LUUI.Txt(slot, "Sayi", "", 52, Kahve, true), 26);
            LUUI.Place(cnt.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, -142), new Vector2(526f / n - 8, 62), new Vector2(0.5f, 0.5f));
            var chk = LUUI.CheckMark(slot, "Tamam");
            LUUI.Place(chk.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, -141), new Vector2(64, 64), new Vector2(0.5f, 0.5f));
            goalSlots.Add((icon, cnt, chk));
        }
        levelText.text = LUGunData.Playing ? LULoc.T("day.tag") : LULoc.F("hud.level", V.Def.number);
        rotatePopup.gameObject.SetActive(false);
        DugmeDiz();
        quitPanel.gameObject.SetActive(false);
        meterShown = V.B.rotateMax > 0 ? V.B.rotateMeter / (float)V.B.rotateMax : 0f;
        rotateTipShown = false; hazir = false; movesText.color = Color.white; hamle.localScale = Vector3.one;
        Refresh();
    }

    // alt dugmelerin araligi: dar ekranda taslaktaki kadar, genis ekranda biraz acilir ama ortada kalir. Pencere boyu degisince (iPad) yeniden dizilir.
    float diziEn;
    void DugmeDiz()
    {
        bool rot = V.B.rotateMax > 0; diziEn = LUDuzen.CW; rotateBtn.root.gameObject.SetActive(rot);
        float en = Mathf.Max(1080f, diziEn), ar = rot ? Mathf.Min(236f, en * 0.1972f) : Mathf.Min(262f, en * 0.226f);
        float[] xs = rot ? new[] { -2f, -1f, 1f, 2f } : new[] { -1.5f, -0.5f, 0.5f, 1.5f };
        var btns = new[] { undoBtn, boosterBtns[0], boosterBtns[1], boosterBtns[2] };
        for (int k = 0; k < 4; k++) btns[k].root.anchoredPosition = new Vector2(xs[k] * ar, 0);
        rotateBtn.root.anchoredPosition = new Vector2(0, 5);
    }

    public static Sprite GoalSprite(LUGoal g)
    {
        switch (g.kind)
        {
            case LUGoalKind.Color: return LUSprites.Piece(g.color);
            case LUGoalKind.Baklava: return LUSprites.Pastry(3);
            case LUGoalKind.Box: return LUSprites.Box(1);
            case LUGoalKind.Syrup: return LUSprites.Syrup;
            case LUGoalKind.Package: return LUSprites.Package;
            case LUGoalKind.Honey: return LUSprites.Honey;
            case LUGoalKind.Chest: return LUSprites.Chest;
            case LUGoalKind.Fabric: return LUSprites.Obs(LUObs.Fabric, 1, 0, 0);
            case LUGoalKind.Samovar: return LUSprites.Obs(LUObs.Samovar, 3, 0, 9);
            case LUGoalKind.Pigeon: return LUSprites.Bird;
            case LUGoalKind.Mill: return LUSprites.Obs(LUObs.Mill, 4, 0, 0);
            case LUGoalKind.Steam: return LUSprites.Fog;
            default: return LUSprites.Jar;
        }
    }

    // ---------- Yenile ----------

    // bitis soleni: kalan hamleler sayactan tek tek taslara ucar (-1 = gercek sayi)
    public int movesOverride = -1;
    public Vector3 MovesPoint => movesText.rectTransform.position;
    RectTransform feast;
    public void ShowFeast()
    {
        if (feast == null)
        {
            var im = LUUI.Img(transform, "Solen", null, Color.white);
            LUUI.Ribbon(im);
            feast = LUUI.Place(im.rectTransform, new Vector2(0.5f, 0.7f), Vector2.zero, new Vector2(940, 218), new Vector2(0.5f, 0.5f));
            var t = LUUI.OneLine(LUUI.Fancy(LUUI.Txt(feast, "Yazi", LULoc.T("hud.feast"), 82, Color.white, true)), 40);
            LUUI.RibbonText(t, 940, 218, 74, 14);
            LUUI.DropShadow(t, LUUI.A(Color.black, 0.35f), 5f);
        }
        StartCoroutine(Feast());
    }
    System.Collections.IEnumerator Feast()
    {
        var g = LUUI.Group(feast.gameObject);
        feast.gameObject.SetActive(true); g.alpha = 1f; g.blocksRaycasts = false;
        yield return LUUI.Pop(feast, 0.45f, 0.2f);
        yield return new WaitForSecondsRealtime(0.9f);
        yield return LUUI.Fade(g, 0f, 0.3f);
        feast.gameObject.SetActive(false);
    }

    int goalsMet = -1, movesShown = -1;   // hedef tamamlaninca ve 5 hamle kalinca ses

    public void Refresh()
    {
        if (V == null || V.B == null || goalSlots.Count == 0 && V.B.goals.Count > 0) return;
        var b = V.B;
        if (V.Busy) rotatePopup.gameObject.SetActive(false);   // yon secimi acikken hamle yapildi
        int mv = movesOverride >= 0 ? movesOverride : b.moves;
        movesText.text = mv.ToString();
        int met = 0;
        foreach (var g in b.goals) if (g.Met) met++;
        if (goalsMet >= 0 && met > goalsMet) LUAudio.Goal();
        if (movesShown > 5 && b.moves == 5 && met < b.goals.Count) LUAudio.FewMoves();
        goalsMet = met; movesShown = b.moves;
        movesText.color = b.moves <= 5 ? LUUI.Hex("FFE45C") : Color.white;
        for (int i = 0; i < goalSlots.Count && i < b.goals.Count; i++)
        {
            var g = b.goals[i];
            goalSlots[i].count.text = g.Left.ToString();
            goalSlots[i].count.gameObject.SetActive(!g.Met);
            goalSlots[i].check.gameObject.SetActive(g.Met);
        }
        for (int i = 0; i < 3; i++)
        {
            boosterCounts[i].text = LULoc.Badge(LUSave.boosters[i]);
            bool armed = (i == 0 && V.PendingTool == LUBoardView.Tool.Hammer) || (i == 1 && V.PendingTool == LUBoardView.Tool.Ladle);
            Boya(boosterBtns[i], armed ? "hb_gul" : GucRenk[i]);
        }
        int used = V.UndosUsed;
        undoSub.text = used < LUBoardView.FreeUndos ? LULoc.T("hud.free") : LULoc.T("hud.ad");
        undoTag.gameObject.SetActive(used < LUBoardView.MaxUndos);
        Boya(undoBtn, V.CanUndo && used < LUBoardView.MaxUndos ? "hb_gul" : "hb_kapali");
        if (b.rotateMax > 0)
        {
            if (b.CanRotate && !rotateTipShown && !LUSave.TipSeen(1) && !V.Busy)
            {
                rotateTipShown = true;
                LUSave.MarkTip(1);
                ShowTip(LULoc.T("tip.rotate"), LUSkin.Icon("ikon_cevir_sag"), null, LULoc.T("info.rotate"));
            }
        }
    }

    void Update()
    {
        if (V == null || V.B == null || dolgu == null) return;
        if (LUDuzen.CW != diziEn) DugmeDiz();
        float target = V.B.rotateMax > 0 ? V.B.rotateMeter / (float)V.B.rotateMax : 0f, zz = Time.unscaledTime;
        meterShown = Mathf.MoveTowards(meterShown, target, Time.unscaledDeltaTime * 1.5f);
        dolgu.fillAmount = meterShown <= 0.001f ? 0f : Mathf.Lerp(0.10f, 1f, meterShown);
        bool dolu = V.B.CanRotate; float s = dolu && !LUSave.calm ? 1f + Mathf.Sin(zz * 6f) * 0.03f : 1f; rotateBtn.root.localScale = new Vector3(s, s, 1);
        if (dolu && !hazir) { hazir = true; if (!LUSave.calm) StartCoroutine(LUUI.Pop(rotateBtn.icon.rectTransform, 0.4f, 0.6f)); } else if (!dolu) hazir = false;
        for (int i = 0; i < 2; i++)   // secili alet kipirdar: tahtadan yer secmesi bekleniyor
        {
            bool sec = V.PendingTool == (i == 0 ? LUBoardView.Tool.Hammer : LUBoardView.Tool.Ladle); float k = sec && !LUSave.calm ? 1.05f + Mathf.Sin(zz * 7f) * 0.035f : sec ? 1.06f : 1f; boosterBtns[i].root.localScale = new Vector3(k, k, 1);
        }
        float h = V.B.moves <= 5 && V.B.moves > 0 && movesOverride < 0 && !LUSave.calm ? 1f + Mathf.Max(0, Mathf.Sin(zz * 5f)) * 0.05f : 1f; hamle.localScale = new Vector3(h, h, 1);
    }

    // ---------- Dugmeler ----------

    void OnUndo()
    {
        if (V.Busy) return;
        if (!V.CanUndo) { LUApp.I.Toast(LULoc.T("hud.noUndo")); return; }
        int used = V.UndosUsed;
        if (used >= LUBoardView.MaxUndos) { LUApp.I.Toast(LULoc.T("hud.undoLimit")); return; }
        if (used < LUBoardView.FreeUndos) { V.Undo(); return; }
        LUAds.ShowRewarded("undo", ok => { if (ok) V.Undo(); });
    }

    public void BoosterDebug(int i) => OnBooster(i);
    void OnBooster(int i)
    {
        if (V.Busy) return;
        // ilk dokunusta once ne ise yaradigini anlat
        if (!LUSave.TipSeen(9 + i))
        {
            LUSave.MarkTip(9 + i);
            bool have = LUSave.boosters[i] > 0;
            LUApp.I.Card.Open(LUCard.Page.Of(LUInfo.Boosters[i], null, have ? LULoc.T("info.use") : null), have ? () => OnBooster(i) : (System.Action)null);
            return;
        }
        if (LUSave.boosters[i] <= 0)
        {
            if (!LUBonus.OfferBooster(i, Refresh)) LUBonus.BoosterShop(i, Refresh);
            return;
        }
        if (i == 0) V.ArmTool(LUBoardView.Tool.Hammer);
        else if (i == 1) V.ArmTool(LUBoardView.Tool.Ladle);
        else V.Shuffle();
        Refresh();
    }

    void OnRotate()
    {
        if (V.Busy) return;
        if (!V.B.CanRotate) { LUApp.I.Toast(LULoc.T("hud.rotateNotReady")); return; }
        bool open = !rotatePopup.gameObject.activeSelf;
        rotatePopup.gameObject.SetActive(open);
        if (open) StartCoroutine(LUUI.Pop(rotatePopup, 0.3f, 0.5f));
    }

    void DoRotate(bool cw)
    {
        rotatePopup.gameObject.SetActive(false);
        V.Rotate(cw);
    }
}
