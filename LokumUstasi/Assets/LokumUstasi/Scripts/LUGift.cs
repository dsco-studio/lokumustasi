using System;
using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

// Gunluk hediye: 30 gunluk takvim. Her yerel gunde bir hediye alinir; gun kaciran basa donmez, kaldigi yerden surer.
// 7, 14 ve 21. gun sandik, 30. gun buyuk hazine. 30 bitince takvim bastan baslar.
public static class LUGiftData
{
    public const int Days = 30;
    public struct Gift { public int coins; public int[] boosters; }   // boosters: LUSave.boosters sirasi (Tokmak, Kepce, Karistir, Oklava, Bomba, Surahi)

    static Gift C(int coins) => new Gift { coins = coins, boosters = new int[0] };
    static Gift B(params int[] b) => new Gift { boosters = b };
    static Gift Big(int coins, params int[] b) => new Gift { coins = coins, boosters = b };

    public static readonly Gift[] Table =
    {
        C(100), B(2), C(120), B(3), C(150), B(4), Big(500, 5),
        C(150), B(0), C(180), B(2), C(200), B(3), Big(750, 0, 1),
        C(200), B(4), C(220), B(1), C(250), B(5), Big(1000, 3, 4, 5),
        C(250), B(2), C(280), B(0), C(300), B(3), B(4), C(350), Big(2000, 0, 1, 2, 3, 4, 5),
    };
    public static bool IsBig(int day) => Table[day].coins > 0 && Table[day].boosters.Length > 0;

    static int Today => (int)(DateTime.Now.Date - new DateTime(2020, 1, 1)).TotalDays;
    // saat geri alindiysa beklenir; cok ileri alinip duzeltilmisse (2 gunden fazla) kilitli kalmasin
    public static bool Available => LUSave.giftDay < Today || LUSave.giftDay > Today + 2;
    // siradaki (ya da bugun alinmis) gun: 0..29
    public static int Index => Available ? LUSave.giftCount % Days : (LUSave.giftCount + Days - 1) % Days;
    public static TimeSpan ToNext => DateTime.Now.Date.AddDays(1) - DateTime.Now;

    static void Give(Gift g)
    {
        LUSave.coins += g.coins;
        foreach (int b in g.boosters) LUSave.boosters[b]++;
    }

    public static int Claim()
    {
        if (!Available) return -1;
        int d = LUSave.giftCount % Days;
        Give(Table[d]);
        LUSave.giftCount++; LUSave.giftDay = Today;
        LUSave.Save(); LUCloud.SaveSoon();
        LUAnalytics.Event("gift_claim", "day", d + 1);
        return d;
    }

    public static void Double(int d) { Give(Table[d]); LUSave.Save(); LUCloud.SaveSoon(); }

    // "500 altin, 1 Surahi"
    public static string Text(int d)
    {
        var g = Table[d]; var sb = new StringBuilder();
        if (g.coins > 0) sb.Append(LULoc.N(g.coins)).Append(' ').Append(LULoc.T("win.coins"));
        if (g.boosters.Length == LUSave.boosters.Length) return sb + ", " + LULoc.T("gift.all");
        foreach (int b in g.boosters) { if (sb.Length > 0) sb.Append(", "); sb.Append("1 ").Append(LUInfo.Boosters[b].Name); }
        return sb.ToString();
    }
}

public class LUGift : LUScreen
{
    class Cell { public RectTransform root, glow; public Image plate, icon, icon2, check; public Text day, amount; }
    readonly Cell[] cells = new Cell[LUGiftData.Days];
    RectTransform panel, guyShadow;
    Image guy;
    Text say, timer;
    LUUI.ButtonParts claim, twice;
    int claimed = -1;      // bu acilista alinan gun (2 kati icin)
    float nextTick;
    LUStat stat;

    protected override void Build()
    {
        var dim = LUUI.Img(transform, "Karartma", null, LUUI.A(Color.black, 0.62f), true);
        LUUI.Stretch(dim.rectTransform);
        panel = LUUI.Panel(transform, "Pencere", LUUI.Cream, 56f, true).rectTransform;
        LUUI.Place(panel, new Vector2(0.5f, 0.5f), new Vector2(0, -20), new Vector2(1040, 1690));

        var ribbon = LUUI.Img(panel, "Serit", null, Color.white);
        LUUI.Ribbon(ribbon);
        LUUI.Place(ribbon.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, 74), new Vector2(820, 190), new Vector2(0.5f, 1f));
        var title = LUUI.OneLine(LUUI.Fancy(LUUI.Txt(ribbon.rectTransform, "Baslik", LULoc.T("gift.title"), 68, Color.white, true)), 36);
        LUUI.Stretch(title.rectTransform, 140, 60, 140, 12);
        LUUI.DropShadow(title, LUUI.A(Color.black, 0.35f), 5f);
        var close = LUUI.IconBtn(panel, "Kapat", LUSkin.Icon("ikon_kapat", LUUI.Circle), LUUI.Rose, LUUI.RoseDark, Close, 0.55f);
        LUUI.Place(close.root, new Vector2(1, 1), new Vector2(14, 34), new Vector2(104, 104), new Vector2(1, 1));

        // cirak ve konusma levhasi
        var sh = LUUI.Img(panel, "Golge", LUSkin.Art("Harita/cirak_golge"), new Color(0.35f, 0.18f, 0.08f, 0.45f));
        sh.preserveAspect = false;
        guyShadow = LUUI.Place(sh.rectTransform, new Vector2(0, 1), new Vector2(214, -346), new Vector2(220, 52), new Vector2(0.5f, 0.5f));
        guy = LUUI.Img(panel, "Cirak", null, Color.white);
        LUUI.Place(guy.rectTransform, new Vector2(0, 1), new Vector2(216, -350), new Vector2(10, 10), new Vector2(0.5f, 0f));
        var plaque = LUUI.Panel(panel, "Levha", LUUI.WalnutPanel, 36f).rectTransform;
        LUUI.Place(plaque, new Vector2(0, 1), new Vector2(346, -140), new Vector2(586, 126), new Vector2(0, 1));
        // toplam altin: alinan hediye buraya ucar
        LUUI.StatPill(panel, "ikon_coin", new Vector2(0, 1), new Vector2(490, -274), 300, out var pill);
        pill.pivot = new Vector2(0, 1);
        stat = pill.GetComponent<LUStat>();
        say = LUUI.Txt(plaque, "Yazi", "", 36, LUUI.Cream, true);
        LUUI.Stretch(say.rectTransform, 48, 16, 48, 16);
        say.resizeTextForBestFit = true; say.resizeTextMinSize = 20; say.resizeTextMaxSize = 36; say.verticalOverflow = VerticalWrapMode.Truncate;

        // 5 x 6 takvim
        const float cw = 168f, ch = 162f;
        for (int i = 0; i < cells.Length; i++)
        {
            int d = i;
            var c = cells[i] = new Cell();
            c.root = LUUI.Node(panel, "Gun" + (i + 1));
            LUUI.Place(c.root, new Vector2(0.5f, 1), new Vector2((i % 5 - 2) * cw, -374 - ch * 0.5f - i / 5 * ch), new Vector2(160, 154), new Vector2(0.5f, 0.5f));
            var gl = LUUI.Img(c.root, "Isik", LUSkin.Art("Board/secim"), new Color(1f, 0.86f, 0.35f));
            gl.preserveAspect = false; LUUI.Stretch(gl.rectTransform, -15, -15, -15, -15); c.glow = gl.rectTransform;
            c.plate = LUUI.Img(c.root, "Plaka", LUSkin.Art(LUGiftData.IsBig(i) ? "UI/plaka_altin" : "UI/tepsi_mavi"), Color.white, true);
            c.plate.preserveAspect = false; LUUI.Stretch(c.plate.rectTransform);
            var btn = c.plate.gameObject.AddComponent<Button>();
            btn.transition = Selectable.Transition.None;
            btn.onClick.AddListener(() => OnCell(d));
            var g = LUGiftData.Table[i]; bool big = LUGiftData.IsBig(i);
            c.day = LUUI.Txt(c.root, "Gun", (i + 1).ToString(), 30, LUUI.Cream, true);
            LUUI.Place(c.day.rectTransform, new Vector2(0, 1), new Vector2(big ? 24 : 19, big ? -17 : -13), new Vector2(50, 40), new Vector2(0, 1));
            c.day.alignment = TextAnchor.MiddleLeft;
            var pic = big ? LUSkin.Icon(i == cells.Length - 1 ? "magaza_hazine" : "magaza_sandik") : g.coins > 0 ? LUSkin.Icon(g.coins >= 200 ? "ikon_altinlar" : "ikon_coin") : LUInfo.Boosters[g.boosters[0]].pic();
            c.icon = LUUI.Img(c.root, "Ikon", pic, Color.white);
            float s = big ? 96 : g.coins > 0 ? 78 : 94;
            LUUI.Place(c.icon.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(big ? 6 : 0, big ? 8 : g.coins > 0 ? 8 : -2), new Vector2(s, s), new Vector2(0.5f, 0.5f));
            c.amount = LUUI.OneLine(LUUI.Txt(c.root, "Miktar", g.coins > 0 ? LULoc.N(g.coins) : "", 32, Color.white, true), 20);
            LUUI.Place(c.amount.rectTransform, new Vector2(0.5f, 0), new Vector2(0, 8), new Vector2(130, 40), new Vector2(0.5f, 0));
            LUUI.DropShadow(c.day, LUUI.A(Color.black, 0.75f), 3f); LUUI.DropShadow(c.amount, LUUI.A(Color.black, 0.75f), 3f);
            if (big) { LUUI.Outline(c.day, LUUI.Hex("5A2E12"), 3f); LUUI.Outline(c.amount, LUUI.Hex("5A2E12"), 3f); }
            c.day.transform.SetAsLastSibling();
            c.check = LUUI.CheckMark(c.root, "Alindi");
            LUUI.Place(c.check.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(82, 82), new Vector2(0.5f, 0.5f));
        }

        claim = LUUI.Btn(panel, "Al", LULoc.T("gift.claim"), LUUI.Green, LUUI.GreenDark, Color.white, 60, OnClaim, 50f, 14f);
        LUUI.Place(claim.root, new Vector2(0.5f, 0), new Vector2(0, 134), new Vector2(640, 158), new Vector2(0.5f, 0));
        LUUI.OneLine(claim.label, 34);
        twice = LUUI.Btn(panel, "IkiKat", LULoc.T("gift.twice"), LUUI.Gold, LUUI.GoldDark, LUUI.Ink, 46, OnTwice, 50f, 14f);
        LUUI.Place(twice.root, new Vector2(0.5f, 0), new Vector2(0, 134), new Vector2(720, 150), new Vector2(0.5f, 0));
        LUUI.OneLine(twice.label, 28);
        timer = LUUI.OneLine(LUUI.Txt(panel, "Sayac", "", 36, LUUI.Ink, true), 24);
        LUUI.Place(timer.rectTransform, new Vector2(0.5f, 0), new Vector2(0, 84), new Vector2(820, 50), new Vector2(0.5f, 0));
    }

    protected override void OnShow()
    {
        claimed = -1;
        Refresh();
        StartCoroutine(LUUI.Pop(panel, 0.35f, 0.75f));
    }

    void Refresh()
    {
        bool can = LUGiftData.Available;
        int at = LUGiftData.Index;
        for (int i = 0; i < cells.Length; i++)
        {
            var c = cells[i];
            bool got = i < at || i == at && !can, now = i == at && can;
            c.check.gameObject.SetActive(got);
            c.glow.gameObject.SetActive(now);
            c.root.localScale = Vector3.one;
            float a = got ? 0.45f : 1f;
            c.icon.color = new Color(1, 1, 1, a); c.plate.color = new Color(1, 1, 1, got ? 0.7f : 1f);
            c.day.color = LUUI.A(c.day.color, got ? 0.7f : 1f); c.amount.color = LUUI.A(c.amount.color, a);
        }
        claim.root.gameObject.SetActive(can);
        twice.root.gameObject.SetActive(!can && claimed >= 0 && LUAds.RewardedReady);
        LUResult.SetGuy(guy, can ? "sunum" : "yildiz", can ? 222f : 244f);
        say.text = can ? LULoc.T(LUGiftData.IsBig(at) ? "gift.sayBig" : "gift.say") : claimed >= 0 ? LULoc.F("gift.got", LUGiftData.Text(claimed)) : LULoc.T("gift.tomorrow");
        Tick();
    }

    void Tick()
    {
        var t = LUGiftData.ToNext;
        bool can = LUGiftData.Available;
        int big = LUGiftData.Index;
        if (!can) big++;
        int left = 0;
        while (big + left < LUGiftData.Days && !LUGiftData.IsBig(big + left)) left++;
        timer.text = !can ? LULoc.F("gift.next", (int)t.TotalHours, t.Minutes) : left == 0 ? LULoc.T("gift.bigToday") : LULoc.F("gift.bigIn", left);
    }

    void Update()
    {
        float t = Time.unscaledTime;
        if (guy != null && !LUSave.calm)
        {
            float s = 1f + 0.018f * Mathf.Sin(t * 3f);
            guy.rectTransform.localScale = new Vector3(2f - s, s, 1f);
            guy.rectTransform.localRotation = Quaternion.Euler(0, 0, Mathf.Sin(t * 1.7f) * 2f);
        }
        if (LUGiftData.Available)
            cells[LUGiftData.Index].root.localScale = Vector3.one * (1.03f + 0.035f * Mathf.Sin(t * 4f));
        if (t < nextTick) return;
        nextTick = t + 1f;
        // gece yarisi ekran acikken gecti: yeni hediye acilir
        if (Visible && claim != null && LUGiftData.Available != claim.root.gameObject.activeSelf) { claimed = -1; Refresh(); }
        else Tick();
    }

    void OnCell(int d)
    {
        if (LUGiftData.Available && d == LUGiftData.Index) { OnClaim(); return; }
        LUApp.I.Toast(LULoc.F("gift.day", d + 1, LUGiftData.Text(d)));
    }

    void OnClaim()
    {
        int before = LUSave.coins;
        int d = LUGiftData.Claim();
        if (d < 0) return;
        claimed = d;
        LUAudio.Gift(); LUAudio.Vibe();
        if (LUGiftData.IsBig(d)) LUAudio.Win();
        Refresh();
        Celebrate(d, before);
        LUApp.I.Menu.Refresh();
    }

    void OnTwice()
    {
        int d = claimed;
        if (d < 0) return;
        LUAds.ShowRewarded("gift_double", ok =>
        {
            if (!ok || claimed != d) return;
            int before = LUSave.coins;
            LUGiftData.Double(d);
            claimed = -1;
            LUAudio.Coin();
            Refresh();
            say.text = LULoc.T("gift.doubled");
            Celebrate(d, before);
            LUApp.I.Menu.Refresh();
        });
    }

    void Celebrate(int d, int before)
    {
        if (LUSave.coins > before) stat.FlyFrom(panel, cells[d].root.position, before, LUGiftData.IsBig(d) ? 14 : 8);
        StartCoroutine(LUUI.Pop(cells[d].check.transform, 0.45f, 2.2f));
        StartCoroutine(LUUI.Pop(guy.transform.parent.Find("Levha"), 0.35f, 0.85f));
        bool big = LUGiftData.IsBig(d);
        for (int i = 0; i < (LUSave.calm ? 0 : big ? 22 : 10); i++) StartCoroutine(Spark(cells[d].root, i));
    }

    // hediyeden sacilan altin ve yildizlar
    IEnumerator Spark(RectTransform from, int i)
    {
        var im = LUUI.Img(panel, "Parilti", LUSkin.Icon(i % 3 == 0 ? "ikon_yildiz" : "ikon_coin"), Color.white);
        var rt = im.rectTransform;
        LUUI.Place(rt, new Vector2(0.5f, 1), from.anchoredPosition, Vector2.one * UnityEngine.Random.Range(40f, 66f), new Vector2(0.5f, 0.5f));
        float a = UnityEngine.Random.Range(0f, Mathf.PI * 2f), v = UnityEngine.Random.Range(260f, 760f), life = UnityEngine.Random.Range(0.6f, 1f);
        var vel = new Vector2(Mathf.Cos(a) * v, Mathf.Sin(a) * v + 380f);
        for (float t = 0; t < life; t += Time.unscaledDeltaTime)
        {
            vel += new Vector2(0, -1600f) * Time.unscaledDeltaTime;
            rt.anchoredPosition += vel * Time.unscaledDeltaTime;
            im.color = new Color(1, 1, 1, Mathf.Clamp01((life - t) / 0.25f));
            yield return null;
        }
        Destroy(im.gameObject);
    }

    protected override void OnHide()
    {
        // yarida kalan pariltilar
        if (panel != null) foreach (Transform t in panel) if (t.name == "Parilti") Destroy(t.gameObject);
    }

    public override bool Back() { Close(); return true; }
    void Close() { Hide(0.2f); LUApp.I.Menu.Refresh(); if (!LUGiftData.Available) LUNotify.Offer(); }

#if UNITY_EDITOR
    public void ClaimDebug() => OnClaim();
#endif
}
