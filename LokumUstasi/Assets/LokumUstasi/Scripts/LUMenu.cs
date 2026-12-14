using UnityEngine;
using UnityEngine.UI;

// Ana sayfa: oyun adi, siradaki bolum, altin ve yildiz.
public class LUMenu : LUScreen
{
    Text levelText, coinText, starsText, hardText, streakText;
    RectTransform sweets;

    protected override void Build()
    {
        var bg = LUUI.Img(transform, "Zemin", LUUI.Gradient, LUUI.Hex("5A2342"));
        LUUI.Stretch(bg.rectTransform);
        bg.preserveAspect = false;
        bg.transform.localScale = new Vector3(1, -1, 1);   // asagisi koyu
        var safe = SafeArea();

        var title = LUUI.Txt(safe, "Baslik", LULoc.T("game.title"), 140, LUUI.Gold, true);
        LUUI.Place(title.rectTransform, new Vector2(0.5f, 0.8f), Vector2.zero, new Vector2(1000, 220));
        LUUI.Outline(title, LUUI.CopperDark, 6f);
        LUUI.DropShadow(title, LUUI.A(Color.black, 0.5f), 10f);
        var sub = LUUI.Txt(safe, "AltBaslik", LULoc.T("game.subtitle"), 60, LUUI.Cream, true);
        LUUI.Place(sub.rectTransform, new Vector2(0.5f, 0.8f), new Vector2(0, -150), new Vector2(900, 90));

        // dans eden tatlilar
        sweets = LUUI.Node(safe, "Tatlilar");
        LUUI.Place(sweets, new Vector2(0.5f, 0.55f), Vector2.zero, new Vector2(960, 200));
        for (int i = 0; i < 6; i++)
        {
            var img = LUUI.Img(sweets, "Tatli" + i, LUSprites.Piece(i), Color.white);
            LUUI.Place(img.rectTransform, new Vector2(i / 5f, 0.5f), Vector2.zero, new Vector2(140, 140));
        }

        coinText = LUUI.CoinPill(safe, new Vector2(0, 1), new Vector2(30, -30), out var coinRoot);
        coinRoot.pivot = new Vector2(0, 1);
        var star = LUUI.Panel(safe, "Yildiz", LUUI.DarkPill, 60f).rectTransform;
        LUUI.Place(star, new Vector2(1, 1), new Vector2(-30, -30), new Vector2(300, 96), new Vector2(1, 1));
        starsText = LUUI.Txt(star, "Sayi", "", 44, LUUI.Gold, true);
        LUUI.Stretch(starsText.rectTransform, 12, 0, 12, 0);

        hardText = LUUI.Txt(safe, "Zor", LULoc.T("menu.hard"), 46, LUUI.Rose, true);
        LUUI.Place(hardText.rectTransform, new Vector2(0.5f, 0.3f), new Vector2(0, 200), new Vector2(700, 70));

        var play = LUUI.Btn(safe, "Oyna", "", LUUI.Green, LUUI.GreenDark, Color.white, 80, () => LUApp.I.StartLevel(), 60f, 16f);
        LUUI.Place(play.root, new Vector2(0.5f, 0.3f), Vector2.zero, new Vector2(680, 260));
        levelText = play.label;
        LUUI.DropShadow(levelText, LUUI.A(Color.black, 0.35f), 6f);

        streakText = LUUI.Txt(safe, "Seri", "", 40, LUUI.Muted, true);
        LUUI.Place(streakText.rectTransform, new Vector2(0.5f, 0.3f), new Vector2(0, -190), new Vector2(700, 60));

        var lang = LUUI.Btn(safe, "Dil", "", LUUI.WalnutPanel, LUUI.DarkPill, LUUI.Cream, 40, ToggleLang, 30f, 8f);
        LUUI.Place(lang.root, new Vector2(0.5f, 0f), new Vector2(0, 60), new Vector2(260, 100), new Vector2(0.5f, 0f));
        lang.label.text = LUSave.lang == "en" ? "Türkçe" : "English";
    }

    void ToggleLang()
    {
        LUSave.lang = LUSave.lang == "en" ? "tr" : "en";
        LUSave.Save();
        LUApp.I.RebuildScreens();
    }

    protected override void OnShow() => Refresh();

    public void Refresh()
    {
        EnsureBuilt();
        int next = LUSave.level + 1;
        levelText.text = LULoc.F("menu.level", next);
        coinText.text = LUSave.coins.ToString("N0");
        starsText.text = LULoc.F("menu.stars", LUSave.stars);
        hardText.gameObject.SetActive(LULevels.Get(next).hard);
        streakText.text = LUSave.winStreak > 0 ? LULoc.F("menu.streak", LUSave.winStreak) : "";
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
    }
}
