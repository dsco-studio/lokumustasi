using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

// Oyunun kalbi: her seyi koddan kurar ve ekranlar arasindaki akisi yonetir.
// Sahneye bir sey eklemeye gerek yok: Play'e basinca kendiliginden baslar.
public class LUApp : MonoBehaviour
{
    public static LUApp I { get; private set; }

    public LUBoardView Board { get; private set; }
    public LUHud Hud { get; private set; }
    public LUMenu Menu { get; private set; }
    public LUResult Result { get; private set; }
    public LUStart StartPanel { get; private set; }
    public LUDukkan Dukkan { get; private set; }
    public LUCarsi Carsi { get; private set; }
    public LUMap Map { get; private set; }
    public bool MapNext { get; private set; }   // ana sayfa yalniz haritanin altinda aciliyor
    public LUSettings Settings { get; private set; }
    public LUCard Card { get; private set; }
    public LUGuide Guide { get; private set; }
    public LUGift Gift { get; private set; }
    public LUGunluk Gunluk { get; private set; }
    public LUSenlik Senlik { get; private set; }
    public LURozet Rozet { get; private set; }
    public static bool Touring;      // editor ekran turu: kendiliginden acilan kartlar cikmasin
    public RectTransform UIRoot { get; private set; }

    Camera cam;
    CanvasGroup fader, toastGroup;
    Text toastText;
    float toastUntil;
    bool busy;
    int levelCoins;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void AutoStart()
    {
        if (FindAnyObjectByType<LUApp>() == null) new GameObject("LokumUstasi").AddComponent<LUApp>();
    }

    void Awake()
    {
        if (I != null && I != this) { Destroy(gameObject); return; }
        I = this;
    }

    bool hazir;          // oyun kuruldu mu (Android'de once acilis resmi cizilir)
#if UNITY_ANDROID && !UNITY_EDITOR
    // Android: motor acilir acilmaz yalniz acilis resmi cizilir (sistemin duragan resmiyle ayni kare, bkz. LUIcon.AndroidResmi), oyun ondan sonra kurulur:
    // yukleme ve ilk golgelendirici derlemesi surerken ekranda bos/siyah kare kalmaz.
    IEnumerator Start()
    {
        if (UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline is UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset ra) ra.renderScale = .94f;      // ilk kare de ara dokudan cikar: renkler ilk andan dogru
        var k = Camera.main; if (k != null) k.cullingMask = 0;
        var spr = Resources.Load<Sprite>("Art/Acilis/acilis_tam"); GameObject g = null;
        if (spr != null)
        {
            g = new GameObject("OnAcilis", typeof(Canvas)); g.transform.SetParent(transform, false); var c = g.GetComponent<Canvas>(); c.renderMode = RenderMode.ScreenSpaceOverlay; c.sortingOrder = 30000;
            var r = new GameObject("Resim", typeof(RectTransform), typeof(RawImage)).GetComponent<RawImage>(); r.transform.SetParent(g.transform, false); r.raycastTarget = false; r.texture = spr.texture;
            var rt = r.rectTransform; rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = rt.offsetMax = Vector2.zero;
            float a = Screen.width / (float)Mathf.Max(1, Screen.height), ta = spr.texture.width / (float)spr.texture.height;
            r.uvRect = a < ta ? new Rect(.5f - a / ta * .5f, 0, a / ta, 1) : new Rect(0, .5f - ta / a * .5f, 1, ta / a);
        }
        float bas = Time.realtimeSinceStartup; for (int i = 0; i < 8 || Time.realtimeSinceStartup - bas < .25f; i++) yield return null;      // resim gercekten ekrana gelsin, agir isler sonra ekran kartina gitsin
        Kur();
        for (int i = 0; i < 6; i++) yield return null;      // oyunun kendi acilis kapagi yerine otursun
        if (g != null) Destroy(g);
    }
#else
    void Start() { Kur(); }
#endif

    void Kur()
    {
        hazir = true;
        Application.targetFrameRate = 60;
        Screen.orientation = ScreenOrientation.Portrait;
        LUSave.Load();
        LUNotify.Clear();

        SetupCamera();
        EnsureEventSystem();
        BuildCanvas();
        LUAudio.Create(transform);

        Board = new GameObject("Tahta").AddComponent<LUBoardView>();
        Board.transform.SetParent(transform, false);
        Board.Init(cam);
        Board.Changed += () => { if (Hud != null && Hud.Visible) Hud.Refresh(); };
        Board.Ended += OnLevelEnded;
        Board.Tip += msg => Toast(msg);
        Board.Made += OnSpecialMade;
        Board.gameObject.SetActive(false);

        BuildScreens();
        BuildToast();
        BuildFader();

        Menu.Show(0f);
        LUAudio.Music("muzik_anasayfa");
        StartCoroutine(BootCover());

        StartCoroutine(LUAds.InitRoutine());
        LUCloud.Init();
        LUAnalytics.Event("session_start", "level", LUSave.level);
    }

    void BuildScreens()
    {
        // siralama = ust uste binme sirasi
        Hud = LUScreen.Make<LUHud>(UIRoot, "OyunEkrani");
        Result = LUScreen.Make<LUResult>(UIRoot, "BolumSonu");
        Menu = LUScreen.Make<LUMenu>(UIRoot, "AnaSayfa");
        Map = LUScreen.Make<LUMap>(UIRoot, "Harita");
        Dukkan = LUScreen.Make<LUDukkan>(UIRoot, "Dukkan");
        Carsi = LUScreen.Make<LUCarsi>(UIRoot, "Carsi");
        Gift = LUScreen.Make<LUGift>(UIRoot, "Hediye");
        Gunluk = LUScreen.Make<LUGunluk>(UIRoot, "GununTepsisi");
        Senlik = LUScreen.Make<LUSenlik>(UIRoot, "CevirmeSenligi");
        Rozet = LUScreen.Make<LURozet>(UIRoot, "Nisanlar");
        StartPanel = LUScreen.Make<LUStart>(UIRoot, "BolumBaslangic");
        Settings = LUScreen.Make<LUSettings>(UIRoot, "Ayarlar");
        Guide = LUScreen.Make<LUGuide>(UIRoot, "Rehber");
        Card = LUScreen.Make<LUCard>(UIRoot, "TanitimKarti");
    }

    public void KeepOverlaysOnTop() { toastGroup.transform.SetAsLastSibling(); fader.transform.SetAsLastSibling(); }

    // dil degisince ekranlar yeniden kurulur
    public void RebuildScreens()
    {
        FadeThrough(() =>
        {
            bool inGame = Hud.Visible;
            Destroy(Hud.gameObject); Destroy(Result.gameObject); Destroy(Menu.gameObject); Destroy(Map.gameObject); Destroy(StartPanel.gameObject);
            Destroy(Dukkan.gameObject); Destroy(Carsi.gameObject); Destroy(Settings.gameObject);
            Destroy(Guide.gameObject); Destroy(Card.gameObject); Destroy(Gift.gameObject);
            Destroy(Gunluk.gameObject); Destroy(Senlik.gameObject); Destroy(Rozet.gameObject);
            BuildScreens();
            toastGroup.transform.SetAsLastSibling();
            fader.transform.SetAsLastSibling();
            if (inGame) { Hud.Show(0); Hud.SetupLevel(); }
            else Menu.Show(0);
        });
    }

    // ---------- Kurulum yardimcilari ----------

    void SetupCamera()
    {
        cam = Camera.main;
        if (cam == null)
        {
            var go = new GameObject("Main Camera");
            go.tag = "MainCamera";
            cam = go.AddComponent<Camera>();
        }
        foreach (var v in FindObjectsByType<UnityEngine.Rendering.Volume>()) v.enabled = false;
        LUDunya.Kur(transform, cam);   // 2.0: 3B seker atolyesi
    }

    void EnsureEventSystem()
    {
        if (FindAnyObjectByType<EventSystem>() != null) return;
        var go = new GameObject("EventSystem");
        go.AddComponent<EventSystem>();
        go.AddComponent<InputSystemUIInputModule>();
    }

    void BuildCanvas()
    {
        var go = new GameObject("Arayuz", typeof(RectTransform));
        go.layer = 5;
        go.transform.SetParent(transform, false);
        var canvas = go.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 10;
        var sc = go.AddComponent<CanvasScaler>();
        sc.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        sc.referenceResolution = new Vector2(1080, 1920);
        sc.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;   // en az 1080x1920: uzun telefonda yukseklik, tablette genislik artar
        go.AddComponent<GraphicRaycaster>();
        UIRoot = (RectTransform)go.transform;
    }

    // D&S acilis standardi (butun oyunlarda ayni): sistemin acilis resmi oyunun ilk karesinde aynen durur, tabela ust ortada belirir;
    // sonra resim 0,45 sn'de solup hafifce buyurken tabela ana sayfadaki yerine suzulur. Altta oyun ve 3B dunya bu sirada hazirlanir.
    public bool Acilista { get; private set; }
    const float TabelaOrta = 0.1806f;   // logo cizimi zincirlidir: tabelanin ortasi cizimin alttan %18'inde
    IEnumerator BootCover()
    {
        var sp = LUSkin.Art("Acilis/acilis_tam");
        if (sp == null) { yield return LUUI.Fade(fader, 0f, 0.6f); yield break; }
        Acilista = true; fader.alpha = 0f; bool sakin = LUSave.calm;
        var kok = LUUI.Stretch(LUUI.Node(UIRoot, "AcilisKapak")); var kat = LUUI.Stretch(LUUI.Node(kok, "Resim"));
        var img = kat.gameObject.AddComponent<RawImage>(); img.texture = sp.texture; img.raycastTarget = true;   // gecis bitene kadar dokunma yok
        var grp = LUUI.Group(kat.gameObject); kok.SetAsLastSibling();
        // resim ekrani doldurur (kirpilir, ezilmez). Tuval olcegi ilk karelerde yerine oturdugu icin olculer her karede yeniden okunur
        void Kirp() { var r = UIRoot.rect; float e = r.width / Mathf.Max(1f, r.height), te = sp.texture.width / (float)sp.texture.height; img.uvRect = e < te ? new Rect(0.5f - e / te * 0.5f, 0, e / te, 1) : new Rect(0, 0.5f - te / e * 0.5f, 1, te / e); }
        Kirp(); if (!sakin) LUDunya.I.EvBakisi(1); var evLogo = Menu.Logo; var evGrup = LUUI.Group(evLogo.gameObject); evGrup.alpha = 0f;
        for (int i = 0; i < 4; i++) { yield return null; Kirp(); }   // ilk oyun kareleri (3B orguler, golgelendiriciler) resmin altinda hazirlanir
        if (Menu.Logo != evLogo) { evLogo = Menu.Logo; evGrup = LUUI.Group(evLogo.gameObject); evGrup.alpha = 0f; }
        var lo = LUUI.Img(kok, "Logo", evLogo.GetComponent<Image>().sprite, Color.white); lo.preserveAspect = true; var lr = lo.rectTransform;
        LUUI.Place(lr, new Vector2(0.5f, 0.5f), Vector2.zero, evLogo.rect.size, new Vector2(0.5f, TabelaOrta)); lr.localScale = Vector3.zero;
        Vector2 Ev() => kok.InverseTransformPoint(evLogo.TransformPoint(new Vector3(evLogo.rect.center.x, evLogo.rect.yMin + evLogo.rect.height * TabelaOrta)));   // tabelanin ana sayfadaki yeri
        Vector2 Ust() => sakin ? Ev() : new Vector2(0, UIRoot.rect.height * 0.33f);                                                                                 // acilistaki yeri: ustten %17
        float Boy() => sakin ? 1f : Mathf.Min(UIRoot.rect.width, UIRoot.rect.height * 0.5625f) * 0.66f / evLogo.rect.width;
        float Adim() => Mathf.Min(Time.unscaledDeltaTime, 1f / 30f);                                                                                                // yukleme takilsa da gecis atlanmaz
        for (float t = 0; t < 0.45f; t += Adim())
        {
            float u = t / 0.45f; Kirp(); lr.anchoredPosition = Ust(); lr.localScale = Vector3.one * (Boy() * (sakin ? 1f : Mathf.LerpUnclamped(0.55f, 1f, LUUI.BackOut(u)))); lo.color = new Color(1, 1, 1, Mathf.Clamp01(u * (sakin ? 1f : 4f)));
            yield return null;
        }
        lo.color = Color.white;
        for (float t = 0; t < 0.5f; t += Adim()) { Kirp(); lr.anchoredPosition = Ust(); lr.localScale = Vector3.one * Boy(); yield return null; }
        if (!sakin) StartCoroutine(BakisGeri());
        for (float t = 0; t < 0.45f; t += Adim())
        {
            float u = t / 0.45f, e = LUUI.EaseInOut(u); grp.alpha = 1f - e; Kirp();
            if (!sakin) { kat.localScale = Vector3.one * (1f + 0.05f * u); lr.anchoredPosition = Vector2.Lerp(Ust(), Ev(), e); lr.localScale = Vector3.one * Mathf.Lerp(Boy(), 1f, e); }
            yield return null;
        }
        evGrup.alpha = 1f; Destroy(kok.gameObject); Acilista = false;
    }

    // kamera acilis resmindeki yerinden ana sayfadaki yerine geri suzulur
    IEnumerator BakisGeri() { for (float t = 0; t < 1.0f; t += Mathf.Min(Time.unscaledDeltaTime, 1f / 30f)) { LUDunya.I.EvBakisi(1f - LUUI.EaseInOut(t)); yield return null; } LUDunya.I.EvBakisi(0); }

    void BuildFader()
    {
        var img = LUUI.Img(UIRoot, "Karartma", null, Color.black, true);
        LUUI.Stretch(img.rectTransform);
        fader = LUUI.Group(img.gameObject);
        fader.alpha = 1f;
        fader.blocksRaycasts = false;
    }

    void BuildToast()
    {
        var bg = LUUI.Panel(UIRoot, "Bildirim", LUUI.A(LUUI.DarkPill, 0.92f), 44);
        var rt = bg.rectTransform;
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.74f);
        rt.sizeDelta = new Vector2(980, 150);
        LUSkin.Use(bg, "UI/mesaj", new Vector4(130, 83, 130, 83));
        toastText = LUUI.Txt(rt, "Yazi", "", 40, LUUI.Cream, true);
        LUUI.Stretch(toastText.rectTransform, 96, 8, 96, 8);
        toastText.resizeTextForBestFit = true; toastText.resizeTextMinSize = 26; toastText.resizeTextMaxSize = 40;
        toastText.verticalOverflow = VerticalWrapMode.Truncate;
        toastGroup = LUUI.Group(bg.gameObject);
        toastGroup.alpha = 0;
        toastGroup.blocksRaycasts = false;
    }

    public static bool ToastSus;      // tanitim cekiminde bildirim cikmaz (LUTest)
    public void Toast(string msg, float seconds = 2.2f)
    {
        if (ToastSus) return;
        toastText.text = msg;
        toastUntil = Time.unscaledTime + seconds;
        toastGroup.transform.SetAsLastSibling();
        fader.transform.SetAsLastSibling();
    }

    static bool Tam(LUScreen s) => s != null && s.Visible && s.Group.alpha > 0.995f;

    void Update()
    {
        if (!hazir) return;
        LUCloud.Tick();
        LUAds.Pump();
#if UNITY_EDITOR
        DebugKeys();
#endif
        BackKey();
        // ekrani butunuyle kaplayan sayfa acikken arkadaki 3B dunya cizilmez (pil ve isi)
        if (LUDunya.I != null && Rozet != null) LUDunya.I.Ort(Tam(Map) || Tam(Dukkan) || Tam(Carsi) || Tam(Guide) || Tam(Rozet));
        if (toastGroup != null)
        {
            float target = Time.unscaledTime < toastUntil ? 1f : 0f;
            toastGroup.alpha = Mathf.MoveTowards(toastGroup.alpha, target, Time.unscaledDeltaTime * 5f);
        }
    }

#if UNITY_EDITOR
    // Test kisayollari (sadece Editor): F1 +1000 altin · F2 bolumu kazan · F3 gostergeyi doldur · F4 sonraki bolume atla · F5 bolumu kaybet
    void DebugKeys()
    {
        var k = UnityEngine.InputSystem.Keyboard.current;
        if (k == null) return;
        if (k.f1Key.wasPressedThisFrame) { LUSave.coins += 1000; LUSave.Save(); Toast("+1000 (test)"); }
        if (k.f2Key.wasPressedThisFrame && Board.Active && !Board.Busy)
        {
            Board.FinishDebug();   // gercek bitis: kalan hamleler patlar, sonra odul penceresi
        }
        // K: bolum sonu ekranlari turu (kayit yazmaz)
        if (k.kKey.wasPressedThisFrame && !touring) StartCoroutine(ResultTour());
        if (k.f3Key.wasPressedThisFrame && Board.Active) { Board.B.rotateMeter = Board.B.rotateMax; Hud.Refresh(); Toast("Gösterge dolu (test)"); }
        if (k.f5Key.wasPressedThisFrame && Board.Active && !Board.Busy) { Board.B.moves = 0; Board.InputEnabled = false; OnLevelEnded(false); }
        // F8: deneme modu - kayit dondurulur (bu Play boyunca hicbir sey yazilmaz), oyun sifirdan baslar
        if (k.f8Key.wasPressedThisFrame && !touring)
        {
            LUSave.Frozen = true;
            LUSave.level = LUSave.stars = LUSave.tasksDone = LUSave.winStreak = LUSave.tipsSeen = LUSave.mapLevel = 0; LUSave.coins = 200;
            for (int i = 0; i < LUSave.boosters.Length; i++) LUSave.boosters[i] = i < 3 ? 1 : 2;
            Menu.Refresh(); Toast("Deneme modu: kayıt yapılmaz");
        }
        if (k.f7Key.wasPressedThisFrame && !touring) StartCoroutine(Tour());
        if (k.hKey.wasPressedThisFrame && !touring) StartCoroutine(MapTour());
        // U: ana sayfa butun ekran oranlarinda (kayit yazmaz)
        if (k.uKey.wasPressedThisFrame && !touring) StartCoroutine(MenuTour());
        // T: hediye takvimi turu · Y: hediyede bir gun ilerle (ikisi de kayit yazmaz)
        if (k.tKey.wasPressedThisFrame && !touring) StartCoroutine(GiftTour());
        if (k.yKey.wasPressedThisFrame && !touring)
        {
            if (!LUSave.Frozen) { LUSave.Freeze(); }
            LUSave.giftDay = 0; Gift.Show(0.2f); Menu.Refresh();
        }
        if (touring && !giftTour && Gift.Visible) Gift.Hide(0);
        // R: odullu reklam teklifleri turu (kayit yazmaz)
        if (k.rKey.wasPressedThisFrame && !touring) StartCoroutine(AdTour());
        if (k.lKey.wasPressedThisFrame && !touring) StartCoroutine(LevelTour());
        // G: sirayla her yeni engelin tanitim bolumunu ac (kayit yapilmaz)
        if (k.gKey.wasPressedThisFrame && !touring)
        {
            int[] first = { LULevels.ChestFrom, LULevels.FabricFrom, LULevels.SamovarFrom, LULevels.PigeonFrom, LULevels.MillFrom, LULevels.SteamFrom, LULevels.BeltFrom, LULevels.GateFrom };
            if (!LUSave.Frozen) { LUSave.Freeze(); }
            LUSave.tipsSeen = 0x1FFFF; LUSave.winStreak = 0; LUSave.level = first[nextObstacle++ % first.Length] - 1;
            Card.CloseNow(); Result.Hide(0); if (Board.Active) { Hud.Hide(0); Board.End(); }
            StartLevel();
        }
        if (k.f9Key.wasPressedThisFrame && !touring) StartCoroutine(SizeTour());
        // N: haritada son bolumu gecilmis say ve canlandirmayi izle (kayit yapilmaz); bolge sonunda bulutlar dagilir
        if (k.nKey.wasPressedThisFrame && !touring)
        {
            LUSave.Frozen = true; LUSave.mapLevel = LUSave.level; LUSave.level = Mathf.Min(LUSave.level + 1, LULevels.Total); LUSave.stars++;
            Map.Show(0);
        }
        if (k.f10Key.wasPressedThisFrame && !touring) StartCoroutine(BigNumberTour());
        if (k.f11Key.wasPressedThisFrame && !touring) StartCoroutine(YeniTur());   // 1.1 ekranlari: Build/ekranlar/y_*.png
        if (k.f4Key.wasPressedThisFrame) { LUSave.level = Mathf.Min(LUSave.level + 1, LULevels.Total); LUSave.Save(); Menu.Refresh(); Toast("Bölüm " + (LUSave.level + 1) + " (test)"); }
    }

    // F7: butun ekranlari gezip tam cozunurlukte goruntu alir (Build/ekranlar/)
    IEnumerator MenuTour()
    {
        touring = true; Touring = true; LUSave.Freeze();
        int l = LUSave.level; LUSave.level = 9; Menu.Show(0); Menu.Refresh();
        foreach (var s in new[] { new Vector2Int(1080, 2520), new Vector2Int(1080, 2340), new Vector2Int(1080, 1920), new Vector2Int(1200, 1920), new Vector2Int(1600, 2560), new Vector2Int(1668, 2388), new Vector2Int(1536, 2048), new Vector2Int(1812, 2176) })
        {
            // ekran boyutu degisince Menu.Refresh cagrilmadan da duzelmeli
            UnityEditor.PlayModeWindow.SetCustomRenderingResolution((uint)s.x, (uint)s.y, "LU test");
            yield return new WaitForSecondsRealtime(0.8f); yield return Shot("m_" + s.x + "x" + s.y);
        }
        UnityEditor.PlayModeWindow.SetCustomRenderingResolution(1080, 2340, "LU test");
        LUSave.level = l; LUSave.Thaw(); Menu.Refresh(); touring = false; Touring = false; LUAudio.WriteLog(); Toast("Ana sayfa turu bitti");
    }

    IEnumerator ResultTour()
    {
        touring = true; Touring = true; LUSave.Freeze();
        int l = LUSave.level, co = LUSave.coins, ws = LUSave.winStreak, tp = LUSave.tipsSeen, mp = LUSave.mapLevel, ch = LUSave.chest, st = LUSave.stars;
        var bo = (int[])LUSave.boosters.Clone(); string lang = LUSave.lang;
        LUSave.tipsSeen = -1;
        foreach (var s in new[] { new Vector2Int(1080, 2340), new Vector2Int(1080, 1920), new Vector2Int(1536, 2048) })
        {
            UnityEditor.PlayModeWindow.SetCustomRenderingResolution((uint)s.x, (uint)s.y, "LU test"); yield return new WaitForSecondsRealtime(1f);
            string p = "k" + s.x + "x" + s.y + "_";
            LUSave.level = LUSave.mapLevel = 15; LUSave.coins = 1250; LUSave.winStreak = 3; LUSave.chest = 2; LUSave.stars = 0;
            Menu.Show(0); StartPanel.Open(18); yield return Shot(p + "0baslangic"); StartPanel.Hide(0);
            StartLevel(); yield return new WaitForSecondsRealtime(2.4f);
            Board.B.moves = 0; Board.InputEnabled = false; OnLevelEnded(false); yield return Shot(p + "1kaybetti"); Result.Hide(0);
            LUBonus.UseMovesDebug(); LUSave.coins = 320; LUSave.winStreak = 0;
            foreach (var g in Board.B.goals) g.done = g.need - (g == Board.B.goals[0] ? 1 : 0); Result.OpenLose(); yield return Shot(p + "2azkaldi");
            Result.CoinDebug(); yield return Shot(p + "2b_carsi"); LUIAP.Buy(System.Array.Find(LUIAP.Items, x => x.id == "lu_coins_small")); yield return new WaitForSecondsRealtime(1.5f);
            Carsi.CloseDebug(); yield return Shot(p + "2c_donus"); Result.CoinDebug(); yield return new WaitForSecondsRealtime(0.6f);
            Debug.Assert(Board.B.moves == 5 && LUSave.coins == 320 + LUEkonomi.PackSmall - 500 && !Result.Visible && !Carsi.Visible, "Carsi'dan donus: hamle " + Board.B.moves + " altin " + LUSave.coins);
            Board.B.moves = 12; LUSave.coins = 1250; Board.InputEnabled = true;
            if (s.y == 2340)
            {
                Board.FinishDebug();
                for (int i = 0; i < 16; i++) { ScreenCapture.CaptureScreenshot(System.IO.Path.Combine(Application.dataPath, "../Build/ekranlar/k_solen" + i.ToString("00") + ".png")); yield return new WaitForSecondsRealtime(0.45f); }
                for (float t = 0; t < 14f && !Result.Visible; t += Time.unscaledDeltaTime) yield return null;
            }
            else { Board.InputEnabled = false; OnLevelEnded(true); }
            yield return new WaitForSecondsRealtime(2.2f); yield return Shot(p + "3kazandi"); Result.Hide(0);
            LUSave.chest = 5; LUSave.stars = 60; OnLevelEnded(true); yield return new WaitForSecondsRealtime(4.8f); yield return Shot(p + "4sandik");
            Result.TakeDebug(); yield return new WaitForSecondsRealtime(1.2f); yield return Shot(p + "5sandik_sonra"); Result.Hide(0);
            if (s.y == 2340)
            {
                LUSave.lang = "en"; RebuildScreens(); yield return new WaitForSecondsRealtime(1f); LUSave.winStreak = 3; LUSave.coins = 1250; LUBonus.AttemptStarted();
                foreach (var g in Board.B.goals) g.done = 0; Result.OpenLose(); yield return Shot(p + "6en"); Result.Hide(0); LUSave.lang = lang; RebuildScreens(); yield return new WaitForSecondsRealtime(1f);
            }
            Hud.Hide(0); Board.End();
        }
        UnityEditor.PlayModeWindow.SetCustomRenderingResolution(1080, 2340, "LU test");
        LUSave.level = l; LUSave.coins = co; LUSave.winStreak = ws; LUSave.tipsSeen = tp; LUSave.mapLevel = mp; LUSave.chest = ch; LUSave.stars = st; bo.CopyTo(LUSave.boosters, 0);
        LUBonus.AttemptEnded(); LUSave.Thaw(); Menu.Show(0); Menu.Refresh(); touring = false; Touring = false; Toast("Bölüm sonu turu bitti");
    }

    IEnumerator AdTour()
    {
        touring = true; Touring = true; LUSave.Freeze();
        int l = LUSave.level, co = LUSave.coins, ws = LUSave.winStreak, tp = LUSave.tipsSeen, ad = LUSave.adDay, ab = LUSave.adBoosters, ac = LUSave.adCoins, mp = LUSave.mapLevel;
        var bo = (int[])LUSave.boosters.Clone(); string lang = LUSave.lang;
        var log = new System.Text.StringBuilder();
        void Say(string s) => log.AppendLine(s + " | altin " + LUSave.coins + " seri " + LUSave.winStreak + " guc " + string.Join(",", LUSave.boosters) + " gunluk " + LUSave.adBoosters + "/" + LUSave.adCoins);
        var ad4 = new WaitForSecondsRealtime(3.4f);
        LUSave.level = LUSave.mapLevel = 9; LUSave.coins = 500; LUSave.winStreak = 3; LUSave.tipsSeen = -1; LUSave.adDay = 0;
        for (int i = 0; i < 6; i++) LUSave.boosters[i] = 0;
        LUBonus.AttemptEnded(); Say("basla");
        StartPanel.Open(10); StartPanel.ToggleDebug(0); yield return Shot("r01_baslangic_teklif");
        Card.PressDebug(true); yield return ad4; Say("oklava alindi"); yield return Shot("r02_baslangic_secili");
        StartPanel.ToggleDebug(1); Say("ikinci teklif cikmamali, Carsi acilmali: kart " + Card.Visible + " carsi " + Carsi.Visible); yield return Shot("r03_hak_bitti"); Carsi.CloseDebug();
        StartPanel.Hide(0); LUBonus.AttemptEnded(); StartLevel(); yield return new WaitForSecondsRealtime(3f);
        Hud.BoosterDebug(0); yield return Shot("r04_bolum_teklif"); Card.PressDebug(false); Say("vazgec"); yield return new WaitForSecondsRealtime(0.4f);
        Hud.BoosterDebug(0); Card.PressDebug(true); yield return ad4; Say("tokmak alindi"); yield return Shot("r05_bolum_tokmak");
        Hud.BoosterDebug(1); Say("kepce yok: carsi " + Carsi.Visible + " tahta kapali " + !Board.InputEnabled); yield return Shot("r05b_bolum_carsi"); LUSave.coins -= 450; LUSave.boosters[1] += 3; Carsi.CloseDebug(); yield return new WaitForSecondsRealtime(0.4f); Say("carsidan donus: tahta acik " + Board.InputEnabled); LUSave.coins += 450; LUSave.boosters[1] = 0; Hud.Refresh();
        for (int i = 0; i < 3; i++)
        {
            Board.B.moves = 0; Board.InputEnabled = false; OnLevelEnded(false); yield return Shot("r06_kaybetti_" + (i + 1));
            if (i < 2) { Result.AdDebug(); yield return ad4; Say("+5 hamle: " + Board.B.moves); }
        }
        Result.AdDebug(); Say("3. reklam yok: hamle " + Board.B.moves);
        Result.Leave(true); yield return Shot("r07_seri"); Card.PressDebug(true); yield return ad4; yield return new WaitForSecondsRealtime(1.2f); Say("seri korundu"); yield return Shot("r08_seri_sonrasi");
        StartPanel.Hide(0); StartLevel(); yield return new WaitForSecondsRealtime(3f);
        Board.B.moves = 0; Board.InputEnabled = false; OnLevelEnded(false); Result.Leave(false); yield return new WaitForSecondsRealtime(0.5f);
        Card.PressDebug(false); yield return new WaitForSecondsRealtime(1.2f); Say("seri birakildi");
        Carsi.Show(0); yield return Shot("r09_carsi");
        for (int i = 0; i < 4; i++) { Carsi.WatchFree(); yield return ad4; Say("bedava altin " + (i + 1)); }
        yield return Shot("r10_carsi_bitti"); Carsi.Hide(0);
        LUSave.lang = "en"; RebuildScreens(); yield return new WaitForSecondsRealtime(1f);
        LUSave.adDay = 0; LUSave.winStreak = 3; LUBonus.AttemptEnded(); LUSave.boosters[2] = 0;
        LUBonus.OfferBooster(2, () => { }); yield return Shot("r11_en_guc"); Card.CloseNow(); yield return new WaitForSecondsRealtime(0.3f);
        LUBonus.OfferStreak(_ => { }); yield return Shot("r12_en_seri"); Card.CloseNow(); Carsi.Show(0); yield return Shot("r13_en_carsi"); Carsi.Hide(0);
        LUSave.lang = lang; RebuildScreens(); yield return new WaitForSecondsRealtime(1f);
        System.IO.File.WriteAllText(System.IO.Path.Combine(Application.dataPath, "../Build/ekranlar/r_sonuc.txt"), log.ToString());
        LUSave.level = l; LUSave.coins = co; LUSave.winStreak = ws; LUSave.tipsSeen = tp; LUSave.adDay = ad; LUSave.adBoosters = ab; LUSave.adCoins = ac; LUSave.mapLevel = mp; bo.CopyTo(LUSave.boosters, 0);
        LUBonus.AttemptEnded(); LUSave.Thaw(); Menu.Show(0); Menu.Refresh(); touring = false; Touring = false; Toast("Reklam turu bitti");
    }

    bool touring, giftTour; int nextObstacle;
    IEnumerator GiftTour()
    {
        touring = true; Touring = true; giftTour = true; LUSave.Freeze();
        int gd = LUSave.giftDay, gc = LUSave.giftCount, co = LUSave.coins; var bo = (int[])LUSave.boosters.Clone(); string lang = LUSave.lang;
        foreach (int n in new[] { 0, 9, 13, 29 })
        {
            LUSave.giftDay = 0; LUSave.giftCount = n; Menu.Refresh(); Gift.Show(0); yield return Shot("g" + n.ToString("00") + "_1");
            Gift.ClaimDebug(); yield return new WaitForSecondsRealtime(0.25f);
            ScreenCapture.CaptureScreenshot(System.IO.Path.Combine(Application.dataPath, "../Build/ekranlar/g" + n.ToString("00") + "_2.png"));
            yield return Shot("g" + n.ToString("00") + "_3"); Gift.Hide(0);
        }
        LUSave.giftDay = 0; LUSave.giftCount = 3; Menu.Show(0); Menu.Refresh(); yield return Shot("g_menu");
        LUSave.lang = "en"; RebuildScreens(); yield return new WaitForSecondsRealtime(1f); Gift.Show(0); yield return Shot("g_en"); Gift.Hide(0); LUSave.lang = lang; RebuildScreens(); yield return new WaitForSecondsRealtime(1f);
        foreach (var s in new[] { new Vector2Int(1080, 1920), new Vector2Int(1536, 2048) })
        {
            UnityEditor.PlayModeWindow.SetCustomRenderingResolution((uint)s.x, (uint)s.y, "LU test"); yield return new WaitForSecondsRealtime(1f);
            Gift.Show(0); yield return Shot("g_" + s.x + "x" + s.y); Gift.Hide(0);
        }
        UnityEditor.PlayModeWindow.SetCustomRenderingResolution(1080, 2340, "LU test");
        LUSave.giftDay = gd; LUSave.giftCount = gc; LUSave.coins = co; bo.CopyTo(LUSave.boosters, 0);
        LUSave.Thaw(); Menu.Refresh(); touring = false; Touring = false; giftTour = false; LUAudio.WriteLog(); Toast("Hediye turu bitti");
    }
    // 1.1 ekranlari: Gunun Tepsisi, Cevirme Senligi, Nisanlar, ana sayfa yan dugmeleri, Ayarlar; dort dil + buyuk yazi + uc ekran olcusu
    IEnumerator YeniTur()
    {
        touring = true; Touring = true; LUSave.Freeze(); string lang = LUSave.lang; bool big = LUSave.bigText; int lv = LUSave.level; var bo = (int[])LUSave.boosters.Clone();
        LUSave.level = Mathf.Max(40, lv); LUSave.dayStreak = 4; LUSave.dayWon = LUGunData.Today - 1; LUSave.dayBest = 4; LUSave.stSpin = 25; LUSave.stSpecial = 84; LUSave.stBake = 18;
        LUSenlikData.Spun(187); LUSave.festTaken = 1;
        foreach (var d in new[] { "tr", "en", "de", "fr" })
            for (int b = 0; b < (d == "tr" || d == "de" ? 2 : 1); b++)
            {
                LUSave.lang = d; LUSave.bigText = b == 1; RebuildScreens(); yield return new WaitForSecondsRealtime(1f); string p = "y_" + d + (b == 1 ? "B" : "") + "_";
                yield return Shot(p + "ana"); Gunluk.Ac(); yield return Shot(p + "gun"); Gunluk.Hide(0);
                int co = LUSave.coins; LUSave.dayStreak = 6; Gunluk.Kazandi(LUGunData.Win()); yield return Shot(p + "kazan"); Gunluk.Hide(0);
                Gunluk.Ac(); yield return Shot(p + "yarin"); Gunluk.Hide(0); LUSave.coins = co; LUSave.dayStreak = 4; LUSave.dayWon = LUGunData.Today - 1;
                Senlik.Show(0); yield return Shot(p + "senlik"); Senlik.Hide(0); Rozet.Show(0); yield return Shot(p + "nisan"); Rozet.Hide(0);
                Settings.Open(false); yield return Shot(p + "ayar"); Settings.Hide(0);
            }
        LUSave.lang = lang; LUSave.bigText = big; RebuildScreens(); yield return new WaitForSecondsRealtime(1f);
        foreach (var s in new[] { new Vector2Int(1080, 1920), new Vector2Int(1536, 2048) })
        {
            UnityEditor.PlayModeWindow.SetCustomRenderingResolution((uint)s.x, (uint)s.y, "LU test"); yield return new WaitForSecondsRealtime(1f); string p = "y_" + s.x + "_";
            yield return Shot(p + "ana"); Gunluk.Ac(); yield return Shot(p + "gun"); Gunluk.Hide(0); Senlik.Show(0); yield return Shot(p + "senlik"); Senlik.Hide(0); Rozet.Show(0); yield return Shot(p + "nisan"); Rozet.Hide(0);
            Settings.Open(false); yield return Shot(p + "ayar"); Settings.Hide(0);
        }
        UnityEditor.PlayModeWindow.SetCustomRenderingResolution(1080, 2340, "LU test"); LUSave.level = lv; bo.CopyTo(LUSave.boosters, 0); LUSave.EkOku(); LUSave.Thaw(); touring = false; Touring = false; Menu.Refresh(); Toast("Ekran turu bitti");
    }

    IEnumerator Shot(string name)
    {
        yield return new WaitForSecondsRealtime(0.9f);
        string dir = System.IO.Path.Combine(Application.dataPath, "../Build/ekranlar");
        System.IO.Directory.CreateDirectory(dir);
        ScreenCapture.CaptureScreenshot(System.IO.Path.Combine(dir, name + ".png"));
        yield return new WaitForSecondsRealtime(0.4f);
    }

    // L: secilmis bolumlerin acilis goruntusu (kayit yapilmaz)
    IEnumerator LevelTour()
    {
        touring = true; Touring = true; LUSave.Freeze();
        int l = LUSave.level, ws = LUSave.winStreak; LUSave.winStreak = 0;
        int tp = LUSave.tipsSeen;
        foreach (int lv in new[] { 97, 37, 61, 133, 181, 229, 289, 349, 299, 420, 463, 475, 500 })
        {
            LUSave.tipsSeen = lv == 97 || lv == 289 ? 0x1FFFF : -1;
            LUSave.level = lv - 1; StartLevel(); yield return new WaitForSecondsRealtime(2f);
            if (LUSave.tipsSeen != -1) { yield return Shot("L" + lv.ToString("000") + "_kart"); Card.CloseNow(); yield return new WaitForSecondsRealtime(0.3f); }
            yield return Shot("L" + lv.ToString("000"));
            // birkac hamle kendiliginden oynansin: engellerin hareketi gorulsun
            for (int m = 0; m < (lv == 97 ? 9 : 5) && Board.Active; m++)
            {
                if (m == 0) foreach (var cl in Board.B.c) if (cl.obs == LUObs.Samovar) cl.timer = 1;   // tasma canlandirmasi gorulsun
                var mv = Board.B.HintMove(); if (mv == null) break;
                Board.TryMove(mv[0], mv[1]);
                yield return new WaitForSecondsRealtime(0.3f);
                for (float w = 0; w < 8f && Board.Busy; w += Time.unscaledDeltaTime) yield return null;
                if (lv == 97 && m < 2) yield return Shot("L097_m" + m);
            }
            yield return Shot("L" + lv.ToString("000") + "_5");
            // cevirme ve geri alma da engellerle denensin
            if (Board.Active && Board.B.rotateMax > 0)
            {
                Board.B.rotateMeter = Board.B.rotateMax; Board.Rotate(lv % 2 == 0);
                yield return new WaitForSecondsRealtime(0.8f);
                for (float w = 0; w < 10f && Board.Busy; w += Time.unscaledDeltaTime) yield return null;
                yield return Shot("L" + lv.ToString("000") + "_cevir");
                if (Board.Active && Board.CanUndo) { Board.Undo(); yield return new WaitForSecondsRealtime(0.3f); }
            }
            Result.Hide(0); Hud.Hide(0); Board.End(); Menu.Show(0); yield return new WaitForSecondsRealtime(0.4f);
        }
        LUSave.tipsSeen = tp;
        LUSave.level = l; LUSave.winStreak = ws; LUSave.Thaw(); Menu.Refresh();
        touring = false; Touring = false; LUAudio.WriteLog(); Toast("Bölüm turu bitti");
    }

    IEnumerator MapTour()
    {
        touring = true; Touring = true; LUSave.Freeze();
        int l = LUSave.level, ml = LUSave.mapLevel, st = LUSave.stars, ta = LUSave.tasksDone;
        LUSave.level = LUSave.mapLevel = 4; LUSave.tasksDone = 2; LUSave.stars = 2; Map.Show(0); yield return Shot("h1_bolge1");
        Map.ScrollDebug(1f); yield return Shot("h2_bulut"); Map.ScrollDebug(0f); yield return Shot("h3_bas");
        LUSave.level = LUSave.mapLevel = 17; LUSave.tasksDone = 9; LUSave.stars = 0; Map.Show(0); yield return Shot("h4_bolge2");
        Map.ScrollDebug(0.62f); yield return Shot("h5_oda");
        LUSave.level = 24; LUSave.mapLevel = 23; LUSave.tasksDone = 12; Map.Show(0);
        for (int i = 0; i < 20; i++) { yield return new WaitForSecondsRealtime(0.6f); ScreenCapture.CaptureScreenshot(System.IO.Path.Combine(Application.dataPath, "../Build/ekranlar/h6_acilis" + i.ToString("00") + ".png")); }
        LUSave.level = 6; LUSave.mapLevel = 5; LUSave.tasksDone = 3; Map.Show(0); yield return new WaitForSecondsRealtime(1.05f);
        for (int i = 0; i < 14; i++) { ScreenCapture.CaptureScreenshot(System.IO.Path.Combine(Application.dataPath, "../Build/ekranlar/h8_yuru" + i.ToString("00") + ".png")); yield return new WaitForSecondsRealtime(0.09f); }
        // bolge sinirlari (yolun birlestigi yer ekranin ortasinda) ve her turun isigi
        for (int a = 1; a < 9; a++) { LUSave.level = LUSave.mapLevel = a * 12 + 6; LUSave.tasksDone = LUDukkanData.DoneBy(a * 12); Map.Show(0); Map.SeamDebug(a); yield return Shot("h7_ek" + a); }
        foreach (int lv in new[] { 102, 198, 210, 294, 390, 480, 490, 499, 500 }) { LUSave.level = LUSave.mapLevel = lv; LUSave.tasksDone = LUDukkanData.DoneBy(lv); Map.Show(0); yield return Shot("h9_" + lv); }
        Map.ScrollDebug(1f); yield return Shot("h9_son"); Menu.Refresh(); Map.Hide(0); yield return Shot("h9_menu500");
        LUSave.level = 500; LUSave.mapLevel = 499; Map.Show(0); yield return new WaitForSecondsRealtime(2.2f); yield return Shot("h9_bitis");
        LUSave.level = l; LUSave.mapLevel = ml; LUSave.stars = st; LUSave.tasksDone = ta; LUSave.Thaw();
        Map.Hide(0); Menu.Refresh(); touring = false; Touring = false; LUAudio.WriteLog(); Toast("Harita turu bitti");
    }

    // F10: cok buyuk para/yildiz/guclendirici sayilariyla tasma kontrolu (kayit yapilmaz)
    IEnumerator BigNumberTour()
    {
        touring = true; Touring = true; LUSave.Freeze();
        int l = LUSave.level, co = LUSave.coins, st = LUSave.stars, ws = LUSave.winStreak;
        var bo = (int[])LUSave.boosters.Clone();
        int[] coins = { 385, 12345, 987654, 123456789 }, stars = { 1, 12, 128, 1250 };
        for (int i = 0; i < coins.Length; i++)
        {
            LUSave.coins = coins[i]; LUSave.stars = stars[i]; LUSave.winStreak = stars[i]; LUSave.level = stars[i] + 3;
            for (int b = 0; b < bo.Length; b++) LUSave.boosters[b] = stars[i];
            string p = "t" + i + "_";
            Menu.Show(0); Menu.Refresh(); yield return Shot(p + "1menu");
            Dukkan.Show(0); yield return Shot(p + "2dukkan"); Dukkan.Hide(0);
            Carsi.Show(0); yield return Shot(p + "3carsi"); Carsi.Hide(0);
            StartPanel.Open(LUSave.level + 1); yield return Shot(p + "4baslangic"); StartPanel.Hide(0);
            StartLevel(); yield return new WaitForSecondsRealtime(2f); Hud.CloseTipDebug(); yield return Shot(p + "5oyun");
            Hud.Hide(0); Board.End();
        }
        bo.CopyTo(LUSave.boosters, 0);
        LUSave.level = l; LUSave.coins = co; LUSave.stars = st; LUSave.winStreak = ws;
        LUSave.Thaw(); Menu.Show(0); Menu.Refresh();
        touring = false; Touring = false; Toast("Taşma turu bitti");
    }

    // F9: ana ekranlari farkli telefon/tablet oranlarinda ceker (kayit yapilmaz)
    IEnumerator SizeTour()
    {
        touring = true; Touring = true; LUSave.Freeze();
        int mapWas = LUSave.mapLevel, l = LUSave.level, tp = LUSave.tipsSeen, co = LUSave.coins, st = LUSave.stars, ta = LUSave.tasksDone, ws = LUSave.winStreak;
        var sizes = new[] { new Vector2Int(1080, 1920), new Vector2Int(1080, 2520), new Vector2Int(1536, 2048) };
        foreach (var s in sizes)
        {
            UnityEditor.PlayModeWindow.SetCustomRenderingResolution((uint)s.x, (uint)s.y, "LU test");
            yield return new WaitForSecondsRealtime(1.2f);
            string p = "s" + s.x + "x" + s.y + "_";
            LUSave.tasksDone = 3; LUSave.stars = 5; LUSave.coins = 1250; LUSave.winStreak = 2; LUSave.level = 9; LUSave.tipsSeen = 0;
            Menu.Show(0); Menu.Refresh(); yield return Shot(p + "01menu");
            StartPanel.Open(16); yield return Shot(p + "02baslangic"); StartPanel.Hide(0);
            Carsi.Show(0); yield return Shot(p + "03carsi"); Carsi.Hide(0);
            Dukkan.Show(0); yield return Shot(p + "04dukkan"); Dukkan.Hide(0);
            { int lv0 = LUSave.level, mp0 = LUSave.mapLevel; LUSave.level = LUSave.mapLevel = 77; Map.Show(0); yield return Shot(p + "11harita"); LUSave.level = lv0; LUSave.mapLevel = mp0; Map.Hide(0); }
            Settings.Open(false); yield return Shot(p + "05ayarlar"); Settings.Hide(0);
            Guide.Show(0); yield return Shot(p + "06rehber"); Guide.Hide(0);
            Card.Open(new List<LUCard.Page> { new LUCard.Page { title = LULoc.T("info.welcome"), text = LULoc.T("info.welcome.d"), guy = "sunum" }, LUCard.Page.Of(LUInfo.Match) }); yield return Shot(p + "06b_hosgeldin"); Card.CloseNow(); yield return new WaitForSecondsRealtime(0.3f);
            Card.Open(new LUCard.Page { title = LULoc.T("info.shop"), text = LULoc.T("info.shop.d"), guy = "yildiz", button = LULoc.T("win.repair") }); yield return Shot(p + "06c_ilkyildiz"); Card.CloseNow(); yield return new WaitForSecondsRealtime(0.3f);
            LUSave.level = 3; StartLevel(); yield return new WaitForSecondsRealtime(2.2f); yield return Shot(p + "07kart");
            Hud.CloseTipDebug(); Board.B.rotateMeter = Board.B.rotateMax; Hud.Refresh(); Hud.ShowRotatePopupDebug(); yield return Shot(p + "08tahta");
            foreach (var g in Board.B.goals) g.done = g.need; Board.InputEnabled = false; OnLevelEnded(true); yield return new WaitForSecondsRealtime(1.5f); yield return Shot(p + "09kazandi"); Result.Hide(0);
            Hud.Hide(0); Board.End(); LUSave.level = 15; StartLevel(); yield return new WaitForSecondsRealtime(2.2f); Hud.CloseTipDebug();
            Board.B.moves = 0; Board.InputEnabled = false; OnLevelEnded(false); yield return Shot(p + "10kaybetti"); Result.Hide(0);
            foreach (var g in Board.B.goals) g.done = g.need - (g == Board.B.goals[0] ? 1 : 0); Result.OpenLose(); yield return Shot(p + "10b_azkaldi"); Result.Hide(0);
            Hud.Hide(0); Board.End(); Menu.Show(0); yield return new WaitForSecondsRealtime(0.5f);
        }
        UnityEditor.PlayModeWindow.SetCustomRenderingResolution(1080, 2340, "LU test");
        LUSave.level = l; LUSave.mapLevel = mapWas; LUSave.tipsSeen = tp; LUSave.coins = co; LUSave.stars = st; LUSave.tasksDone = ta; LUSave.winStreak = ws;
        LUSave.Thaw(); Menu.Refresh();
        touring = false; Touring = false; Toast("Boyut turu bitti");
    }

    IEnumerator Tour()
    {
        touring = true; Touring = true;
        LUSave.Freeze();
        int saveLevel = LUSave.level, saveTips = LUSave.tipsSeen, saveCoins = LUSave.coins, saveStars = LUSave.stars, saveTasks = LUSave.tasksDone, saveStreak = LUSave.winStreak;
        string lang = LUSave.lang;
        yield return Shot("01_menu");
        LUSave.tasksDone = 3; LUSave.stars = 5; LUSave.coins = 1250; LUSave.winStreak = 2; LUSave.level = 9; Menu.Refresh(); yield return Shot("01b_menu_dolu");
        LUSave.tasksDone = 46; Menu.Refresh(); yield return Shot("01c_menu_saray");
        LUSave.tasksDone = saveTasks; LUSave.stars = saveStars; LUSave.coins = saveCoins; LUSave.winStreak = saveStreak; LUSave.level = saveLevel; Menu.Refresh();
        StartPanel.Open(LUSave.level + 1); yield return Shot("02_baslangic"); StartPanel.Hide(0);
        Carsi.Show(0); yield return Shot("03_carsi"); Carsi.Hide(0);
        Dukkan.Show(0); yield return Shot("04_dukkan"); Dukkan.Hide(0);
        { int td = LUSave.tasksDone; LUSave.tasksDone = 5; Dukkan.Show(0); yield return Shot("04b_dukkan_dolu"); Dukkan.Hide(0); LUSave.tasksDone = 2; Dukkan.Show(0); yield return Shot("04c_dukkan_iki"); Dukkan.Hide(0); LUSave.tasksDone = 6; Dukkan.Show(0); yield return Shot("04d_vitrin_bos"); Dukkan.Hide(0); LUSave.tasksDone = 9; Dukkan.Show(0); yield return Shot("04e_vitrin_uc"); Dukkan.Hide(0); LUSave.tasksDone = 11; Dukkan.Show(0); yield return Shot("04f_vitrin_bes"); Dukkan.Hide(0); LUSave.tasksDone = 17; Dukkan.Show(0); yield return Shot("04g_bolge3"); Dukkan.Hide(0); LUSave.tasksDone = 23; Dukkan.Show(0); yield return Shot("04g_bolge4"); Dukkan.Hide(0); LUSave.tasksDone = 29; Dukkan.Show(0); yield return Shot("04g_bolge5"); Dukkan.Hide(0); LUSave.tasksDone = 35; Dukkan.Show(0); yield return Shot("04g_bolge6"); Dukkan.Hide(0); LUSave.tasksDone = 41; Dukkan.Show(0); yield return Shot("04g_bolge7"); Dukkan.Hide(0); LUSave.tasksDone = 47; Dukkan.Show(0); yield return Shot("04g_bolge8"); Dukkan.Hide(0);
          var bo = (int[])LUSave.boosters.Clone(); int sc = LUSave.coins, ss = LUSave.stars;
          for (int a = 0; a < LUDukkanData.AreaCount; a++) { LUSave.tasksDone = a * LUDukkanData.TasksPerArea + 5; LUSave.stars = 30; Dukkan.Show(0); Dukkan.TapNextDebug(); if (a == 2) yield return Shot("04i_yildizlar"); yield return new WaitForSecondsRealtime(0.8f); yield return Shot("04h_bitti" + (a + 1)); if (a == 1 || a == 7) { Dukkan.TapNextDebug(); yield return Shot("04j_devam" + (a + 1)); } Dukkan.Hide(0); }
          bo.CopyTo(LUSave.boosters, 0); LUSave.coins = sc; LUSave.stars = ss; LUSave.tasksDone = td; }
        Settings.Open(false); yield return Shot("05_ayarlar"); Settings.Hide(0);
        Guide.Show(0); yield return Shot("06_rehber1"); Guide.ScrollTo(0.5f); yield return Shot("06_rehber2"); Guide.ScrollTo(0f); yield return Shot("06_rehber3"); Guide.Hide(0);
        Carsi.Show(0); Carsi.ScrollTo(0f); yield return Shot("03b_carsi_alt"); Carsi.Hide(0);
        StartPanel.Open(16); StartPanel.ToggleDebug(1); yield return Shot("02b_baslangic"); StartPanel.Hide(0);
        int[] levels = { 1, 3, 4, 5, 6, 8, 12, 15, 25, 40, 77 };
        LUSave.tipsSeen = 0;
        int idx = 0;
        foreach (int lv in levels)
        {
            idx++;
            LUSave.level = lv - 1;
            StartLevel();
            yield return new WaitForSecondsRealtime(2.2f);
            yield return Shot($"1{idx:00}_bolum{lv}_ipucu");
            Hud.CloseTipDebug();
            yield return Shot($"1{idx:00}_bolum{lv}");
            if (lv == 4) { Board.B.rotateMeter = Board.B.rotateMax; Hud.Refresh(); Hud.ShowRotatePopupDebug(); yield return Shot("1xx_cevir"); }
            if (lv == 5) { Settings.Open(true); yield return Shot("1xx_oyun_ayar"); Settings.Hide(0); Hud.AskQuit(); yield return Shot("1xx_cikis"); }
            if (lv == 6) { foreach (var g in Board.B.goals) g.done = g.need; Board.InputEnabled = false; OnLevelEnded(true); yield return Shot("1xx_kazandi"); Result.Hide(0); }
            if (lv == 8) { Board.B.moves = 0; Board.InputEnabled = false; OnLevelEnded(false); yield return Shot("1xx_kaybetti"); Result.Hide(0); }
            Hud.Hide(0); Board.End(); Menu.Show(0);
            yield return new WaitForSecondsRealtime(0.6f);
        }
        LUSave.lang = "en"; RebuildScreens(); yield return new WaitForSecondsRealtime(0.5f);
        yield return Shot("90_menu_en");
        StartPanel.Open(LUSave.level + 1); yield return Shot("91_baslangic_en"); StartPanel.Hide(0);
        Carsi.Show(0); yield return Shot("92_carsi_en"); Carsi.Hide(0);
        Dukkan.Show(0); yield return Shot("93_dukkan_en"); Dukkan.Celebrate(7); yield return new WaitForSecondsRealtime(0.8f); yield return Shot("94_bitti_en"); Dukkan.Hide(0);
        LUSave.lang = lang; RebuildScreens();
        LUSave.level = saveLevel; LUSave.tipsSeen = saveTips; LUSave.coins = saveCoins; LUSave.stars = saveStars; LUSave.tasksDone = saveTasks; LUSave.winStreak = saveStreak;
        LUSave.Thaw();
        LUSave.Save(); Menu.Refresh();
        touring = false; Touring = false;
        Toast("Tur bitti");
    }
#endif

    // Android geri tusu (Editor'de Esc): en ustteki pencere kapanir; oyunda cikis sorusu, ana sayfada oyundan cikis
    void BackKey()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        if (!LUGeriTusu.Al()) return;
#else
        var k = UnityEngine.InputSystem.Keyboard.current;
        if (k == null || !k.escapeKey.wasPressedThisFrame) return;
#endif
        if (busy || LUAds.Busy || Menu == null || Touring) return;
        LUScreen[] order = { Card, Guide, Settings, Carsi, StartPanel, Gunluk, Senlik, Rozet, Gift, Dukkan, Map, Result, Hud, Menu };
        foreach (var s in order)
            if (s != null && s.Visible) { if (s.Back()) { LUAudio.Click(); return; } }
    }

    public static void QuitApp()
    {
        LUSave.Save();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    public void FadeThrough(Action mid, float outTime = 0.3f, float inTime = 0.4f)
    {
        if (busy) return;
        StartCoroutine(FadeCo(mid, outTime, inTime));
    }

    IEnumerator FadeCo(Action mid, float outTime, float inTime)
    {
        busy = true;
        fader.blocksRaycasts = true;
        fader.transform.SetAsLastSibling();
        yield return LUUI.Fade(fader, 1f, outTime);
        mid?.Invoke();
        yield return null;
        yield return LUUI.Fade(fader, 0f, inTime);
        fader.blocksRaycasts = false;
        busy = false;
    }

    // ---------- Akis ----------

    List<LUSpecial> pendingBoosters;

    // ana sayfadaki Oyna: once baslangic penceresi
    public void OpenStart()
    {
        if (LUSave.level >= LULevels.Total) { Toast(LULoc.T("menu.allDone")); return; }   // butun bolumler gecildi
        StartPanel.Open(LUSave.level + 1);
    }

    public void StartLevel(List<LUSpecial> boosters = null) { LUGunData.Playing = false; Launch(boosters); }

    // Gunun Tepsisi: bolum ilerlemesine dokunmayan ayri tepsi (LUGunluk)
    public void StartDaily() { LUGunData.Playing = true; Launch(null); }
    public void EndDaily()
    {
        LUGunData.Playing = false; LUBonus.AttemptEnded();
        LUAds.MaybeInterstitial(() => FadeThrough(() => { Result.Hide(0); Hud.Hide(0); Board.End(); Menu.Show(0); LUAudio.Music("muzik_anasayfa"); }));
    }

    void Launch(List<LUSpecial> boosters)
    {
        pendingBoosters = boosters;
        FadeThrough(() =>
        {
            Map.Hide(0);
            Menu.Hide(0);
            Result.Hide(0);
            BeginLevel();
        }, 0.3f, 0.45f);
    }

    void BeginLevel()
    {
        bool gun = LUGunData.Playing;
        int number = gun ? LUGunData.Map : LUSave.level + 1;
        LUBonus.AttemptStarted();
        var def = LULevels.Get(number);
        // seri odulu: art arda kazanilan her bolum icin baslangicta bir ozel tas (en fazla 3)
        def.startSpecials = gun ? 0 : Mathf.Min(3, LUSave.winStreak);
        def.startBoosters = pendingBoosters;
        pendingBoosters = null;
        uint seed = gun ? LUGunData.Seed : (uint)(number * 2654435761u) ^ (uint)DateTime.UtcNow.Ticks;
        Board.Begin(def, seed);
        Hud.Show(0);
        Hud.SetupLevel();
        LUAudio.Music(LUAudio.TrackFor(number));
        RefreshInput();
        LUAnalytics.Event(gun ? "daily_start" : "level_start", "level", number);
        LUOlay.BolumBasla(number, gun ? "daily" : "normal");
        StartCoroutine(FirstTips(def));
    }

    // ilk kez yapilan her ozel tasi tanit
    void OnSpecialMade(LUSpecial s)
    {
        if (s != LUSpecial.None) LUSave.stSpecial++;
        var it = LUInfo.OfSpecial(s);
        int bit = s == LUSpecial.Bomb ? 13 : s == LUSpecial.Spoon ? 14 : s == LUSpecial.Rainbow ? 15 : 12;
        if (it == null || Touring || LUSave.TipSeen(bit)) return;
        LUSave.MarkTip(bit);
        Card.Open(LUCard.Page.Of(it, LULoc.F("info.made", it.Name)));
    }

    IEnumerator FirstTips(LULevelDef def)
    {
        yield return new WaitForSeconds(0.7f);
        string tip = null;
        int bit = -1;
        bool Has(char ch) { foreach (var r in def.rows) if (r.IndexOf(ch) >= 0) return true; return false; }
        if (def.number == 1 && !LUSave.TipSeen(0)) { tip = "tip.swap"; bit = 0; }
        else if (def.number == 2 && !LUSave.TipSeen(6)) { tip = "tip.special"; bit = 6; }
        else if ((Has('o') || Has('q')) && !LUSave.TipSeen(2)) { tip = "tip.oven"; bit = 2; }
        else if ((Has('s') || Has('q') || Has('k')) && !LUSave.TipSeen(3)) { tip = "tip.syrup"; bit = 3; }
        else if ((Has('1') || Has('2') || Has('3')) && !LUSave.TipSeen(4)) { tip = "tip.box"; bit = 4; }
        else if ((Has('j') || Has('k')) && !LUSave.TipSeen(5)) { tip = "tip.jar"; bit = 5; }
        else if (Has('p') || HasGoal(def, LUGoalKind.Package)) { if (!LUSave.TipSeen(7)) { tip = "tip.package"; bit = 7; } }
        else if (Has('h') && !LUSave.TipSeen(8)) { tip = "tip.honey"; bit = 8; }
        // yeni engeller: ilk gorulduklerinde tanitim karti
        if (tip == null)
            foreach (var ob in LUInfo.NewObstacles)
            {
                bool here = false;
                foreach (char ch in ob.chars) here |= Has(ch);
                if (!here || LUSave.TipSeen(ob.bit)) continue;
                LUSave.MarkTip(ob.bit);
                Card.Open(LUCard.Page.Of(ob.item));
                yield break;
            }
        if (bit == 0)
        {
            LUSave.MarkTip(0);
            Card.Open(new List<LUCard.Page>
            {
                new LUCard.Page { title = LULoc.T("info.welcome"), text = LULoc.T("info.welcome.d"), guy = "sunum" },
                LUCard.Page.Of(LUInfo.Match),
                LUCard.Page.Of(LUInfo.Moves),
            });
            yield break;
        }
        if (tip != null)
        {
            LUSave.MarkTip(bit);
            Sprite pic = null, top = null;
            switch (bit)
            {
                case 0: pic = LUSprites.Piece(0); break;
                case 6: pic = LUInfo.Line.pic(); break;
                case 2: pic = LUSprites.Oven; top = LUSprites.OvenTop; break;
                case 3: pic = LUSprites.Syrup; top = LUSprites.SyrupTop; break;
                case 4: pic = LUSprites.Box(2); break;
                case 5: pic = LUSprites.Piece(3); top = LUSprites.Jar; break;
                case 7: pic = LUSprites.Package; break;
                case 8: pic = LUSprites.Honey; break;
            }
            Hud.ShowTip(LULoc.T(tip), pic, top);
        }
    }

    static bool HasGoal(LULevelDef d, LUGoalKind k) { foreach (var g in d.goals) if (g.kind == k) return true; return false; }

    void OnLevelEnded(bool won)
    {
        int number = Board.Def.number;
        if (won) foreach (var g in Board.B.goals) if (g.kind == LUGoalKind.Baklava) LUSave.stBake += g.need;
        if (won) LUOlay.BolumBitti(true, Board.B.moves, 0, Board.UndosUsed > 0);   // moves = kalan hamle
        if (LUGunData.Playing)
        {
            if (won) { LUAudio.Win(); Gunluk.Kazandi(LUGunData.Win()); } else { LUAudio.Lose(); Result.OpenLose(); }
            RefreshInput();
            return;
        }
        if (won)
        {
            int movesLeft = Board.B.moves;
            levelCoins = LUEkonomi.LevelCoins(Board.Def.tier, movesLeft);
            LUSave.level = Mathf.Max(LUSave.level, number);
            LUSave.coins += levelCoins;
            LUSave.stars += 1;
            LUSave.winStreak++; LUSave.bestStreak = Mathf.Max(LUSave.bestStreak, LUSave.winStreak);
            var chest = LUChest.Add(Board.Def.tier);
            LUSave.Save();
            LUCloud.SaveSoon();
            LUAudio.Win();
            LUAnalytics.Event("level_win", new System.Collections.Generic.Dictionary<string, object>
            {
                { "level", number }, { "moves_left", movesLeft }, { "undos", Board.UndosUsed }
            });
            Result.OpenWin(levelCoins, movesLeft, chest);
        }
        else
        {
            LUAudio.Lose();
            Result.OpenLose();
        }
        RefreshInput();
    }

    public void ContinueWithMoves(int k)
    {
        Board.AddMoves(k);
        LUAnalytics.Event("level_continue", "level", Board.Def.number);
        RefreshInput();
    }

    // kaybettikten sonra ya da cikista: seri sifirlanir
    void LoseStreak()
    {
        if (LUSave.winStreak > 0) { LUSave.winStreak = 0; LUSave.Save(); }
    }

    public void RetryLevel(bool keepStreak = false)
    {
        LUBonus.AttemptEnded(); LUOlay.BolumBitti(false, Board.B.moves, 0, false, "moves");
        if (LUGunData.Playing) { FadeThrough(() => { Result.Hide(0); Hud.Hide(0); Board.End(); BeginLevel(); }); return; }
        LUAnalytics.Event("level_fail", "level", Board.Def.number);
        if (!keepStreak) LoseStreak();
        FadeThrough(() =>
        {
            Result.Hide(0);
            Hud.Hide(0);
            Board.End();
            ShowMap();
            StartPanel.Open(LUSave.level + 1);
        });
    }

    // harita, altinda ana sayfa (geri tusu oraya doner)
    void ShowMap()
    {
        LUAudio.Music("muzik_anasayfa");
        MapNext = true; Menu.Show(0); MapNext = false;
        Map.Show(0);
    }

    public void NextLevel(bool openShop = false)
    {
        LUBonus.AttemptEnded();
        Result.Hide(0.2f);
        LUAds.MaybeInterstitial(() => FadeThrough(() =>
        {
            Hud.Hide(0);
            Board.End();
            ShowMap();
            if (openShop) Dukkan.Show(0f);
            LUAudio.Music("muzik_anasayfa");
            if (!openShop) LUReview.AfterWin(LUSave.level);
        }));
    }

    public void QuitLevel(bool keepStreak = false)
    {
        LUBonus.AttemptEnded(); LUOlay.BolumBitti(false, Board.Active ? Board.B.moves : 0, 0, false, "quit");
        if (Board.Active && !Board.B.Won) { if (!keepStreak && !LUGunData.Playing) LoseStreak(); LUAnalytics.Event(LUGunData.Playing ? "daily_quit" : "level_quit", "level", Board.Def.number); }
        LUGunData.Playing = false;
        FadeThrough(() =>
        {
            Result.Hide(0);
            Hud.Hide(0);
            Board.End();
            Menu.Show(0);
            LUAudio.Music("muzik_anasayfa");
        });
    }

    public void RefreshInput()
    {
        if (Board == null) return;
        Board.InputEnabled = Board.Active && Hud.Visible && !Result.Visible && !Hud.Blocking && !Settings.Visible && !Card.Visible && !Guide.Visible && !Carsi.Visible && !Gunluk.Visible;
    }

    // arka plana alininca kaydet
    void OnApplicationPause(bool pause)
    {
        if (!hazir) return;      // kayit daha okunmadi: uzerine yazma
        if (pause) { LUSave.Save(); LUCloud.SaveNow(); LUNotify.Plan(); }
        else LUNotify.Clear();
    }

    void OnApplicationQuit() { if (!hazir) return; LUSave.Save(); LUNotify.Plan(); }

    void OnDestroy() { if (I == this) I = null; }
}
