using UnityEngine;
using UnityEngine.UI;

// Haftanin Cevirme Senligi: tepsi her cevrildiginde tabaga dokulen tatlilar sayilir. Uc esik, uc odul; her pazartesi yeniden baslar.
public static class LUSenlikData
{
    public const int From = 8, Oklava = 3;
    public static readonly int[] Need = { 60, 150, 300 }, Coins = { 100, 200, 400 };

    static int Gun => LUGunData.Today + 2;               // 1 Ocak 2020 carsamba: hafta pazartesi baslar
    public static int Week => Gun / 7;
    public static int DaysLeft => 7 - Gun % 7;
    public static bool Open => LUSave.level >= From;
    public static int Count { get { Roll(); return LUSave.festN; } }

    static void Roll() { if (LUSave.festWeek == Week) return; LUSave.festWeek = Week; LUSave.festN = LUSave.festTaken = 0; }

    // LUBoardView: tepsi cevrildi, su kadar tatli dokuldu
    public static void Spun(int dokulen)
    {
        Roll(); LUSave.stSpin++; LUSave.stSpill += dokulen; if (Open) LUSave.festN += dokulen; LUSave.Save();
    }
    public static bool Taken(int i) => (LUSave.festTaken & (1 << i)) != 0;
    public static bool Ready(int i) => Count >= Need[i] && !Taken(i);
    public static bool AnyReady { get { if (!Open) return false; for (int i = 0; i < Need.Length; i++) if (Ready(i)) return true; return false; } }
    public static bool Take(int i)
    {
        if (!Ready(i)) return false;
        LUSave.festTaken |= 1 << i; LUSave.coins += Coins[i]; if (i == Need.Length - 1) LUSave.boosters[Oklava]++;
        LUSave.Save(); LUCloud.SaveSoon(); LUAnalytics.Event("festival_reward", "step", i + 1); return true;
    }
}

public class LUSenlik : LUPencere
{
    class Kutu { public RectTransform root; public Image plaka; public Text need, coin; public LUUI.ButtonParts al; public Image tik; }
    readonly Kutu[] kutu = new Kutu[3];
    RectTransform tepsi, dolu;
    Text soz, sayi, kalan;
    LUStat stat;

    protected override void Build()
    {
        Cerceve(1330, LULoc.T("fest.title"));
        kalan = Yazi(card, "Kalan", 38, LUUI.InkSoft, -128, 800, 54);

        // donen tepsi: icinde alti tatli, ortada sayac
        var im = LUUI.Img(card, "Tepsi", LUSkin.Art("Board/tepsi"), Color.white);
        tepsi = LUUI.Place(im.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, -392), new Vector2(300, 300), new Vector2(0.5f, 0.5f));
        var ic = LUUI.Panel(tepsi, "Zemin", LUUI.WalnutPanel, 24f).rectTransform; LUUI.Stretch(ic, 12, 12, 12, 12);
        for (int i = 0; i < 8; i++)
        {
            float a = i * Mathf.PI / 4f; var p = LUUI.Img(tepsi, "Tatli" + i, LUSprites.Piece(i % 5), Color.white);
            LUUI.Place(p.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * (i % 2 == 0 ? 98f : 128f), new Vector2(64, 64), new Vector2(0.5f, 0.5f));
        }
        var orta = LUUI.Img(card, "Sayac", LUSkin.Art("UI/yuvar_mavi"), Color.white); LUUI.Place(orta.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, -392), new Vector2(150, 150), new Vector2(0.5f, 0.5f));
        sayi = LUUI.OneLine(LUUI.Txt(orta.rectTransform, "Sayi", "0", 54, LUUI.Cream, true), 24); LUUI.Stretch(sayi.rectTransform, 26, 34, 26, 34); LUUI.DropShadow(sayi, LUUI.A(Color.black, 0.6f), 4f);
        soz = Yazi(card, "Soz", 40, LUUI.Ink, -596, 820, 110, 26);

        var yol = LUUI.Img(card, "Yol", null, Color.white); LUSkin.Use(yol, "UI/bar_yol", new Vector4(34, 34, 34, 34)); LUUI.Place(yol.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, -728), new Vector2(820, 66), new Vector2(0.5f, 1f));
        var d = LUUI.Img(yol.rectTransform, "Dolu", null, Color.white); LUSkin.Use(d, "UI/bar_turkuaz", new Vector4(29, 29, 29, 29));
        dolu = d.rectTransform; dolu.anchorMin = Vector2.zero; dolu.anchorMax = new Vector2(0, 1); dolu.offsetMin = new Vector2(9, 9); dolu.offsetMax = new Vector2(-9, -9);

        for (int i = 0; i < 3; i++)
        {
            int k = i; bool son = i == 2; var c = kutu[i] = new Kutu();
            c.root = LUUI.Node(card, "Odul" + (i + 1)); LUUI.Place(c.root, new Vector2(0.5f, 1f), new Vector2((i - 1) * 280, -822), new Vector2(262, 390), new Vector2(0.5f, 1f));
            c.plaka = LUUI.Img(c.root, "Plaka", LUSkin.Art(son ? "UI/plaka_altin" : "UI/plaka_mavi"), Color.white); c.plaka.preserveAspect = false; LUUI.Place(c.plaka.rectTransform, new Vector2(0.5f, 1f), Vector2.zero, new Vector2(262, 262), new Vector2(0.5f, 1f));
            c.need = LUUI.OneLine(LUUI.Txt(c.plaka.rectTransform, "Esik", LUSenlikData.Need[i].ToString(), 40, LUUI.Cream, true), 22); LUUI.Place(c.need.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, -52), new Vector2(140, 46), new Vector2(0.5f, 1f)); LUUI.DropShadow(c.need, LUUI.A(Color.black, 0.6f), 3f);
            var al = LUUI.Img(c.plaka.rectTransform, "Altin", LUSkin.Icon("ikon_altinlar"), Color.white); LUUI.Place(al.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(son ? -42 : 0, -2), new Vector2(86, 86), new Vector2(0.5f, 0.5f));
            if (son) { var o = LUUI.Img(c.plaka.rectTransform, "Oklava", LUInfo.Boosters[LUSenlikData.Oklava].pic(), Color.white); LUUI.Place(o.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(44, -2), new Vector2(86, 86), new Vector2(0.5f, 0.5f)); }
            c.coin = LUUI.OneLine(LUUI.Txt(c.plaka.rectTransform, "Miktar", "+" + LUSenlikData.Coins[i], 40, Color.white, true), 22); LUUI.Place(c.coin.rectTransform, new Vector2(0.5f, 0f), new Vector2(0, 50), new Vector2(150, 46), new Vector2(0.5f, 0f)); LUUI.DropShadow(c.coin, LUUI.A(Color.black, 0.7f), 3f);
            c.al = LUUI.Btn(c.root, "Al", LULoc.T("rz.take"), LUUI.Green, LUUI.GreenDark, Color.white, 40, () => Al(k), 36f, 9f); LUUI.Place(c.al.root, new Vector2(0.5f, 0f), new Vector2(0, 0), new Vector2(236, 104), new Vector2(0.5f, 0f)); LUUI.OneLine(c.al.label, 22);
            c.tik = LUUI.CheckMark(c.root, "Alindi"); LUUI.Place(c.tik.rectTransform, new Vector2(0.5f, 0f), new Vector2(0, 8), new Vector2(92, 92), new Vector2(0.5f, 0f));
        }
        LUUI.StatPill(card, "ikon_coin", new Vector2(0.5f, 0f), new Vector2(0, -22), 330, out var pill); pill.pivot = new Vector2(0.5f, 1f); stat = pill.GetComponent<LUStat>();
    }

    protected override void OnShow() { base.OnShow(); Yenile(); }

    void Yenile()
    {
        int n = LUSenlikData.Count, son = LUSenlikData.Need[2]; float k = Mathf.Clamp01(n / (float)son);
        sayi.text = LULoc.Short(n); soz.text = LULoc.T(n >= son ? "fest.full" : "fest.say"); kalan.text = LULoc.F("fest.left", LUSenlikData.DaysLeft);
        dolu.gameObject.SetActive(k > 0.005f); dolu.anchorMax = new Vector2(Mathf.Max(0.07f, k), 1);
        for (int i = 0; i < 3; i++)
        {
            bool al = LUSenlikData.Taken(i), hazir = LUSenlikData.Ready(i); var c = kutu[i];
            c.tik.gameObject.SetActive(al); c.al.root.gameObject.SetActive(!al); c.al.button.interactable = hazir; LUUI.Recolor(c.al, hazir ? LUUI.Green : LUUI.Disabled);
            c.plaka.color = new Color(1, 1, 1, al ? 0.55f : 1f);
        }
    }

    void Al(int i)
    {
        int once = LUSave.coins; if (!LUSenlikData.Take(i)) return;
        LUAudio.Gift(); LUAudio.Vibe(); stat.FlyFrom(card, kutu[i].root.position, once, 10); Yenile(); StartCoroutine(LUUI.Pop(kutu[i].tik.transform, 0.45f, 2.2f));
        if (i == 2) LUApp.I.Toast("+1 " + LUInfo.Boosters[LUSenlikData.Oklava].Name);
    }

    void Update() { if (tepsi != null && !LUSave.calm) tepsi.localRotation = Quaternion.Euler(0, 0, -Time.unscaledTime * 14f); }
}
