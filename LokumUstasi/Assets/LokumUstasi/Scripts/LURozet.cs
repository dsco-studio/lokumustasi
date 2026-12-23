using System;
using UnityEngine;
using UnityEngine.UI;

// Ustalik Nisanlari: 12 hedef, her birinin altin odulu var. Bolum, onarim ve seri eski kayittan okunur; cevirme, baklava ve
// ozel tas sayaclari 1.1 ile saymaya baslar (LUSave.st*).
public static class LURozetData
{
    public class R
    {
        public string key, tur; public Func<Sprite> pic; public Func<int> now; public int need, coins;
        public string Name => LULoc.T("rz." + key);
        public string Desc => LULoc.F("rz.d." + tur, LULoc.N(need));
    }
    static R B(string key, string tur, Func<Sprite> pic, Func<int> now, int need, int coins) => new R { key = key, tur = tur, pic = pic, now = now, need = need, coins = coins };
    static Func<Sprite> Ic(string n) => () => LUSkin.Icon(n);

    public static readonly R[] All =
    {
        B("cirak", "level", () => LUSkin.Art("Cirak/yildiz"), () => LUSave.level, 10, 50),
        B("cambaz", "spin", Ic("ikon_cevir_sag"), () => LUSave.stSpin, 25, 60),
        B("kalfa", "level", Ic("ikon_yildiz"), () => LUSave.level, 50, 100),
        B("sihir", "special", () => LUSkin.Art("Pieces/surahi"), () => LUSave.stSpecial, 200, 100),
        B("baklava", "bake", () => LUSkin.Art("Board/baklava"), () => LUSave.stBake, 60, 100),
        B("hafta", "day", Ic("menu_takvim"), () => LUSave.dayBest, 7, 150),
        B("durmaz", "streak", Ic("menu_kupa"), () => LUSave.bestStreak, 10, 150),
        B("usta", "level", Ic("guc_oklava"), () => LUSave.level, 150, 200),
        B("dolap", "spin", Ic("ikon_cevir_sol"), () => LUSave.stSpin, 250, 200),
        B("gurur", "repair", Ic("menu_dukkan"), () => LUSave.tasksDone, 40, 250),
        B("saray", "level", Ic("magaza_sandik"), () => LUSave.level, 300, 300),
        B("sultan", "level", Ic("magaza_hazine"), () => LUSave.level, LULevels.Total, 1000),
    };

    public static bool Taken(int i) => (LUSave.badges & (1 << i)) != 0;
    public static bool Done(int i) => All[i].now() >= All[i].need;
    public static bool Ready(int i) => Done(i) && !Taken(i);
    public static bool AnyReady { get { for (int i = 0; i < All.Length; i++) if (Ready(i)) return true; return false; } }
    public static int DoneCount { get { int n = 0; for (int i = 0; i < All.Length; i++) if (Done(i)) n++; return n; } }
    public static bool Take(int i)
    {
        if (!Ready(i)) return false;
        LUSave.badges |= 1 << i; LUSave.coins += All[i].coins; LUSave.Save(); LUCloud.SaveSoon();
        LUAnalytics.Event("badge_claim", "badge", All[i].key); return true;
    }
}

public class LURozet : LUScreen
{
    class Satir { public Image zemin, tik; public Text sayi, odul; public RectTransform dolu, altin; public LUUI.ButtonParts al; }
    readonly Satir[] satir = new Satir[LURozetData.All.Length];
    ScrollRect kaydir; Text alt; LUStat stat;

    protected override void Build()
    {
        LUUI.Backdrop(transform, "Backgrounds/arka_ana", LUUI.Hex("4A2536"));
        var safe = SafeArea();
        var back = LUUI.IconBtn(safe, "Geri", LUSkin.Icon("ikon_geri"), LUUI.WalnutPanel, LUUI.DarkPill, Kapat, 0.62f);
        LUUI.Place(back.root, new Vector2(0, 1), new Vector2(30, -30), new Vector2(130, 130), new Vector2(0, 1));
        var flag = LUUI.Img(safe, "Sancak", null, Color.white); LUUI.Ribbon(flag, true);
        LUUI.Place(flag.rectTransform, new Vector2(0.5f, 1), new Vector2(60, -22), new Vector2(760, 178), new Vector2(0.5f, 1));
        var title = LUUI.OneLine(LUUI.Fancy(LUUI.Txt(flag.rectTransform, "Baslik", LULoc.T("rz.title"), 60, LUUI.Cream, true)), 32);
        LUUI.Stretch(title.rectTransform, 110, 58, 110, 14); LUUI.DropShadow(title, LUUI.A(Color.black, 0.35f), 4f);
        alt = LUUI.OneLine(LUUI.Txt(safe, "Alt", "", 42, LUUI.Cream, true), 26);
        LUUI.Place(alt.rectTransform, new Vector2(0.5f, 1), new Vector2(-170, -214), new Vector2(560, 60), new Vector2(0.5f, 1)); LUUI.DropShadow(alt, LUUI.A(Color.black, 0.6f), 4f);
        LUUI.StatPill(safe, "ikon_coin", new Vector2(1, 1), new Vector2(-40, -200), 330, out var pill); pill.pivot = new Vector2(1, 1); stat = pill.GetComponent<LUStat>();

        var liste = LUUI.ScrollList(safe, 306f, out kaydir);
        for (int i = 0; i < satir.Length; i++) satir[i] = Kur(liste, i);
    }

    Satir Kur(RectTransform liste, int i)
    {
        var r = LURozetData.All[i]; var s = new Satir();
        var kap = LUUI.Node(liste, "Nisan" + (i + 1)); kap.gameObject.AddComponent<LayoutElement>().preferredHeight = 216;
        s.zemin = LUUI.Panel(kap, "Zemin", LUUI.Cream, 40f); var z = s.zemin.rectTransform; LUUI.Place(z, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1010, 206), new Vector2(0.5f, 0.5f));
        var pl = LUUI.Img(z, "Plaka", LUSkin.Art("UI/yuvar_mavi"), Color.white); LUUI.Place(pl.rectTransform, new Vector2(0, 0.5f), new Vector2(120, 0), new Vector2(172, 172), new Vector2(0.5f, 0.5f));
        var im = LUUI.Img(pl.rectTransform, "Resim", r.pic(), Color.white); im.preserveAspect = true; LUUI.Stretch(im.rectTransform, 38, 38, 38, 38);
        s.tik = LUUI.CheckMark(pl.rectTransform, "Tamam"); LUUI.Place(s.tik.rectTransform, new Vector2(1, 0), new Vector2(-22, 22), new Vector2(66, 66), new Vector2(0.5f, 0.5f));
        var ad = LUUI.OneLine(LUUI.Txt(z, "Ad", r.Name, 46, LUUI.Ink, true, TextAnchor.MiddleLeft), 26); LUUI.Place(ad.rectTransform, new Vector2(0, 1), new Vector2(226, -34), new Vector2(470, 52), new Vector2(0, 1));
        var ac = LUUI.OneLine(LUUI.Txt(z, "Aciklama", r.Desc, 34, LUUI.InkSoft, true, TextAnchor.MiddleLeft), 20); LUUI.Place(ac.rectTransform, new Vector2(0, 1), new Vector2(226, -84), new Vector2(470, 42), new Vector2(0, 1));
        var yol = LUUI.Panel(z, "Yol", LUUI.DarkPill, 20f).rectTransform; LUUI.Place(yol, new Vector2(0, 0), new Vector2(226, 34), new Vector2(470, 44), new Vector2(0, 0));
        var d = LUUI.Img(yol, "Dolu", null, Color.white); LUSkin.Use(d, "UI/bar_turkuaz", new Vector4(29, 29, 29, 29)); s.dolu = d.rectTransform; s.dolu.anchorMin = Vector2.zero; s.dolu.anchorMax = new Vector2(0, 1); s.dolu.offsetMin = new Vector2(7, 7); s.dolu.offsetMax = new Vector2(-7, -7);
        s.sayi = LUUI.OneLine(LUUI.Txt(yol, "Sayi", "", 30, Color.white, true), 18); LUUI.Stretch(s.sayi.rectTransform, 10, 2, 10, 2); LUUI.DropShadow(s.sayi, LUUI.A(Color.black, 0.6f), 3f);
        s.altin = LUUI.Node(z, "Odul"); LUUI.Place(s.altin, new Vector2(1, 1), new Vector2(-96, -34), new Vector2(200, 60), new Vector2(1, 1));
        var ik = LUUI.Img(s.altin, "Ikon", LUSkin.Icon("ikon_coin"), Color.white); LUUI.Place(ik.rectTransform, new Vector2(0, 0.5f), new Vector2(36, 0), new Vector2(58, 58), new Vector2(0.5f, 0.5f));
        s.odul = LUUI.OneLine(LUUI.Txt(s.altin, "Miktar", LULoc.N(r.coins), 42, LUUI.Ink, true, TextAnchor.MiddleLeft), 24); LUUI.Stretch(s.odul.rectTransform, 74, 4, 4, 4);
        s.al = LUUI.Btn(z, "Al", LULoc.T("rz.take"), LUUI.Green, LUUI.GreenDark, Color.white, 42, () => Al(i), 36f, 9f); LUUI.Place(s.al.root, new Vector2(1, 0), new Vector2(-84, 28), new Vector2(224, 92), new Vector2(1, 0)); LUUI.OneLine(s.al.label, 24);
        return s;
    }

    protected override void OnShow() { Yenile(); kaydir.verticalNormalizedPosition = 1f; }

    void Yenile()
    {
        alt.text = LULoc.F("rz.count", LURozetData.DoneCount, LURozetData.All.Length);
        for (int i = 0; i < satir.Length; i++)
        {
            var r = LURozetData.All[i]; var s = satir[i]; bool bitti = LURozetData.Done(i), al = LURozetData.Taken(i); int n = Mathf.Min(r.need, r.now()); float k = n / (float)r.need;
            s.tik.gameObject.SetActive(bitti); s.al.root.gameObject.SetActive(bitti && !al); s.altin.gameObject.SetActive(!al);
            s.dolu.gameObject.SetActive(k > 0.01f); s.dolu.anchorMax = new Vector2(Mathf.Max(0.1f, k), 1); s.sayi.text = LULoc.N(n) + " / " + LULoc.N(r.need);
            s.zemin.color = new Color(s.zemin.color.r, s.zemin.color.g, s.zemin.color.b, al ? 0.72f : 1f);
        }
    }

    void Al(int i)
    {
        int once = LUSave.coins; if (!LURozetData.Take(i)) return;
        LUAudio.Gift(); LUAudio.Vibe(); stat.FlyFrom((RectTransform)transform, satir[i].al.root.position, once, 10); Yenile(); StartCoroutine(LUUI.Pop(satir[i].tik.transform, 0.45f, 2.2f));
    }

    void Kapat() { Hide(0.2f); LUApp.I.Menu.Refresh(); }
    public override bool Back() { Kapat(); return true; }
}
