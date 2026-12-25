using UnityEngine;
using UnityEngine.UI;

// Dukkani onarma (meta katman): bolum gecince kazanilan yildizlar gorevlere harcanir.
// 8 bolge x 6 gorev, toplam 500 yildiz = 500 bolum (LULevels.Total). Gorev: yildiz basina 20 altin (en az 40);
// bolge bitince +400 altin ve her guclendiriciden 1. Bolge toplamlari 12'nin kati: her bolge haritada bir 12'ligin sonunda biter.
public static class LUDukkanData
{
    public const int TasksPerArea = 6;
    public static readonly int[][] Costs =
    {
        new[] { 1, 2, 3, 5, 6, 7 },          // 24
        new[] { 3, 4, 5, 7, 8, 9 },          // 36
        new[] { 5, 6, 7, 9, 10, 11 },        // 48
        new[] { 7, 8, 9, 11, 12, 13 },       // 60
        new[] { 9, 10, 11, 13, 14, 15 },     // 72
        new[] { 11, 12, 13, 15, 16, 17 },    // 84
        new[] { 11, 12, 13, 15, 16, 17 },    // 84
        new[] { 12, 13, 14, 16, 18, 19 },    // 92
    };
    public const int AreaCoins = LUEkonomi.AreaCoins;
    public static int CoinsFor(int cost) => LUEkonomi.TaskCoins(cost);

    // [bolge] = { ad TR, ad EN, gorev1 TR, gorev1 EN, ... }
    public static readonly string[][] Areas =
    {
        new[] { "Tezgâh", "The Counter",
            "Tezgâhı kur", "Set up the counter", "Teraziyi koy", "Place the scale", "Kasayı kur", "Set up the till",
            "Tepsileri diz", "Line up the trays", "Bakır kepçeleri as", "Hang the copper ladles", "Tabelayı boya", "Paint the sign" },
        new[] { "Vitrin", "The Display",
            "Camı değiştir", "Replace the glass", "Rafları kur", "Build the shelves", "Işıkları tak", "Put up the lights",
            "Lokum kutularını diz", "Stack the delight boxes", "Çini panoyu as", "Hang the tile panel", "Vitrin süsünü yap", "Dress the window" },
        new[] { "Mutfak", "The Kitchen",
            "Ocağı yak", "Light the stove", "Kazanları parlat", "Polish the cauldrons", "Un çuvallarını taşı", "Carry the flour sacks",
            "Fırını onar", "Repair the oven", "Baharat rafını kur", "Build the spice rack", "Mermer tezgâh", "Lay the marble top" },
        new[] { "Avlu", "The Courtyard",
            "Avluyu süpür", "Sweep the courtyard", "Çeşmeyi aç", "Turn on the fountain", "Masaları kur", "Set the tables",
            "Sardunyaları dik", "Plant the geraniums", "Asmayı bağla", "Train the grapevine", "Fenerleri as", "Hang the lanterns" },
        new[] { "Çatı Katı", "The Attic",
            "Merdiveni onar", "Fix the stairs", "Sandıkları aç", "Open the chests", "Pencereyi tamir et", "Mend the window",
            "Kilimleri ser", "Lay the rugs", "Eski tarifleri bul", "Find the old recipes", "Çatıyı kapat", "Seal the roof" },
        new[] { "Çarşı Kapısı", "The Bazaar Gate",
            "Kapıyı boya", "Paint the gate", "Kaldırımı onar", "Fix the pavement", "Sokak lambası tak", "Put up a street lamp",
            "Afişleri as", "Hang the posters", "Tatlı arabası yap", "Build a sweets cart", "Açılış kurdelesi", "Cut the opening ribbon" },
        new[] { "Sahil Şubesi", "The Seaside Shop",
            "Dükkânı kirala", "Rent the shop", "Mavi panjurlar", "Blue shutters", "Deniz kenarı masaları", "Seaside tables",
            "Dondurma dolabı", "Ice cream freezer", "Simit tezgâhı", "Simit stand", "Şube tabelası", "Branch sign" },
        new[] { "Saray Mutfağı", "The Palace Kitchen",
            "Kapıları aç", "Open the doors", "Gümüş tepsiler", "Silver trays", "Altın kazan", "Golden cauldron",
            "Saray şefini davet et", "Invite the palace chef", "Lokum kulesi", "Turkish delight tower", "Büyük ziyafet", "The grand feast" },
    };

    public static int AreaCount => Areas.Length;
    public static int Area => Mathf.Min(LUSave.tasksDone / TasksPerArea, AreaCount - 1);
    public static int TaskInArea => LUSave.tasksDone >= AreaCount * TasksPerArea ? TasksPerArea : LUSave.tasksDone % TasksPerArea;
    public static bool AllDone => LUSave.tasksDone >= AreaCount * TasksPerArea;
    public static int NextCost => AllDone ? 0 : Costs[Area][TaskInArea];
    public static bool CanDoNext => !AllDone && LUSave.stars >= NextCost;

    // kazanilan yildizlarin hepsi harcansa kac gorev biterdi (ekran turlari icin)
    public static int DoneBy(int total) { int n = 0; foreach (var a in Costs) foreach (int c in a) { total -= c; if (total < 0) return n; n++; } return n; }

    public static string AreaName(int a) => Ad("area." + a, Areas[a], 0);
    public static string TaskName(int a, int t) => Ad("area." + a + "." + t, Areas[a], 2 + t * 2);
    static string Ad(string k, string[] v, int i) { int e = LULoc.Ek; return e >= 0 && LULocEk.M.TryGetValue(k, out var m) ? m[e] : v[i + (LULoc.Turkish ? 0 : 1)]; }

    // sonraki gorevi yap; bolge bittiyse true
    public static bool DoNext()
    {
        if (!CanDoNext) return false;
        int cost = NextCost;
        LUSave.stars -= cost;
        LUSave.tasksDone++;
        LUSave.coins += CoinsFor(cost);
        bool areaDone = LUSave.tasksDone % TasksPerArea == 0;
        if (areaDone)
        {
            LUSave.coins += AreaCoins;
            for (int i = 0; i < LUSave.boosters.Length; i++) LUSave.boosters[i]++;
        }
        LUSave.Save();
        LUCloud.SaveSoon();
        LUAnalytics.Event("task_done", "task", LUSave.tasksDone);
        return areaDone;
    }
}

// Dukkan ekrani: bolge adi, ilerleme ve gorev listesi
public class LUDukkan : LUScreen
{
    Text areaTitle, areaSub;
    RectTransform list, progressFill, scene, sceneLayer;
    int builtArea = -2;
    float pulse;

    // bolge cizimleri: bos oda + dolu oda farkindan cikarilan yamalar (ArtAI/isle_dukkan_maske.py)
    // konum: sahne biriminde (980 x 553) sol-ust; cizim sirasi arkadan one
    internal static readonly string[] AreaBg = { "sahne", "sahne2", "sahne3", "sahne4", "sahne5", "sahne6", "sahne7", "sahne8" };
    internal static readonly string[][] AreaArt =
    {
        new[] { "t1_tezgah", "t2_terazi", "t3_kasa", "t4_tepsiler", "t5_kepceler", "t6_tabela" },
        new[] { "v1_cam", "v2_raflar", "v3_isiklar", "v4_kutular", "v5_cini", "v6_sus" },
        new[] { "m1_ocak", "m2_kazanlar", "m3_cuvallar", "m4_firin", "m5_baharat", "m6_tezgah" },
        new[] { "a1_supurge", "a2_cesme", "a3_masalar", "a4_sardunya", "a5_asma", "a6_fenerler" },
        new[] { "c1_merdiven", "c2_sandiklar", "c3_pencere", "c4_kilim", "c5_tarifler", "c6_cati" },
        new[] { "k1_kapi", "k2_kaldirim", "k3_lamba", "k4_afis", "k5_araba", "k6_kurdele" },
        new[] { "s1_kapi", "s2_panjur", "s3_masalar", "s4_dondurma", "s5_simit", "s6_tabela" },
        new[] { "p1_kapi", "p2_tepsiler", "p3_kazan", "p4_sef", "p5_kule", "p6_ziyafet" },
    };
    internal static readonly Vector2[][] AreaPos =
    {
        new[] { new Vector2(200.0f, 326.8f), new Vector2(261.2f, 209.0f), new Vector2(578.3f, 243.2f), new Vector2(220.9f, 119.3f), new Vector2(641.3f, 166.8f), new Vector2(359.6f, 0.0f) },
        new[] { new Vector2(333.3f, 320.7f), new Vector2(99.4f, 197.1f), new Vector2(177.6f, 0.0f), new Vector2(713.4f, 372.5f), new Vector2(697.5f, 171.9f), new Vector2(318.9f, 49.4f) },
        new[] { new Vector2(203.9f, 250.8f), new Vector2(546.6f, 114.2f), new Vector2(736.8f, 339.4f), new Vector2(561.0f, 221.9f), new Vector2(294.4f, 125.0f), new Vector2(420.1f, 320.7f) },
        new[] { new Vector2(160.7f, 276.0f), new Vector2(262.7f, 195.6f), new Vector2(315.3f, 412.5f), new Vector2(242.5f, 343.7f), new Vector2(308.8f, 93.0f), new Vector2(16.9f, 174.7f) },
        new[] { new Vector2(0.0f, 81.4f), new Vector2(255.4f, 371.1f), new Vector2(417.6f, 228.4f), new Vector2(486.8f, 445.7f), new Vector2(767.4f, 334.4f), new Vector2(483.0f, 0.0f) },
        new[] { new Vector2(407.5f, 148.1f), new Vector2(249.0f, 418.3f), new Vector2(211.1f, 147.4f), new Vector2(649.2f, 212.2f), new Vector2(668.3f, 315.6f), new Vector2(331.1f, 69.9f) },
        new[] { new Vector2(429.8f, 169.3f), new Vector2(181.2f, 167.5f), new Vector2(10.1f, 332.6f), new Vector2(742.2f, 361.4f), new Vector2(419.7f, 405.3f), new Vector2(371.5f, 49.0f) },
        new[] { new Vector2(438.5f, 187.7f), new Vector2(232.4f, 184.8f), new Vector2(651.8f, 304.8f), new Vector2(814.6f, 206.8f), new Vector2(91.9f, 269.5f), new Vector2(295.4f, 414.3f) },
    };
    internal static readonly int[][] AreaOrder =
    {
        new[] { 3, 4, 5, 0, 2, 1 },  // raf, kepce, tabela, tezgah, kasa, terazi
        new[] { 5, 2, 4, 1, 0, 3 },  // sus, isiklar, cini, raflar, vitrin cami, kutular
        new[] { 4, 1, 0, 3, 2, 5 },
        new[] { 4, 5, 3, 1, 0, 2 },
        new[] { 5, 2, 3, 0, 4, 1 },
        new[] { 5, 3, 0, 1, 2, 4 },
        new[] { 5, 1, 0, 3, 2, 4 },
        new[] { 0, 1, 3, 2, 4, 5 },
    };
    Image sceneBg, sceneFrame;

    void BuildSceneItems(int area)
    {
        if (builtArea == area) return;
        builtArea = area;
        bool art = area >= 0 && area < AreaArt.Length && LUSkin.Art("Dukkan/" + AreaArt[area][0]) != null;
        if (sceneBg != null)
        {
            var bg = art ? LUSkin.Art("Dukkan/" + AreaBg[area]) : null;
            sceneBg.sprite = bg != null ? bg : LUSkin.Art("Dukkan/sahne");
        }
        for (int k = 0; k < LUDukkanData.TasksPerArea; k++)
        {
            int i = art ? AreaOrder[area][k] : k;
            var img = sceneParts[i];
            img.transform.SetSiblingIndex(k);
            var rt = img.rectTransform;
            if (art)
            {
                var sp = LUSkin.Art("Dukkan/" + AreaArt[area][i]);
                img.sprite = sp;
                rt.anchorMin = rt.anchorMax = new Vector2(0, 1);
                rt.pivot = new Vector2(0.5f, 0.5f);
                Vector2 size = sp.rect.size * (100f / sp.pixelsPerUnit) * 0.5f;  // esyalar 2x cozunurlukte
                rt.sizeDelta = size;
                var pos = AreaPos[area][i];
                rt.anchoredPosition = new Vector2(pos.x + size.x / 2, -pos.y - size.y / 2);
            }
            else
            {
                // cizimi olmayan bolgeler: altin yildiz madalyonlari dizisi
                img.sprite = LUSkin.Icon("ikon_yildiz", LUUI.Circle);
                rt.anchorMin = rt.anchorMax = new Vector2((i + 0.5f) / LUDukkanData.TasksPerArea, 0.42f);
                rt.pivot = new Vector2(0.5f, 0.5f);
                rt.sizeDelta = new Vector2(130, 130);
                rt.anchoredPosition = Vector2.zero;
            }
            img.preserveAspect = true;
        }
    }

    void Update()
    {
        if (celebrate >= 0) return;             // biten bolge gosteriliyor, onizleme yok
        int next = LUDukkanData.TaskInArea;
        if (LUDukkanData.AllDone || next >= LUDukkanData.TasksPerArea) return;
        if (sceneParts[next] == null) return;   // ekran henuz kurulmadi
        pulse += Time.unscaledDeltaTime;
        var c = Undone;
        c.a = Mathf.Lerp(0.15f, 0.42f, 0.5f + 0.5f * Mathf.Sin(pulse * 2.6f));
        sceneParts[next].color = c;
        // yildiz yetiyorsa siradaki gorevin dugmesi dikkat ceker
        float beat = LUDukkanData.CanDoNext ? 1f + 0.06f * Mathf.Max(0f, Mathf.Sin(pulse * 5f)) : 1f;
        taskBtns[next].root.localScale = new Vector3(beat, beat, 1f);
    }

    static readonly Color Undone = new Color(1f, 1f, 1f, 0f);  // yapilmamis esya gorunmez; siradaki soluk onizleme olarak nefes alir
    readonly Text[] taskNames = new Text[LUDukkanData.TasksPerArea];
    readonly LUUI.ButtonParts[] taskBtns = new LUUI.ButtonParts[LUDukkanData.TasksPerArea];
    readonly Image[] taskChecks = new Image[LUDukkanData.TasksPerArea];
    readonly Image[] rows = new Image[LUDukkanData.TasksPerArea];
    readonly Image[] sceneParts = new Image[LUDukkanData.TasksPerArea];

    protected override void Build()
    {
        LUUI.Backdrop(transform, "Backgrounds/arka_ana", LUUI.Hex("4A2536"));
        var safe = SafeArea();

        var back = LUSkin.Icon("ikon_geri") != null
            ? LUUI.IconBtn(safe, "Geri", LUSkin.Icon("ikon_geri"), LUUI.WalnutPanel, LUUI.DarkPill, Close, 0.62f)
            : LUUI.Btn(safe, "Geri", "<", LUUI.WalnutPanel, LUUI.DarkPill, LUUI.Cream, 70, Close, 30, 8);
        LUUI.Place(back.root, new Vector2(0, 1), new Vector2(30, -30), new Vector2(130, 130), new Vector2(0, 1));
        // altin ve yildiz yan yana, ana sayfadaki sirayla
        LUUI.StatPill(safe, "ikon_yildiz", new Vector2(1, 1), new Vector2(-30, -48), 216, out _);
        LUUI.StatPill(safe, "ikon_coin", new Vector2(1, 1), new Vector2(-272, -48), 310, out _);

        var flag = LUUI.Img(safe, "Sancak", null, Color.white);
        LUUI.Ribbon(flag);
        LUUI.Place(flag.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -206), new Vector2(760, 178), new Vector2(0.5f, 1));
        areaTitle = LUUI.Fancy(LUUI.Txt(flag.rectTransform, "Bolge", "", 70, LUUI.Cream, true));
        LUUI.Stretch(areaTitle.rectTransform, 110, 68, 110, 16);   // tek satir: uzun ad kuculur
        areaTitle.resizeTextForBestFit = true; areaTitle.resizeTextMinSize = 34; areaTitle.resizeTextMaxSize = 70; areaTitle.verticalOverflow = VerticalWrapMode.Truncate;
        LUUI.DropShadow(areaTitle, LUUI.A(Color.black, 0.35f), 4f);
        areaSub = LUUI.Txt(safe, "Alt", "", 40, LUUI.Cream, true);
        LUUI.Place(areaSub.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -368), new Vector2(1000, 56), new Vector2(0.5f, 1));
        LUUI.SayfaYazi(areaSub);

        // bolge sahnesi: dukkan ici cizimi + her gorevde yerine gelen esya
        scene = LUUI.Node(safe, "Sahne");
        LUUI.Place(scene, new Vector2(0.5f, 1), new Vector2(0, -448), new Vector2(980, 553), new Vector2(0.5f, 1));
        var sbg = LUSkin.Art("Dukkan/sahne");
        if (sbg != null)
        {
            var bgi = LUUI.Img(scene, "Arka", sbg, Color.white);
            LUUI.Stretch(bgi.rectTransform);
            sceneBg = bgi;
        }
        else
        {
            var p0 = LUUI.Panel(scene, "Arka", LUUI.A(LUUI.Cream, 0.12f), 40f);
            LUUI.Stretch(p0.rectTransform);
        }
        sceneLayer = LUUI.Node(scene, "Esyalar");
        LUUI.Stretch(sceneLayer);
        sceneFrame = LUUI.Img(scene, "Cerceve", LUSkin.Art("UI/cerceve_sahne"), Color.white);
        sceneFrame.preserveAspect = false;
        LUUI.Stretch(sceneFrame.rectTransform, -22, -22, -22, -22);
        for (int i = 0; i < LUDukkanData.TasksPerArea; i++)
        {
            var part = LUUI.Img(sceneLayer, "Parca" + i, null, Color.white);
            sceneParts[i] = part;
        }
        BuildSceneItems(-1);

        var bar = LUUI.Panel(safe, "Ilerleme", LUUI.DarkPill, 24f).rectTransform;
        LUUI.Place(bar, new Vector2(0.5f, 1), new Vector2(0, -1032), new Vector2(900, 48), new Vector2(0.5f, 1));
        progressFill = LUUI.Panel(bar, "Dolu", LUUI.Gold, 24f).rectTransform;
        progressFill.anchorMin = Vector2.zero; progressFill.anchorMax = new Vector2(0, 1);
        progressFill.offsetMin = new Vector2(5, 5); progressFill.offsetMax = new Vector2(-5, -5);

        list = LUUI.Node(safe, "Gorevler");
        list.anchorMin = new Vector2(0, 0); list.anchorMax = new Vector2(1, 1);
        list.offsetMin = new Vector2(24, 24); list.offsetMax = new Vector2(-24, -1084);
        var vl = list.gameObject.AddComponent<VerticalLayoutGroup>();
        vl.spacing = 8;
        vl.childControlWidth = true; vl.childControlHeight = true;
        vl.childForceExpandWidth = true; vl.childForceExpandHeight = true;
        for (int i = 0; i < LUDukkanData.TasksPerArea; i++)
        {
            int k = i;
            var row = LUUI.Panel(list, "Gorev" + i, LUUI.Cream, 30f).rectTransform;
            taskNames[i] = LUUI.Txt(row, "Ad", "", 42, LUUI.Ink, true, TextAnchor.MiddleLeft);
            LUUI.Stretch(taskNames[i].rectTransform, 108, 0, 372, 0);
            taskNames[i].resizeTextForBestFit = true; taskNames[i].resizeTextMinSize = 26; taskNames[i].resizeTextMaxSize = 42;
            var b = LUUI.Btn(row, "Yap", "", LUUI.Green, LUUI.GreenDark, Color.white, 38, () => OnTask(k), 30f, 8f);
            b.root.anchorMin = b.root.anchorMax = new Vector2(1, 0.5f);
            b.root.pivot = new Vector2(1, 0.5f);
            b.root.anchoredPosition = new Vector2(-82, 0);
            b.root.sizeDelta = new Vector2(280, 100);
            taskBtns[i] = b;
            rows[i] = row.GetComponent<Image>();
            var chk = LUUI.CheckMark(row, "Tamam");
            chk.rectTransform.anchorMin = chk.rectTransform.anchorMax = new Vector2(1, 0.5f);
            chk.rectTransform.pivot = new Vector2(1, 0.5f);
            chk.rectTransform.anchoredPosition = new Vector2(-150, 0);
            chk.rectTransform.sizeDelta = new Vector2(92, 92);
            taskChecks[i] = chk;
        }
        BuildDonePanel(safe);
    }

    protected override void OnShow() { celebrate = -1; Refresh(); }

    // ---- bolge bitti: tamamlanan oda ekranda kalir, gorev listesi yerine odul penceresi cikar ----
    int celebrate = -1;
    RectTransform donePanel, burst;
    Text doneText, doneNext;

    void BuildDonePanel(Transform safe)
    {
        donePanel = LUUI.Panel(safe, "BolgeBitti", LUUI.Cream, 56f).rectTransform;
        LUUI.Place(donePanel, new Vector2(0.5f, 1), new Vector2(0, -1180), new Vector2(940, 800), new Vector2(0.5f, 1));
        var ribbon = LUUI.Panel(donePanel, "Serit", LUUI.Rose, 40f).rectTransform;
        LUUI.Ribbon(ribbon.GetComponent<Image>());
        LUUI.Place(ribbon, new Vector2(0.5f, 1), new Vector2(0, 70), new Vector2(860, 180), new Vector2(0.5f, 1));
        doneText = LUUI.Fancy(LUUI.Txt(ribbon, "Baslik", "", 60, Color.white, true));
        LUUI.Stretch(doneText.rectTransform, 130, 72, 130, 18);   // tek satir
        LUUI.DropShadow(doneText, LUUI.A(Color.black, 0.35f), 5f);

        Reward(-190, LUSkin.Icon("ikon_altinlar", LUUI.Circle), "+" + LUDukkanData.AreaCoins);
        Reward(190, LUInfo.Hammer.pic(), LULoc.T("shop.eachBooster"));

        doneNext = LUUI.Txt(donePanel, "Siradaki", "", 40, LUUI.InkSoft, true);
        LUUI.Place(doneNext.rectTransform, new Vector2(0.5f, 0), new Vector2(0, 268), new Vector2(760, 70), new Vector2(0.5f, 0));
        var go = LUUI.Btn(donePanel, "Devam", LULoc.T("win.next"), LUUI.Green, LUUI.GreenDark, Color.white, 60, NextArea, 50f, 14f);
        LUUI.Place(go.root, new Vector2(0.5f, 0), new Vector2(0, 92), new Vector2(560, 156), new Vector2(0.5f, 0));
        donePanel.gameObject.SetActive(false);
    }

    void Reward(float x, Sprite icon, string text)
    {
        var box = LUUI.Panel(donePanel, "Odul", LUUI.WalnutPanel, 36f).rectTransform;
        LUUI.Place(box, new Vector2(0.5f, 1), new Vector2(x, -150), new Vector2(350, 260), new Vector2(0.5f, 1));
        var ic = LUUI.Img(box, "Ikon", icon, Color.white);
        ic.preserveAspect = true;
        LUUI.Place(ic.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -28), new Vector2(130, 130), new Vector2(0.5f, 1));
        var t = LUUI.Txt(box, "Yazi", text, 48, LUUI.Cream, true);
        LUUI.Place(t.rectTransform, new Vector2(0.5f, 0), new Vector2(0, 22), new Vector2(300, 80), new Vector2(0.5f, 0));
        t.resizeTextForBestFit = true; t.resizeTextMinSize = 26; t.resizeTextMaxSize = 48; t.verticalOverflow = VerticalWrapMode.Truncate;
        t.horizontalOverflow = HorizontalWrapMode.Overflow; t.resizeTextForBestFit = false; t.fontSize = text.Length > 8 ? 42 : 50;
    }

    // a: biten bolge
    public void Celebrate(int a)
    {
        celebrate = a;
        Refresh();
        doneText.text = LULoc.F("shop.areaDoneTitle", LUDukkanData.AreaName(a));
        doneNext.text = a + 1 < LUDukkanData.AreaCount ? LULoc.F("shop.nextArea", LUDukkanData.AreaName(a + 1)) : LULoc.T("shop.allDone");
        doneText.fontSize = doneText.text.Length > 22 ? 42 : doneText.text.Length > 19 ? 52 : 60;   // serit tek satir
        doneNext.fontSize = doneNext.text.Length > 34 ? 34 : 40;
        StartCoroutine(LUUI.Pop(donePanel, 0.5f, 0.6f));
        StartCoroutine(StarBurst());
    }

    void NextArea()
    {
        celebrate = -1;
        Refresh();
        StartCoroutine(LUUI.Pop(scene, 0.35f, 0.92f));
    }

    System.Collections.IEnumerator StarBurst()
    {
        const int n = 16;
        burst = LUUI.Node(scene, "Yildizlar");
        LUUI.Stretch(burst);
        var st = new Image[n];
        for (int i = 0; i < n; i++)
        {
            st[i] = LUUI.Img(burst, "Yildiz", LUSkin.Icon("ikon_yildiz", LUUI.Circle), Color.white);
            st[i].preserveAspect = true;
            LUUI.Place(st[i].rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.one * (46 + i % 3 * 18));
        }
        for (float t = 0; t < 1.3f; t += Time.unscaledDeltaTime)
        {
            if (burst == null) yield break;
            float k = t / 1.3f;
            for (int i = 0; i < n; i++)
            {
                float a = (i + 0.5f) * Mathf.PI * 2f / n;
                float r = LUUI.EaseOut(k) * (1f + i % 2 * 0.25f);
                st[i].rectTransform.anchoredPosition = new Vector2(Mathf.Cos(a) * 430f * r, Mathf.Sin(a) * 250f * r - 90f * k * k);
                st[i].rectTransform.localRotation = Quaternion.Euler(0, 0, k * 200f * (i % 2 == 0 ? 1 : -1));
                st[i].color = LUUI.A(Color.white, Mathf.Clamp01((1f - k) * 2.2f));
            }
            yield return null;
        }
        ClearBurst();
    }

    void ClearBurst()
    {
        if (burst != null) Destroy(burst.gameObject);
        burst = null;
    }

    // buyuk mimari yamalar (cati, kaldirim) buyuyerek degil, belirerek gelir
    System.Collections.IEnumerator FadeIn(Image img, float dur = 0.8f)
    {
        for (float t = 0; t < dur; t += Time.unscaledDeltaTime)
        {
            img.color = LUUI.A(Color.white, t / dur);
            yield return null;
        }
        img.color = Color.white;
    }

    void Refresh()
    {
        bool party = celebrate >= 0;
        int a = party ? celebrate : LUDukkanData.Area;
        int done = party ? LUDukkanData.TasksPerArea : LUDukkanData.TaskInArea;
        ClearBurst();
        donePanel.gameObject.SetActive(party);
        list.gameObject.SetActive(!party);
        BuildSceneItems(a);
        areaTitle.text = LUDukkanData.AreaName(a);
        areaSub.text = LUDukkanData.AllDone && !party ? LULoc.T("shop.allDone") : LULoc.F("shop.areaOf", a + 1, LUDukkanData.AreaCount);
        progressFill.anchorMax = new Vector2(done / (float)LUDukkanData.TasksPerArea, 1);
        for (int i = 0; i < LUDukkanData.TasksPerArea; i++)
        {
            bool isDone = i < done;
            bool isNext = i == done && !LUDukkanData.AllDone;
            taskNames[i].text = LUDukkanData.TaskName(a, i);
            taskNames[i].color = LUUI.Ink;
            LUSkin.Use(rows[i], isDone ? "UI/satir_tamam" : isNext ? "UI/satir" : "UI/satir_kilit", LUSkin.RowBorder);
            taskChecks[i].gameObject.SetActive(isDone);
            taskBtns[i].root.gameObject.SetActive(!isDone);
            taskBtns[i].label.text = LULoc.F(LUDukkanData.Costs[a][i] == 1 ? "menu.star1" : "shop.cost", LUDukkanData.Costs[a][i]);
            bool can = isNext && LUSave.stars >= LUDukkanData.Costs[a][i];
            LUUI.Recolor(taskBtns[i], can ? LUUI.Green : (isNext ? LUUI.Copper : LUUI.Disabled));
            taskBtns[i].button.interactable = isNext;
            sceneParts[i].color = isDone ? Color.white : Undone;
        }
    }

#if UNITY_EDITOR || UNITY_WEBGL
    public void TapNextDebug() { if (celebrate >= 0) NextArea(); else taskBtns[LUDukkanData.TaskInArea].button.onClick.Invoke(); }
#endif

    void OnTask(int i)
    {
        if (i != LUDukkanData.TaskInArea) return;
        if (LUSave.stars < LUDukkanData.NextCost) { LUApp.I.Toast(LULoc.T("shop.needStars")); return; }
        int reward = LUDukkanData.CoinsFor(LUDukkanData.NextCost);
        bool areaDone = LUDukkanData.DoNext();
        LUAudio.Repair();
        if (areaDone) LUAudio.Region();
        if (areaDone) Celebrate(LUSave.tasksDone / LUDukkanData.TasksPerArea - 1);
        else
        {
            LUApp.I.Toast(LULoc.F("shop.taskDone", reward));
            Refresh();
        }
        var part = sceneParts[i];
        if (part.rectTransform.sizeDelta.x > 420f) StartCoroutine(FadeIn(part));
        else StartCoroutine(LUUI.Pop(part.rectTransform, 0.4f, 0.4f));
    }

    public override bool Back() { Close(); return true; }
    void Close()
    {
        Hide(0.2f);
        LUApp.I.Menu.Refresh();
        LUApp.I.Map.Refresh();
    }
}
