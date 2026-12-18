using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Bolum baslangic penceresi: hedefler, zorluk etiketi, bolum oncesi guclendiriciler (Oklava, Tepsi Bombasi, Serbet Surahisi).
public class LUStart : LUScreen
{
    // LUSave.boosters icindeki yerleri
    public const int PreLine = 3, PreBomb = 4, PreRainbow = 5;
    static readonly int[] Slots = { PreLine, PreBomb, PreRainbow };
    static readonly LUSpecial[] Specials = { LUSpecial.LineH, LUSpecial.Bomb, LUSpecial.Rainbow };

    RectTransform panel, goalsRow;
    Text title, tierText, boosterInfo, rewardCoins, chestPts;
    readonly bool[] picked = new bool[3];
    readonly LUUI.ButtonParts[] btns = new LUUI.ButtonParts[3];
    readonly Text[] counts = new Text[3];
    readonly Image[] checks = new Image[3];
    LULevelDef def;

    protected override void Build()
    {
        var dim = LUUI.Img(transform, "Karartma", null, LUUI.A(Color.black, 0.6f), true);
        LUUI.Stretch(dim.rectTransform);
        var dimBtn = dim.gameObject.AddComponent<Button>();
        dimBtn.transition = Selectable.Transition.None;
        dimBtn.onClick.AddListener(Close);

        panel = LUUI.Panel(transform, "Pencere", LUUI.Cream, 56f, true).rectTransform;
        LUUI.Place(panel, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(960, 1440));
        LUUI.Outline(panel.GetComponent<Image>(), LUUI.Copper, 6f);

        var ribbon = LUUI.Panel(panel, "Serit", LUUI.Rose, 40f).rectTransform;
        LUUI.Place(ribbon, new Vector2(0.5f, 1f), new Vector2(0, 50), new Vector2(720, 170), new Vector2(0.5f, 1f));
        LUUI.Ribbon(ribbon.GetComponent<Image>());
        LUUI.Place(ribbon, new Vector2(0.5f, 1f), new Vector2(0, 70), new Vector2(820, 190), new Vector2(0.5f, 1f));
        title = LUUI.Fancy(LUUI.Txt(ribbon, "Baslik", "", 72, Color.white, true));
        LUUI.Stretch(title.rectTransform, 150, 54, 150, 0);
        LUUI.DropShadow(title, LUUI.A(Color.black, 0.35f), 5f);

        var close = LUUI.IconBtn(panel, "Kapat", LUSkin.Icon("ikon_kapat", LUUI.Circle), LUUI.Rose, LUUI.RoseDark, Close, 0.55f);
        LUUI.Place(close.root, new Vector2(1, 1), new Vector2(30, 30), new Vector2(100, 100), new Vector2(1, 1));

        tierText = LUUI.Txt(panel, "Zorluk", "", 42, LUUI.Rose, true);
        LUUI.Place(tierText.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, -122), new Vector2(760, 54), new Vector2(0.5f, 1f));

        var gl = LUUI.Txt(panel, "HedefBaslik", LULoc.T("goal.title"), 50, LUUI.Ink, true);
        LUUI.Place(gl.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, -176), new Vector2(760, 64), new Vector2(0.5f, 1f));
        goalsRow = LUUI.Node(panel, "Hedefler");
        LUUI.Place(goalsRow, new Vector2(0.5f, 1f), new Vector2(0, -252), new Vector2(760, 320), new Vector2(0.5f, 1f));

        var bl = LUUI.Txt(panel, "GucBaslik", LULoc.T("start.boosters"), 44, LUUI.Ink, true);
        LUUI.Place(bl.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, -596), new Vector2(760, 60), new Vector2(0.5f, 1f));
        string[] names = { LULoc.T("start.line"), LULoc.T("start.bomb"), LULoc.T("start.rainbow") };
        for (int i = 0; i < 3; i++)
        {
            int k = i;
            var b = LUUI.Btn(panel, "Guc" + i, "", LUUI.Copper, LUUI.CopperDark, Color.white, 30, () => Toggle(k), 36f, 10f);
            LUUI.Place(b.root, new Vector2(0.235f + 0.265f * i, 1f), new Vector2(0, -676), new Vector2(214, 214), new Vector2(0.5f, 1f));
            var ic = LUUI.Img(b.face.rectTransform, "Ikon", LUInfo.Boosters[Slots[i]].pic(), Color.white);
            LUUI.Place(ic.rectTransform, new Vector2(0.5f, 0.54f), Vector2.zero, new Vector2(144, 144), new Vector2(0.5f, 0.5f));
            b.label.text = names[i];
            LUHud.Plaque(b, 206, 54, 4);
            counts[i] = LUUI.Badge(b.root, "Sayac", "0", 36, 68, out var badge);
            LUUI.Place(badge, new Vector2(1, 1), new Vector2(12, 12), new Vector2(68, 68), new Vector2(1, 1));
            var chk = LUUI.CheckMark(b.root, "Secili");
            LUUI.Place(chk.rectTransform, new Vector2(0, 1), new Vector2(-12, 12), new Vector2(68, 68), new Vector2(0, 1));
            checks[i] = chk;
            btns[i] = b;
        }

        boosterInfo = LUUI.Txt(panel, "GucAciklama", "", 34, LUUI.Ink, false);
        LUUI.Place(boosterInfo.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, -926), new Vector2(770, 120), new Vector2(0.5f, 1f));
        boosterInfo.resizeTextForBestFit = true; boosterInfo.resizeTextMinSize = 26; boosterInfo.resizeTextMaxSize = 34;
        boosterInfo.verticalOverflow = VerticalWrapMode.Truncate;

        // kazaninca ne gelecek
        var rw = LUUI.Img(panel, "Odul", null, Color.white);
        LUSkin.Use(rw, "UI/mesaj", new Vector4(130, 83, 130, 83));
        LUUI.Place(rw.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, -1056), new Vector2(740, 104), new Vector2(0.5f, 1f));
        var rl = LUUI.Txt(rw.rectTransform, "Yazi", LULoc.T("start.reward"), 36, LUUI.Cream, true, TextAnchor.MiddleLeft);
        LUUI.Place(rl.rectTransform, new Vector2(0, 0.5f), new Vector2(78, 0), new Vector2(180, 80), new Vector2(0, 0.5f));
        Text Prize(float x, string icon, string val)
        {
            var pi = LUUI.Img(rw.rectTransform, icon, LUSkin.Icon(icon), Color.white);
            LUUI.Place(pi.rectTransform, new Vector2(0, 0.5f), new Vector2(x, 3), new Vector2(72, 72), new Vector2(0, 0.5f));
            var pt = LUUI.Txt(rw.rectTransform, "Deger", val, 44, LUUI.Cream, true, TextAnchor.MiddleLeft);
            LUUI.Place(pt.rectTransform, new Vector2(0, 0.5f), new Vector2(x + 82, 2), new Vector2(150, 80), new Vector2(0, 0.5f));
            return pt;
        }
        Prize(254, "ikon_yildiz", "1");
        rewardCoins = Prize(366, "ikon_coin", "20+");
        chestPts = Prize(544, "ikon_coin", "+1");
        var ci = rw.rectTransform.GetChild(rw.rectTransform.childCount - 2).GetComponent<Image>();
        ci.sprite = LUSkin.Art("Sonuc/sandik_kapali"); ci.preserveAspect = true;
        ci.rectTransform.sizeDelta = new Vector2(86, 86); ci.rectTransform.anchoredPosition += new Vector2(-8, 2);

        var play = LUUI.Btn(panel, "Oyna", LULoc.T("menu.play"), LUUI.Green, LUUI.GreenDark, Color.white, 78, Play, 50f, 14f);
        LUUI.Place(play.root, new Vector2(0.5f, 0f), new Vector2(0, 92), new Vector2(600, 176), new Vector2(0.5f, 0f));
        LUUI.DropShadow(play.label, LUUI.A(Color.black, 0.35f), 5f);
    }

    public void Open(int number)
    {
        EnsureBuilt();
        def = LULevels.Get(number);
        title.text = LULoc.F("menu.level", number);
        tierText.text = def.tier >= 2 ? LULoc.T("menu.veryHard") : def.tier == 1 ? LULoc.T("menu.hard") : "";
        foreach (Transform t in goalsRow) Destroy(t.gameObject);
        int n = def.goals.Count;
        for (int i = 0; i < n; i++)
        {
            var g = def.goals[i];
            var slot = LUUI.Node(goalsRow, "Hedef" + i);
            slot.anchorMin = new Vector2(i / (float)n, 0); slot.anchorMax = new Vector2((i + 1) / (float)n, 1);
            slot.offsetMin = slot.offsetMax = Vector2.zero;
            var plate = LUUI.Panel(slot, "Zemin", LUUI.WalnutPanel, 36f).rectTransform;
            LUUI.Place(plate, new Vector2(0.5f, 1f), Vector2.zero, new Vector2(208, 196), new Vector2(0.5f, 1f));
            var ic = LUUI.Img(plate, "Ikon", LUHud.GoalSprite(g), Color.white);
            LUUI.Place(ic.rectTransform, new Vector2(0.5f, 0.56f), Vector2.zero, new Vector2(136, 136), new Vector2(0.5f, 0.5f));
            var tag = LUUI.Img(plate, "Plaka", null, Color.white);
            LUSkin.Use(tag, "UI/etiket", new Vector4(96, 59, 96, 59));
            LUUI.Place(tag.rectTransform, new Vector2(0.5f, 0f), new Vector2(0, -26), new Vector2(176, 62), new Vector2(0.5f, 0f));
            LUUI.Stretch(LUUI.Txt(tag.rectTransform, "Sayi", g.need.ToString(), 46, LUUI.Ink, true).rectTransform);
            var what = LUUI.Txt(slot, "Ne", LUInfo.GoalText(g), 38, LUUI.Ink, true);
            LUUI.Place(what.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, -230), new Vector2(Mathf.Min(720, 750 / n), 84), new Vector2(0.5f, 1f));
            what.resizeTextForBestFit = true; what.resizeTextMinSize = 26; what.resizeTextMaxSize = 38;
            what.verticalOverflow = VerticalWrapMode.Truncate;
        }
        for (int i = 0; i < 3; i++) picked[i] = false;
        rewardCoins.text = LUEkonomi.BaseFor(def.tier) + "+";
        chestPts.text = "+" + LUChest.PointsFor(def.tier);
        boosterInfo.text = LULoc.T("start.pick");
        Refresh();
        Show(0.2f);
        StartCoroutine(LUUI.Pop(panel, 0.4f, 0.55f));
    }

    void Refresh()
    {
        for (int i = 0; i < 3; i++)
        {
            int have = LUSave.boosters[Slots[i]];
            counts[i].text = LULoc.Badge(have);
            checks[i].gameObject.SetActive(picked[i]);
            LUUI.Recolor(btns[i], picked[i] ? LUUI.Green : LUUI.Copper);
        }
    }

    void Toggle(int i)
    {
        boosterInfo.text = LUInfo.Boosters[Slots[i]].StartDesc;
        if (!picked[i] && LUSave.boosters[Slots[i]] <= 0)
        {
            if (!LUBonus.OfferBooster(Slots[i], () => { picked[i] = true; Refresh(); })) LUBonus.BoosterShop(Slots[i], Refresh);
            return;
        }
        picked[i] = !picked[i];
        Refresh();
    }

    public void ToggleDebug(int i) => Toggle(i);

    void Play()
    {
        var list = new List<LUSpecial>();
        for (int i = 0; i < 3; i++)
            if (picked[i] && LUSave.boosters[Slots[i]] > 0)
            {
                LUSave.boosters[Slots[i]]--;
                list.Add(Specials[i]);
            }
        LUSave.Save();
        Hide(0.15f);
        LUApp.I.StartLevel(list);
    }

    public override bool Back() { Close(); return true; }
    void Close() => Hide(0.2f);
}
