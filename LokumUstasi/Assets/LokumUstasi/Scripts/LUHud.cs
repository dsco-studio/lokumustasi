using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Oyun ekrani: ustte hamle + hedefler, altta Geri Al / guclendiriciler / Tepsiyi Cevir.
public class LUHud : LUScreen
{
    Text movesText, levelText, rotateLabel, undoSub;
    RectTransform goalsRow, meterFill, rotatePopup;
    LUUI.ButtonParts rotateBtn, undoBtn;
    readonly List<(Image icon, Text count, Image check)> goalSlots = new List<(Image, Text, Image)>();
    readonly Text[] boosterCounts = new Text[3];
    readonly LUUI.ButtonParts[] boosterBtns = new LUUI.ButtonParts[3];
    RectTransform quitPanel;
    float meterShown;
    bool rotateTipShown;

    LUBoardView V => LUApp.I.Board;

    protected override void Build()
    {
        var safe = SafeArea();

        // ---------- ust panel ----------
        var top = LUUI.Panel(safe, "UstPanel", LUUI.A(LUUI.WalnutPanel, 0.96f), 44f).rectTransform;
        LUUI.Band(top, 1f, -12f, 306f, 14f, 1f);
        LUSkin.Use(top.GetComponent<Image>(), "UI/ustpanel", new Vector4(160, 160, 160, 160));
        LUUI.Outline(top.GetComponent<Image>(), LUUI.PillBorder, 4f);

        // hamle kutusu
        var mv = LUUI.Panel(top, "Hamle", LUUI.DarkPill, 36f).rectTransform;
        LUUI.Place(mv, new Vector2(0, 0.5f), new Vector2(34, 4), new Vector2(232, 244), new Vector2(0, 0.5f));
        LUSkin.Use(mv.GetComponent<Image>(), "UI/hamle", new Vector4(80, 110, 80, 150));
        var ml = LUUI.Txt(mv, "Baslik", LULoc.T("hud.moves"), 36, LUUI.Cream, true);
        LUUI.Place(ml.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, -68), new Vector2(200, 50), new Vector2(0.5f, 1f));
        movesText = LUUI.Txt(mv, "Sayi", "0", 98, LUUI.Cream, true);
        LUUI.Place(LUUI.OneLine(movesText, 50).rectTransform, new Vector2(0.5f, 0.34f), new Vector2(0, -11), new Vector2(196, 126));
        LUUI.DropShadow(movesText, LUUI.A(Color.black, 0.4f), 5f);

        // hedefler
        var gp = LUUI.Panel(top, "Hedefler", LUUI.A(LUUI.Cream, 0.95f), 36f).rectTransform;
        gp.anchorMin = new Vector2(0, 0); gp.anchorMax = new Vector2(1, 1);
        gp.offsetMin = new Vector2(276, 46); gp.offsetMax = new Vector2(-160, -28);
        LUSkin.Use(gp.GetComponent<Image>(), "UI/hedef", new Vector4(130, 158, 130, 158));
        goalsRow = gp;

        // bolum no + cikis
        var lvTag = LUUI.Panel(top, "BolumEtiketi", LUUI.Rose, 30f).rectTransform;
        LUUI.Place(lvTag, new Vector2(0.5f, 0f), new Vector2(57, -34), new Vector2(250, 66), new Vector2(0.5f, 0f));
        levelText = LUUI.Txt(lvTag, "Bolum", "", 36, Color.white, true);
        LUUI.Stretch(LUUI.OneLine(levelText, 22).rectTransform, 38, 6, 38, 6);
        LUUI.DropShadow(levelText, LUUI.A(Color.black, 0.35f), 3f);
        var gear = LUUI.IconBtn(top, "Ayarlar", LUSkin.Icon("ikon_disli", LUUI.Gear), LUUI.WalnutPanel, LUUI.DarkPill, OpenSettings, 0.62f);
        LUUI.Place(gear.root, new Vector2(1, 0.5f), new Vector2(-32, 4), new Vector2(116, 116), new Vector2(1, 0.5f));

        // ---------- alt cubuk ----------
        var bar = LUUI.Node(safe, "AltCubuk");
        LUUI.Band(bar, 0f, 24f, 250f, 20f, 0f);

        undoBtn = SmallBtn(bar, "GeriAl", LULoc.T("hud.undo"), 0.09f, LUUI.Green, LUUI.GreenDark, OnUndo, "ikon_geri_al");
        // ustte kucuk etiket: Bedava / Reklam
        var ub = LUUI.Panel(undoBtn.root, "Etiket", LUUI.Rose, 30f).rectTransform;
        LUUI.Place(ub, new Vector2(0.5f, 1f), new Vector2(0, 22), new Vector2(150, 54), new Vector2(0.5f, 1f));
        undoSub = LUUI.Txt(ub, "Alt", "", 26, Color.white, true);
        LUUI.Stretch(undoSub.rectTransform, 6, 2, 6, 2);

        boosterBtns[0] = SmallBtn(bar, "Merdane", LULoc.T("hud.hammer"), 0.28f, LUUI.Copper, LUUI.CopperDark, () => OnBooster(0), "guc_tokmak");
        boosterBtns[1] = SmallBtn(bar, "Kepce", LULoc.T("hud.ladle"), 0.72f, LUUI.Copper, LUUI.CopperDark, () => OnBooster(1), "guc_kepce");
        boosterBtns[2] = SmallBtn(bar, "Karistir", LULoc.T("hud.shuffle"), 0.91f, LUUI.Copper, LUUI.CopperDark, () => OnBooster(2), "guc_karistir");
        for (int i = 0; i < 3; i++)
        {
            boosterCounts[i] = LUUI.Badge(boosterBtns[i].root, "Sayac", "0", 36, 64, out var badge);
            LUUI.Place(badge, new Vector2(1, 1), new Vector2(10, 10), new Vector2(64, 64), new Vector2(1, 1));
        }

        // Tepsiyi Cevir: buyuk orta dugme + gosterge
        rotateBtn = LUUI.Btn(bar, "Cevir", "", LUUI.Gold, LUUI.GoldDark, LUUI.Ink, 46, OnRotate, 50f, 12f);
        LUUI.Place(rotateBtn.root, new Vector2(0.5f, 0.5f), new Vector2(0, 6), new Vector2(184, 220));
        rotateLabel = rotateBtn.label;
        rotateLabel.text = LULoc.T("hud.rotate");
        var rIcon = LUUI.AddIcon(rotateBtn, LUSkin.Icon("ikon_cevir_sag"), 84, 0.78f);
        if (rIcon != null) LUUI.Place(rIcon.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, 3), new Vector2(112, 112), new Vector2(0.5f, 0.5f));
        Plaque(rotateBtn, 184, 54, 18);
        var meterBg = LUUI.Panel(rotateBtn.face.rectTransform, "Gosterge", LUUI.DarkPill, 20f).rectTransform;
        LUUI.Place(meterBg, new Vector2(0.5f, 0f), new Vector2(0, -44), new Vector2(172, 36), new Vector2(0.5f, 0f));
        meterFill = LUUI.Panel(meterBg, "Dolgu", LUUI.Rose, 20f).rectTransform;
        meterFill.anchorMin = Vector2.zero; meterFill.anchorMax = new Vector2(0, 1);
        meterFill.offsetMin = new Vector2(4, 4); meterFill.offsetMax = new Vector2(-4, -4);

        // yon secimi
        rotatePopup = LUUI.Node(bar, "YonSecimi");
        LUUI.Place(rotatePopup, new Vector2(0.5f, 1f), new Vector2(0, 30), new Vector2(660, 150), new Vector2(0.5f, 0f));
        var left = LUUI.Btn(rotatePopup, "Sola", "     " + LULoc.T("hud.rotateLeft"), LUUI.Gold, LUUI.GoldDark, LUUI.Ink, 46, () => DoRotate(false), 40f, 10f);
        LUUI.Place(left.root, new Vector2(0, 0.5f), Vector2.zero, new Vector2(320, 132), new Vector2(0, 0.5f));
        var right = LUUI.Btn(rotatePopup, "Saga", LULoc.T("hud.rotateRight") + "     ", LUUI.Gold, LUUI.GoldDark, LUUI.Ink, 46, () => DoRotate(true), 40f, 10f);
        LUUI.Place(right.root, new Vector2(1, 0.5f), Vector2.zero, new Vector2(320, 132), new Vector2(1, 0.5f));
        var li = LUUI.Img(left.face.rectTransform, "Ikon", LUSkin.Icon("ikon_cevir_sol", LUUI.Circle), Color.white);
        LUUI.Place(li.rectTransform, new Vector2(0, 0.55f), new Vector2(54, 0), new Vector2(76, 76), new Vector2(0, 0.5f));
        var ri = LUUI.Img(right.face.rectTransform, "Ikon", LUSkin.Icon("ikon_cevir_sag", LUUI.Circle), Color.white);
        LUUI.Place(ri.rectTransform, new Vector2(1, 0.55f), new Vector2(-54, 0), new Vector2(76, 76), new Vector2(1, 0.5f));
        rotatePopup.gameObject.SetActive(false);

        BuildQuit();
    }

    LUUI.ButtonParts SmallBtn(RectTransform parent, string name, string label, float ax, Color face, Color shadow, UnityEngine.Events.UnityAction onClick, string icon = null)
    {
        var b = LUUI.Btn(parent, name, label, face, shadow, Color.white, 34, onClick, 36f, 10f);
        LUUI.Place(b.root, new Vector2(ax, 0.5f), new Vector2(0, -10), new Vector2(160, 184));
        b.label.resizeTextForBestFit = true; b.label.resizeTextMinSize = 22; b.label.resizeTextMaxSize = 34;
        if (icon != null) { var ic = LUUI.AddIcon(b, LUSkin.Icon(icon), icon.StartsWith("guc_") ? 112 : 92, 0.5f); ic.rectTransform.pivot = new Vector2(0.5f, 0.5f); ic.rectTransform.anchoredPosition = new Vector2(0, 5); }
        Plaque(b, 166, 50, 12);
        return b;
    }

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
            icon.preserveAspect = true;
            LUUI.Place(icon.rectTransform, new Vector2(0.5f, 0.66f), Vector2.zero, new Vector2(112, 112));
            var cnt = LUUI.Txt(slot, "Sayi", "", 50, LUUI.Ink, true);
            LUUI.Place(cnt.rectTransform, new Vector2(0.5f, 0f), new Vector2(0, 26), new Vector2(200, 56), new Vector2(0.5f, 0f));
            var chk = LUUI.CheckMark(slot, "Tamam");
            LUUI.Place(chk.rectTransform, new Vector2(0.5f, 0f), new Vector2(0, 12), new Vector2(66, 66), new Vector2(0.5f, 0f));
            goalSlots.Add((icon, cnt, chk));
        }
        levelText.text = LUGunData.Playing ? LULoc.T("day.tag") : LULoc.F("hud.level", V.Def.number);
        rotatePopup.gameObject.SetActive(false);
        bool rot = V.B.rotateMax > 0;
        rotateBtn.root.gameObject.SetActive(rot);
        float[] xs = rot ? new[] { 0.15f, 0.325f, 0.675f, 0.85f } : new[] { 0.16f, 0.387f, 0.613f, 0.84f };
        var btns = new[] { undoBtn, boosterBtns[0], boosterBtns[1], boosterBtns[2] };
        for (int k = 0; k < 4; k++) { var r = btns[k].root; r.pivot = new Vector2(0.5f, 0.5f); r.anchorMin = r.anchorMax = new Vector2(xs[k], 0.5f); r.anchoredPosition = new Vector2(0, -10); }
        quitPanel.gameObject.SetActive(false);
        meterShown = V.B.rotateMax > 0 ? V.B.rotateMeter / (float)V.B.rotateMax : 0f;
        rotateTipShown = false;
        Refresh();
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
            LUUI.Stretch(t.rectTransform, 160, 74, 160, 14);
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
        movesText.color = b.moves <= 5 ? LUUI.Gold : LUUI.Cream;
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
            LUUI.Recolor(boosterBtns[i], armed ? LUUI.Rose : LUUI.Copper);
        }
        int used = V.UndosUsed;
        undoSub.text = used < LUBoardView.FreeUndos ? LULoc.T("hud.free") : (used < LUBoardView.MaxUndos ? LULoc.T("hud.ad") : "-");
        LUUI.Recolor(undoBtn, V.CanUndo && used < LUBoardView.MaxUndos ? LUUI.Green : LUUI.Disabled);
        if (b.rotateMax > 0)
        {
            LUUI.Recolor(rotateBtn, b.CanRotate ? LUUI.Gold : LUUI.Disabled);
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
        if (V == null || V.B == null || meterFill == null) return;
        float target = V.B.rotateMax > 0 ? V.B.rotateMeter / (float)V.B.rotateMax : 0f;
        meterShown = Mathf.MoveTowards(meterShown, target, Time.unscaledDeltaTime * 1.5f);
        meterFill.anchorMax = new Vector2(meterShown, 1);
        if (V.B.CanRotate && rotateBtn != null)
        {
            float s = 1f + Mathf.Sin(Time.unscaledTime * 6f) * 0.03f;
            rotateBtn.root.localScale = new Vector3(s, s, 1);
        }
        else if (rotateBtn != null) rotateBtn.root.localScale = Vector3.one;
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
