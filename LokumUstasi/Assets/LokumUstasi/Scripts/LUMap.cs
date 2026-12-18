using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Bolum haritasi: ana sayfadaki "Bolum N" dugmesiyle acilir. 12 bolumluk bolgeler tek bir yolla birbirine baglidir
// (500 bolum = 42 bolge; 8 manzara sirayla doner, her turda gunun baska bir vakti ve aynalanmis yol). Siradaki bolge bulutlarin altindadir;
// bolgenin son bolumu gecilince bulutlar dagilir.
// Gorseller ve yol ekseni (Harita/yol.txt: bolge basina bir satir, alttan yukari): ArtAI/harita.py
public class LUMap : LUScreen
{
    public const int PerSection = 12;
    const float W = 1080f, ArtH = 1912f, Step = 1842f;   // resimler 70 birim ust uste biner (harita.py FADE), alttaki kenar yumusak
    const float Foot = 250f, Peek = 1500f;               // Foot: yolun basindaki bulutlar · Peek: kapali bolgenin gorunen kismi

    static int LastSection => SectionOf(LULevels.Total - 1);
    static int EndOf(int s) => Mathf.Min((s + 1) * PerSection, LULevels.Total);   // bolgenin son bolumu
    static int CountIn(int s) => Mathf.Max(0, EndOf(s) - s * PerSection);   // son bolgede 8 durak
    bool Finished => shown >= LULevels.Total;
    int Cur => Mathf.Min(shown, LULevels.Total - 1);

    // her turda (8 bolge) gunun vakti degisir, tek turlarda manzara aynalanir
    static readonly Color[] Light = { Color.white, new Color(1f, 0.82f, 0.68f), new Color(0.55f, 0.62f, 0.95f), new Color(1f, 0.86f, 0.92f), new Color(0.82f, 0.92f, 1f), new Color(1f, 0.93f, 0.72f) };
    static int Tour(int s) { Road0(0); return s / roads.Count; }
    static bool Mirror(int s) => Tour(s) % 2 == 1;
    static Color LightOf(int s) => Light[Tour(s) % Light.Length];

    // yol ekseni: bolge resminin ustunden asagi (x, y)
    static List<Vector2[]> roads;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetRoads() { roads = null; tasks = null; }
    static Vector2[] Road0(int s)
    {
        if (roads == null)
        {
            roads = new List<Vector2[]>();
            foreach (var line in Resources.Load<TextAsset>("Art/Harita/yol").text.Split('\n'))
            {
                var l = new List<Vector2>();
                foreach (var w in line.Trim().Split(' ')) { var p = w.Split(','); if (p.Length == 2) l.Add(new Vector2(int.Parse(p[0]), int.Parse(p[1]))); }
                if (l.Count > 1) roads.Add(l.ToArray());
            }
        }
        return roads[s % roads.Count];
    }
    static Vector2[] Road(int s)
    {
        var r = Road0(s);
        if (!Mirror(s)) return r;
        var q = new Vector2[r.Length];
        for (int i = 0; i < r.Length; i++) q[i] = new Vector2(W - r[i].x, r[i].y);
        return q;
    }
    // tabela_ayna.png yeri, doku oraninda (harita.py yazdirir)
    static readonly Rect SignRect = new Rect(389f / 1156f, 184f / 2047f, 162f / 1156f, 77f / 2047f);
    static int Art(int s) { Road0(0); return s % roads.Count; }

    static float Length(Vector2[] r) { float l = 0; for (int i = 1; i < r.Length; i++) l += Vector2.Distance(r[i - 1], r[i]); return l; }
    static Vector2 Along(Vector2[] r, float d)
    {
        for (int i = 1; i < r.Length; i++) { float k = Vector2.Distance(r[i - 1], r[i]); if (d <= k) return Vector2.Lerp(r[i - 1], r[i], d / Mathf.Max(0.01f, k)); d -= k; }
        return r[r.Length - 1];
    }
    // duraklar yola esit aralikla dizilir
    static float NodeDist(int s, Vector2[] r, int i) => 150f + (Length(r) - 340f) * i / Mathf.Max(1, CountIn(s) - 1);

    // onarimlar: toplam yildiz maliyeti = kacinci bolumden sonra yapilabildigi; o bolumun duraginin yaninda durur
    class Task { public int area, i, need; }
    static Dictionary<int, List<Task>> tasks;
    static readonly List<Task> none = new List<Task>();
    static List<Task> TasksIn(int s)
    {
        if (tasks == null)
        {
            tasks = new Dictionary<int, List<Task>>();
            int sum = 0;
            for (int a = 0; a < LUDukkanData.AreaCount; a++)
                for (int i = 0; i < LUDukkanData.TasksPerArea; i++)
                {
                    sum += LUDukkanData.Costs[a][i];
                    int sec = SectionOf(sum - 1);
                    if (!tasks.TryGetValue(sec, out var l)) tasks[sec] = l = new List<Task>();
                    l.Add(new Task { area = a, i = i, need = sum });
                }
        }
        return tasks.TryGetValue(s, out var r) ? r : none;
    }

    class Node { public RectTransform root, star; public Image plate; public Text num; public int level; }
    class Section { public RectTransform root, marks; public List<RectTransform> mist = new List<RectTransform>(); public List<Vector2> mistHome = new List<Vector2>(); public Node[] nodes; public List<Task> jobs; public Image[] ticks, pics; public GameObject[] alerts; }
    class Puff { public RectTransform rt; public Image img; public Vector2 home; public float phase, side; }

    RectTransform content, cloudLayer, token, tokenShadow, topBar, lockTag, splash;
    Text areaName, areaRange, splashText;
    int named = -1;
    ScrollRect scroll;
    Text lockText;
    LUUI.ButtonParts play;
    Image haze;
    readonly Dictionary<int, Section> sections = new Dictionary<int, Section>();
    readonly List<RectTransform> foot = new List<RectTransform>();
    readonly List<Puff> puffs = new List<Puff>();
    int shown;             // haritada "siradaki" olarak gorunen bolum (gecilen sayisi)
    int open;              // bulutsuz son bolge
    bool animating, parting;
    Vector2 tokenPos;
    float hop, stretch = 1f, tilt;

    // lokum ciragi (ArtAI/cirak.py): duruyor, zipliyor, iniyor, seviniyor. "Zipla" saga, digerleri sola bakar.
    enum Pose { Stand, Jump, Land, Cheer }
    static readonly string[] PoseArt = { "cirak_dur", "cirak_zipla", "cirak_in", "cirak_sevin" };
    Image tokenImg;
    Pose pose;
    float look = 1f;        // +1 saga, -1 sola bakar
    float cheerUntil;
    void SetPose(Pose p) { pose = p; tokenImg.sprite = LUSkin.Art("Harita/" + PoseArt[(int)p]); }
    void LookAtNode(int level) { look = NodePos(level).x >= RestPos(level).x ? 1f : -1f; }

    static int SectionOf(int level) => level / PerSection;
    // icerik koordinati: x ortadan, y alttan
    static Vector2 ToContent(int s, Vector2 p) => new Vector2(p.x - W * 0.5f, Foot + s * Step + ArtH - p.y);
    static Vector2 NodePos(int level) { var r = Road(SectionOf(level)); return ToContent(SectionOf(level), Along(r, NodeDist(SectionOf(level), r, level % PerSection))); }

    protected override void Build()
    {
        var bg = LUUI.Img(transform, "Zemin", null, LUUI.Hex("F3E3E0"), true);
        LUUI.Stretch(bg.rectTransform);

        var view = LUUI.Stretch(LUUI.Node(transform, "Pencere"));
        view.gameObject.AddComponent<Image>().color = new Color(0, 0, 0, 0);
        scroll = view.gameObject.AddComponent<ScrollRect>();
        scroll.horizontal = false;
        scroll.movementType = ScrollRect.MovementType.Clamped;
        scroll.scrollSensitivity = 40;
        scroll.decelerationRate = 0.12f;
        content = LUUI.Node(view, "Icerik");
        content.anchorMin = content.anchorMax = new Vector2(0.5f, 0);
        content.pivot = new Vector2(0.5f, 0);
        content.sizeDelta = new Vector2(W, 100);
        scroll.content = content; scroll.viewport = view;
        scroll.onValueChanged.AddListener(_ => Ensure());

        // yol bulutlarin icinden baslar
        for (int i = 0; i < 5; i++)
        {
            var fc = LUUI.Img(content, "AltBulut", LUSkin.Art("Harita/bulut" + (i + 1) % 4), Color.white);
            LUUI.Place(fc.rectTransform, new Vector2(0.5f, 0), new Vector2(-620 + i * 310, i % 2 == 0 ? 90 : 150), new Vector2(860, 480), new Vector2(0.5f, 0.5f));
            foot.Add(fc.rectTransform);
        }

        cloudLayer = LUUI.Node(content, "Bulutlar");
        cloudLayer.anchorMin = cloudLayer.anchorMax = new Vector2(0.5f, 0); cloudLayer.pivot = new Vector2(0.5f, 0);
        cloudLayer.sizeDelta = Vector2.zero;
        haze = LUUI.Img(cloudLayer, "Pus", null, LUUI.Hex("F1DDE2"));
        LUUI.Place(haze.rectTransform, new Vector2(0.5f, 0), new Vector2(0, 330), new Vector2(2400, Peek + 600), new Vector2(0.5f, 0));
        for (int r = 0; r < 10; r++)
            for (int c = 0; c < 3; c++)
            {
                var im = LUUI.Img(cloudLayer, "Bulut", LUSkin.Art("Harita/bulut" + (r * 2 + c) % 4), Color.white);
                float x = -430 + c * 430 + ((r & 1) == 0 ? 70 : -70), y = 130 + r * 160 + (c == 1 ? 40 : 0);
                var pf = new Puff { rt = im.rectTransform, img = im, home = new Vector2(x, y), phase = r * 1.7f + c * 2.3f, side = x + (c == 1 ? (r & 1) * 2 - 1 : 0) < 0 ? -1 : 1 };
                LUUI.Place(pf.rt, new Vector2(0.5f, 0), pf.home, new Vector2(880, 560), new Vector2(0.5f, 0.5f));
                if ((r + c & 1) == 1) pf.rt.localScale = new Vector3(-1, 1, 1);
                puffs.Add(pf);
            }
        // alttaki sira en ustte cizilsin
        for (int i = 0; i < puffs.Count; i++) puffs[i].rt.SetSiblingIndex(1 + puffs.Count - 1 - i);
        var lt = LUUI.Img(cloudLayer, "Kilit", null, Color.white);
        LUSkin.Use(lt, "UI/mesaj", new Vector4(130, 83, 130, 83));
        lockTag = lt.rectTransform;
        LUUI.Place(lockTag, new Vector2(0.5f, 0), new Vector2(0, 470), new Vector2(820, 150), new Vector2(0.5f, 0.5f));
        var lk = LUUI.Img(lockTag, "Ikon", LUSkin.Art("Harita/kilit"), Color.white);
        LUUI.Place(lk.rectTransform, new Vector2(0.5f, 1), new Vector2(0, 92), new Vector2(230, 260), new Vector2(0.5f, 0.5f));
        lockText = LUUI.Txt(lockTag, "Yazi", "", 40, LUUI.Cream, true);
        LUUI.Stretch(lockText.rectTransform, 100, 18, 100, 14);
        lockText.resizeTextForBestFit = true; lockText.resizeTextMinSize = 26; lockText.resizeTextMaxSize = 40;
        lockText.verticalOverflow = VerticalWrapMode.Truncate;

        var ts = LUUI.Img(content, "Golge", LUSkin.Art("Harita/cirak_golge"), new Color(0.15f, 0.08f, 0.02f, 0.5f));
        tokenShadow = ts.rectTransform; ts.preserveAspect = false;
        LUUI.Place(tokenShadow, new Vector2(0.5f, 0), Vector2.zero, new Vector2(190, 72), new Vector2(0.5f, 0.5f));
        tokenImg = LUUI.Img(content, "Cirak", null, Color.white);
        token = tokenImg.rectTransform;
        LUUI.Place(token, new Vector2(0.5f, 0), Vector2.zero, new Vector2(198, 186), new Vector2(0.5f, 0.04f));
        SetPose(Pose.Stand);

        // ust cubuk
        var cor = LUUI.Img(transform, "Kornis", LUSkin.Art("Harita/kornis"), Color.white, true);
        cor.preserveAspect = false;
        topBar = cor.rectTransform;
        topBar.anchorMin = new Vector2(0, 1); topBar.anchorMax = new Vector2(1, 1); topBar.pivot = new Vector2(0.5f, 1);
        LUUI.DropShadow(cor, LUUI.A(Color.black, 0.45f), 10f);
        var safe = SafeArea();
        var back = LUUI.IconBtn(safe, "Geri", LUSkin.Icon("ikon_geri"), LUUI.WalnutPanel, LUUI.DarkPill, Close, 0.62f);
        LUUI.Place(back.root, new Vector2(0, 1), new Vector2(26, -14), new Vector2(122, 122), new Vector2(0, 1));
        LUUI.StatPill(safe, "ikon_yildiz", new Vector2(1, 1), new Vector2(-30, -28), 216, out _);
        LUUI.StatPill(safe, "ikon_coin", new Vector2(1, 1), new Vector2(-272, -28), 310, out _);

        // bolge adi: ust cubuga asili sancak, kaydirdikca degisir
        var rb = LUUI.Img(safe, "Sancak", null, Color.white);
        LUUI.Ribbon(rb);
        LUUI.Place(rb.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -134), new Vector2(600, 140), new Vector2(0.5f, 1));
        areaName = LUUI.OneLine(LUUI.Fancy(LUUI.Txt(rb.rectTransform, "Ad", "", 52, LUUI.Cream, true)), 28);
        LUUI.Stretch(areaName.rectTransform, 92, 50, 92, 12);
        LUUI.DropShadow(areaName, LUUI.A(Color.black, 0.35f), 4f);
        var rt2 = LUUI.Img(rb.rectTransform, "Aralik", null, Color.white);
        LUSkin.Use(rt2, "UI/etiket", new Vector4(96, 59, 96, 59));
        LUUI.Place(rt2.rectTransform, new Vector2(0.5f, 0), new Vector2(0, 6), new Vector2(310, 54), new Vector2(0.5f, 0.5f));
        areaRange = LUUI.OneLine(LUUI.Txt(rt2.rectTransform, "Yazi", "", 29, LUUI.Ink, true), 18);
        LUUI.Stretch(areaRange.rectTransform, 30, 5, 30, 7);

        // yeni bolge acilis yazisi
        var sp = LUUI.Img(transform, "YeniBolge", null, Color.white);
        LUUI.Ribbon(sp);
        splash = LUUI.Place(sp.rectTransform, new Vector2(0.5f, 0.56f), Vector2.zero, new Vector2(1000, 232), new Vector2(0.5f, 0.5f));
        splashText = LUUI.OneLine(LUUI.Fancy(LUUI.Txt(splash, "Ad", "", 86, Color.white, true)), 40);
        LUUI.Stretch(splashText.rectTransform, 160, 86, 160, 24);
        LUUI.DropShadow(splashText, LUUI.A(Color.black, 0.4f), 5f);
        splash.gameObject.SetActive(false);

        play = LUUI.Btn(safe, "Oyna", "", LUUI.Green, LUUI.GreenDark, Color.white, 78, OnPlay, 60f, 14f);
        LUUI.Place(play.root, new Vector2(0.5f, 0), new Vector2(0, 34), new Vector2(640, 182), new Vector2(0.5f, 0));
        LUUI.OneLine(LUUI.Fancy(play.label), 44);
        play.label.rectTransform.offsetMin = new Vector2(112, play.label.rectTransform.offsetMin.y + 30);
        play.label.rectTransform.offsetMax = new Vector2(-112, play.label.rectTransform.offsetMax.y - 30);
    }

    // ---------- Bolge ----------

    static void Tap(Image img, UnityEngine.Events.UnityAction a)
    {
        img.raycastTarget = true;
        var b = img.gameObject.AddComponent<Button>();
        b.transition = Selectable.Transition.None;
        b.navigation = new Navigation { mode = Navigation.Mode.None };
        b.onClick.AddListener(a); b.onClick.AddListener(() => LUAudio.Click());
    }

    Section Make(int s)
    {
        var sec = new Section();
        var root = sec.root = LUUI.Node(content, "Bolge" + s);
        root.anchorMin = new Vector2(0, 0); root.anchorMax = new Vector2(1, 0); root.pivot = new Vector2(0.5f, 0);
        root.anchoredPosition = new Vector2(0, Foot + s * Step);
        root.sizeDelta = new Vector2(0, ArtH);
        sections[s] = sec;
        // duraklar ayri katmanda: ustteki bolgenin kenari ve ek yerindeki bulutlar onlari ortmesin; kapali bolgede gizli
        var marks = sec.marks = LUUI.Node(content, "Duraklar" + s);
        marks.anchorMin = root.anchorMin; marks.anchorMax = root.anchorMax; marks.pivot = root.pivot;
        marks.anchoredPosition = root.anchoredPosition; marks.sizeDelta = root.sizeDelta;
        marks.gameObject.SetActive(s <= open);

        var art = LUUI.Img(root, "Manzara", LUSkin.Art("Harita/bolge" + Art(s)), Color.white);
        art.preserveAspect = false; LUUI.Stretch(art.rectTransform);
        if (Mirror(s)) art.rectTransform.localScale = new Vector3(-1, 1, 1);
        Image sign = null;
        if (Mirror(s) && Art(s) == 0)   // dukkan tabelasi ters okunmasin
        {
            sign = LUUI.Img(art.transform, "Tabela", LUSkin.Art("Harita/tabela_ayna"), Color.white);
            sign.preserveAspect = false;
            sign.rectTransform.anchorMin = new Vector2(SignRect.xMin, 1f - SignRect.yMax); sign.rectTransform.anchorMax = new Vector2(SignRect.xMax, 1f - SignRect.yMin);
            sign.rectTransform.offsetMin = sign.rectTransform.offsetMax = Vector2.zero;
        }
        // yeni tura girerken isik bolge boyunca yavasca degisir
        Color lightTop = LightOf(s), lightLow = s > 0 ? LightOf(s - 1) : lightTop;
        if (lightLow == lightTop) art.color = lightTop;
        else { var g = art.gameObject.AddComponent<LUVerticalTint>(); g.low = lightLow; g.top = lightTop; }
        if (sign != null) sign.color = Color.Lerp(lightLow, lightTop, 1f - SignRect.center.y);
        var road = Road(s);

        // bolgelerin birlestigi yerde yolun iki yaninda alcak bulutlar (binalarin gecisini ortsun, yola degmesin)
        if (s > 0)
            for (int i = 0; i < 4; i++)
            {
                float sx = i < 2 ? -1 : 1;
                var home = new Vector2(road[0].x - W * 0.5f + sx * (i % 2 == 0 ? 385 : 540), i % 2 == 0 ? 18 : 78);
                var mi = LUUI.Img(root, "Sis", LUSkin.Art("Harita/bulut" + (i + s) % 4), LUUI.A(Color.Lerp(Color.white, lightLow, 0.7f), 0.96f));
                LUUI.Place(mi.rectTransform, new Vector2(0.5f, 0), home, new Vector2(i % 2 == 0 ? 400 : 520, i % 2 == 0 ? 240 : 300), new Vector2(0.5f, 0.5f));
                if (i % 2 == 1) mi.rectTransform.localScale = new Vector3(-1, 1, 1);
                sec.mist.Add(mi.rectTransform); sec.mistHome.Add(home);
            }

        // onarimlar: duragin yaninda esyanin kucuk resmi
        var jobs = sec.jobs = TasksIn(s);
        sec.ticks = new Image[jobs.Count]; sec.pics = new Image[jobs.Count]; sec.alerts = new GameObject[jobs.Count];
        for (int i = 0; i < jobs.Count; i++)
        {
            var job = jobs[i];
            int slot = (job.need - 1) % PerSection;
            var p = Along(road, NodeDist(s, road, slot));
            var plate = LUUI.Img(marks, "Onarim" + job.area + "_" + job.i, LUSkin.Art("UI/tepsi_mavi"), Color.white);
            var pl = LUUI.Place(plate.rectTransform, new Vector2(0.5f, 1), new Vector2(Mathf.Clamp(p.x - W * 0.5f + 136 * Side(p.x, slot), -478f, 478f), -p.y + (slot == CountIn(s) - 1 ? -22 : 34)), new Vector2(98, 94), new Vector2(0.5f, 0.5f));
            Tap(plate, () => OnTask(job));
            var im = LUUI.Img(pl, "Esya", null, Color.white);
            LUUI.Stretch(im.rectTransform, 13, 13, 13, 13);
            sec.pics[i] = im;
            var tick = LUUI.CheckMark(pl, "Tamam");
            LUUI.Place(tick.rectTransform, new Vector2(1, 1), new Vector2(-2, -2), new Vector2(46, 46), new Vector2(0.5f, 0.5f));
            sec.ticks[i] = tick;
            LUUI.Badge(pl, "Uyari", "!", 38, 56, out var al);
            LUUI.Place(al, new Vector2(1, 1), new Vector2(-2, -2), new Vector2(56, 56), new Vector2(0.5f, 0.5f));
            sec.alerts[i] = al.gameObject;
        }

        // duraklar: ustteki (uzaktaki) once cizilir
        sec.nodes = new Node[CountIn(s)];
        for (int i = sec.nodes.Length - 1; i >= 0; i--)
        {
            var n = new Node { level = s * PerSection + i };
            var p = Along(road, NodeDist(s, road, i));
            n.plate = LUUI.Img(marks, "Durak" + n.level, null, Color.white);
            n.root = LUUI.Place(n.plate.rectTransform, new Vector2(0.5f, 1), new Vector2(p.x - W * 0.5f, -p.y), new Vector2(146, 110), new Vector2(0.5f, 0.5f));
            int lv = n.level;
            Tap(n.plate, () => OnNode(lv));
            n.num = LUUI.OneLine(LUUI.Txt(n.root, "No", (n.level + 1).ToString(), 46, LUUI.Ink, true), 18);
            var st = LUUI.Img(n.root, "Yildiz", LUSkin.Icon("ikon_yildiz"), Color.white);
            n.star = LUUI.Place(st.rectTransform, new Vector2(0.5f, 0), new Vector2(0, 8), new Vector2(58, 58), new Vector2(0.5f, 0.5f));
            sec.nodes[i] = n;
        }
        Order();
        RefreshSection(s);
        return sec;
    }

    // ustteki bolge alttakinin ustune biner (yumusak alt kenari); bulutlar ve lokum en ustte
    void Order()
    {
        var keys = new List<int>(sections.Keys); keys.Sort();
        foreach (int k in keys) sections[k].root.SetAsLastSibling();
        foreach (int k in keys) sections[k].marks.SetAsLastSibling();
        foreach (var f in foot) f.SetAsLastSibling();
        cloudLayer.SetAsLastSibling();
        tokenShadow.SetAsLastSibling();
        token.SetAsLastSibling();
    }

    void RefreshSection(int s)
    {
        var sec = sections[s];
        foreach (var n in sec.nodes) Paint(n);
        for (int i = 0; i < sec.jobs.Count; i++)
        {
            var job = sec.jobs[i];
            int index = job.area * LUDukkanData.TasksPerArea + job.i, done = LUSave.tasksDone;
            sec.ticks[i].gameObject.SetActive(index < done);
            sec.alerts[i].SetActive(index == done && LUDukkanData.CanDoNext);
            // yapilan: esyanin resmi · bekleyen: cekic
            var item = LUSkin.Art("Dukkan/" + LUDukkan.AreaArt[job.area][job.i]);
            bool show = index < done && item != null && item.rect.width < item.rect.height * 2.6f;
            sec.pics[i].sprite = show ? item : LUSkin.Icon("ikon_cekic");
            sec.pics[i].color = new Color(1, 1, 1, index <= done ? 1f : 0.6f);
        }
    }

    // onarim simgesi duragin hangi yaninda (12. durakta bulutun altinda kalmasin diye sagda)
    static float Side(float x, int i) => i == PerSection - 1 || x >= 540f ? 1f : -1f;

    // lokumun duragin yaninda bekledigi yer (onarim simgesinin karsi yani)
    static Vector2 RestPos(int level) { var p = NodePos(level); return p + new Vector2(-138f * Side(p.x + W * 0.5f, level % PerSection), -34f); }

    static string NameOf(int s)
    {
        string name = LULoc.T("map.place" + Art(s)); int t = Tour(s) % Light.Length;
        return t == 0 ? name : name + " · " + LULoc.T("map.time" + t);
    }

    void Paint(Node n)
    {
        bool done = n.level < shown, cur = n.level == shown;
        bool hard = LULevels.Get(n.level + 1).tier >= 1;
        n.plate.sprite = LUSkin.Art("Harita/" + (done ? "durak_gecti" : cur ? "durak_simdi" : hard ? "durak_zor" : "durak_kilitli"));
        var r = n.plate.sprite.rect;
        float w = cur ? 196 : 148;
        n.root.sizeDelta = new Vector2(w, w * r.height / r.width);
        // sayi, halkanin ic dairesinin tam merkezine (olculen merkez, resim oraninda: x, alttan y)
        var c = done ? new Vector2(0.505f, 0.613f) : cur ? new Vector2(0.526f, 0.560f) : hard ? new Vector2(0.503f, 0.557f) : new Vector2(0.508f, 0.612f);
        int size = cur ? 60 : 42;
        n.num.fontSize = n.num.resizeTextMaxSize = size;
        // yazi tipinde rakamlar satir kutusunun ortasindan 0,09 em asagida durur: yukari al
        LUUI.Place(n.num.rectTransform, c, Vector2.zero, new Vector2(w * (cur ? 0.46f : 0.52f), size * 1.35f), new Vector2(0.5f, 0.5f));
        n.num.color = !done && !cur && !hard ? LUUI.Cream : LUUI.Ink;
        n.star.gameObject.SetActive(done);
        if (!cur) n.root.localScale = Vector3.one;
    }

    // tablette harita eni kadar buyur (resim, duraklar ve lokum birlikte); butun olculer harita biriminde
    float Zoom => Mathf.Max(1f, ((RectTransform)transform).rect.width / W);
    float ViewH => ((RectTransform)transform).rect.height / Zoom;
    float ContentH => Foot + (open + 1) * Step + Peek;
    float Cam { get => -content.anchoredPosition.y / content.localScale.x; set => content.anchoredPosition = new Vector2(0, -Mathf.Clamp(value, 0, Mathf.Max(0, ContentH - ViewH)) * content.localScale.x); }
    float CamFor(float y) => Mathf.Clamp(y - ViewH * 0.45f, 0, Mathf.Max(0, ContentH - ViewH));

    // yalniz ekrana yakin bolgeler kurulu durur
    void Ensure()
    {
        float y0 = Cam - 500, y1 = Cam + ViewH + 500;
        for (int s = 0; s <= open + 1; s++)
        {
            float b = Foot + s * Step;
            bool near = b < y1 && b + ArtH > y0;
            bool has = sections.ContainsKey(s);
            if (near && !has) Make(s);
            else if (!near && has && (b > y1 + ArtH || b + ArtH < y0 - ArtH)) { Destroy(sections[s].root.gameObject); Destroy(sections[s].marks.gameObject); sections.Remove(s); }
        }
    }

    void LayoutClouds()
    {
        content.sizeDelta = new Vector2(W, ContentH);
        cloudLayer.gameObject.SetActive(true);
        cloudLayer.anchoredPosition = new Vector2(0, Foot + (open + 1) * Step + 143);   // 12. durak acikta kalsin
        haze.color = LUUI.Hex("F1DDE2");
        lockTag.localScale = Vector3.one;
        foreach (var p in puffs) { p.rt.anchoredPosition = p.home; p.img.color = Color.white; p.rt.localScale = new Vector3(Mathf.Sign(p.rt.localScale.x), 1, 1); }
        RefreshLock();
    }

    void RefreshLock()
    {
        int left = EndOf(open) - shown;
        lockText.text = open == LastSection ? LULoc.T("map.soon") : LULoc.F(left == 1 ? "map.lock1" : "map.lock", left);
    }

    // ---------- Acilis ----------

    protected override void OnShow()
    {
        animating = parting = false;
        hop = tilt = 0f; stretch = 1f;
        splash.gameObject.SetActive(false);
        LUUI.Group(play.root.gameObject).alpha = 1f; play.button.interactable = true;
        float inset = 0f;
        var canvas = GetComponentInParent<Canvas>();
        if (canvas != null && canvas.scaleFactor > 0f) inset = (Screen.height - Screen.safeArea.yMax) / canvas.scaleFactor;
        topBar.sizeDelta = new Vector2(0, 148 + inset);
        topBar.anchoredPosition = Vector2.zero;

        int level = Mathf.Min(LUSave.level, LULevels.Total);
        bool walk = LUSave.mapLevel < level && LUSave.mapLevel >= 0;
        shown = walk ? level - 1 : level;
        LUSave.mapLevel = level; LUSave.Save();
        open = SectionOf(Cur);
        foreach (var sec in sections.Values) { Destroy(sec.root.gameObject); Destroy(sec.marks.gameObject); }
        sections.Clear();
        Canvas.ForceUpdateCanvases();
        content.localScale = Vector3.one * Zoom;
        LayoutClouds();
        scroll.StopMovement(); scroll.enabled = true;
        tokenPos = RestPos(Cur); LookAtNode(Cur); SetPose(Pose.Stand); cheerUntil = 0f;
        Cam = CamFor(NodePos(Cur).y);
        Ensure();
        RefreshTop();
        play.root.localScale = Vector3.one;
        if (walk) StartCoroutine(Walk());
    }

    void RefreshTop()
    {
        play.label.text = Finished ? LULoc.T("menu.end") : LULoc.F("menu.level", shown + 1);
        named = -1;
    }

    // Dukkan'dan donunce
    public void Refresh()
    {
        if (!Visible) return;
        RefreshTop();
        foreach (int s in new List<int>(sections.Keys)) RefreshSection(s);
    }

    bool Covered => LUApp.I.Dukkan.Visible || LUApp.I.Card.Visible || LUApp.I.Guide.Visible;

    // ---------- Ilerleme canlandirmasi ----------

    static bool Finished0(int level) => level >= LULevels.Total;

    IEnumerator Walk()
    {
        animating = true;
        scroll.enabled = false;
        LUUI.Group(play.root.gameObject).alpha = 0f;
        play.button.interactable = false;
        yield return null;
        while (Covered) yield return null;
        yield return new WaitForSecondsRealtime(0.45f);

        int from = shown, to = shown + 1;
        bool gate = !Finished0(to) && SectionOf(to) > open;
        // gecilen durak: turkuaza doner, yildizi yerine oturur
        shown = to;
        if (sections.TryGetValue(SectionOf(from), out var sec))
        {
            var n = sec.nodes[from % PerSection];
            Paint(n);
            LUAudio.Star();
            cheerUntil = Time.unscaledTime + 1.1f;
            Burst(NodePos(from), 10);
            StartCoroutine(LUUI.Pop(n.star, 0.5f, 2.4f));
            StartCoroutine(LUUI.Pop(n.root, 0.4f, 1.35f));
        }
        RefreshTop();
        yield return new WaitForSecondsRealtime(0.55f);

        if (gate) yield return PartClouds();
        if (!Finished) { yield return Hop(from, to); cheerUntil = Time.unscaledTime + 0.9f; }
        else cheerUntil = Time.unscaledTime + 4f;
        if (!Finished && sections.TryGetValue(SectionOf(to), out var sec2))
        {
            var n = sec2.nodes[to % PerSection];
            Paint(n);
            StartCoroutine(LUUI.Pop(n.root, 0.45f, 0.6f));
        }
        RefreshLock();
        scroll.enabled = true;
        animating = false;
        play.button.interactable = true;
        StartCoroutine(LUUI.Pop(play.root, 0.4f, 0.6f));
        yield return LUUI.Fade(LUUI.Group(play.root.gameObject), 1f, 0.2f);
        if (LUApp.Touring || LUApp.I.Menu.StarTip()) yield break;
        // siradaki bolumun penceresi kendiliginden gelir (yeni bolge acildiysa once haritaya baksin)
        yield return new WaitForSecondsRealtime(0.25f);
        if (Finished) LUApp.I.Toast(LULoc.T("map.finished"));
        else if (!gate && Visible && !Covered && !LUApp.I.StartPanel.Visible) LUApp.I.OpenStart();
    }

    // bir duraktan sonrakine yol boyunca (bekleme yerinden bekleme yerine)
    static List<Vector2> Route(int from, int to)
    {
        int s = SectionOf(from), s2 = SectionOf(to);
        var a = Road(s); var r = new List<Vector2> { RestPos(from) };
        float d0 = NodeDist(s, a, from % PerSection) + 90f, d1 = s2 == s ? NodeDist(s, a, to % PerSection) - 90f : Length(a) - 60f;
        for (int q = 0; q <= 14; q++) r.Add(ToContent(s, Along(a, Mathf.Lerp(d0, d1, q / 14f))));
        if (s2 != s)
        {
            var b = Road(s2); float e = NodeDist(s2, b, to % PerSection) - 60f;
            for (int q = 0; q <= 6; q++) r.Add(ToContent(s2, Along(b, Mathf.Lerp(80f, e, q / 6f))));
        }
        r.Add(RestPos(to));
        return r;
    }

    // lokum sicrayarak ilerler: comelir, uzayarak ucar, yere inince ezilir ve toz kaldirir
    IEnumerator Hop(int from, int to)
    {
        cheerUntil = 0f;
        var path = Route(from, to).ToArray();
        float len = Length(path);
        int hops = Mathf.Clamp(Mathf.RoundToInt(len / 165f), 2, 7);
        for (int h = 0; h < hops; h++)
        {
            bool last = h == hops - 1;
            Vector2 a = Along(path, len * h / hops), b = last ? path[path.Length - 1] : Along(path, len * (h + 1) / hops);
            float dir = Mathf.Clamp((b.x - a.x) / 90f, -1f, 1f), high = last ? 150f : 105f, air = last ? 0.46f : 0.36f;
            if (Mathf.Abs(dir) > 0.12f) look = Mathf.Sign(dir);
            // comelme
            for (float t = 0; t < 0.09f; t += Time.unscaledDeltaTime) { stretch = Mathf.Lerp(1f, 0.8f, t / 0.09f); yield return null; }
            SetPose(Pose.Jump);
            for (float t = 0; t < air; t += Time.unscaledDeltaTime)
            {
                float k = t / air;
                tokenPos = Vector2.Lerp(a, b, k);
                hop = 4f * high * k * (1f - k);
                stretch = k < 0.25f ? Mathf.Lerp(0.8f, 1.12f, k / 0.25f) : Mathf.Lerp(1.12f, 1.02f, (k - 0.25f) / 0.75f);
                tilt = -dir * 13f * Mathf.Cos(k * Mathf.PI);
                Cam = Mathf.Lerp(Cam, CamFor(tokenPos.y), 1f - Mathf.Exp(-5f * Time.unscaledDeltaTime));
                Ensure();
                yield return null;
            }
            tokenPos = b; hop = 0f; tilt = 0f;
            SetPose(Pose.Land);
            LUAudio.Hop();
            Dust(b, last ? 8 : 5);
            // inis: ezil ve toparlan
            float down = last ? 0.2f : 0.08f;
            for (float t = 0; t < down; t += Time.unscaledDeltaTime) { float k = t / down; stretch = last ? 1f - 0.16f * Mathf.Cos(k * Mathf.PI * 1.5f) * (1f - k) : Mathf.Lerp(0.86f, 0.97f, k); yield return null; }
        }
        stretch = 1f;
        LookAtNode(to); SetPose(Pose.Cheer);
        LUAudio.Click();
        float c0 = Cam, c1 = CamFor(NodePos(to).y);
        for (float t = 0; t < 0.25f; t += Time.unscaledDeltaTime) { Cam = Mathf.Lerp(c0, c1, LUUI.EaseInOut(t / 0.25f)); yield return null; }
        Cam = c1; Ensure();
    }

    // inis tozu: pudra sekeri bulutu
    void Dust(Vector2 at, int n)
    {
        for (int i = 0; i < n; i++)
        {
            var im = LUUI.Img(content, "Toz", LUSkin.Art("Pieces/isilti"), new Color(1f, 0.96f, 0.9f, 0.9f));
            LUUI.Place(im.rectTransform, new Vector2(0.5f, 0), at + new Vector2(0, 6), Vector2.one * Random.Range(40f, 62f), new Vector2(0.5f, 0.5f));
            float side = (i + 0.5f) / n * 2f - 1f;
            StartCoroutine(Puffing(im, new Vector2(side * Random.Range(120f, 210f), Random.Range(20f, 80f)), Random.Range(0.3f, 0.45f)));
        }
        token.SetAsLastSibling();   // toz lokumun onune gecmesin
    }

    static IEnumerator Puffing(Image im, Vector2 vel, float life)
    {
        var rt = im.rectTransform; Vector2 p0 = rt.anchoredPosition;
        for (float t = 0; t < life; t += Time.unscaledDeltaTime)
        {
            float k = t / life;
            rt.anchoredPosition = p0 + vel * LUUI.EaseOut(k) * 0.45f;
            rt.localScale = Vector3.one * Mathf.Lerp(0.6f, 1.5f, k);
            im.color = new Color(1f, 0.96f, 0.9f, 0.9f * (1f - k));
            yield return null;
        }
        Destroy(im.gameObject);
    }

    // bulutlar iki yana dagilir, kamera yeni bolgenin odasina cikar, oda acilir, sonra yola doner
    IEnumerator PartClouds()
    {
        int s = open + 1;
        // once buluta yaklas
        float c0 = Cam, c1 = Mathf.Min(ContentH - ViewH, Foot + s * Step - ViewH * 0.35f);
        for (float t = 0; t < 0.8f; t += Time.unscaledDeltaTime) { Cam = Mathf.Lerp(c0, c1, LUUI.EaseInOut(t / 0.8f)); Ensure(); yield return null; }
        // kilit titrer ve kaybolur
        parting = true;
        for (float t = 0; t < 0.45f; t += Time.unscaledDeltaTime)
        {
            float k = t / 0.45f;
            lockTag.localRotation = Quaternion.Euler(0, 0, Mathf.Sin(k * 38f) * 5f * (1f - k));
            yield return null;
        }
        lockTag.localRotation = Quaternion.identity;
        LUAudio.Obstacle(LUObs.Chest, true); LUAudio.Vibe();
        Burst(new Vector2(0, Foot + s * Step + 520), 22);
        for (float t = 0; t < 0.22f; t += Time.unscaledDeltaTime) { lockTag.localScale = Vector3.one * (1f - t / 0.22f); yield return null; }
        lockTag.localScale = Vector3.zero;
        // duraklar bulutlar gidince sirayla belirir
        if (!sections.TryGetValue(s, out var sec)) sec = Make(s);
        foreach (var n in sec.nodes) n.root.localScale = Vector3.zero;

        int old = open;
        sec.marks.gameObject.SetActive(true);
        open = s;                                   // kamera yeni bolgeye cikabilsin
        content.sizeDelta = new Vector2(W, ContentH);
        c0 = Cam;
        float top = Foot + s * Step + ArtH * 0.5f - ViewH * 0.5f;   // yeni manzarayi ortala
        LUAudio.Clouds();
        cheerUntil = Time.unscaledTime + 6f;        // cirak yeni bolgeye sevinir
        const float dur = 2.3f;
        for (float t = 0; t < dur; t += Time.unscaledDeltaTime)
        {
            foreach (var p in puffs)
            {
                float k = Mathf.Clamp01((t - p.home.y * 0.0006f) / 1.15f), e = k * k * (3f - 2f * k);
                p.rt.anchoredPosition = p.home + new Vector2(p.side * e * 1350f, e * 130f + Mathf.Sin(t * 1.4f + p.phase) * 8f);
                float sc = 1f + e * 0.35f;
                p.rt.localScale = new Vector3(Mathf.Sign(p.rt.localScale.x) * sc, sc, 1f);
                p.img.color = new Color(1, 1, 1, 1f - Mathf.Clamp01((k - 0.25f) / 0.5f));
            }
            haze.color = LUUI.A(haze.color, 1f - Mathf.Clamp01(t / 0.7f));
            Cam = Mathf.Lerp(c0, top, LUUI.EaseInOut(Mathf.Clamp01((t - 0.5f) / 1.6f)));
            for (int i = 0; i < sec.nodes.Length; i++)
                sec.nodes[i].root.localScale = Vector3.one * Mathf.Max(0f, LUUI.BackOut(Mathf.Clamp01((t - 0.7f - i * 0.09f) / 0.35f)));
            Ensure();
            yield return null;
        }
        foreach (var n in sec.nodes) n.root.localScale = Vector3.one;
        parting = false;
        LayoutClouds();                             // bulutlar bir sonraki bolgenin ustune
        Cam = top; Ensure();
        LUAudio.Region();
        // "Vitrin" sancagi
        splashText.text = NameOf(s);
        splash.gameObject.SetActive(true);
        Burst(new Vector2(0, Cam + ViewH * 0.56f), 30);
        yield return LUUI.Pop(splash, 0.5f, 0.2f);
        yield return new WaitForSecondsRealtime(1.0f);
        for (float t = 0; t < 0.25f; t += Time.unscaledDeltaTime) { splash.localScale = Vector3.one * (1f - LUUI.EaseInOut(t / 0.25f)); yield return null; }
        splash.gameObject.SetActive(false);
        // geri inis
        c0 = Cam; c1 = CamFor(NodePos(old * PerSection + PerSection - 1).y);
        for (float t = 0; t < 1.1f; t += Time.unscaledDeltaTime) { Cam = Mathf.Lerp(c0, c1, LUUI.EaseInOut(t / 1.1f)); Ensure(); yield return null; }
    }

    // yildiz ve seker sacilmasi
    void Burst(Vector2 at, int n)
    {
        for (int i = 0; i < n; i++)
        {
            var im = LUUI.Img(content, "Parilti", i % 3 == 0 ? LUSkin.Icon("ikon_yildiz") : LUSprites.Piece(i % 5), Color.white);
            LUUI.Place(im.rectTransform, new Vector2(0.5f, 0), at, Vector2.one * Random.Range(34f, 66f), new Vector2(0.5f, 0.5f));
            float a = Random.Range(0f, Mathf.PI * 2f), v = Random.Range(320f, 900f);
            StartCoroutine(Fly(im, new Vector2(Mathf.Cos(a) * v, Mathf.Sin(a) * v + 420f), Random.Range(0.7f, 1.2f)));
        }
    }

    static IEnumerator Fly(Image im, Vector2 vel, float life)
    {
        var rt = im.rectTransform;
        float spin = Random.Range(-260f, 260f);
        for (float t = 0; t < life; t += Time.unscaledDeltaTime)
        {
            float dt = Time.unscaledDeltaTime;
            vel += new Vector2(0, -1700f) * dt;
            rt.anchoredPosition += vel * dt;
            rt.localRotation = Quaternion.Euler(0, 0, spin * t);
            im.color = new Color(1, 1, 1, Mathf.Clamp01((life - t) / 0.3f));
            yield return null;
        }
        Destroy(im.gameObject);
    }

    void LateUpdate()   // coroutine'lerden sonra: poz ve yer ayni karede degissin
    {
        float t = Time.unscaledTime;
        if (!parting)
            foreach (var p in puffs)
                p.rt.anchoredPosition = p.home + new Vector2(Mathf.Sin(t * 0.45f + p.phase) * 26f, Mathf.Sin(t * 0.8f + p.phase * 1.3f) * 9f);
        // cirak: beklerken nefes alir, ara sira sevinip yerinde ziplar; sevinirken ust uste ziplar
        float lift = hop, sy = stretch, rot = tilt;
        bool cheer = t < cheerUntil, hopping = animating && !cheer;
        if (!hopping)
        {
            float span = cheer ? 0.62f : 5.5f, c = t % span;
            bool up = false;
            sy = 1f + 0.02f * Mathf.Sin(t * 3f);
            if (c < 0.1f) sy = Mathf.Lerp(1f, 0.9f, c / 0.1f);
            else if (c < 0.46f) { float k = (c - 0.1f) / 0.36f; up = true; lift = 4f * 40f * k * (1f - k); sy = Mathf.Lerp(1.07f, 1.01f, k); rot = Mathf.Sin(k * Mathf.PI) * 4f * look; }
            else if (c < 0.62f) { float k = (c - 0.46f) / 0.16f; up = true; sy = 1f - 0.1f * (1f - k) * Mathf.Cos(k * Mathf.PI * 1.5f); }
            var want = cheer || up ? Pose.Cheer : Pose.Stand;
            if (pose != want) SetPose(want);
        }
        else if (hop <= 0f && pose == Pose.Cheer) SetPose(Pose.Stand);
        token.anchoredPosition = tokenPos + new Vector2(0, lift);
        float face = pose == Pose.Jump ? look : -look;
        token.localScale = new Vector3(Mathf.Clamp(2f - sy, 0.85f, 1.2f) * face, sy, 1f);
        token.localRotation = Quaternion.Euler(0, 0, rot);
        tokenShadow.anchoredPosition = tokenPos + new Vector2(0, 4);
        tokenShadow.localScale = Vector3.one * (1f - Mathf.Clamp01(lift / 160f) * 0.55f);
        for (int i = 0; i < foot.Count; i++) foot[i].anchoredPosition = new Vector2(-620 + i * 310 + Mathf.Sin(t * 0.4f + i * 1.9f) * 22f, (i % 2 == 0 ? 90 : 150) + Mathf.Sin(t * 0.7f + i) * 8f);
        foreach (var sc in sections.Values)
            for (int i = 0; i < sc.mist.Count; i++)
                sc.mist[i].anchoredPosition = sc.mistHome[i] + new Vector2(Mathf.Sin(t * 0.5f + i * 2.1f) * 10f, Mathf.Sin(t * 0.8f + i) * 6f);
        // ekranin ortasindaki bolgenin adi
        int mid = Mathf.Clamp(Mathf.FloorToInt((Cam + ViewH * 0.5f - Foot - 60f) / Step), 0, open);
        if (mid != named) { named = mid; areaName.text = NameOf(mid); areaRange.text = LULoc.F("map.range", mid * PerSection + 1, EndOf(mid)); }
        if (!animating && !Finished && sections.TryGetValue(SectionOf(shown), out var sec))
            sec.nodes[shown % PerSection].root.localScale = Vector3.one * (1f + 0.045f * Mathf.Sin(t * 4f));
    }

    // ---------- Dokunma ----------

    void OnPlay() { if (!animating) StartCoroutine(GoAndOpen()); }

    IEnumerator GoAndOpen()
    {
        float c0 = Cam, c1 = CamFor(NodePos(Cur).y);
        scroll.StopMovement();
        if (Mathf.Abs(c0 - c1) > 60f)
        {
            animating = true;
            float d = Mathf.Min(0.7f, 0.25f + Mathf.Abs(c0 - c1) / 9000f);
            for (float t = 0; t < d; t += Time.unscaledDeltaTime) { Cam = Mathf.Lerp(c0, c1, LUUI.EaseInOut(t / d)); Ensure(); yield return null; }
            Cam = c1; Ensure();
            animating = false;
        }
        LUApp.I.OpenStart();
    }

    void OnNode(int level)
    {
        if (animating) return;
        if (level == shown) LUApp.I.OpenStart();
        else LUApp.I.Toast(level < shown ? LULoc.T("map.done") : LULoc.F("map.first", shown + 1));
    }

    void OnTask(Task job)
    {
        if (animating) return;
        int index = job.area * LUDukkanData.TasksPerArea + job.i, need = job.need;
        if (index < LUSave.tasksDone || index == LUSave.tasksDone && LUDukkanData.CanDoNext) LUApp.I.Dukkan.Show(0.2f);
        else if (shown < need) LUApp.I.Toast(LULoc.F("map.task", need));
        else LUApp.I.Toast(LULoc.T("map.order"));
    }

    public override bool Back() { if (!animating) Close(); return true; }
    void Close()
    {
        Hide(0.25f);
        LUApp.I.Menu.Refresh();
    }

    public void SeamDebug(int s) { Cam = Foot + s * Step - ViewH * 0.5f; Ensure(); }
    public void ScrollDebug(float k) { Cam = k * (ContentH - ViewH); Ensure(); }
}

// Manzaranin rengini alttan yukari yumusakca degistirir (gunduzden aksama gecis)
public class LUVerticalTint : BaseMeshEffect
{
    public Color low = Color.white, top = Color.white;
    public override void ModifyMesh(VertexHelper vh)
    {
        if (!IsActive()) return;
        var r = graphic.rectTransform.rect; var v = new UIVertex();
        for (int i = 0; i < vh.currentVertCount; i++)
        {
            vh.PopulateUIVertex(ref v, i);
            v.color = (Color)v.color * Color.Lerp(low, top, Mathf.InverseLerp(r.yMin, r.yMax, v.position.y));
            vh.SetUIVertex(v, i);
        }
    }
}
