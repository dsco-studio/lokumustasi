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
    RectTransform tipPanel, quitPanel;
    Text tipText;
    float meterShown;
    bool rotateTipShown;

    LUBoardView V => LUApp.I.Board;

    protected override void Build()
    {
        var safe = SafeArea();

        // ---------- ust panel ----------
        var top = LUUI.Panel(safe, "UstPanel", LUUI.A(LUUI.WalnutPanel, 0.96f), 44f).rectTransform;
        LUUI.Band(top, 1f, -16f, 300f, 20f, 1f);
        LUUI.Outline(top.GetComponent<Image>(), LUUI.PillBorder, 4f);

        // hamle kutusu
        var mv = LUUI.Panel(top, "Hamle", LUUI.DarkPill, 36f).rectTransform;
        LUUI.Place(mv, new Vector2(0, 0.5f), new Vector2(24, -6), new Vector2(220, 230), new Vector2(0, 0.5f));
        var ml = LUUI.Txt(mv, "Baslik", LULoc.T("hud.moves"), 38, LUUI.Muted, true);
        LUUI.Place(ml.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, -16), new Vector2(210, 60), new Vector2(0.5f, 1f));
        movesText = LUUI.Txt(mv, "Sayi", "0", 110, LUUI.Cream, true);
        LUUI.Place(movesText.rectTransform, new Vector2(0.5f, 0.42f), Vector2.zero, new Vector2(210, 140));
        LUUI.DropShadow(movesText, LUUI.A(Color.black, 0.4f), 5f);

        // hedefler
        var gp = LUUI.Panel(top, "Hedefler", LUUI.A(LUUI.Cream, 0.95f), 36f).rectTransform;
        gp.anchorMin = new Vector2(0, 0); gp.anchorMax = new Vector2(1, 1);
        gp.offsetMin = new Vector2(264, 34); gp.offsetMax = new Vector2(-152, -34);
        goalsRow = gp;

        // bolum no + cikis
        var lvTag = LUUI.Panel(top, "BolumEtiketi", LUUI.Rose, 30f).rectTransform;
        LUUI.Place(lvTag, new Vector2(0.5f, 0f), new Vector2(57, -34), new Vector2(250, 66), new Vector2(0.5f, 0f));
        levelText = LUUI.Txt(lvTag, "Bolum", "", 36, Color.white, true);
        LUUI.Stretch(levelText.rectTransform, 8, 4, 8, 4);
        LUUI.DropShadow(levelText, LUUI.A(Color.black, 0.35f), 3f);
        var gear = LUUI.IconBtn(top, "Ayarlar", LUSkin.Icon("ikon_disli", LUUI.Gear), LUUI.WalnutPanel, LUUI.DarkPill, OpenSettings, 0.62f);
        LUUI.Place(gear.root, new Vector2(1, 0.5f), new Vector2(-24, 0), new Vector2(112, 112), new Vector2(1, 0.5f));

        // ---------- alt cubuk ----------
        var bar = LUUI.Node(safe, "AltCubuk");
        LUUI.Band(bar, 0f, 24f, 250f, 20f, 0f);

        undoBtn = SmallBtn(bar, "GeriAl", LULoc.T("hud.undo"), 0.09f, LUUI.Green, LUUI.GreenDark, OnUndo, "ikon_geri_al");
        // ustte kucuk etiket: Bedava / Reklam
        var ub = LUUI.Panel(undoBtn.root, "Etiket", LUUI.Rose, 30f).rectTransform;
        LUUI.Place(ub, new Vector2(0.5f, 1f), new Vector2(0, 22), new Vector2(150, 54), new Vector2(0.5f, 1f));
        undoSub = LUUI.Txt(ub, "Alt", "", 26, Color.white, true);
        LUUI.Stretch(undoSub.rectTransform, 6, 2, 6, 2);

        boosterBtns[0] = SmallBtn(bar, "Merdane", LULoc.T("hud.hammer"), 0.28f, LUUI.Copper, LUUI.CopperDark, () => OnBooster(0), "ikon_merdane");
        boosterBtns[1] = SmallBtn(bar, "Kepce", LULoc.T("hud.ladle"), 0.72f, LUUI.Copper, LUUI.CopperDark, () => OnBooster(1), "ikon_kepce");
        boosterBtns[2] = SmallBtn(bar, "Karistir", LULoc.T("hud.shuffle"), 0.91f, LUUI.Copper, LUUI.CopperDark, () => OnBooster(2), "ikon_karistir");
        for (int i = 0; i < 3; i++)
        {
            var badge = LUUI.Panel(boosterBtns[i].root, "Sayac", LUUI.Rose, 30f).rectTransform;
            LUUI.Place(badge, new Vector2(1, 1), new Vector2(10, 10), new Vector2(64, 64), new Vector2(1, 1));
            boosterCounts[i] = LUUI.Txt(badge, "Sayi", "0", 36, Color.white, true);
            LUUI.Stretch(boosterCounts[i].rectTransform);
        }

        // Tepsiyi Cevir: buyuk orta dugme + gosterge
        rotateBtn = LUUI.Btn(bar, "Cevir", "", LUUI.Gold, LUUI.GoldDark, LUUI.Ink, 46, OnRotate, 50f, 12f);
        LUUI.Place(rotateBtn.root, new Vector2(0.5f, 0.5f), new Vector2(0, 6), new Vector2(184, 220));
        rotateLabel = rotateBtn.label;
        rotateLabel.text = LULoc.T("hud.rotate");
        var rIcon = LUUI.AddIcon(rotateBtn, LUSkin.Icon("ikon_cevir_sag"), 84, 0.78f);
        if (rIcon != null) { rotateLabel.alignment = TextAnchor.MiddleCenter; }
        rotateLabel.rectTransform.offsetMin = new Vector2(12, 62);
        if (rIcon != null) { rotateLabel.rectTransform.offsetMax = new Vector2(-12, -122); rotateLabel.fontSize = 36; }
        var meterBg = LUUI.Panel(rotateBtn.face.rectTransform, "Gosterge", LUUI.A(LUUI.Ink, 0.5f), 20f).rectTransform;
        LUUI.Place(meterBg, new Vector2(0.5f, 0f), new Vector2(0, 30), new Vector2(144, 36), new Vector2(0.5f, 0f));
        meterFill = LUUI.Panel(meterBg, "Dolgu", LUUI.Rose, 20f).rectTransform;
        meterFill.anchorMin = Vector2.zero; meterFill.anchorMax = new Vector2(0, 1);
        meterFill.offsetMin = new Vector2(4, 4); meterFill.offsetMax = new Vector2(-4, -4);

        // yon secimi
        rotatePopup = LUUI.Node(bar, "YonSecimi");
        LUUI.Place(rotatePopup, new Vector2(0.5f, 1f), new Vector2(0, 30), new Vector2(560, 150), new Vector2(0.5f, 0f));
        var left = LUUI.Btn(rotatePopup, "Sola", "     " + LULoc.T("hud.rotateLeft"), LUUI.Gold, LUUI.GoldDark, LUUI.Ink, 46, () => DoRotate(false), 40f, 10f);
        LUUI.Place(left.root, new Vector2(0, 0.5f), Vector2.zero, new Vector2(270, 140), new Vector2(0, 0.5f));
        var right = LUUI.Btn(rotatePopup, "Saga", LULoc.T("hud.rotateRight") + "     ", LUUI.Gold, LUUI.GoldDark, LUUI.Ink, 46, () => DoRotate(true), 40f, 10f);
        LUUI.Place(right.root, new Vector2(1, 0.5f), Vector2.zero, new Vector2(270, 140), new Vector2(1, 0.5f));
        var li = LUUI.Img(left.face.rectTransform, "Ikon", LUSkin.Icon("ikon_cevir_sol", LUUI.Circle), Color.white);
        LUUI.Place(li.rectTransform, new Vector2(0, 0.55f), new Vector2(18, 0), new Vector2(80, 80), new Vector2(0, 0.5f));
        var ri = LUUI.Img(right.face.rectTransform, "Ikon", LUSkin.Icon("ikon_cevir_sag", LUUI.Circle), Color.white);
        LUUI.Place(ri.rectTransform, new Vector2(1, 0.55f), new Vector2(-18, 0), new Vector2(80, 80), new Vector2(1, 0.5f));
        rotatePopup.gameObject.SetActive(false);

        BuildTip(safe);
        BuildQuit();
    }

    LUUI.ButtonParts SmallBtn(RectTransform parent, string name, string label, float ax, Color face, Color shadow, UnityEngine.Events.UnityAction onClick, string icon = null)
    {
        var b = LUUI.Btn(parent, name, label, face, shadow, Color.white, 34, onClick, 36f, 10f);
        LUUI.Place(b.root, new Vector2(ax, 0.5f), new Vector2(0, -10), new Vector2(160, 184));
        b.label.resizeTextForBestFit = true; b.label.resizeTextMinSize = 22; b.label.resizeTextMaxSize = 34;
        if (icon != null) LUUI.AddIcon(b, LUSkin.Icon(icon), 92, 0.64f, 30);
        return b;
    }

    Image tipImage, tipImage2;
    Text tipTitle;

    void BuildTip(RectTransform safe)
    {
        var dim = LUUI.Img(safe, "IpucuKarartma", null, LUUI.A(Color.black, 0.55f), true);
        LUUI.Stretch(dim.rectTransform, -400, -400, -400, -400);
        tipPanel = dim.rectTransform;
        var card = LUUI.Panel(dim.rectTransform, "Kart", LUUI.Cream, 48f, true).rectTransform;
        LUUI.Place(card, new Vector2(0.5f, 0.5f), new Vector2(0, -40), new Vector2(900, 820));
        var ribbon = LUUI.Panel(card, "Serit", LUUI.Rose, 40f).rectTransform;
        LUUI.Ribbon(ribbon.GetComponent<Image>());
        LUUI.Place(ribbon, new Vector2(0.5f, 1f), new Vector2(0, 70), new Vector2(720, 170), new Vector2(0.5f, 1f));
        tipTitle = LUUI.Txt(ribbon, "Baslik", LULoc.T("tip.title"), 60, Color.white, true);
        LUUI.Stretch(tipTitle.rectTransform, 140, 28, 140, 12);
        LUUI.DropShadow(tipTitle, LUUI.A(Color.black, 0.35f), 4f);
        var pic = LUUI.Panel(card, "ResimZemin", LUUI.WalnutPanel, 40f).rectTransform;
        LUUI.Place(pic, new Vector2(0.5f, 1f), new Vector2(0, -120), new Vector2(300, 260), new Vector2(0.5f, 1f));
        tipImage = LUUI.Img(pic, "Resim", null, Color.white);
        tipImage.preserveAspect = true;
        LUUI.Stretch(tipImage.rectTransform, 40, 30, 40, 30);
        tipImage2 = LUUI.Img(tipImage.rectTransform, "Ust", null, Color.white);
        tipImage2.preserveAspect = true;
        LUUI.Stretch(tipImage2.rectTransform);
        tipText = LUUI.Txt(card, "Yazi", "", 46, LUUI.Ink, true);
        LUUI.Stretch(tipText.rectTransform, 60, 190, 60, 400);
        tipText.resizeTextForBestFit = true; tipText.resizeTextMinSize = 30; tipText.resizeTextMaxSize = 46;
        tipText.lineSpacing = 1.05f;
        var ok = LUUI.Btn(card, "Tamam", LULoc.T("tip.ok"), LUUI.Green, LUUI.GreenDark, Color.white, 56, CloseTip, 40f, 10f);
        LUUI.Place(ok.root, new Vector2(0.5f, 0f), new Vector2(0, 50), new Vector2(420, 140), new Vector2(0.5f, 0f));
        tipPanel.gameObject.SetActive(false);
    }

    void BuildQuit()
    {
        var dim = LUUI.Img(transform, "CikisKarartma", null, LUUI.A(Color.black, 0.6f), true);
        LUUI.Stretch(dim.rectTransform);
        quitPanel = dim.rectTransform;
        var p = LUUI.Panel(dim.rectTransform, "Pencere", LUUI.Cream, 48f).rectTransform;
        LUUI.Place(p, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(860, 420));
        var t = LUUI.Txt(p, "Baslik", LULoc.T("quit.title"), 58, LUUI.Ink, true);
        LUUI.Place(t.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, -50), new Vector2(780, 130), new Vector2(0.5f, 1f));
        var yes = LUUI.Btn(p, "Evet", LULoc.T("quit.yes"), LUUI.Rose, LUUI.RoseDark, Color.white, 50, () => { quitPanel.gameObject.SetActive(false); LUApp.I.QuitLevel(); }, 40f, 10f);
        LUUI.Place(yes.root, new Vector2(0.27f, 0f), new Vector2(0, 56), new Vector2(340, 140), new Vector2(0.5f, 0f));
        var no = LUUI.Btn(p, "Hayir", LULoc.T("quit.no"), LUUI.Green, LUUI.GreenDark, Color.white, 50, () => { quitPanel.gameObject.SetActive(false); LUApp.I.RefreshInput(); }, 40f, 10f);
        LUUI.Place(no.root, new Vector2(0.73f, 0f), new Vector2(0, 56), new Vector2(340, 140), new Vector2(0.5f, 0f));
        quitPanel.gameObject.SetActive(false);
    }

    public bool Blocking => (tipPanel != null && tipPanel.gameObject.activeSelf) || (quitPanel != null && quitPanel.gameObject.activeSelf);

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

    public void ShowTip(string text, Sprite pic = null, Sprite overPic = null)
    {
        EnsureBuilt();
        tipText.text = text;
        tipImage.sprite = pic;
        tipImage.transform.parent.gameObject.SetActive(pic != null);
        tipImage2.sprite = overPic;
        tipImage2.enabled = overPic != null;
        var t = tipText.rectTransform;
        t.offsetMax = new Vector2(-60, pic != null ? -400 : -150);
        tipPanel.gameObject.SetActive(true);
        tipPanel.SetAsLastSibling();
        StartCoroutine(LUUI.Pop(tipPanel.GetChild(0) as RectTransform, 0.35f, 0.6f));
        LUApp.I.RefreshInput();
    }

    public void CloseTipDebug() { if (tipPanel != null) CloseTip(); }
    public void ShowRotatePopupDebug() { EnsureBuilt(); rotatePopup.gameObject.SetActive(true); }

    void CloseTip()
    {
        tipPanel.gameObject.SetActive(false);
        LUApp.I.RefreshInput();
    }

    // ---------- Bolum basinda ----------

    public void SetupLevel()
    {
        EnsureBuilt();
        foreach (Transform t in goalsRow) Destroy(t.gameObject);
        goalSlots.Clear();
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
            var cnt = LUUI.Txt(slot, "Sayi", "", 44, Color.white, true);
            LUUI.Place(cnt.rectTransform, new Vector2(0.5f, 0f), new Vector2(0, 26), new Vector2(200, 56), new Vector2(0.5f, 0f));
            LUUI.Outline(cnt, LUUI.Hex("5A1E3C"), 4f);
            var chk = LUUI.Img(slot, "Tamam", LUUI.Circle, LUUI.Green);
            LUUI.Place(chk.rectTransform, new Vector2(0.5f, 0f), new Vector2(0, 8), new Vector2(60, 60), new Vector2(0.5f, 0f));
            var tick = LUUI.Img(chk.rectTransform, "Tik", LUSprites.Check, Color.white);
            LUUI.Stretch(tick.rectTransform, 10, 10, 10, 10);
            goalSlots.Add((icon, cnt, chk));
        }
        levelText.text = LULoc.F("hud.level", V.Def.number);
        rotatePopup.gameObject.SetActive(false);
        bool rot = V.B.rotateMax > 0;
        rotateBtn.root.gameObject.SetActive(rot);
        float[] xs = rot ? new[] { 0.09f, 0.295f, 0.705f, 0.91f } : new[] { 0.1f, 0.367f, 0.633f, 0.9f };
        var btns = new[] { undoBtn, boosterBtns[0], boosterBtns[1], boosterBtns[2] };
        for (int k = 0; k < 4; k++) { btns[k].root.anchorMin = btns[k].root.anchorMax = new Vector2(xs[k], 0.5f); }
        quitPanel.gameObject.SetActive(false);
        tipPanel.gameObject.SetActive(false);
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
            default: return LUSprites.Jar;
        }
    }

    // ---------- Yenile ----------

    public void Refresh()
    {
        if (V == null || V.B == null || goalSlots.Count == 0 && V.B.goals.Count > 0) return;
        var b = V.B;
        movesText.text = b.moves.ToString();
        movesText.color = b.moves <= 5 ? LUUI.Rose : LUUI.Cream;
        for (int i = 0; i < goalSlots.Count && i < b.goals.Count; i++)
        {
            var g = b.goals[i];
            goalSlots[i].count.text = g.Left.ToString();
            goalSlots[i].count.gameObject.SetActive(!g.Met);
            goalSlots[i].check.gameObject.SetActive(g.Met);
        }
        for (int i = 0; i < 3; i++)
        {
            boosterCounts[i].text = LUSave.boosters[i] > 0 ? LUSave.boosters[i].ToString() : "+";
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
                ShowTip(LULoc.T("tip.rotate"), LUSkin.Icon("ikon_cevir_sag"));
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

    void OnBooster(int i)
    {
        if (V.Busy) return;
        if (LUSave.boosters[i] <= 0) { LUApp.I.Toast(LULoc.T("hud.noBooster")); return; }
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
