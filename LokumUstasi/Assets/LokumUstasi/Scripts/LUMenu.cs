using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Ana sayfa (2.0): arkada 3B seker atolyesi (Gor/LUEv), onunde asili tabela, siradaki onarim, buyuk oyna dugmesi, alt menu.
public class LUMenu : LUScreen
{
    Text levelText, hardText, streakText, taskText, taskProg;
    public RectTransform Logo { get; private set; }   // acilis ortusu tabelayi buraya suzdurur
    RectTransform strip;                              // onarim seridi
    RectTransform giftBadge, taskFill, taskBadge, hardTag, streakTag, nav;
    RectTransform streakCup;
    readonly Image[] streakSlots = new Image[3], streakStones = new Image[3];
    RectTransform dayBtn, festBtn, rozBtn, dayBadge, festBadge, rozBadge;   // yan dugmeler (1.1)
    float nextCheck;

    protected override void Build()
    {
        // atolyeye dokunma alani: dokunulan cirak ziplar
        var alan = LUUI.Img(transform, "Atolye", null, new Color(0, 0, 0, 0), true); LUUI.Stretch(alan.rectTransform); alan.gameObject.AddComponent<LUEvDokun>();
        var full = LUUI.Stretch(LUUI.Node(transform, "Yerlesim"));

        // asili tabela: zincirler ekranin tepesine kadar gider
        var logo = LUSkin.Art(LULoc.Turkish ? "UI/logo_tr" : "UI/logo_en");
        var li = LUUI.Img(full, "Logo", logo, Color.white);
        const float lw = 920;
        LUUI.Place(li.rectTransform, new Vector2(0.5f, 1 - 0.293f), Vector2.zero,
                   new Vector2(lw, logo != null ? lw * logo.rect.height / logo.rect.width : 300), new Vector2(0.5f, 0f));
        Logo = li.rectTransform;

        // ust sira: altin, yildiz, ayarlar
        var safe = SafeArea();
        LUUI.StatPill(safe, "ikon_coin", new Vector2(0, 1), new Vector2(30, -28), 348, out var coinRoot, 80);
        var buy = LUUI.IconBtn(coinRoot, "Artir", LUSkin.Icon("ikon_arti"), LUUI.Emerald, LUUI.GreenDark, OpenCarsi, 0.56f);
        LUUI.Place(buy.root, new Vector2(1, 0.5f), new Vector2(12, 0), new Vector2(84, 84), new Vector2(1, 0.5f));
        LUUI.StatPill(safe, "ikon_yildiz", new Vector2(0, 1), new Vector2(416, -28), 216, out _);
        var gear = LUUI.IconBtn(safe, "Ayarlar", LUSkin.Icon("ikon_disli"), LUUI.WalnutPanel, LUUI.DarkPill, () => LUApp.I.Settings.Open(false), 0.6f);
        LUUI.Place(gear.root, new Vector2(1, 1), new Vector2(-24, -18), new Vector2(118, 118), new Vector2(1, 1));

        var help = LUUI.Btn(safe, "Yardim", "?", LUUI.Green, LUUI.GreenDark, Color.white, 66, () => LUApp.I.Guide.Show(0.2f), 30f, 8f);
        LUUI.Place(help.root, new Vector2(1, 1), new Vector2(-156, -18), new Vector2(118, 118), new Vector2(1, 1));
        LUUI.Stretch(help.label.rectTransform);

        // siradaki onarim: ferman seridi
        var stripImg = LUUI.Img(full, "Gorev", null, Color.white, true);
        LUSkin.Use(stripImg, "UI/gorev_serit", new Vector4(190, 99, 190, 99));
        var sr = strip = stripImg.rectTransform;
        LUUI.Place(sr, new Vector2(0.5f, 1 - 0.661f), Vector2.zero, new Vector2(980, 156), new Vector2(0.5f, 0.5f));
        Tap(stripImg, OpenDukkan);
        var ham = LUUI.Img(sr, "Cekic", LUSkin.Icon("ikon_cekic"), Color.white);
        LUUI.Place(ham.rectTransform, new Vector2(0, 0.5f), new Vector2(118, 0), new Vector2(96, 96), new Vector2(0, 0.5f));
        taskText = LUUI.Txt(sr, "Ad", "", 46, LUUI.Ink, true, TextAnchor.MiddleLeft);
        LUUI.Place(taskText.rectTransform, new Vector2(0, 0.5f), new Vector2(226, 0), new Vector2(370, 110), new Vector2(0, 0.5f));
        taskText.resizeTextForBestFit = true; taskText.resizeTextMinSize = 28; taskText.resizeTextMaxSize = 46;
        taskText.verticalOverflow = VerticalWrapMode.Truncate;
        var bar = LUUI.Panel(sr, "Ilerleme", LUUI.DarkPill, 20f).rectTransform;
        LUUI.Place(bar, new Vector2(1, 0.5f), new Vector2(-130, 0), new Vector2(250, 54), new Vector2(1, 0.5f));
        var fill = LUUI.Img(bar, "Dolu", null, Color.white);
        LUSkin.Use(fill, "UI/bar_mercan", new Vector4(29, 29, 29, 29));
        taskFill = fill.rectTransform;
        taskFill.anchorMin = Vector2.zero; taskFill.anchorMax = new Vector2(0, 1);
        taskFill.offsetMin = new Vector2(8, 9); taskFill.offsetMax = new Vector2(-8, -9);
        taskProg = LUUI.Txt(bar, "Sayi", "", 34, Color.white, true);
        LUUI.Stretch(taskProg.rectTransform);
        LUUI.DropShadow(taskProg, LUUI.A(Color.black, 0.6f), 3f);
        LUUI.Badge(sr, "Uyari", "!", 54, 84, out taskBadge);
        LUUI.Place(taskBadge, new Vector2(1, 1), new Vector2(-40, -8), new Vector2(84, 84), new Vector2(0.5f, 0.5f));

        // oyna
        var play = LUUI.Btn(full, "Oyna", "", LUUI.Green, LUUI.GreenDark, Color.white, 100, () => LUApp.I.Map.Show(0.25f), 60f, 14f);
        LUUI.Place(play.root, new Vector2(0.5f, 1 - 0.757f), Vector2.zero, new Vector2(800, 232), new Vector2(0.5f, 0.5f));
        levelText = LUUI.OneLine(LUUI.Fancy(play.label), 50);
        var lr = levelText.rectTransform;   // cicek suslerine degmesin, tek satir kalsin
        lr.offsetMin = new Vector2(140, lr.offsetMin.y + 44); lr.offsetMax = new Vector2(-140, lr.offsetMax.y - 44);
        var hard = LUUI.Panel(play.root, "Zor", LUUI.Rose, 36f);
        hardTag = hard.rectTransform;
        LUUI.Place(hardTag, new Vector2(0.5f, 1f), new Vector2(0, -2), new Vector2(380, 78), new Vector2(0.5f, 0.5f));
        hardText = LUUI.Txt(hardTag, "Yazi", "", 36, Color.white, true);
        LUUI.Stretch(hardText.rectTransform);
        var stk = LUUI.Img(full, "Seri", null, Color.white);
        LUSkin.Use(stk, "UI/kapsul_sade", new Vector4(66, 59, 66, 59));
        streakTag = stk.rectTransform;
        LUUI.Place(streakTag, new Vector2(0.5f, 1 - 0.757f), new Vector2(6, -164), new Vector2(476, 88), new Vector2(0.5f, 0.5f));
        // seri: kupa + sayi + sonraki bolume hazir baslayacak ozel taslar (en cok 3)
        var cup = LUUI.Img(streakTag, "Kupa", LUSkin.Icon("menu_kupa"), Color.white);
        streakCup = LUUI.Place(cup.rectTransform, new Vector2(0, 0.5f), new Vector2(34, 4), new Vector2(118, 118), new Vector2(0.5f, 0.5f));
        streakText = LUUI.OneLine(LUUI.Txt(streakTag, "Yazi", "", 42, LUUI.Cream, true), 24);
        LUUI.Stretch(streakText.rectTransform, 90, 12, 238, 12);
        string[] stones = { "Pieces/ozel_cizgi", "Pieces/ozel_bomba", "Pieces/ozel_kasik" };
        for (int i = 0; i < 3; i++)
        {
            var slot = LUUI.Img(streakTag, "Yuva" + i, LUSkin.Art("UI/tepsi_mavi"), Color.white);
            LUUI.Place(slot.rectTransform, new Vector2(1, 0.5f), new Vector2(-198 + i * 67, 0), new Vector2(64, 61), new Vector2(0.5f, 0.5f));
            var ic = LUUI.Img(slot.rectTransform, "Tas", LUSkin.Art(stones[i]), Color.white);
            LUUI.Stretch(ic.rectTransform, 6, 6, 6, 6);
            streakSlots[i] = slot; streakStones[i] = ic;
        }
        stk.raycastTarget = true;
        Tap(stk, () => LUApp.I.Card.Open(LUCard.Page.Of(LUInfo.Streak)));

        // yan dugmeler: solda Gunun Tepsisi, sagda Cevirme Senligi (bolum ilerledikce acilir); Nisanlar alt menude
        dayBtn = Yan(full, "GununTepsisi", "menu_takvim", "day.nav", 0f, 0.329f, () => LUApp.I.Gunluk.Ac(), out dayBadge);
        festBtn = Yan(full, "Senlik", "ikon_cevir_sag", "fest.nav", 1f, 0.329f, () => LUApp.I.Senlik.Show(0.2f), out festBadge);

        BuildNav();
    }

    // cini yuvarlak dugme + altinda ad plakasi; isaret: alinacak odul ya da oynanmamis tepsi var
    RectTransform Yan(RectTransform full, string name, string icon, string key, float ax, float ay, UnityEngine.Events.UnityAction onTap, out RectTransform badge)
    {
        var cell = LUUI.Img(full, name, null, new Color(0, 0, 0, 0), true);
        var rt = LUUI.Place(cell.rectTransform, new Vector2(ax, 1 - ay), new Vector2(ax < 0.5f ? 112 : -112, 0), new Vector2(200, 226), new Vector2(0.5f, 0.5f));
        var yuv = LUUI.Img(rt, "Yuvar", LUSkin.Art("UI/yuvar_mavi"), Color.white);
        LUUI.Place(yuv.rectTransform, new Vector2(0.5f, 1f), Vector2.zero, new Vector2(168, 168), new Vector2(0.5f, 1f));
        var ic = LUUI.Img(yuv.rectTransform, "Ikon", LUSkin.Icon(icon), Color.white); LUUI.Stretch(ic.rectTransform, 32, 32, 32, 32);
        var tag = LUUI.Img(rt, "Plaka", null, Color.white); LUSkin.Use(tag, "UI/etiket", new Vector4(96, 59, 96, 59));
        LUUI.Place(tag.rectTransform, new Vector2(0.5f, 0f), new Vector2(0, 2), new Vector2(204, 58), new Vector2(0.5f, 0f));
        var t = LUUI.OneLine(LUUI.Txt(tag.rectTransform, "Yazi", LULoc.T(key), 32, LUUI.Ink, true), 18); LUUI.Stretch(t.rectTransform, 16, 4, 16, 4);
        LUUI.Badge(rt, "Uyari", "!", 40, 60, out badge); LUUI.Place(badge, new Vector2(0.5f, 1f), new Vector2(62, -26), new Vector2(60, 60), new Vector2(0.5f, 0.5f));
        Tap(cell, onTap);
        return rt;
    }

    void BuildNav()
    {
        var bar = LUUI.Img(transform, "AltMenu", null, Color.white, true);
        nav = bar.rectTransform;
        nav.anchorMin = new Vector2(0, 0); nav.anchorMax = new Vector2(1, 0);
        nav.pivot = new Vector2(0.5f, 0);
        bar.sprite = LUSkin.Sliced("UI/altmenu", new Vector4(1, 60, 1, 150));
        bar.type = Image.Type.Sliced;
        bar.preserveAspect = false;
        bar.pixelsPerUnitMultiplier = 1620f / 1100f;
        FitNav();
        NavItem(0, "menu_carsi", "menu.shop", OpenCarsi);
        NavItem(1, "menu_dukkan", "nav.shop", OpenDukkan);
        var gift = NavItem(2, "menu_hediye", "nav.gift", () => LUApp.I.Gift.Show(0.2f));
        LUUI.Badge(gift, "Uyari", "!", 46, 70, out giftBadge);
        LUUI.Place(giftBadge, new Vector2(0.5f, 0), new Vector2(74, 196), new Vector2(70, 70), new Vector2(0.5f, 0.5f));
        rozBtn = NavItem(3, "menu_kupa", "rz.nav", () => LUApp.I.Rozet.Show(0.2f));
        LUUI.Badge(rozBtn, "Uyari", "!", 46, 70, out rozBadge);
        LUUI.Place(rozBadge, new Vector2(0.5f, 0), new Vector2(74, 196), new Vector2(70, 70), new Vector2(0.5f, 0.5f));
    }

    // alt menu: uc dugme, nisanlar acilinca dort; hep esit aralikli ve ortali
    readonly List<RectTransform> navs = new List<RectTransform>(); Vector2 sonBoy;
    void NavDiz()
    {
        bool dort = LUSave.level >= 5; rozBtn.gameObject.SetActive(dort); int n = dort ? 4 : 3; float ar = Mathf.Min(dort ? 262f : 346f, ((RectTransform)transform).rect.width * (dort ? 0.243f : 0.32f));
        for (int i = 0; i < n; i++) navs[i].anchoredPosition = new Vector2((i - (n - 1) * 0.5f) * ar, -24);
    }

    // menu yalniz ana sayfada gorundugu icin secili sekme yok
    RectTransform NavItem(int i, string icon, string key, UnityEngine.Events.UnityAction onTap)
    {
        var cell = LUUI.Img(nav, "Dugme" + i, null, new Color(0, 0, 0, 0), true);
        var rt = cell.rectTransform;
        LUUI.Place(rt, new Vector2(0.5f, 1f), new Vector2(0, -24), new Vector2(256, 250), new Vector2(0.5f, 1f)); navs.Add(rt);
        var ic = LUUI.Img(rt, "Ikon", LUSkin.Icon(icon), Color.white);
        LUUI.Place(ic.rectTransform, new Vector2(0.5f, 0f), new Vector2(0, 66), new Vector2(150, 150), new Vector2(0.5f, 0f));
        var tag = LUUI.Img(rt, "Plaka", null, Color.white);
        LUSkin.Use(tag, "UI/etiket", new Vector4(96, 59, 96, 59));
        LUUI.Place(tag.rectTransform, new Vector2(0.5f, 0f), new Vector2(0, 26), new Vector2(236, 62), new Vector2(0.5f, 0f));
        var t = LUUI.OneLine(LUUI.Txt(tag.rectTransform, "Yazi", LULoc.T(key), 35, LUUI.Ink, true), 20);
        LUUI.Stretch(t.rectTransform, 18, 4, 18, 4);
        Tap(cell, onTap);
        return rt;
    }

    // alt cubuk (gesture bar) payi: menu asagi uzar, icerik yukarida kalir
    void FitNav()
    {
        float inset = 0f;
        var canvas = GetComponentInParent<Canvas>();
        if (canvas != null && canvas.scaleFactor > 0f) inset = LUKenar.Alan.yMin / canvas.scaleFactor;
        nav.sizeDelta = new Vector2(20, 272 + inset);
        nav.anchoredPosition = new Vector2(0, -8);
    }

    static void Tap(Image img, UnityEngine.Events.UnityAction onTap)
    {
        var b = img.gameObject.AddComponent<Button>();
        b.transition = Selectable.Transition.None;
        b.navigation = new Navigation { mode = Navigation.Mode.None };
        b.onClick.AddListener(onTap);
        b.onClick.AddListener(() => LUAudio.Click());
    }

    public override bool Back()
    {
        LUApp.I.Card.Open(new LUCard.Page
        {
            title = LULoc.T("exit.title"), text = LULoc.T("exit.d"), guy = "uzgun",
            button = LULoc.T("exit.stay"), no = LULoc.T("exit.leave"), onNo = LUApp.QuitApp,
        });
        return true;
    }

    void OpenDukkan() => LUApp.I.Dukkan.Show(0.2f);
    void OpenCarsi() => LUApp.I.Carsi.Show(0.2f);

    protected override void OnShow()
    {
        if (LUDunya.I != null) LUDunya.I.Git(LUDunya.Bakis.Ev);
        Refresh();
        if (!LUApp.I.MapNext && !StarTip()) OfferGift();
    }

    // gunun hediyesi: acilista bir kez kendiliginden gelir (ilk bolumler ogretici, o yuzden 3. bolumden sonra)
    static bool giftOffered;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetOffer() { giftOffered = false; }
    void OfferGift()
    {
        if (giftOffered || LUApp.Touring || LUSave.level < 3 || !LUGiftData.Available) return;
        giftOffered = true;
        StartCoroutine(ShowGiftSoon());
    }
    System.Collections.IEnumerator ShowGiftSoon()
    {
        while (LUApp.I.Acilista) yield return null;   // acilis ortusu kalkmadan hediye penceresi acilmaz
        yield return new WaitForSecondsRealtime(1.1f);
        var a = LUApp.I;
        if (Visible && !LUApp.Touring && !a.Map.Visible && !a.StartPanel.Visible && !a.Dukkan.Visible && !a.Carsi.Visible && !a.Card.Visible && !a.Guide.Visible && !a.Settings.Visible && !a.Gunluk.Visible && !a.Senlik.Visible && !a.Rozet.Visible) a.Gift.Show(0.25f);
    }

    // ilk yildiz: yildizin ne ise yaradigini goster ve Dukkan'a gotur
    public bool StarTip()
    {
        if (!LUApp.Touring && LUDukkanData.CanDoNext && LUSave.tasksDone == 0 && !LUSave.TipSeen(16))
        {
            LUSave.MarkTip(16);
            LUApp.I.Card.Open(new LUCard.Page { title = LULoc.T("info.shop"), text = LULoc.T("info.shop.d"), guy = "yildiz", button = LULoc.T("win.repair") }, OpenDukkan);
            return true;
        }
        return false;
    }

    public void Refresh()
    {
        EnsureBuilt();
        FitStrip();
        FitNav(); NavDiz();
        int next = LUSave.level + 1;
        bool end = next > LULevels.Total;
        levelText.text = end ? LULoc.T("menu.end") : LULoc.F("menu.level", next);
        var def = LULevels.Get(next);
        hardText.text = def.tier >= 2 ? LULoc.T("menu.veryHard") : def.tier == 1 ? LULoc.T("menu.hard") : "";
        hardTag.gameObject.SetActive(!end && def.tier >= 1);
        streakText.text = LULoc.F("menu.streak", LUSave.winStreak);
        for (int i = 0; i < 3; i++)
        {
            bool on = i < LUSave.winStreak;
            streakSlots[i].color = new Color(1, 1, 1, on ? 1f : 0.5f);
            streakStones[i].color = on ? Color.white : new Color(0.02f, 0.05f, 0.14f, 0.55f);
        }
        streakTag.gameObject.SetActive(LUSave.winStreak > 0);
        int a = LUDukkanData.Area, done = LUDukkanData.TaskInArea;
        taskText.text = LUDukkanData.AllDone ? LUDukkanData.AreaName(a) : LUDukkanData.TaskName(a, done);
        // siradaki onarim icin biriken yildiz
        int cost = LUDukkanData.NextCost, have = Mathf.Min(LUSave.stars, cost);
        float part = LUDukkanData.AllDone ? 1f : have / (float)cost;
        taskFill.anchorMax = new Vector2(Mathf.Max(0.14f, part), 1);
        taskFill.gameObject.SetActive(part > 0f);
        taskProg.text = LUDukkanData.AllDone ? LULoc.T("menu.full") : LULoc.F("menu.have", have, cost);
        taskBadge.gameObject.SetActive(LUDukkanData.CanDoNext);
        giftBadge.gameObject.SetActive(LUGiftData.Available);
        Yanlar();
    }

    void Yanlar()
    {
        dayBtn.gameObject.SetActive(LUGunData.Open); dayBadge.gameObject.SetActive(LUGunData.Available);
        festBtn.gameObject.SetActive(LUSenlikData.Open); festBadge.gameObject.SetActive(LUSenlikData.AnyReady);
        rozBadge.gameObject.SetActive(LURozetData.AnyReady);
    }

    // kisa ekranda "Zor bolum" etiketi seride, seri kutusu alt menuye degmesin (kutu oyna dugmesinin altina yanasir)
    void FitStrip()
    {
        if (strip == null) return; float H = ((RectTransform)transform).rect.height; strip.anchoredPosition = new Vector2(0, Mathf.Lerp(34f, 0f, Mathf.InverseLerp(1920f, 2150f, H)));
        streakTag.anchoredPosition = new Vector2(6, -164f + Mathf.Clamp(nav.sizeDelta.y - 8f - (H * 0.243f - 220f), 0f, 62f));
    }

    void Update()
    {
        if (strip == null) return;
        // tuval ilk karede henuz olceklenmemis olur; pencere boyu da degisebilir: alt menu gercek genislige gore yeniden dizilir
        var boy = ((RectTransform)transform).rect.size; if (boy != sonBoy) { sonBoy = boy; FitNav(); NavDiz(); }
        FitStrip();
        // gece yarisi gecince hediye isareti kendiliginden gelir
        if (Time.unscaledTime > nextCheck) { nextCheck = Time.unscaledTime + 1f; giftBadge.gameObject.SetActive(LUGiftData.Available); Yanlar(); }
        if (LUSave.calm) return;   // sakin hareket: kupa durur
        if (streakCup != null) streakCup.localRotation = Quaternion.Euler(0, 0, Mathf.Sin(Time.unscaledTime * 2.2f) * 4f);
        if (taskBadge != null && taskBadge.gameObject.activeSelf)
        {
            float s = 1f + Mathf.Sin(Time.unscaledTime * 5f) * 0.08f;
            taskBadge.localScale = new Vector3(s, s, 1);
        }
    }
}

// ana sayfada atolyeye dokunma: dokunulan cirak ziplar
public class LUEvDokun : MonoBehaviour, UnityEngine.EventSystems.IPointerDownHandler
{
    public void OnPointerDown(UnityEngine.EventSystems.PointerEventData e) { if (LUEv.I != null && LUEv.I.isActiveAndEnabled && LUEv.I.Dokun(e.position)) LUAudio.Click(); }
}
