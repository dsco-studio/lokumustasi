using UnityEngine;
using UnityEngine.UI;

// Ana sayfa: oyun adi, dukkan karti, siradaki bolum, carsi ve ayarlar.
public class LUMenu : LUScreen
{
    Text levelText, coinText, starsText, hardText, streakText, areaText, areaProgText;
    RectTransform sweets, areaFill, dukkanBadge;

    protected override void Build()
    {
        LUUI.Backdrop(transform, "Backgrounds/arka_ana", LUUI.Hex("5A2342"));
        var safe = SafeArea();

        coinText = LUUI.CoinPill(safe, new Vector2(0, 1), new Vector2(30, -30), out var coinRoot);
        coinRoot.pivot = new Vector2(0, 1);
        var star = LUUI.Panel(safe, "Yildiz", LUUI.DarkPill, 60f).rectTransform;
        LUUI.Place(star, new Vector2(1, 1), new Vector2(-30, -30), new Vector2(300, 96), new Vector2(1, 1));
        starsText = LUUI.Txt(star, "Sayi", "", 44, LUUI.Gold, true);
        LUUI.Stretch(starsText.rectTransform, 12, 0, 12, 0);
        StarIcon(star, starsText);

        var logo = LUSkin.Art(LULoc.English ? "UI/logo_en" : "UI/logo_tr");
        if (logo != null)
        {
            var li = LUUI.Img(safe, "Logo", logo, Color.white);
            li.preserveAspect = true;
            LUUI.Place(li.rectTransform, new Vector2(0.5f, 0.84f), new Vector2(0, 10), new Vector2(1020, 300));
        }
        else
        {
            var title = LUUI.Txt(safe, "Baslik", LULoc.T("game.title"), 140, LUUI.Gold, true);
            LUUI.Place(title.rectTransform, new Vector2(0.5f, 0.84f), Vector2.zero, new Vector2(1000, 220));
            LUUI.Outline(title, LUUI.CopperDark, 6f);
            LUUI.DropShadow(title, LUUI.A(Color.black, 0.5f), 10f);
        }
        var sub = LUUI.Txt(safe, "AltBaslik", LULoc.T("game.subtitle"), 56, LUUI.Cream, true);
        LUUI.DropShadow(sub, LUUI.A(Color.black, 0.5f), 4f);
        LUUI.Place(sub.rectTransform, new Vector2(0.5f, 0.84f), new Vector2(0, -140), new Vector2(900, 90));

        sweets = LUUI.Node(safe, "Tatlilar");
        LUUI.Place(sweets, new Vector2(0.5f, 0.67f), Vector2.zero, new Vector2(960, 180));
        for (int i = 0; i < 6; i++)
        {
            var img = LUUI.Img(sweets, "Tatli" + i, LUSprites.Piece(i), Color.white);
            LUUI.Place(img.rectTransform, new Vector2(i / 5f, 0.5f), Vector2.zero, new Vector2(130, 130));
        }

        // dukkan karti
        var card = LUUI.Btn(safe, "Dukkan", "", LUUI.WalnutPanel, LUUI.DarkPill, LUUI.Cream, 40, OpenDukkan, 44f, 12f);
        LUUI.Place(card.root, new Vector2(0.5f, 0.5f), new Vector2(0, -10), new Vector2(900, 250));
        LUUI.Outline(card.face, LUUI.Copper, 4f);
        var cap = LUUI.Txt(card.face.rectTransform, "Ust", LULoc.T("menu.dukkan"), 38, LUUI.Hex("F3D9E6"), true);
        LUUI.Place(cap.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -22), new Vector2(800, 50), new Vector2(0.5f, 1));
        areaText = LUUI.Txt(card.face.rectTransform, "Bolge", "", 58, LUUI.Gold, true);
        LUUI.Place(areaText.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -72), new Vector2(800, 80), new Vector2(0.5f, 1));
        var bar = LUUI.Panel(card.face.rectTransform, "Ilerleme", LUUI.DarkPill, 20f).rectTransform;
        LUUI.Place(bar, new Vector2(0.5f, 0), new Vector2(-60, 40), new Vector2(620, 40), new Vector2(0.5f, 0));
        areaFill = LUUI.Panel(bar, "Dolu", LUUI.Gold, 20f).rectTransform;
        areaFill.anchorMin = Vector2.zero; areaFill.anchorMax = new Vector2(0, 1);
        areaFill.offsetMin = new Vector2(4, 4); areaFill.offsetMax = new Vector2(-4, -4);
        areaProgText = LUUI.Txt(card.face.rectTransform, "Sayi", "", 36, LUUI.Cream, true);
        LUUI.Place(areaProgText.rectTransform, new Vector2(0.5f, 0), new Vector2(330, 34), new Vector2(160, 52), new Vector2(0.5f, 0));
        dukkanBadge = LUUI.Panel(card.root, "Uyari", LUUI.Rose, 36f).rectTransform;
        LUUI.Place(dukkanBadge, new Vector2(1, 1), new Vector2(14, 14), new Vector2(80, 80), new Vector2(1, 1));
        var ex = LUUI.Txt(dukkanBadge, "!", "!", 54, Color.white, true);
        LUUI.Stretch(ex.rectTransform);

        hardText = LUUI.Txt(safe, "Zor", "", 46, LUUI.Rose, true);
        LUUI.Place(hardText.rectTransform, new Vector2(0.5f, 0.27f), new Vector2(0, 170), new Vector2(700, 70));

        var play = LUUI.Btn(safe, "Oyna", "", LUUI.Green, LUUI.GreenDark, Color.white, 80, () => LUApp.I.OpenStart(), 60f, 16f);
        LUUI.Place(play.root, new Vector2(0.5f, 0.27f), Vector2.zero, new Vector2(680, 240));
        levelText = play.label;
        LUUI.DropShadow(levelText, LUUI.A(Color.black, 0.35f), 6f);

        streakText = LUUI.Txt(safe, "Seri", "", 40, LUUI.Muted, true);
        LUUI.Place(streakText.rectTransform, new Vector2(0.5f, 0.27f), new Vector2(0, -170), new Vector2(700, 60));

        // alt sira: carsi ve ayarlar
        var shop = LUUI.Btn(safe, "Carsi", LULoc.T("menu.shop"), LUUI.Copper, LUUI.CopperDark, Color.white, 46, () => LUApp.I.Carsi.Show(0.2f), 40f, 10f);
        LUUI.Place(shop.root, new Vector2(0, 0), new Vector2(40, 50), new Vector2(340, 150), new Vector2(0, 0));
        var shopIcon = LUUI.AddIcon(shop, LUSkin.Icon("ikon_carsi"), 96, 0.55f);
        if (shopIcon != null)
        {
            LUUI.Place(shopIcon.rectTransform, new Vector2(0, 0.55f), new Vector2(26, 0), new Vector2(96, 96), new Vector2(0, 0.5f));
            shop.label.rectTransform.offsetMin = new Vector2(110, shop.label.rectTransform.offsetMin.y);
        }
        var gear = LUUI.IconBtn(safe, "Ayarlar", LUSkin.Icon("ikon_disli", LUUI.Gear), LUUI.WalnutPanel, LUUI.DarkPill, () => LUApp.I.Settings.Open(false), 0.7f);
        LUUI.Place(gear.root, new Vector2(1, 0), new Vector2(-40, 50), new Vector2(140, 140), new Vector2(1, 0));
        if (gear.icon.sprite == LUUI.Gear) gear.icon.color = LUUI.Cream;
    }

    void OpenDukkan() => LUApp.I.Dukkan.Show(0.2f);

    // yildiz kapsulune ikon
    public static void StarIcon(RectTransform pill, Text t)
    {
        var s = LUSkin.Icon("ikon_yildiz");
        if (s == null) return;
        var i = LUUI.Img(pill, "Yildiz", s, Color.white);
        LUUI.Place(i.rectTransform, new Vector2(0, 0.5f), new Vector2(10, 0), new Vector2(80, 80), new Vector2(0, 0.5f));
        t.rectTransform.offsetMin = new Vector2(96, t.rectTransform.offsetMin.y);
    }

    protected override void OnShow() => Refresh();

    public void Refresh()
    {
        EnsureBuilt();
        int next = LUSave.level + 1;
        levelText.text = LULoc.F("menu.level", next);
        coinText.text = LUSave.coins.ToString("N0");
        starsText.text = LULoc.F(LUSave.stars == 1 ? "menu.star1" : "menu.stars", LUSave.stars);
        var def = LULevels.Get(next);
        hardText.text = def.tier >= 2 ? LULoc.T("menu.veryHard") : def.tier == 1 ? LULoc.T("menu.hard") : "";
        streakText.text = LUSave.winStreak > 0 ? LULoc.F("menu.streak", LUSave.winStreak) : "";
        areaText.text = LUDukkanData.AreaName(LUDukkanData.Area);
        int done = LUDukkanData.TaskInArea;
        areaFill.anchorMax = new Vector2(done / (float)LUDukkanData.TasksPerArea, 1);
        areaProgText.text = done + "/" + LUDukkanData.TasksPerArea;
        dukkanBadge.gameObject.SetActive(LUDukkanData.CanDoNext);
    }

    void Update()
    {
        if (sweets == null) return;
        for (int i = 0; i < sweets.childCount; i++)
        {
            var t = (RectTransform)sweets.GetChild(i);
            float y = Mathf.Sin(Time.unscaledTime * 2.2f + i * 0.9f) * 18f;
            t.anchoredPosition = new Vector2(0, y);
            t.localRotation = Quaternion.Euler(0, 0, Mathf.Sin(Time.unscaledTime * 1.6f + i) * 8f);
        }
        if (dukkanBadge != null && dukkanBadge.gameObject.activeSelf)
        {
            float s = 1f + Mathf.Sin(Time.unscaledTime * 5f) * 0.08f;
            dukkanBadge.localScale = new Vector3(s, s, 1);
        }
    }
}
