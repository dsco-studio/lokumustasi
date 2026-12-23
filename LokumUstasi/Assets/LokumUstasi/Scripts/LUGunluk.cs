using System;
using UnityEngine;
using UnityEngine.UI;

// Gunun Tepsisi: 10. bolumden sonra her gun tek ozel tepsi. Kazaninca altin verir ve gunluk seriyi uzatir; 7. gunde Surahi.
// Bolum sayisini, yildizi, galibiyet serisini ve lokum sandigini etkilemez.
public static class LUGunData
{
    public const int From = 10, Hafta = 7, Surahi = 5;   // Surahi: LUSave.boosters sirasi
    public static bool Playing;                          // tahtada su an gunun tepsisi mi var
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetStatics() { Playing = false; }

    public static int Today => (int)(DateTime.Now.Date - new DateTime(2020, 1, 1)).TotalDays;
    public static bool Open => LUSave.level >= From;
    // saat geri alindiysa beklenir (2 gune kadar), yoksa ayni gun iki kez oynanirdi
    public static bool Won => LUSave.dayWon >= Today && LUSave.dayWon <= Today + 2;
    public static bool Available => Open && !Won;
    public static int Streak => LUSave.dayWon >= Today - 1 ? LUSave.dayStreak : 0;   // dun bos gectiyse seri sifirdan
    public static TimeSpan ToNext => DateTime.Now.Date.AddDays(1) - DateTime.Now;

    // Gunun tepsisi oyuncunun tanidigi engellerden secilir ve gun boyunca degismez
    public static int Map
    {
        get
        {
            if (LUSave.dayMapDay == Today && LUSave.dayMap >= LULevelMaps.First) return LUSave.dayMap;
            int top = Mathf.Clamp(LUSave.level, 36, LULevels.Total), n = top - LULevelMaps.First + 1;
            uint h = (uint)Today * 2654435761u; h ^= h >> 15; h *= 2246822519u; h ^= h >> 13;
            LUSave.dayMap = LULevelMaps.First + (int)(h % (uint)n); LUSave.dayMapDay = Today; LUSave.Save();
            return LUSave.dayMap;
        }
    }
    public static LULevelDef Def() => LULevels.Get(Map);
    public static uint Seed => (uint)Today * 2246822519u + 77u;       // tekrar denenince ayni tepsi gelir

    public static int RewardFor(int streak) => 60 + 20 * (Mathf.Clamp(streak, 1, Hafta) - 1);   // 60, 80 ... 180
    public static bool BigDay(int streak) => streak > 0 && streak % Hafta == 0;

    // odulu kayda isler; verilen altini doner
    public static int Win()
    {
        int s = Streak + 1, c = RewardFor(s);
        LUSave.dayStreak = s; LUSave.dayWon = Today; LUSave.dayBest = Mathf.Max(LUSave.dayBest, s);
        LUSave.coins += c;
        if (BigDay(s)) LUSave.boosters[Surahi]++;
        LUSave.Save(); LUCloud.SaveSoon();
        LUAnalytics.Event("daily_win", "streak", s);
        return c;
    }
}

public class LUGunluk : LUPencere
{
    readonly RectTransform[] gun = new RectTransform[LUGunData.Hafta];
    readonly Image[] tik = new Image[LUGunData.Hafta], isik = new Image[LUGunData.Hafta];
    RectTransform hedefler, odulSatir;
    Text alt, soz, seri, odul, sayac;
    Image surahi;
    LUUI.ButtonParts oyna, ikiKat, devam;
    LUStat stat;
    bool kazandi; int kazanc; float tik1;

    protected override void Build()
    {
        Cerceve(1230, LULoc.T("day.title"));
        alt = Yazi(card, "Alt", 38, LUUI.InkSoft, -128, 800, 54);

        // bugunku hedefler: ceviz levha
        var band = LUUI.Panel(card, "Hedefler", LUUI.WalnutPanel, 40f).rectTransform;
        LUUI.Place(band, new Vector2(0.5f, 1f), new Vector2(0, -196), new Vector2(820, 220), new Vector2(0.5f, 1f));
        hedefler = LUUI.Stretch(LUUI.Node(band, "Sira"), 30, 20, 30, 20);
        soz = Yazi(card, "Soz", 42, LUUI.Ink, -440, 820, 106, 26);

        // yedi gunluk seri
        for (int i = 0; i < gun.Length; i++)
        {
            bool son = i == gun.Length - 1;
            var g = gun[i] = LUUI.Node(card, "Gun" + (i + 1));
            LUUI.Place(g, new Vector2(0.5f, 1f), new Vector2((i - 3) * 113, -622), new Vector2(102, 98), new Vector2(0.5f, 0.5f));
            var gl = isik[i] = LUUI.Img(g, "Isik", LUSkin.Art("Board/secim"), new Color(1f, 0.86f, 0.35f)); gl.preserveAspect = false; LUUI.Stretch(gl.rectTransform, -11, -11, -11, -11);
            var pl = LUUI.Img(g, "Plaka", LUSkin.Art(son ? "UI/plaka_altin" : "UI/tepsi_mavi"), Color.white); pl.preserveAspect = false; LUUI.Stretch(pl.rectTransform);
            if (son) { surahi = LUUI.Img(g, "Surahi", LUInfo.Boosters[LUGunData.Surahi].pic(), Color.white); LUUI.Stretch(surahi.rectTransform, 20, 18, 20, 18); }
            else { var no = LUUI.Txt(g, "No", (i + 1).ToString(), 44, LUUI.Cream, true); LUUI.Stretch(no.rectTransform); LUUI.DropShadow(no, LUUI.A(Color.black, 0.6f), 3f); }
            tik[i] = LUUI.CheckMark(g, "Tamam"); LUUI.Place(tik[i].rectTransform, new Vector2(1, 0), new Vector2(-14, 14), new Vector2(54, 54), new Vector2(0.5f, 0.5f));
        }
        seri = Yazi(card, "Seri", 38, LUUI.InkSoft, -692, 820, 50);

        // odul satiri
        odulSatir = LUUI.Panel(card, "Odul", LUUI.WalnutPanel, 40f).rectTransform;
        LUUI.Place(odulSatir, new Vector2(0.5f, 1f), new Vector2(0, -758), new Vector2(430, 108), new Vector2(0.5f, 1f));
        var ic = LUUI.Img(odulSatir, "Ikon", LUSkin.Icon("ikon_altinlar"), Color.white); LUUI.Place(ic.rectTransform, new Vector2(0, 0.5f), new Vector2(76, 0), new Vector2(92, 92), new Vector2(0.5f, 0.5f));
        odul = LUUI.OneLine(LUUI.Txt(odulSatir, "Sayi", "", 56, LUUI.Cream, true), 28); LUUI.Stretch(odul.rectTransform, 136, 14, 30, 14); LUUI.DropShadow(odul, LUUI.A(Color.black, 0.55f), 4f);

        oyna = LUUI.Btn(card, "Oyna", LULoc.T("day.play"), LUUI.Green, LUUI.GreenDark, Color.white, 64, Oyna, 50f, 14f);
        LUUI.Place(oyna.root, new Vector2(0.5f, 0), new Vector2(0, 146), new Vector2(640, 158), new Vector2(0.5f, 0)); LUUI.OneLine(oyna.label, 34);
        ikiKat = LUUI.Btn(card, "IkiKat", LULoc.T("gift.twice"), LUUI.Gold, LUUI.GoldDark, LUUI.Ink, 46, IkiKat, 50f, 14f);
        LUUI.Place(ikiKat.root, new Vector2(0.5f, 0), new Vector2(0, 268), new Vector2(720, 140), new Vector2(0.5f, 0)); LUUI.OneLine(ikiKat.label, 28);
        devam = LUUI.Btn(card, "Devam", LULoc.T("day.done"), LUUI.Green, LUUI.GreenDark, Color.white, 60, Kapat, 50f, 14f);
        LUUI.Place(devam.root, new Vector2(0.5f, 0), new Vector2(0, 96), new Vector2(600, 150), new Vector2(0.5f, 0)); LUUI.OneLine(devam.label, 34);
        sayac = LUUI.OneLine(LUUI.Txt(card, "Sayac", "", 36, LUUI.Ink, true), 22);
        LUUI.Place(sayac.rectTransform, new Vector2(0.5f, 0), new Vector2(0, 92), new Vector2(780, 50), new Vector2(0.5f, 0));
        LUUI.StatPill(card, "ikon_coin", new Vector2(0.5f, 0f), new Vector2(0, -22), 330, out var pill);
        pill.pivot = new Vector2(0.5f, 1f); stat = pill.GetComponent<LUStat>();
    }

    public void Ac() { kazandi = false; Show(0.2f); }
    public void Kazandi(int altin)
    {
        kazandi = true; kazanc = altin; Show(0.3f);
        stat.FlyFrom(card, odulSatir.position, LUSave.coins - altin, 10);
        int son = (LUGunData.Streak - 1) % LUGunData.Hafta; if (son >= 0) StartCoroutine(LUUI.Pop(tik[son].transform, 0.5f, 2.4f));
    }

    protected override void OnShow() { base.OnShow(); Yenile(); }

    void Yenile()
    {
        bool acik = LUGunData.Available; int s = LUGunData.Streak;
        head.text = LULoc.T(kazandi ? "day.won" : "day.title");
        alt.text = LULoc.T(kazandi ? "day.title" : "day.sub");
        soz.text = kazandi ? (s < 2 ? LULoc.T("day.wonSay1") : LULoc.F("day.wonSay", s)) + (LUGunData.BigDay(s) ? "\n+1 " + LUInfo.Boosters[LUGunData.Surahi].Name : "") : LULoc.T(acik ? "day.say" : "day.tomorrow");
        foreach (Transform t in hedefler) Destroy(t.gameObject);
        var g = LUGunData.Def().goals; int n = g.Count;
        for (int i = 0; i < n; i++)
        {
            var y = LUUI.Node(hedefler, "Hedef" + i); y.anchorMin = new Vector2(i / (float)n, 0); y.anchorMax = new Vector2((i + 1) / (float)n, 1); y.offsetMin = y.offsetMax = Vector2.zero;
            var im = LUUI.Img(y, "Ikon", LUHud.GoalSprite(g[i]), Color.white); im.preserveAspect = true; LUUI.Place(im.rectTransform, new Vector2(0.5f, 1f), Vector2.zero, new Vector2(120, 120), new Vector2(0.5f, 1f));
            var c = LUUI.OneLine(LUUI.Txt(y, "Sayi", g[i].need.ToString(), 46, LUUI.Cream, true), 24); LUUI.Place(c.rectTransform, new Vector2(0.5f, 0f), Vector2.zero, new Vector2(150, 56), new Vector2(0.5f, 0f));
        }
        // doluluk: bugun kazanildiysa bugun dahil
        int dolu = s <= 0 ? 0 : (s - 1) % LUGunData.Hafta + 1; if (acik && dolu == LUGunData.Hafta) dolu = 0;
        for (int i = 0; i < gun.Length; i++) { tik[i].gameObject.SetActive(i < dolu); isik[i].gameObject.SetActive(acik && i == dolu); gun[i].localScale = Vector3.one; }
        seri.text = s > 0 ? LULoc.F("day.streak", s) : LULoc.T("day.streak0");
        odul.text = "+" + LULoc.N(kazandi ? kazanc : LUGunData.RewardFor(acik ? s + 1 : Mathf.Max(1, s)));
        odulSatir.gameObject.SetActive(kazandi || acik);
        bool iki = kazandi && kazanc > 0 && LUAds.RewardedReady;
        oyna.root.gameObject.SetActive(!kazandi && acik); ikiKat.root.gameObject.SetActive(iki); devam.root.gameObject.SetActive(kazandi); sayac.gameObject.SetActive(!kazandi);
        card.sizeDelta = new Vector2(980, kazandi ? (iki ? 1330 : 1180) : acik ? 1230 : 960);
        Say();
    }

    void Say() { var t = LUGunData.ToNext; sayac.text = LUGunData.Available ? LULoc.T("day.once") : LULoc.F("day.next", (int)t.TotalHours, t.Minutes); }

    void Update()
    {
        float t = Time.unscaledTime;
        if (!LUSave.calm) for (int i = 0; i < gun.Length; i++) if (isik[i] != null && isik[i].gameObject.activeSelf) gun[i].localScale = Vector3.one * (1.02f + 0.03f * Mathf.Sin(t * 4f));
        if (t < tik1 || kazandi || sayac == null) return;
        tik1 = t + 1f; if (LUGunData.Available != oyna.root.gameObject.activeSelf) Yenile(); else Say();
    }

    void Oyna() { if (!LUGunData.Available) return; Hide(0.2f); LUApp.I.StartDaily(); }

    void IkiKat()
    {
        int k = kazanc; if (k <= 0) return;
        LUAds.ShowRewarded("daily_double", ok =>
        {
            if (!ok || kazanc != k) return;
            kazanc = 0; int once = LUSave.coins; LUSave.coins += k; LUSave.Save(); LUCloud.SaveSoon(); LUAudio.Coin();
            stat.FlyFrom(card, odulSatir.position, once, 10); odul.text = "+" + LULoc.N(k * 2); ikiKat.root.gameObject.SetActive(false);
        });
    }

    protected override void Kapat()
    {
        if (kazandi) { kazandi = false; Hide(0.2f); LUApp.I.EndDaily(); return; }
        base.Kapat();
    }
}
