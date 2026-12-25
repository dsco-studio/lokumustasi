using UnityEngine;
using UnityEngine.UI;

// Ayarlar: muzik ve efekt sesi, titresim, dil, analitik, satin almalari geri yukle, gizlilik, ana menu, sifirlama.
public class LUSettings : LUScreen
{
    // Gizlilik politikasi sayfasi. Bos birakilirsa dugme gizlenir.
    public const string PrivacyUrl = "https://dsco-studio.github.io/lokumustasi/privacy.html";

    const float SatirH = 96f, DugmeH = 92f, Ara = 14f;   // 1.1: iki satir daha eklendi, kisa ekrana sigsin
    Text title, musicLabel, sfxLabel, vibLabel, calmLabel, bigLabel, notifLabel, langLabel, analyticsLabel, analyticsHint, version;
    Slider music, sfx;
    LUUI.ButtonParts guideBtn, vibBtn, calmBtn, bigBtn, notifBtn, langBtn, analyticsBtn, restoreBtn, privacyBtn, consentBtn, menuBtn, resetBtn;
    RectTransform card, list;
    bool fromGame;
    float resetArmedUntil;

    protected override void Build()
    {
        var dim = LUUI.Img(Rt, "Karartma", null, LUUI.A(Color.black, 0.7f), true);
        LUUI.Stretch(dim.rectTransform);
        var safe = SafeArea();

        var c = LUUI.Panel(safe, "Kart", LUUI.Cream, 48, true);
        card = c.rectTransform;
        LUUI.Place(card, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(960, 1640));
        LUUI.DropShadow(c, LUUI.CreamShadow, 12);

        var ribbon = LUUI.Panel(card, "Serit", LUUI.Rose, 40f).rectTransform;
        LUUI.Ribbon(ribbon.GetComponent<Image>());
        LUUI.Place(ribbon, new Vector2(0.5f, 1f), new Vector2(0, 70), new Vector2(760, 180), new Vector2(0.5f, 1f));
        title = LUUI.Fancy(LUUI.Txt(ribbon, "Baslik", "", 68, Color.white, true));
        LUUI.Stretch(title.rectTransform, 150, 54, 150, 0);
        LUUI.DropShadow(title, LUUI.A(Color.black, 0.35f), 5f);
        var close = LUSkin.Icon("ikon_kapat") != null
            ? LUUI.IconBtn(card, "Kapat", LUSkin.Icon("ikon_kapat"), LUUI.Rose, LUUI.RoseDark, Close, 0.55f)
            : LUUI.Btn(card, "Kapat", "X", LUUI.Copper, LUUI.CopperDark, Color.white, 54, Close, 30, 8);
        LUUI.Place(close.root, new Vector2(1, 1), new Vector2(20, 20), new Vector2(120, 120));

        list = LUUI.Node(card, "Liste");
        list.anchorMin = Vector2.zero; list.anchorMax = Vector2.one;
        list.offsetMin = new Vector2(96, 120); list.offsetMax = new Vector2(-96, -160);
        var v = list.gameObject.AddComponent<VerticalLayoutGroup>();
        v.spacing = Ara;
        v.childControlWidth = true; v.childControlHeight = true;
        v.childForceExpandWidth = true; v.childForceExpandHeight = false;

        // ses
        musicLabel = Row(out var mrow, SatirH);
        music = MakeSlider(mrow, LUSave.musicVol, x => { LUSave.musicVol = x; LUAudio.RefreshVolume(); });
        sfxLabel = Row(out var srow, SatirH);
        sfx = MakeSlider(srow, LUSave.sfxVol, x => { LUSave.sfxVol = x; });

        // acik/kapali secimler
        vibLabel = Row(out var vrow, SatirH);
        vibBtn = Toggle(vrow, () => { LUSave.vibrateOn = !LUSave.vibrateOn; LUSave.Save();
#if UNITY_ANDROID || UNITY_IOS
            if (LUSave.vibrateOn) Handheld.Vibrate();
#endif
            Refresh(); });
        calmLabel = Row(out var crow, SatirH);
        calmBtn = Toggle(crow, () => { LUSave.calm = !LUSave.calm; LUSave.Save(); Refresh(); });
        bigLabel = Row(out var brow, SatirH);
        bigBtn = Toggle(brow, () => { LUSave.bigText = !LUSave.bigText; LUSave.Save(); Hide(0.1f); LUApp.I.RebuildScreens(); });   // butun yazilar yeniden kurulur
        notifLabel = Row(out var nrow, SatirH);
        notifBtn = Toggle(nrow, OnNotify);
        nrow.gameObject.SetActive(LUNotify.Available);
        langLabel = Row(out var lrow, SatirH);
        langBtn = Toggle(lrow, () => dilKat.gameObject.SetActive(true));
        analyticsLabel = Row(out var arow, SatirH);
        analyticsBtn = Toggle(arow, () => { LUSave.analyticsOn = !LUSave.analyticsOn; LUSave.Save(); LUAnalytics.ApplyConsent(); Refresh(); });
        analyticsHint = LUUI.Txt(list, "AnalitikAciklama", "", 28, LUUI.InkSoft, false, TextAnchor.UpperLeft);
        analyticsHint.gameObject.AddComponent<LayoutElement>().preferredHeight = 60;
#if !LU_UGS
        // Analitik paketi (UGS) kurulu degil: calismayan bir anahtar gostermeyelim (App Review 2.1 / yaniltici ozellik)
        arow.gameObject.SetActive(false);
        analyticsHint.gameObject.SetActive(false);
#endif

        // dugmeler
        guideBtn = ListButton(LUUI.Green, LUUI.GreenDark, Color.white, () => { Hide(0.1f); LUApp.I.Guide.Show(0.2f); });
        restoreBtn = ListButton(LUUI.WalnutPanel, LUUI.DarkPill, LUUI.Cream, () => LUIAP.Restore());
        privacyBtn = ListButton(LUUI.WalnutPanel, LUUI.DarkPill, LUUI.Cream, () => Application.OpenURL(PrivacyUrl + "?lang=" + LUSave.lang));
        consentBtn = ListButton(LUUI.WalnutPanel, LUUI.DarkPill, LUUI.Cream, () => LUAds.ShowPrivacyOptions());
        menuBtn = ListButton(LUUI.Copper, LUUI.CopperDark, Color.white, () => { Hide(0.2f); LUApp.I.Hud.AskQuit(); });
        resetBtn = ListButton(new Color(0, 0, 0, 0), new Color(0, 0, 0, 0), new Color(0.7f, 0.25f, 0.15f), OnReset);
        resetBtn.label.fontStyle = FontStyle.Normal;

        BuildLangs(safe);

        version = LUUI.Txt(card, "Surum", "", 26, LUUI.InkSoft);
        LUUI.Place(version.rectTransform, new Vector2(0.5f, 0), new Vector2(0, 78), new Vector2(760, 40), new Vector2(0.5f, 0));
        version.resizeTextForBestFit = true; version.resizeTextMinSize = 16; version.resizeTextMaxSize = 26; version.verticalOverflow = VerticalWrapMode.Truncate;
    }

    // ---------- Dil secici ----------

    RectTransform dilKat;
    void BuildLangs(RectTransform safe)
    {
        dilKat = LUUI.Node(safe, "DilSecici"); LUUI.Stretch(dilKat);
        var perde = LUUI.Img(dilKat, "Perde", null, LUUI.A(Color.black, 0.6f), true); LUUI.Stretch(perde.rectTransform, -400, -400, -400, -400);
        perde.gameObject.AddComponent<Button>().onClick.AddListener(() => dilKat.gameObject.SetActive(false));
        var k = LUUI.Panel(dilKat, "Kart", LUUI.Cream, 48, true); float satir = 128f;
        LUUI.Place(k.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(720, LULoc.Langs.Length * satir + 90f)); LUUI.DropShadow(k, LUUI.CreamShadow, 12);
        for (int i = 0; i < LULoc.Langs.Length; i++)
        {
            string kod = LULoc.Langs[i]; bool secili = kod == LUSave.lang;
            var b = LUUI.Btn(k.rectTransform, kod, LULoc.LangNames[i], secili ? LUUI.Green : LUUI.WalnutPanel, secili ? LUUI.GreenDark : LUUI.DarkPill, secili ? Color.white : LUUI.Cream, 44, () =>
            {
                if (LUSave.lang == kod) { dilKat.gameObject.SetActive(false); return; }
                LUSave.lang = kod; LUSave.Save(); Hide(0.1f); LUApp.I.RebuildScreens();
            }, 34, 8);
            LUUI.Place(b.root, new Vector2(0.5f, 1f), new Vector2(0, -45f - satir * (i + 0.5f)), new Vector2(600, 108));
        }
        dilKat.gameObject.SetActive(false);
    }

    // ---------- Yapi parcalari ----------

    Text Row(out RectTransform row, float h)
    {
        row = LUUI.Node(list, "Satir");
        row.gameObject.AddComponent<LayoutElement>().preferredHeight = h;
        var t = LUUI.Txt(row, "Ad", "", 42, LUUI.Ink, true, TextAnchor.MiddleLeft);
        t.rectTransform.anchorMin = new Vector2(0, 0); t.rectTransform.anchorMax = new Vector2(0.45f, 1);
        t.rectTransform.offsetMin = t.rectTransform.offsetMax = Vector2.zero;
        t.resizeTextForBestFit = true; t.resizeTextMinSize = 28; t.resizeTextMaxSize = 42; t.verticalOverflow = VerticalWrapMode.Truncate;
        return t;
    }

    Slider MakeSlider(RectTransform row, float value, System.Action<float> onChange)
    {
        var root = LUUI.Node(row, "Kaydirici");
        root.anchorMin = new Vector2(0.47f, 0.5f); root.anchorMax = new Vector2(1f, 0.5f);
        root.sizeDelta = new Vector2(0, 70); root.anchoredPosition = Vector2.zero;
        var bg = LUUI.Panel(root, "Yol", LUUI.DarkPill, 22);
        bg.rectTransform.anchorMin = new Vector2(0, 0.5f); bg.rectTransform.anchorMax = new Vector2(1, 0.5f);
        bg.rectTransform.sizeDelta = new Vector2(0, 40);
        var fillArea = LUUI.Node(root, "DoluAlan");
        fillArea.anchorMin = new Vector2(0, 0.5f); fillArea.anchorMax = new Vector2(1, 0.5f);
        fillArea.sizeDelta = new Vector2(-40, 28);
        var fill = LUUI.Panel(fillArea, "Dolu", LUUI.Gold, 14);
        fill.rectTransform.sizeDelta = new Vector2(40, 0);
        var handleArea = LUUI.Node(root, "TutamakAlani");
        handleArea.anchorMin = Vector2.zero; handleArea.anchorMax = Vector2.one;
        handleArea.offsetMin = new Vector2(30, 0); handleArea.offsetMax = new Vector2(-30, 0);
        var knob = LUSkin.Art("UI/topuz");
        var handle = LUUI.Img(handleArea, "Tutamak", knob != null ? knob : LUUI.Circle, knob != null ? Color.white : LUUI.CopperDark, true);
        handle.rectTransform.sizeDelta = new Vector2(84, 84);
        if (knob == null)
        {
            var inner = LUUI.Img(handle.rectTransform, "Ic", LUUI.Circle, LUUI.Gold);
            LUUI.Stretch(inner.rectTransform, 10, 10, 10, 10);
        }

        var s = root.gameObject.AddComponent<Slider>();
        s.fillRect = fill.rectTransform;
        s.handleRect = handle.rectTransform;
        s.targetGraphic = handle;
        s.direction = Slider.Direction.LeftToRight;
        s.minValue = 0; s.maxValue = 1;
        s.value = value;
        s.onValueChanged.AddListener(x => onChange(x));
        // birakinca kaydet ve ornek ses cal
        var trigger = root.gameObject.AddComponent<UnityEngine.EventSystems.EventTrigger>();
        var up = new UnityEngine.EventSystems.EventTrigger.Entry { eventID = UnityEngine.EventSystems.EventTriggerType.PointerUp };
        up.callback.AddListener(_ => { LUSave.Save(); LUAudio.Coin(); });
        trigger.triggers.Add(up);
        return s;
    }

    LUUI.ButtonParts Toggle(RectTransform row, UnityEngine.Events.UnityAction onClick)
    {
        var b = LUUI.Btn(row, "Secim", "", LUUI.Green, LUUI.GreenDark, Color.white, 38, onClick, 34, 8);
        b.root.anchorMin = new Vector2(1, 0.5f); b.root.anchorMax = new Vector2(1, 0.5f);
        b.root.pivot = new Vector2(1, 0.5f);
        b.root.sizeDelta = new Vector2(300, 86);
        b.root.anchoredPosition = Vector2.zero;
        return b;
    }

    LUUI.ButtonParts ListButton(Color face, Color shadow, Color text, UnityEngine.Events.UnityAction onClick)
    {
        var b = LUUI.Btn(list, "Dugme", "", face, shadow, text, 38, onClick, 34, 8);
        b.root.gameObject.AddComponent<LayoutElement>().preferredHeight = DugmeH;
        return b;
    }

    static void SetToggle(LUUI.ButtonParts b, bool on, string onText, string offText)
    {
        b.label.text = on ? onText : offText;
        b.face.color = on ? LUUI.Green : LUUI.Disabled;
        b.shadow.color = on ? LUUI.GreenDark : LUUI.Hex("A88B5C");
        LUUI.Recolor(b, on ? LUUI.Green : LUUI.Disabled);
    }

    // ---------- Acma, kapama ----------

    public void Open(bool inGame)
    {
        fromGame = inGame;
        Show(0.25f);
    }

    protected override void OnShow()
    {
        dilKat.gameObject.SetActive(false);
        music.SetValueWithoutNotify(LUSave.musicVol);
        sfx.SetValueWithoutNotify(LUSave.sfxVol);
        resetArmedUntil = 0;
        Refresh();
        StartCoroutine(LUUI.Pop(card, 0.35f, 0.85f));
    }

    void Refresh()
    {
        title.text = LULoc.T("set.title");
        musicLabel.text = LULoc.T("set.music");
        sfxLabel.text = LULoc.T("set.sfx");
        vibLabel.text = LULoc.T("set.vibration");
        langLabel.text = LULoc.T("set.language");
        analyticsLabel.text = LULoc.T("set.analytics");
        analyticsHint.text = LULoc.T("set.analytics.desc");
        SetToggle(vibBtn, LUSave.vibrateOn, LULoc.T("set.on"), LULoc.T("set.off"));
        SetToggle(notifBtn, LUNotify.On, LULoc.T("set.on"), LULoc.T("set.off"));
        notifLabel.text = LULoc.T("set.notify");
        calmLabel.text = LULoc.T("set.calm"); SetToggle(calmBtn, LUSave.calm, LULoc.T("set.on"), LULoc.T("set.off"));
        bigLabel.text = LULoc.T("set.big"); SetToggle(bigBtn, LUSave.bigText, LULoc.T("set.on"), LULoc.T("set.off"));
        SetToggle(analyticsBtn, LUSave.analyticsOn, LULoc.T("set.on"), LULoc.T("set.off"));
        langBtn.label.text = LULoc.LangName;
        guideBtn.label.text = LULoc.T("guide.title");
        restoreBtn.label.text = LULoc.T("set.restore");
        privacyBtn.label.text = LULoc.T("set.privacy");
        consentBtn.label.text = LULoc.T("set.consent");
        menuBtn.label.text = LULoc.T("set.menu");
        resetBtn.label.text = LULoc.T("menu.reset");
        privacyBtn.root.gameObject.SetActive(!string.IsNullOrEmpty(PrivacyUrl));
        consentBtn.root.gameObject.SetActive(LUAds.PrivacyOptionsRequired);
        menuBtn.root.gameObject.SetActive(fromGame);
        resetBtn.root.gameObject.SetActive(!fromGame);
        string id = LUCloud.PlayerId;
        version.text = "Lokum Ustası " + Application.version + (string.IsNullOrEmpty(id) ? "" : "  ·  ID: " + id);
        // kart yuksekligini icerige gore ayarla (bos alan kalmasin)
        float h = 0f; int n = 0;
        foreach (RectTransform ch in list)
        {
            if (!ch.gameObject.activeSelf) continue;
            var le = ch.GetComponent<LayoutElement>();
            h += le != null ? le.preferredHeight : 0f; n++;
        }
        card.sizeDelta = new Vector2(960, h + Mathf.Max(0, n - 1) * Ara + 160f + 120f + 20f);
    }

    // bildirimler: kapatmak aninda; acmak telefonun iznini ister, izin kapaliysa telefonun ayarlarini acar
    void OnNotify()
    {
        if (LUNotify.On) { LUSave.notifyOn = false; LUSave.Save(); Refresh(); return; }
        LUSave.notifyAsked = true;
        StartCoroutine(LUNotify.Ask(ok =>
        {
            LUSave.notifyOn = ok; LUSave.Save();
            if (!ok) { LUApp.I.Toast(LULoc.T("not.denied"), 3f); LUNotify.OpenSystemSettings(); }
            Refresh();
        }));
    }

    void OnReset()
    {
        if (Time.unscaledTime > resetArmedUntil)
        {
            resetArmedUntil = Time.unscaledTime + 3f;
            LUApp.I.Toast(LULoc.T("toast.resetConfirm"));
            return;
        }
        resetArmedUntil = 0;
        LUSave.ResetAll();
        LUApp.I.Toast(LULoc.T("toast.reset"));
        LUApp.I.Menu.Refresh();
    }

    public override bool Back() { if (dilKat.gameObject.activeSelf) { dilKat.gameObject.SetActive(false); return true; } Close(); return true; }
    void Close()
    {
        LUSave.Save();
        Hide(0.2f);
        LUApp.I.Menu.Refresh();
        LUApp.I.RefreshInput();
    }
}
