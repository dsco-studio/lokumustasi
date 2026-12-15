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
    Text title, tierText;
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
        LUUI.Place(panel, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(940, 1200));
        LUUI.Outline(panel.GetComponent<Image>(), LUUI.Copper, 6f);

        var ribbon = LUUI.Panel(panel, "Serit", LUUI.Rose, 40f).rectTransform;
        LUUI.Place(ribbon, new Vector2(0.5f, 1f), new Vector2(0, 50), new Vector2(720, 150), new Vector2(0.5f, 1f));
        LUUI.Ribbon(ribbon.GetComponent<Image>());
        LUUI.Place(ribbon, new Vector2(0.5f, 1f), new Vector2(0, 70), new Vector2(820, 190), new Vector2(0.5f, 1f));
        title = LUUI.Txt(ribbon, "Baslik", "", 68, Color.white, true);
        LUUI.Stretch(title.rectTransform, 150, 30, 150, 14);
        LUUI.DropShadow(title, LUUI.A(Color.black, 0.35f), 5f);

        var close = LUUI.IconBtn(panel, "Kapat", LUSkin.Icon("ikon_kapat", LUUI.Circle), LUUI.Rose, LUUI.RoseDark, Close, 0.55f);
        LUUI.Place(close.root, new Vector2(1, 1), new Vector2(30, 30), new Vector2(100, 100), new Vector2(1, 1));

        tierText = LUUI.Txt(panel, "Zorluk", "", 44, LUUI.Rose, true);
        LUUI.Place(tierText.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, -130), new Vector2(800, 64), new Vector2(0.5f, 1f));

        var gl = LUUI.Txt(panel, "HedefBaslik", LULoc.T("goal.title"), 46, LUUI.InkSoft, true);
        LUUI.Place(gl.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, -200), new Vector2(800, 64), new Vector2(0.5f, 1f));
        var gbg = LUUI.Panel(panel, "Hedefler", LUUI.CreamDark, 40f).rectTransform;
        LUUI.Place(gbg, new Vector2(0.5f, 1f), new Vector2(0, -270), new Vector2(820, 250), new Vector2(0.5f, 1f));
        goalsRow = gbg;

        var bl = LUUI.Txt(panel, "GucBaslik", LULoc.T("start.boosters"), 40, LUUI.InkSoft, true);
        LUUI.Place(bl.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, -560), new Vector2(800, 60), new Vector2(0.5f, 1f));
        string[] names = { LULoc.T("start.line"), LULoc.T("start.bomb"), LULoc.T("start.rainbow") };
        Sprite[] icons = { LUSprites.Stripes, LUSprites.BombMark, LUSprites.Rainbow };
        for (int i = 0; i < 3; i++)
        {
            int k = i;
            var b = LUUI.Btn(panel, "Guc" + i, "", LUUI.Copper, LUUI.CopperDark, Color.white, 30, () => Toggle(k), 36f, 10f);
            LUUI.Place(b.root, new Vector2(0.2f + 0.3f * i, 1f), new Vector2(0, -640), new Vector2(220, 230), new Vector2(0.5f, 1f));
            var bg = LUUI.Img(b.face.rectTransform, "Tas", LUSprites.Piece(i == 2 ? -1 : 0), Color.white);
            LUUI.Place(bg.rectTransform, new Vector2(0.5f, 0.62f), Vector2.zero, new Vector2(120, 120));
            if (i < 2)
            {
                var ic = LUUI.Img(bg.rectTransform, "Isaret", icons[i], Color.white);
                LUUI.Stretch(ic.rectTransform);
            }
            b.label.text = names[i];
            b.label.fontSize = 30;
            b.label.rectTransform.offsetMax = new Vector2(-6, -150);
            var badge = LUUI.Panel(b.root, "Sayac", LUUI.Rose, 30f).rectTransform;
            LUUI.Place(badge, new Vector2(1, 1), new Vector2(12, 12), new Vector2(68, 68), new Vector2(1, 1));
            counts[i] = LUUI.Txt(badge, "Sayi", "0", 36, Color.white, true);
            LUUI.Stretch(counts[i].rectTransform);
            var chk = LUUI.Img(b.root, "Secili", LUUI.Circle, LUUI.Green);
            LUUI.Place(chk.rectTransform, new Vector2(0, 1), new Vector2(-12, 12), new Vector2(68, 68), new Vector2(0, 1));
            var tick = LUUI.Img(chk.rectTransform, "Tik", LUSprites.Check, Color.white);
            LUUI.Stretch(tick.rectTransform, 10, 10, 10, 10);
            checks[i] = chk;
            btns[i] = b;
        }

        var play = LUUI.Btn(panel, "Oyna", LULoc.T("menu.play"), LUUI.Green, LUUI.GreenDark, Color.white, 72, Play, 50f, 14f);
        LUUI.Place(play.root, new Vector2(0.5f, 0f), new Vector2(0, 50), new Vector2(600, 180), new Vector2(0.5f, 0f));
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
            var slot = LUUI.Node(goalsRow, "Hedef" + i);
            slot.anchorMin = new Vector2(i / (float)n, 0); slot.anchorMax = new Vector2((i + 1) / (float)n, 1);
            slot.offsetMin = slot.offsetMax = Vector2.zero;
            var ic = LUUI.Img(slot, "Ikon", LUHud.GoalSprite(def.goals[i]), Color.white);
            LUUI.Place(ic.rectTransform, new Vector2(0.5f, 0.6f), Vector2.zero, new Vector2(130, 130));
            var tx = LUUI.Txt(slot, "Sayi", def.goals[i].need.ToString(), 50, LUUI.Ink, true);
            LUUI.Place(tx.rectTransform, new Vector2(0.5f, 0f), new Vector2(0, 8), new Vector2(200, 64), new Vector2(0.5f, 0f));
        }
        for (int i = 0; i < 3; i++) picked[i] = false;
        Refresh();
        Show(0.2f);
        StartCoroutine(LUUI.Pop(panel, 0.4f, 0.55f));
    }

    void Refresh()
    {
        for (int i = 0; i < 3; i++)
        {
            int have = LUSave.boosters[Slots[i]];
            counts[i].text = have > 0 ? have.ToString() : "+";
            checks[i].gameObject.SetActive(picked[i]);
            LUUI.Recolor(btns[i], picked[i] ? LUUI.Green : LUUI.Copper);
        }
    }

    void Toggle(int i)
    {
        if (!picked[i] && LUSave.boosters[Slots[i]] <= 0) { LUApp.I.Toast(LULoc.T("hud.noBooster")); return; }
        picked[i] = !picked[i];
        Refresh();
    }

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

    void Close() => Hide(0.2f);
}
