using UnityEngine;
using UnityEngine.UI;

// Dukkani onarma (meta katman): bolum gecince kazanilan yildizlar gorevlere harcanir.
// Her bolge 6 gorev (1,1,2,2,3,3 yildiz = 12). Gorev +40 altin, bolge bitince +400 altin ve her guclendiriciden 1.
public static class LUDukkanData
{
    public const int TasksPerArea = 6;
    public static readonly int[] Cost = { 1, 1, 2, 2, 3, 3 };
    public const int TaskCoins = 40, AreaCoins = 400;

    // [bolge] = { ad TR, ad EN, gorev1 TR, gorev1 EN, ... }
    public static readonly string[][] Areas =
    {
        new[] { "Tezgâh", "The Counter",
            "Tezgâhı sil", "Wipe the counter", "Teraziyi onar", "Fix the scale", "Kasayı kur", "Set up the till",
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
    public static int NextCost => AllDone ? 0 : Cost[TaskInArea];
    public static bool CanDoNext => !AllDone && LUSave.stars >= NextCost;

    public static string AreaName(int a) => Areas[a][LULoc.English ? 1 : 0];
    public static string TaskName(int a, int t) => Areas[a][2 + t * 2 + (LULoc.English ? 1 : 0)];

    // sonraki gorevi yap; bolge bittiyse true
    public static bool DoNext()
    {
        if (!CanDoNext) return false;
        LUSave.stars -= NextCost;
        LUSave.tasksDone++;
        LUSave.coins += TaskCoins;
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
    Text areaTitle, areaSub, starsText, coinText;
    RectTransform list, progressFill, scene, sceneLayer;
    int builtArea = -2;
    float pulse;

    // bolge cizimleri: bos oda + dolu oda farkindan cikarilan yamalar (ArtAI/isle_dukkan_maske.py)
    // konum: sahne biriminde (980 x 553) sol-ust; cizim sirasi arkadan one
    static readonly string[] AreaBg = { "sahne", "sahne2" };
    static readonly string[][] AreaArt =
    {
        new[] { "t1_tezgah", "t2_terazi", "t3_kasa", "t4_tepsiler", "t5_kepceler", "t6_tabela" },
        new[] { "v1_cam", "v2_raflar", "v3_isiklar", "v4_kutular", "v5_cini", "v6_sus" },
    };
    static readonly Vector2[][] AreaPos =
    {
        new[] { new Vector2(200.0f, 326.8f), new Vector2(261.2f, 209.0f), new Vector2(578.3f, 243.2f), new Vector2(220.9f, 119.3f), new Vector2(641.3f, 166.8f), new Vector2(359.6f, 0.0f) },
        new[] { new Vector2(333.3f, 320.7f), new Vector2(99.4f, 197.1f), new Vector2(177.6f, 0.0f), new Vector2(713.4f, 372.5f), new Vector2(697.5f, 171.9f), new Vector2(318.9f, 49.4f) },
    };
    static readonly int[][] AreaOrder =
    {
        new[] { 3, 4, 5, 0, 2, 1 },  // raf, kepce, tabela, tezgah, kasa, terazi
        new[] { 5, 2, 4, 1, 0, 3 },  // sus, isiklar, cini, raflar, vitrin cami, kutular
    };
    Image sceneBg;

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
        int next = LUDukkanData.TaskInArea;
        if (LUDukkanData.AllDone || next >= LUDukkanData.TasksPerArea) return;
        if (sceneParts[next] == null) return;   // ekran henuz kurulmadi
        pulse += Time.unscaledDeltaTime;
        var c = Undone;
        c.a = Mathf.Lerp(0.15f, 0.42f, 0.5f + 0.5f * Mathf.Sin(pulse * 2.6f));
        sceneParts[next].color = c;
    }

    static readonly Color Undone = new Color(1f, 1f, 1f, 0f);  // yapilmamis esya gorunmez; siradaki soluk onizleme olarak nefes alir
    readonly Text[] taskNames = new Text[LUDukkanData.TasksPerArea];
    readonly LUUI.ButtonParts[] taskBtns = new LUUI.ButtonParts[LUDukkanData.TasksPerArea];
    readonly Image[] taskChecks = new Image[LUDukkanData.TasksPerArea];
    readonly Image[] sceneParts = new Image[LUDukkanData.TasksPerArea];

    protected override void Build()
    {
        LUUI.Backdrop(transform, "Backgrounds/arka_ana", LUUI.Hex("4A2536"));
        var safe = SafeArea();

        var back = LUSkin.Icon("ikon_geri") != null
            ? LUUI.IconBtn(safe, "Geri", LUSkin.Icon("ikon_geri"), LUUI.WalnutPanel, LUUI.DarkPill, Close, 0.62f)
            : LUUI.Btn(safe, "Geri", "<", LUUI.WalnutPanel, LUUI.DarkPill, LUUI.Cream, 70, Close, 30, 8);
        LUUI.Place(back.root, new Vector2(0, 1), new Vector2(30, -30), new Vector2(130, 130), new Vector2(0, 1));
        coinText = LUUI.CoinPill(safe, new Vector2(1, 1), new Vector2(-30, -40), out var coinRoot);
        coinRoot.pivot = new Vector2(1, 1);
        var star = LUUI.Panel(safe, "Yildiz", LUUI.DarkPill, 60f).rectTransform;
        LUUI.Place(star, new Vector2(1, 1), new Vector2(-30, -150), new Vector2(300, 90), new Vector2(1, 1));
        starsText = LUUI.Txt(star, "Sayi", "", 42, LUUI.Gold, true);
        LUUI.Stretch(starsText.rectTransform, 10, 0, 10, 0);
        LUMenu.StarIcon(star, starsText);

        areaTitle = LUUI.Txt(safe, "Bolge", "", 84, LUUI.Gold, true);
        LUUI.Place(areaTitle.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -250), new Vector2(1000, 110), new Vector2(0.5f, 1));
        LUUI.Outline(areaTitle, LUUI.CopperDark, 5f);
        areaSub = LUUI.Txt(safe, "Alt", "", 40, LUUI.Cream, true);
        LUUI.Place(areaSub.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -360), new Vector2(1000, 60), new Vector2(0.5f, 1));

        // bolge sahnesi: dukkan ici cizimi + her gorevde yerine gelen esya
        scene = LUUI.Node(safe, "Sahne");
        LUUI.Place(scene, new Vector2(0.5f, 1), new Vector2(0, -440), new Vector2(980, 553), new Vector2(0.5f, 1));
        var sbg = LUSkin.Art("Dukkan/sahne");
        if (sbg != null)
        {
            var frame = LUUI.Panel(scene, "Cerceve", LUUI.Copper, 48f).rectTransform;
            LUUI.Stretch(frame, -14, -14, -14, -14);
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
        for (int i = 0; i < LUDukkanData.TasksPerArea; i++)
        {
            var part = LUUI.Img(sceneLayer, "Parca" + i, null, Color.white);
            sceneParts[i] = part;
        }
        BuildSceneItems(-1);

        var bar = LUUI.Panel(safe, "Ilerleme", LUUI.DarkPill, 24f).rectTransform;
        LUUI.Place(bar, new Vector2(0.5f, 1), new Vector2(0, -1018), new Vector2(900, 48), new Vector2(0.5f, 1));
        progressFill = LUUI.Panel(bar, "Dolu", LUUI.Gold, 24f).rectTransform;
        progressFill.anchorMin = Vector2.zero; progressFill.anchorMax = new Vector2(0, 1);
        progressFill.offsetMin = new Vector2(5, 5); progressFill.offsetMax = new Vector2(-5, -5);

        list = LUUI.Node(safe, "Gorevler");
        list.anchorMin = new Vector2(0, 0); list.anchorMax = new Vector2(1, 1);
        list.offsetMin = new Vector2(50, 40); list.offsetMax = new Vector2(-50, -1093);
        var vl = list.gameObject.AddComponent<VerticalLayoutGroup>();
        vl.spacing = 18;
        vl.childControlWidth = true; vl.childControlHeight = true;
        vl.childForceExpandWidth = true; vl.childForceExpandHeight = true;
        for (int i = 0; i < LUDukkanData.TasksPerArea; i++)
        {
            int k = i;
            var row = LUUI.Panel(list, "Gorev" + i, LUUI.Cream, 30f).rectTransform;
            taskNames[i] = LUUI.Txt(row, "Ad", "", 42, LUUI.Ink, true, TextAnchor.MiddleLeft);
            LUUI.Stretch(taskNames[i].rectTransform, 40, 0, 340, 0);
            taskNames[i].resizeTextForBestFit = true; taskNames[i].resizeTextMinSize = 26; taskNames[i].resizeTextMaxSize = 42;
            var b = LUUI.Btn(row, "Yap", "", LUUI.Green, LUUI.GreenDark, Color.white, 38, () => OnTask(k), 30f, 8f);
            b.root.anchorMin = b.root.anchorMax = new Vector2(1, 0.5f);
            b.root.pivot = new Vector2(1, 0.5f);
            b.root.anchoredPosition = new Vector2(-24, 0);
            b.root.sizeDelta = new Vector2(290, 100);
            taskBtns[i] = b;
            var chk = LUUI.Img(row, "Tamam", LUUI.Circle, LUUI.Green);
            chk.rectTransform.anchorMin = chk.rectTransform.anchorMax = new Vector2(1, 0.5f);
            chk.rectTransform.pivot = new Vector2(1, 0.5f);
            chk.rectTransform.anchoredPosition = new Vector2(-110, 0);
            chk.rectTransform.sizeDelta = new Vector2(90, 90);
            var tick = LUUI.Img(chk.rectTransform, "Tik", LUSprites.Check, Color.white);
            LUUI.Stretch(tick.rectTransform, 14, 14, 14, 14);
            taskChecks[i] = chk;
        }
    }

    protected override void OnShow() => Refresh();

    void Refresh()
    {
        coinText.text = LUSave.coins.ToString("N0");
        starsText.text = LULoc.F(LUSave.stars == 1 ? "menu.star1" : "menu.stars", LUSave.stars);
        int a = LUDukkanData.Area;
        int done = LUDukkanData.TaskInArea;
        BuildSceneItems(a);
        areaTitle.text = LUDukkanData.AreaName(a);
        areaSub.text = LUDukkanData.AllDone ? LULoc.T("shop.allDone") : LULoc.F("shop.areaOf", a + 1, LUDukkanData.AreaCount);
        progressFill.anchorMax = new Vector2(done / (float)LUDukkanData.TasksPerArea, 1);
        for (int i = 0; i < LUDukkanData.TasksPerArea; i++)
        {
            bool isDone = i < done;
            bool isNext = i == done && !LUDukkanData.AllDone;
            taskNames[i].text = LUDukkanData.TaskName(a, i);
            taskNames[i].color = isDone ? LUUI.InkSoft : LUUI.Ink;
            taskChecks[i].gameObject.SetActive(isDone);
            taskBtns[i].root.gameObject.SetActive(!isDone);
            taskBtns[i].label.text = LULoc.F(LUDukkanData.Cost[i] == 1 ? "menu.star1" : "shop.cost", LUDukkanData.Cost[i]);
            bool can = isNext && LUSave.stars >= LUDukkanData.Cost[i];
            LUUI.Recolor(taskBtns[i], can ? LUUI.Green : (isNext ? LUUI.Copper : LUUI.Disabled));
            taskBtns[i].button.interactable = isNext;
            sceneParts[i].color = isDone ? Color.white : Undone;
        }
    }

    void OnTask(int i)
    {
        if (i != LUDukkanData.TaskInArea) return;
        if (LUSave.stars < LUDukkanData.NextCost) { LUApp.I.Toast(LULoc.T("shop.needStars")); return; }
        bool areaDone = LUDukkanData.DoNext();
        LUAudio.Unlock();
        StartCoroutine(LUUI.Pop(sceneParts[i].rectTransform, 0.4f, 0.4f));
        LUApp.I.Toast(areaDone ? LULoc.F("shop.areaDone", LUDukkanData.AreaCoins) : LULoc.F("shop.taskDone", LUDukkanData.TaskCoins));
        Refresh();
    }

    void Close()
    {
        Hide(0.2f);
        LUApp.I.Menu.Refresh();
    }
}
