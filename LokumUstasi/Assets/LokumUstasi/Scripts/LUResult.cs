using UnityEngine;
using UnityEngine.UI;

// Bolum sonu penceresi: kazandin (odul) ya da hamlen bitti (+5 hamle / tekrar dene).
public class LUResult : LUScreen
{
    public const int MoreMovesCost = 900;

    RectTransform panel, winBox, loseBox, goalsRow;
    Text title, rewardText, bonusText, coinBtnText;
    LUUI.ButtonParts adBtn, coinBtn;


    protected override void Build()
    {
        var dim = LUUI.Img(transform, "Karartma", null, LUUI.A(Color.black, 0.62f), true);
        LUUI.Stretch(dim.rectTransform);

        panel = LUUI.Panel(transform, "Pencere", LUUI.Cream, 56f, true).rectTransform;
        LUUI.Place(panel, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(920, 1080));
        LUUI.Outline(panel.GetComponent<Image>(), LUUI.Copper, 6f);

        var ribbon = LUUI.Panel(panel, "Serit", LUUI.Rose, 40f).rectTransform;
        LUUI.Place(ribbon, new Vector2(0.5f, 1f), new Vector2(0, 50), new Vector2(760, 150), new Vector2(0.5f, 1f));
        LUUI.Ribbon(ribbon.GetComponent<Image>());
        LUUI.Place(ribbon, new Vector2(0.5f, 1f), new Vector2(0, 70), new Vector2(860, 190), new Vector2(0.5f, 1f));
        title = LUUI.Txt(ribbon, "Baslik", "", 68, Color.white, true);
        LUUI.Stretch(title.rectTransform, 150, 30, 150, 14);
        LUUI.DropShadow(title, LUUI.A(Color.black, 0.35f), 5f);

        // ---- kazandi ----
        winBox = LUUI.Stretch(LUUI.Node(panel, "Kazandi"), 40, 40, 40, 160);
        var bak = LUUI.Img(winBox, "Yildiz", LUSprites.WinEmblem, Color.white);
        LUUI.Place(bak.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, 0), new Vector2(400, 400), new Vector2(0.5f, 1f));
        emblem = bak.rectTransform;
        rewardText = LUUI.Txt(winBox, "Odul", "", 56, LUUI.Ink, true);
        LUUI.Place(rewardText.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, -40), new Vector2(820, 90));
        bonusText = LUUI.Txt(winBox, "Bonus", "", 40, LUUI.InkSoft, false);
        LUUI.Place(bonusText.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, -120), new Vector2(820, 70));
        var next = LUUI.Btn(winBox, "Devam", LULoc.T("win.next"), LUUI.Green, LUUI.GreenDark, Color.white, 64, () => LUApp.I.NextLevel(), 50f, 14f);
        LUUI.Place(next.root, new Vector2(0.5f, 0f), new Vector2(0, 0), new Vector2(560, 170), new Vector2(0.5f, 0f));

        // ---- kaybetti ----
        loseBox = LUUI.Stretch(LUUI.Node(panel, "Kaybetti"), 40, 40, 40, 160);
        var almost = LUUI.Txt(loseBox, "AzKaldi", LULoc.T("lose.almost"), 50, LUUI.InkSoft, true);
        LUUI.Place(almost.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, -10), new Vector2(800, 70), new Vector2(0.5f, 1f));
        goalsRow = LUUI.Node(loseBox, "Kalanlar");
        LUUI.Place(goalsRow, new Vector2(0.5f, 1f), new Vector2(0, -100), new Vector2(760, 180), new Vector2(0.5f, 1f));

        adBtn = LUUI.Btn(loseBox, "Reklam", LULoc.T("lose.moreAd"), LUUI.Gold, LUUI.GoldDark, LUUI.Ink, 46, OnAdMoves, 44f, 12f);
        LUUI.Place(adBtn.root, new Vector2(0.5f, 0f), new Vector2(0, 420), new Vector2(700, 140), new Vector2(0.5f, 0f));
        coinBtn = LUUI.Btn(loseBox, "Altin", "", LUUI.Copper, LUUI.CopperDark, Color.white, 46, OnCoinMoves, 44f, 12f);
        LUUI.Place(coinBtn.root, new Vector2(0.5f, 0f), new Vector2(0, 260), new Vector2(700, 140), new Vector2(0.5f, 0f));
        coinBtnText = coinBtn.label;
        var retry = LUUI.Btn(loseBox, "Tekrar", LULoc.T("lose.retry"), LUUI.Green, LUUI.GreenDark, Color.white, 46, () => LUApp.I.RetryLevel(), 44f, 12f);
        LUUI.Place(retry.root, new Vector2(0.5f, 0f), new Vector2(0, 100), new Vector2(700, 140), new Vector2(0.5f, 0f));
        var menu = LUUI.Btn(loseBox, "Menu", LULoc.T("lose.menu"), LUUI.WalnutPanel, LUUI.DarkPill, LUUI.Cream, 40, () => LUApp.I.QuitLevel(), 40f, 10f);
        LUUI.Place(menu.root, new Vector2(0.5f, 0f), new Vector2(0, -20), new Vector2(420, 110), new Vector2(0.5f, 0f));
    }

    public void OpenWin(int coins, int movesLeft)
    {
        EnsureBuilt();

        title.text = LULoc.T("win.title");
        rewardText.text = LULoc.F("win.reward", coins);
        bonusText.text = movesLeft > 0 ? LULoc.F("win.bonus", movesLeft) : "";
        winBox.gameObject.SetActive(true);
        loseBox.gameObject.SetActive(false);
        Show(0.3f);
        StartCoroutine(LUUI.Pop(panel, 0.5f, 0.5f));
        StartCoroutine(EmblemSpin());
    }

    RectTransform emblem;
    System.Collections.IEnumerator EmblemSpin()
    {
        float t = 0f;
        while (winBox.gameObject.activeInHierarchy && t < 60f)
        {
            t += Time.unscaledDeltaTime;
            float pop = t < 0.6f ? Mathf.Sin(Mathf.Clamp01(t / 0.6f) * Mathf.PI) * 0.18f : 0f;
            emblem.localScale = Vector3.one * (Mathf.Min(1f, t / 0.35f) + pop + Mathf.Sin(t * 2.4f) * 0.025f);
            emblem.localRotation = Quaternion.Euler(0, 0, Mathf.Sin(t * 1.3f) * 4f);
            yield return null;
        }
    }

    public void OpenLose()
    {
        EnsureBuilt();

        title.text = LULoc.T("lose.title");
        winBox.gameObject.SetActive(false);
        loseBox.gameObject.SetActive(true);
        foreach (Transform t in goalsRow) Destroy(t.gameObject);
        var goals = LUApp.I.Board.B.goals;
        int shown = 0, total = 0;
        foreach (var g in goals) if (!g.Met) total++;
        foreach (var g in goals)
        {
            if (g.Met) continue;
            var slot = LUUI.Node(goalsRow, "Kalan");
            LUUI.Place(slot, new Vector2(0.5f, 0.5f), new Vector2((shown - (total - 1) * 0.5f) * 230, 0), new Vector2(200, 180));
            var ic = LUUI.Img(slot, "Ikon", LUHud.GoalSprite(g), Color.white);
            ic.preserveAspect = true;
            LUUI.Place(ic.rectTransform, new Vector2(0.5f, 1f), Vector2.zero, new Vector2(120, 120), new Vector2(0.5f, 1f));
            var tx = LUUI.Txt(slot, "Sayi", g.Left.ToString(), 50, LUUI.Rose, true);
            LUUI.Place(tx.rectTransform, new Vector2(0.5f, 0f), Vector2.zero, new Vector2(200, 60), new Vector2(0.5f, 0f));
            shown++;
        }
        coinBtnText.text = LULoc.F("lose.moreCoins", MoreMovesCost.ToString("N0"));
        Show(0.3f);
        StartCoroutine(LUUI.Pop(panel, 0.5f, 0.5f));
    }

    void OnAdMoves()
    {
        LUAds.ShowRewarded("more_moves", ok => { if (ok) Continue(); });
    }

    void OnCoinMoves()
    {
        if (LUSave.coins < MoreMovesCost) { LUApp.I.Toast(LULoc.T("lose.noCoins")); return; }
        LUSave.coins -= MoreMovesCost;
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
