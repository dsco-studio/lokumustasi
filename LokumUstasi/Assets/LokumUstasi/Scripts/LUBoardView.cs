using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

// Tahtayi ekrana cizer, dokunmayi okur ve LUBoard'un her adimini canlandirir.
public class LUBoardView : MonoBehaviour
{
    public LUBoard B { get; private set; }
    public LULevelDef Def { get; private set; }
    public bool InputEnabled;
    public bool Busy { get; private set; }
    public bool Active { get; private set; }

    public event Action Changed;          // hamle/hedef/gosterge degisti (HUD yenilensin)
    public event Action<bool> Ended;     // bolum bitti (true = kazandi)
    public event Action<string> Tip;     // ipucu/toast
    public event Action<LUSpecial> Made; // oyuncu ozel tas olusturdu (tahta durulunca)
    LUSpecial madeNow;

    public enum Tool { None, Hammer, Ladle }
    public Tool PendingTool { get; private set; }
    public int UndosUsed { get; private set; }
    public bool CanUndo => undo.Count > 0 && !Busy;
    public const int FreeUndos = 1, MaxUndos = 3;

    Camera cam;
    float cell = 1f;
    float PS => cell * (LUSprites.HasArt ? 1.1f : 0.86f);   // tas boyu (cizimlerin kendi payi var)
    SpriteRenderer bg, tray;
    Transform root, tilesRoot, floorRoot, pieceRoot, overRoot, fxRoot;
    SpriteMask mask;
    readonly Dictionary<int, PieceView> views = new Dictionary<int, PieceView>();
    readonly Stack<LUBoard.Snapshot> undo = new Stack<LUBoard.Snapshot>();
    float lastAspect;
    float idleTime;
    Coroutine hintCo;
    PieceView selected;
    SpriteRenderer selectRing;

    class PieceView
    {
        public LUPiece p;
        public Transform t;
        public SpriteRenderer body, mark, bird;
        public LUSpecial shownSp;
        public int shownColor;
    }

    // sirala: kucuk sayi altta
    const int OTile = 0, OSyrup = 1, OOven = 2, OPastry = 3, OPiece = 10, OMark = 11, OSyrupTop = 12, OBox = 13, OJar = 14, OSelect = 15, OFog = 16, OVoid = 17, OFx = 20;

    public void Init(Camera c)
    {
        cam = c;
        root = new GameObject("Tepsi").transform;
        root.SetParent(transform, false);
        tilesRoot = Child(root, "Karolar");
        floorRoot = Child(root, "Zemin");
        pieceRoot = Child(root, "Taslar");
        overRoot = Child(root, "Engeller");
        fxRoot = Child(transform, "Efektler");
        var m = new GameObject("Maske");
        m.transform.SetParent(root, false);
        mask = m.AddComponent<SpriteMask>();
        mask.sprite = LUSprites.Square;
        var sel = new GameObject("Secim");
        sel.transform.SetParent(root, false);
        selectRing = sel.AddComponent<SpriteRenderer>();
        selectRing.sprite = LUSprites.Select;

        // oyun arka plani (kameraya bagli)
        var bgo = new GameObject("ArkaPlan");
        bgo.transform.SetParent(transform, false);
        bg = bgo.AddComponent<SpriteRenderer>();
        bg.sortingOrder = -100;
        if (LUArt.Exists("Backgrounds/arka_oyun")) bg.sprite = LUArt.World("Backgrounds/arka_oyun", 1f, new Vector2(0.5f, 0.5f));
        // bakir tepsi cercevesi
        var tg = new GameObject("TepsiCerceve");
        tg.transform.SetParent(root, false);
        tray = tg.AddComponent<SpriteRenderer>();
        tray.sortingOrder = OTile - 3;
        selectRing.color = new Color(1f, 0.95f, 0.7f, 0.9f);
        selectRing.sortingOrder = OSelect;
        selectRing.enabled = false;
    }

    static Transform Child(Transform parent, string name)
    {
        var t = new GameObject(name).transform;
        t.SetParent(parent, false);
        return t;
    }

    // ---------- Bolum baslat / bitir ----------

    public void Begin(LULevelDef def, uint seed)
    {
        StopAllCoroutines();
        Def = def;
        B = new LUBoard(def, seed);
        undo.Clear();
        UndosUsed = 0;
        PendingTool = Tool.None;
        madeNow = LUSpecial.None;
        Busy = false;
        Active = true;
        selected = null;
        gameObject.SetActive(true);
        Layout();
        Rebuild();
        Changed?.Invoke();
    }

    void OnDisable() { if (finale) EndFinale(); }

    public void End()
    {
        if (finale) EndFinale();
        StopAllCoroutines();
        Active = false;
        Busy = false;
        Clear();
        gameObject.SetActive(false);
    }

    // ---------- Yerlesim ----------

    // kamera: yukseklik 20 birim. Ust HUD ~%20, alt cubuk ~%15 yer kaplar.
    void Layout()
    {
        lastAspect = cam.aspect;
        cam.orthographicSize = 10f;
        float h = 20f, w = h * cam.aspect;
        int n = B.N;
        // arayuz en az 1080x1920 olacak sekilde olceklenir (LUApp): ekran yuksekligi H arayuz birimi
        float H = Mathf.Max(1920f, 1080f / Mathf.Max(0.3f, cam.aspect));
        const float top = 340f, bottom = 300f;
        float centerUI = (bottom + H - top) * 0.5f;
        float avail = (H - top - bottom - 30f) * h / H;
        cell = Mathf.Min(w * 0.905f / n, avail / n);
        root.localPosition = new Vector3(0, (centerUI - H * 0.5f) * h / H, 0);
        root.localRotation = Quaternion.identity;
        root.localScale = Vector3.one;
        mask.transform.localScale = new Vector3(n * cell, n * cell, 1);
        // arka plan ekrani kaplasin
        if (bg.sprite != null)
        {
            float bw = bg.sprite.bounds.size.x, bh = bg.sprite.bounds.size.y;
            float k = Mathf.Max(w / bw, h / bh);
            bg.transform.localScale = new Vector3(k, k, 1);
            bg.transform.position = new Vector3(cam.transform.position.x, cam.transform.position.y, 5f);
        }
        // tepsi: kenar kalinligi ~0.5 hucre
        if (LUArt.Exists("Board/tepsi"))
        {
            var t = LUArt.Tex("Board/tepsi");
            // cerceve tek parca (kalinlik/kenar orani ArtAI/isle_ui.py'de: 0.046); ic kenari karolarin altina biraz girer
            float side = n * cell / (1f - 2f * 0.046f) - cell * 0.04f;
            tray.sprite = Sprite.Create(t, new Rect(0, 0, t.width, t.height), new Vector2(0.5f, 0.5f), t.width / side, 0, SpriteMeshType.FullRect);
            tray.transform.localPosition = new Vector3(0, 0, 0.01f);
        }
        selectRing.transform.localScale = Vector3.one * cell * 1.05f;
    }

    Vector3 Pos(float x, float y)
    {
        float o = (B.N - 1) * 0.5f;
        return new Vector3((x - o) * cell, (y - o) * cell, 0);
    }

    public bool CellAt(Vector2 screen, out Vector2Int c)
    {
        Vector3 w = cam.ScreenToWorldPoint(new Vector3(screen.x, screen.y, 10f));
        Vector3 l = root.InverseTransformPoint(w);
        float o = (B.N - 1) * 0.5f;
        int x = Mathf.RoundToInt(l.x / cell + o), y = Mathf.RoundToInt(l.y / cell + o);
        c = new Vector2Int(x, y);
        return B.In(x, y) && B.c[x, y].on;
    }

    // tahtanin ekrandaki dikdortgeni (HUD ipucu konumu vb. icin)
    public Rect ScreenRect()
    {
        float half = B.N * cell * 0.5f;
        var a = cam.WorldToScreenPoint(root.position + new Vector3(-half, -half));
        var b = cam.WorldToScreenPoint(root.position + new Vector3(half, half));
        return Rect.MinMaxRect(a.x, a.y, b.x, b.y);
    }

    // ---------- Gorselleri kur ----------

    void Clear()
    {
        foreach (Transform t in tilesRoot) Destroy(t.gameObject);
        foreach (Transform t in floorRoot) Destroy(t.gameObject);
        foreach (Transform t in pieceRoot) Destroy(t.gameObject);
        foreach (Transform t in overRoot) Destroy(t.gameObject);
        foreach (Transform t in fxRoot) Destroy(t.gameObject);
        views.Clear();
        statics.Clear(); timers.Clear();
    }

    readonly Dictionary<string, SpriteRenderer> statics = new Dictionary<string, SpriteRenderer>();

    SpriteRenderer Sr(Transform parent, string name, Sprite s, int order, Vector3 pos, float scale, Color? col = null)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = pos;
        go.transform.localScale = Vector3.one * scale;
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = s;
        sr.sortingOrder = order;
        if (col.HasValue) sr.color = col.Value;
        return sr;
    }

    void Rebuild()
    {
        Clear();
        RebuildStatic();
        for (int y = 0; y < B.N; y++)
            for (int x = 0; x < B.N; x++)
            {
                var cl = B.c[x, y];
                if (cl.on && cl.box == 0 && cl.p != null) MakeView(cl.p, x, y);
            }
    }

    // karolar, zemin ve engeller (taslar haric)
    void RebuildStatic()
    {
        foreach (Transform t in tilesRoot) Destroy(t.gameObject);
        foreach (Transform t in floorRoot) Destroy(t.gameObject);
        foreach (Transform t in overRoot) Destroy(t.gameObject);
        statics.Clear(); timers.Clear();
        var frame = LUUI.Hex("8A4A1F");
        for (int y = 0; y < B.N; y++)
            for (int x = 0; x < B.N; x++)
            {
                var cl = B.c[x, y];
                if (!cl.on) { Sr(tilesRoot, "Dolgu", LUSprites.Marble((x + y) % 2 == 0), OVoid, Pos(x, y), cell * 1.0f, Stone); continue; }
                var p = Pos(x, y);
                // cerceve hissi icin biraz buyuk koyu karo, ustune acik karo
                var art = LUSprites.TileArt((x + y) % 2 == 1);
                if (art != null)
                {
                    Sr(tilesRoot, "Kenar", LUSprites.Tile, OTile - 1, p, cell * 1.08f, LUUI.Hex("2A0E1E"));
                    Sr(tilesRoot, "Karo", art, OTile, p + new Vector3(0, 0, -0.001f), cell * 1.0f);
                    UpdateStatic(x, y);
                    continue;
                }
                Sr(tilesRoot, "Kenar", LUSprites.Tile, OTile - 1, p, cell * 1.1f, frame);
                Sr(tilesRoot, "Karo", LUSprites.Tile, OTile, p + new Vector3(0, 0, -0.001f), cell * 0.98f,
                   (x + y) % 2 == 0 ? LUUI.Hex("5A2E44") : LUUI.Hex("663650")).sortingOrder = OTile + 0;
                UpdateStatic(x, y);
            }
    }

    // oynanmayan kareler: yalniz mermer bloklar (Serkan: ustune sus konmasin)
    static readonly Color Stone = new Color(0.62f, 0.66f, 0.82f);

    static float ObsScale(LUCell cl) => cl.obs == LUObs.None ? 0.98f : cl.obs == LUObs.Samovar || cl.obs == LUObs.Mill ? 1.2f : cl.obs == LUObs.Bean ? 0.94f : 1.12f;

    string K(string kind, int x, int y) => kind + x + "_" + y;

    void UpdateStatic(int x, int y)
    {
        var cl = B.c[x, y];
        var p = Pos(x, y);
        SetStatic(K("s", x, y), cl.syrup > 0, floorRoot, LUSprites.Syrup, OSyrup, p, cell * 0.98f);
        var top = LUSprites.SyrupTop;
        if (top != null) SetStatic(K("S", x, y), cl.syrup > 0 && cl.box == 0, overRoot, top, OSyrupTop, p, cell * 0.98f);
        SetStatic(K("o", x, y), cl.oven, floorRoot, LUSprites.Oven, OOven, p, cell * 0.98f);
        var otop = LUSprites.OvenTop;
        if (otop != null) SetStatic(K("O", x, y), cl.oven && cl.box == 0, overRoot, otop, OSyrupTop, p, cell * 0.98f);
        // pisme asamasi: tasin ustunde sag alt kosede rozet (bos ocakta soluk hamur)
        SetStatic(K("d", x, y), cl.oven && cl.box == 0, overRoot, LUSprites.Pastry(Mathf.Max(1, cl.ovenStage)), OSyrupTop + 1,
                  p + new Vector3(cell * 0.27f, -cell * 0.27f), cell * 0.46f);
        if (statics.TryGetValue(K("d", x, y), out var dsr) && dsr != null) dsr.color = new Color(1, 1, 1, cl.ovenStage > 0 ? 1f : 0.55f);
        SetStatic(K("b", x, y), cl.box > 0, overRoot, cl.box > 0 ? (cl.honey ? LUSprites.Honey : cl.obs != LUObs.None ? LUSprites.Obs(cl.obs, cl.box, cl.tint, cl.timer) : LUSprites.Box(cl.box)) : null, OBox, p, cell * ObsScale(cl));
        // engelin altinda sicak isikli zemin: koyu karoda kaybolmasin
        SetStatic(K("z", x, y), cl.box > 0 && cl.obs != LUObs.None, floorRoot, LUSprites.Tile, OSyrup, p, cell * 0.94f);
        if (statics.TryGetValue(K("z", x, y), out var zs) && zs != null) zs.color = new Color(1f, 0.82f, 0.55f, 0.34f);
        SetStatic(K("j", x, y), cl.jar, overRoot, LUSprites.Jar, OJar, p, cell);
        SetStatic(K("v", x, y), cl.fog, overRoot, LUSprites.Fog, OFog, p, cell * 1.25f);
        SetTimer(x, y, cl.box > 0 && cl.obs == LUObs.Samovar ? cl.timer : 0);
        // yuruyen tezgah: zemin ve kareler arasinda altin ok
        if (cl.belt >= 0)
        {
            var turn = Quaternion.Euler(0, 0, cl.belt * 90f - 90f);
            Vector3 dir = turn * Vector3.up;
            SetStatic(K("w", x, y), true, floorRoot, LUSprites.Belt, OSyrup, p, cell); statics[K("w", x, y)].transform.localRotation = turn;
            SetStatic(K("W", x, y), true, overRoot, LUSprites.BeltArrow, OMark + 1, p - dir * cell * 0.5f, cell * 0.5f); statics[K("W", x, y)].transform.localRotation = turn;
        }
        // carsi gecidi: renkli halka ve kosede kucuk kapi
        if (cl.gate > 0)
        {
            SetStatic(K("g", x, y), true, overRoot, LUSprites.Select, OMark + 1, p, cell * 1.06f);
            statics[K("g", x, y)].color = cl.gate == 1 ? new Color(0.35f, 1f, 0.9f) : new Color(1f, 0.6f, 0.25f);
            SetStatic(K("G", x, y), true, overRoot, LUSprites.Gate(cl.gate), OJar + 1, p + new Vector3(-cell * 0.24f, cell * 0.24f), cell * 0.56f);
        }
    }

    // semaverin ustundeki geri sayim
    readonly Dictionary<string, TextMesh> timers = new Dictionary<string, TextMesh>();
    void SetTimer(int x, int y, int n)
    {
        string k = K("t", x, y);
        timers.TryGetValue(k, out var tm);
        if (n <= 0) { if (tm != null) Destroy(tm.transform.parent.gameObject); timers.Remove(k); return; }
        if (tm == null)
        {
            var go = new GameObject(k);
            go.transform.SetParent(overRoot, false);
            go.transform.localPosition = Pos(x, y) + new Vector3(cell * 0.27f, -cell * 0.24f);
            var disc = Sr(go.transform, "Plaka", LUSkin.Art("UI/rozet_pembe") ?? LUSprites.Tile, OJar + 1, Vector3.zero, 1f);
            disc.transform.localScale = Vector3.one * cell * 0.46f / Mathf.Max(0.01f, disc.sprite.bounds.size.x);
            var txt = new GameObject("Sayi");
            txt.transform.SetParent(go.transform, false);
            tm = txt.AddComponent<TextMesh>();
            tm.font = LUUI.TitleFont; tm.fontSize = 72; tm.anchor = TextAnchor.MiddleCenter; tm.alignment = TextAlignment.Center;
            tm.characterSize = cell * 0.048f;
            txt.transform.localPosition = new Vector3(0, cell * 0.025f, 0);
            var mr = txt.GetComponent<MeshRenderer>(); mr.sharedMaterial = tm.font.material; mr.sortingOrder = OJar + 2;
        }
        tm.text = n.ToString();
        tm.color = n <= 2 ? LUUI.Hex("FFE08A") : Color.white;
        timers[k] = tm;
    }

    void SetStatic(string key, bool on, Transform parent, Sprite s, int order, Vector3 pos, float scale)
    {
        statics.TryGetValue(key, out var sr);
        if (!on)
        {
            if (sr != null) Destroy(sr.gameObject);
            statics.Remove(key);
            return;
        }
        if (sr == null) { sr = Sr(parent, key, s, order, pos, scale); statics[key] = sr; }
        sr.sprite = s;
        sr.transform.localPosition = pos;
        sr.transform.localScale = Vector3.one * scale;
    }

    PieceView MakeView(LUPiece p, float x, float y)
    {
        var go = new GameObject("Tas" + p.id);
        go.transform.SetParent(pieceRoot, false);
        go.transform.localPosition = Pos(x, y);
        var v = new PieceView { p = p, t = go.transform };
        v.body = go.AddComponent<SpriteRenderer>();
        v.body.sortingOrder = OPiece;
        v.body.maskInteraction = SpriteMaskInteraction.VisibleInsideMask;
        var mk = new GameObject("Isaret");
        mk.transform.SetParent(go.transform, false);
        v.mark = mk.AddComponent<SpriteRenderer>();
        v.mark.sortingOrder = OMark;
        v.mark.maskInteraction = SpriteMaskInteraction.VisibleInsideMask;
        go.transform.localScale = Vector3.one * PS;
        views[p.id] = v;
        Refresh(v);
        return v;
    }

    void Refresh(PieceView v)
    {
        v.shownColor = v.p.color;
        v.shownSp = v.p.sp;
        v.body.sprite = v.p.pkg ? LUSprites.Package : LUSprites.Piece(v.p.color);
        if (v.p.bird && v.bird == null)
        {
            var bg2 = new GameObject("Guvercin");
            bg2.transform.SetParent(v.t, false);
            bg2.transform.localPosition = new Vector3(-0.06f, 0.14f, 0);
            bg2.transform.localScale = Vector3.one * 0.68f;
            v.bird = bg2.AddComponent<SpriteRenderer>();
            v.bird.sprite = LUSprites.Bird; v.bird.sortingOrder = OJar + 1;
            v.bird.maskInteraction = SpriteMaskInteraction.VisibleInsideMask;
        }
        if (v.bird != null) v.bird.enabled = v.p.bird;
        v.mark.transform.localRotation = Quaternion.identity;
        switch (v.p.sp)
        {
            case LUSpecial.LineH: v.mark.sprite = LUSprites.Stripes; break;
            case LUSpecial.LineV: v.mark.sprite = LUSprites.Stripes; v.mark.transform.localRotation = Quaternion.Euler(0, 0, 90); break;
            case LUSpecial.Bomb: v.mark.sprite = LUSprites.BombMark; break;
            case LUSpecial.Spoon: v.mark.sprite = LUSprites.SpoonMark; break;
            default: v.mark.sprite = null; break;
        }
    }

    void RefreshAllPieces()
    {
        foreach (var v in views.Values) if (v.p.color != v.shownColor || v.p.sp != v.shownSp) Refresh(v);
    }

    // veri ile gorunumu eslestir (yeni tas olustur, kayboldularsa sil, yerlerine koy)
    void SyncPieces()
    {
        var alive = new HashSet<int>();
        for (int y = 0; y < B.N; y++)
            for (int x = 0; x < B.N; x++)
            {
                var cl = B.c[x, y];
                if (!cl.on || cl.box > 0 || cl.p == null) continue;
                alive.Add(cl.p.id);
                if (!views.TryGetValue(cl.p.id, out var v)) v = MakeView(cl.p, x, y);
                v.p = cl.p;
                v.t.localPosition = Pos(x, y);
                v.t.localScale = Vector3.one * PS;
                Refresh(v);
            }
        var dead = new List<int>();
        foreach (var kv in views) if (!alive.Contains(kv.Key)) dead.Add(kv.Key);
        foreach (int id in dead) { Destroy(views[id].t.gameObject); views.Remove(id); }
    }

    // ---------- Dokunma ----------

    Vector2Int? downCell;
    Vector2 downPos;
    bool dragged, inputReady;

    void Update()
    {
        if (!Active || B == null) return;
        if (finale && Pointer.current != null && Pointer.current.press.wasPressedThisFrame) Time.timeScale = FastFinale;
        if (!Mathf.Approximately(cam.aspect, lastAspect) && !Busy) { Layout(); Rebuild(); }

        if (!Busy && InputEnabled)
        {
            idleTime += Time.deltaTime;
            if (idleTime > (Def.number == 1 ? 1.2f : 6f) && hintCo == null) hintCo = StartCoroutine(Hint());
        }

        var ptr = Pointer.current;
        if (ptr == null || !InputEnabled || Busy) { downCell = null; inputReady = false; return; }
        // pencereyi kapatan dokunus ayni karede alttaki tasa gecmesin
        if (!inputReady) { inputReady = true; return; }
        Vector2 pos = ptr.position.ReadValue();
        if (ptr.press.wasPressedThisFrame)
        {
            if (CellAt(pos, out var c))
            {
                downCell = c; downPos = pos; dragged = false;
                // cok hizli dokunus: basma ve birakma ayni kareye dusebilir
                if (ptr.press.wasReleasedThisFrame) { downCell = null; Tap(c); }
            }
            else { downCell = null; Select(null); }
        }
        else if (ptr.press.isPressed && downCell.HasValue && !dragged)
        {
            Vector2 d = pos - downPos;
            float px = Mathf.Abs(cam.WorldToScreenPoint(Vector3.right * cell).x - cam.WorldToScreenPoint(Vector3.zero).x);
            if (d.magnitude > px * 0.35f && PendingTool == Tool.None)
            {
                dragged = true;
                var dir = Mathf.Abs(d.x) > Mathf.Abs(d.y) ? new Vector2Int(d.x > 0 ? 1 : -1, 0) : new Vector2Int(0, d.y > 0 ? 1 : -1);
                var a = downCell.Value;
                downCell = null;
                Select(null);
                TryMove(a, a + dir);
            }
        }
        else if (ptr.press.wasReleasedThisFrame && downCell.HasValue && !dragged)
        {
            Tap(downCell.Value);
            downCell = null;
        }
    }

    void Select(PieceView v)
    {
        selected = v;
        selectRing.enabled = v != null;
        if (v != null) selectRing.transform.localPosition = v.t.localPosition;
    }

    void Tap(Vector2Int c)
    {
        var cl = B.c[c.x, c.y];
        if (PendingTool == Tool.Hammer) { PendingTool = Tool.None; StartCoroutine(DoBooster(B.UseHammer(c), 0)); return; }
        if (PendingTool == Tool.Ladle) { PendingTool = Tool.None; StartCoroutine(DoBooster(B.UseLadle(c.y), 1)); return; }
        if (!cl.Movable) { Select(null); return; }
        views.TryGetValue(cl.p.id, out var v);
        if (selected != null && selected != v)
        {
            // iki dokunusla takas
            var a = FindCell(selected.p);
            Select(null);
            if (a.HasValue && Mathf.Abs(a.Value.x - c.x) + Mathf.Abs(a.Value.y - c.y) == 1) { TryMove(a.Value, c); return; }
        }
        if (selected == v && v != null && cl.p.sp != LUSpecial.None)
        {
            Select(null);
            StartCoroutine(DoTapSpecial(c));
            return;
        }
        Select(v);
    }

    Vector2Int? FindCell(LUPiece p)
    {
        for (int y = 0; y < B.N; y++) for (int x = 0; x < B.N; x++) if (B.c[x, y].p == p) return new Vector2Int(x, y);
        return null;
    }

    // ---------- Hamleler ----------

    public void TryMove(Vector2Int a, Vector2Int b)
    {
        if (Busy || !B.CanSwap(a, b) || B.moves <= 0) return;
        StartCoroutine(DoSwap(a, b));
    }

    IEnumerator DoSwap(Vector2Int a, Vector2Int b)
    {
        Busy = true;
        StopHint();
        var va = views[B.c[a.x, a.y].p.id];
        var vb = views[B.c[b.x, b.y].p.id];
        var snap = B.Take();
        LUAudio.Swap();
        if (!B.TrySwap(a, b))
        {
            // gecersiz: gidip geri gel
            LUAudio.Invalid();
            yield return MoveTwo(va, Pos(b.x, b.y), vb, Pos(a.x, a.y), 0.12f);
            yield return MoveTwo(va, Pos(a.x, a.y), vb, Pos(b.x, b.y), 0.12f);
            Busy = false;
            yield break;
        }
        undo.Push(snap);
        B.SpendMove();
        Changed?.Invoke();
        yield return MoveTwo(va, Pos(b.x, b.y), vb, Pos(a.x, a.y), 0.14f);

        bool special = B.c[a.x, a.y].p.sp != LUSpecial.None || B.c[b.x, b.y].p.sp != LUSpecial.None;
        var st = special ? B.ActivateSwap(a, b) : B.ResolveMatches(b, a);
        yield return PlayStep(st);
        yield return Settle();
    }

    IEnumerator DoTapSpecial(Vector2Int c)
    {
        if (B.moves <= 0) yield break;
        Busy = true;
        StopHint();
        undo.Push(B.Take());
        B.SpendMove();
        Changed?.Invoke();
        yield return PlayStep(B.TapSpecial(c));
        yield return Settle();
    }

    IEnumerator DoBooster(LUStep st, int kind)
    {
        Busy = true;
        StopHint();
        undo.Clear();   // guclendirici geri alinmaz
        LUSave.boosters[kind] = Mathf.Max(0, LUSave.boosters[kind] - 1);
        LUSave.Save();
        Changed?.Invoke();
        if (kind == 0) LUAudio.Hammer(); else LUAudio.Ladle();
        yield return PlayStep(st);
        yield return Settle();
    }

    public void ArmTool(Tool t)
    {
        if (Busy) return;
        PendingTool = PendingTool == t ? Tool.None : t;
        Select(null);
        if (PendingTool != Tool.None) Tip?.Invoke(LULoc.T(t == Tool.Hammer ? "hud.pickCell" : "hud.pickRow"));
        Changed?.Invoke();
    }

    public void Shuffle()
    {
        if (Busy) return;
        StartCoroutine(DoShuffle(true));
    }

    IEnumerator DoShuffle(bool booster)
    {
        Busy = true;
        StopHint();
        if (booster)
        {
            undo.Clear();
            LUSave.boosters[2] = Mathf.Max(0, LUSave.boosters[2] - 1);
            LUSave.Save();
            B.ForceShuffle();
        }
        Changed?.Invoke();
        LUAudio.Mix();
        // kucul - renk degistir - buyu
        yield return ScaleAll(0.3f, 0.15f);
        RefreshAllPieces();
        yield return ScaleAll(1f, 0.2f);
        yield return Settle();
    }

    IEnumerator ScaleAll(float k, float dur)
    {
        float s = PS;
        var from = new Dictionary<PieceView, float>();
        foreach (var v in views.Values) from[v] = v.t.localScale.x;
        for (float t = 0; t < dur; t += Time.deltaTime)
        {
            float e = LUUI.EaseInOut(t / dur);
            foreach (var kv in from) if (kv.Key.t != null) kv.Key.t.localScale = Vector3.one * Mathf.Lerp(kv.Value, s * k, e);
            yield return null;
        }
        foreach (var kv in from) if (kv.Key.t != null) kv.Key.t.localScale = Vector3.one * s * k;
    }

    // ---------- Tepsiyi Cevir ----------

    public void Rotate(bool cw)
    {
        if (Busy || !B.CanRotate) return;
        StartCoroutine(DoRotate(cw));
    }

    IEnumerator DoRotate(bool cw)
    {
        Busy = true;
        StopHint();
        Select(null);
        undo.Push(B.Take());
        LUAudio.Rotate();
        LUAudio.Vibe();
        float target = cw ? -90f : 90f;
        const float dur = 0.5f;
        for (float t = 0; t < dur; t += Time.deltaTime)
        {
            float e = LUUI.BackOut(Mathf.Clamp01(t / dur));
            root.localRotation = Quaternion.Euler(0, 0, target * e);
            float lift = Mathf.Sin(Mathf.Clamp01(t / dur) * Mathf.PI) * 0.06f;
            root.localScale = Vector3.one * (1f - lift);
            yield return null;
        }
        B.Rotate(cw);
        root.localRotation = Quaternion.identity;
        root.localScale = Vector3.one;
        RebuildStatic();
        SyncPieces();
        Changed?.Invoke();
        yield return new WaitForSeconds(0.08f);
        // alt siradaki tatlilar tabaga dokulur
        var dk = B.SpillBottom();
        LUSenlikData.Spun(dk.destroyed.Count);   // haftalik Cevirme Senligi sayaci
        yield return PlayStep(dk, true);
        yield return Settle();
    }

    // ---------- Geri Al ----------

    public void Undo()
    {
        if (Busy || undo.Count == 0) return;
        StopHint();
        Select(null);
        LUAudio.Undo();
        B.Restore(undo.Pop());
        UndosUsed++;
        Rebuild();
        Changed?.Invoke();
    }

    public void AddMoves(int k)
    {
        B.AddMoves(k);
        Changed?.Invoke();
    }

    // ---------- Adim canlandirma ----------

    IEnumerator PlayStep(LUStep st, bool spill = false)
    {
        if (st == null) yield break;
        float wait = 0.2f;

        foreach (var fx in st.effects)
        {
            switch (fx.sp)
            {
                case LUSpecial.LineH: StartCoroutine(Beam(fx.x, fx.y, true)); break;
                case LUSpecial.LineV: StartCoroutine(Beam(fx.x, fx.y, false)); break;
                case LUSpecial.Bomb: StartCoroutine(Shock(Pos(fx.x, fx.y), 2.6f, new Color(1f, 0.85f, 0.5f))); break;
                case LUSpecial.Rainbow: StartCoroutine(Shock(Pos(fx.x, fx.y), 4f, new Color(0.45f, 0.95f, 0.88f))); break;
                case LUSpecial.Spoon: StartCoroutine(SpoonFly(Pos(fx.x, fx.y), Pos(fx.tx, fx.ty))); wait = 0.34f; break;
            }
        }
        if (st.effects.Count > 0) { foreach (var fx in st.effects) LUAudio.Effect(fx.sp); LUAudio.Vibe(); wait = Mathf.Max(wait, 0.28f); }

        foreach (var p in st.converted) if (views.TryGetValue(p.id, out var cv)) { Refresh(cv); StartCoroutine(Punch(cv.t)); }

        foreach (var g in st.destroyed)
        {
            if (!views.TryGetValue(g.p.id, out var v)) continue;
            views.Remove(g.p.id);
            int col = g.p.color;
            if (spill) StartCoroutine(SpillOut(v));
            else StartCoroutine(PopOut(v, col));
        }
        if (st.destroyed.Count > 0) LUAudio.Pop(B.cascadeDepth);

        foreach (var q in st.boxHit) { Burst(Pos(q.x, q.y), LUUI.Hex("C9965A"), 8); UpdateStatic(q.x, q.y); LUAudio.Box(); }
        foreach (var q in st.jarHit) { Burst(Pos(q.x, q.y), new Color(0.85f, 0.95f, 1f), 8); UpdateStatic(q.x, q.y); LUAudio.Jar(); }
        foreach (var q in st.honeyHit) { Burst(Pos(q.x, q.y), LUUI.Hex("F2B233"), 8); UpdateStatic(q.x, q.y); LUAudio.Honey(); }
        foreach (var o in st.obsHit)
        {
            var col = o.kind == LUObs.Samovar ? LUUI.Hex("E98A4A") : o.kind == LUObs.Fabric ? LUUI.Hex("F3D9A0") : o.kind == LUObs.Chest ? LUUI.Hex("E0B04A") : LUUI.Hex("8A5A34");
            Burst(Pos(o.x, o.y), col, o.gone ? 14 : 7); UpdateStatic(o.x, o.y); LUAudio.Obstacle(o.kind, o.gone);
            if (!o.gone && statics.TryGetValue(K("b", o.x, o.y), out var os) && os != null) StartCoroutine(Shake(os.transform));
            if (o.gone && o.kind != LUObs.Bean) StartCoroutine(Shock(Pos(o.x, o.y), 1.8f, col));
        }
        foreach (var q in st.fogHit) { Burst(Pos(q.x, q.y), new Color(1, 1, 1, 0.8f), 6); UpdateStatic(q.x, q.y); LUAudio.Steam(); }
        foreach (var q in st.birdHit) { StartCoroutine(Served(Pos(q.x, q.y), LUSprites.BirdFly)); LUAudio.Bird(); }
        foreach (var q in st.syrupHit) { Burst(Pos(q.x, q.y), LUUI.Hex("F0A640"), 5); UpdateStatic(q.x, q.y); LUAudio.Syrup(); }
        foreach (var o in st.ovenHit)
        {
            UpdateStatic(o.x, o.y);
            if (o.served) { StartCoroutine(Served(Pos(o.x, o.y))); LUAudio.Oven(); }
        }

        Changed?.Invoke();
        yield return new WaitForSeconds(wait);

        foreach (var m in st.created)
        {
            var v = MakeView(m.p, m.x, m.y);
            StartCoroutine(PopIn(v.t));
            if (madeNow == LUSpecial.None) madeNow = m.p.sp;
        }
        if (st.created.Count > 0) { LUAudio.Special(); yield return new WaitForSeconds(0.12f); }
    }

    IEnumerator Settle()
    {
        // ikinci tur: tezgah ve gecit taslari tasidiktan sonra olusan eslesmeler
        for (int round = 0; round < 2; round++)
        {
            int guard = 0;
            while (guard++ < 60)
            {
                var falls = B.Collapse();
                if (falls.Count > 0) yield return AnimateFalls(falls);
                var got = B.CollectPackages();
                if (got.Count > 0) { yield return CollectAnim(got); continue; }
                var st = B.ResolveMatches();
                if (st == null) break;
                yield return PlayStep(st);
            }
            SyncPieces();
            Changed?.Invoke();
            if (B.Won || B.moves <= 0) break;
            var turn = B.EndTurn();
            if (turn == null) break;
            yield return PlayTurn(turn);
            if (!turn.Moved) break;
        }

        if (B.Won)
        {
            yield return Finale();
            Busy = false;
            Active = false;
            Ended?.Invoke(true);
            yield break;
        }
        if (B.moves <= 0)
        {
            Busy = false;
            Ended?.Invoke(false);
            yield break;
        }
        if (B.EnsureMoves(out _))
        {
            Tip?.Invoke(LULoc.T("hud.shuffled"));
            LUAudio.Mix();
            yield return ScaleAll(0.3f, 0.15f);
            RefreshAllPieces();
            yield return ScaleAll(1f, 0.2f);
        }
        if (B.Stuck)
        {
            // karistirmaya ragmen hamle yok: kaybedilmis say (kilitlenmesin)
            Busy = false;
            Ended?.Invoke(false);
            yield break;
        }
        idleTime = 0f;
        Busy = false;
        Changed?.Invoke();
        if (madeNow != LUSpecial.None) { var s = madeNow; madeNow = LUSpecial.None; Made?.Invoke(s); }
    }

    IEnumerator CollectAnim(List<(int x, int y, LUPiece p)> got)
    {
        LUAudio.Package();
        foreach (var g in got)
        {
            if (!views.TryGetValue(g.p.id, out var v)) continue;
            views.Remove(g.p.id);
            StartCoroutine(Served(v.t.localPosition, LUSprites.Package));
            Destroy(v.t.gameObject);
        }
        Changed?.Invoke();
        yield return new WaitForSeconds(0.3f);
    }

    // hamle sonu: engellerin sirasi (LUBoard.EndTurn)
    IEnumerator PlayTurn(LUTurn t)
    {
        if (t.honey.HasValue) { LUAudio.Honey(true); yield return HoneyGrow(t.honey.Value); }
        if (t.fog.HasValue)
        {
            var q = t.fog.Value;
            UpdateStatic(q.x, q.y);
            if (statics.TryGetValue(K("v", q.x, q.y), out var fs) && fs != null) StartCoroutine(GrowIn(fs.transform, cell * 1.25f));
        }
        foreach (var q in t.ticks) if (!t.boils.Contains(q))
        {
            UpdateStatic(q.x, q.y);
            if (B.c[q.x, q.y].timer <= 2 && statics.TryGetValue(K("b", q.x, q.y), out var ss) && ss != null) StartCoroutine(Shake(ss.transform));
        }
        if (t.hops.Count > 0)
        {
            LUAudio.Bird(true);
            foreach (var h in t.hops) if (views.TryGetValue(h.from.id, out var v)) Refresh(v);
            foreach (var h in t.hops) StartCoroutine(Fly(LUSprites.BirdFly, Pos(h.a.x, h.a.y), Pos(h.b.x, h.b.y), 0.36f, 0.85f));
            yield return new WaitForSeconds(0.36f);
            foreach (var h in t.hops) if (views.TryGetValue(h.to.id, out var v)) Refresh(v);
        }
        if (t.boils.Count > 0)
        {
            LUAudio.Boil(); LUAudio.Vibe();
            foreach (var q in t.boils)
            {
                if (statics.TryGetValue(K("b", q.x, q.y), out var bs) && bs != null) StartCoroutine(Shake(bs.transform));
                StartCoroutine(Shock(Pos(q.x, q.y), 3.2f, LUUI.Hex("FF8A3A")));
                Burst(Pos(q.x, q.y), LUUI.Hex("F0A640"), 16);
            }
            yield return new WaitForSeconds(0.22f);
            foreach (var q in t.spilled) { UpdateStatic(q.x, q.y); Burst(Pos(q.x, q.y), LUUI.Hex("F0A640"), 3); }
            foreach (var q in t.boils) UpdateStatic(q.x, q.y);
            Tip?.Invoke(LULoc.T("hud.boiled"));
            yield return new WaitForSeconds(0.2f);
        }
        if (t.beans.Count > 0)
        {
            LUAudio.Beans();
            foreach (var b in t.beans) StartCoroutine(Fly(LUSprites.Obs(LUObs.Bean, 1, 0, 0), Pos(b.from.x, b.from.y), Pos(b.to.x, b.to.y), 0.32f, 0.7f));
            yield return new WaitForSeconds(0.32f);
            SyncPieces();
            foreach (var b in t.beans)
            {
                UpdateStatic(b.to.x, b.to.y);
                if (statics.TryGetValue(K("b", b.to.x, b.to.y), out var cs) && cs != null) StartCoroutine(GrowIn(cs.transform, cell * ObsScale(B.c[b.to.x, b.to.y])));
            }
        }
        if (t.slides.Count > 0)
        {
            LUAudio.Belt();
            const float dur = 0.24f;
            for (float e = 0; e < dur; e += Time.deltaTime)
            {
                float k = LUUI.EaseInOut(e / dur);
                foreach (var s in t.slides)
                {
                    if (!views.TryGetValue(s.p.id, out var v) || v.t == null) continue;
                    if (!s.wrap) { v.t.localPosition = Vector3.Lerp(Pos(s.a.x, s.a.y), Pos(s.b.x, s.b.y), k); continue; }
                    // basa donen ya da gecitten gecen: burada kuculur, orada buyur
                    v.t.localPosition = k < 0.5f ? Pos(s.a.x, s.a.y) : Pos(s.b.x, s.b.y);
                    v.t.localScale = Vector3.one * PS * Mathf.Abs(1f - 2f * k);
                }
                yield return null;
            }
            SyncPieces();
        }
        Changed?.Invoke();
    }

    IEnumerator Fly(Sprite sp, Vector3 from, Vector3 to, float dur, float size)
    {
        var sr = Sr(root, "Ucan", sp, OFx, from, cell * size);
        if (sp == LUSprites.BirdFly && to.x > from.x) sr.flipX = true;
        for (float t = 0; t < dur; t += Time.deltaTime)
        {
            if (sr == null) yield break;
            float k = LUUI.EaseInOut(t / dur);
            sr.transform.localPosition = Vector3.Lerp(from, to, k) + Vector3.up * Mathf.Sin(k * Mathf.PI) * cell * 0.7f;
            yield return null;
        }
        if (sr != null) Destroy(sr.gameObject);
    }

    IEnumerator Shake(Transform t)
    {
        for (float e = 0; e < 0.3f; e += Time.deltaTime)
        {
            if (t == null) yield break;
            t.localRotation = Quaternion.Euler(0, 0, Mathf.Sin(e * 60f) * 9f * (1f - e / 0.3f));
            yield return null;
        }
        if (t != null) t.localRotation = Quaternion.identity;
    }

    IEnumerator GrowIn(Transform t, float s)
    {
        for (float e = 0; e < 0.28f; e += Time.deltaTime)
        {
            if (t == null) yield break;
            t.localScale = Vector3.one * s * LUUI.BackOut(e / 0.28f);
            yield return null;
        }
        if (t != null) t.localScale = Vector3.one * s;
    }

    IEnumerator HoneyGrow(Vector2Int q)
    {
        var cl = B.c[q.x, q.y];
        // ustu bal olan tasin gorunumunu kaldir
        var dead = new List<int>();
        foreach (var kv in views) if ((kv.Value.t.localPosition - Pos(q.x, q.y)).sqrMagnitude < cell * cell * 0.1f) dead.Add(kv.Key);
        foreach (int id in dead) { Destroy(views[id].t.gameObject); views.Remove(id); }
        UpdateStatic(q.x, q.y);
        if (statics.TryGetValue(K("b", q.x, q.y), out var sr) && sr != null)
        {
            float s0 = cell * 0.98f;
            for (float t = 0; t < 0.3f; t += Time.deltaTime)
            {
                if (sr == null) break;
                sr.transform.localScale = Vector3.one * s0 * LUUI.BackOut(t / 0.3f);
                yield return null;
            }
            if (sr != null) sr.transform.localScale = Vector3.one * s0;
        }
        Changed?.Invoke();
    }

    // ---------- Bitis soleni ----------
    // Kalan her hamle sayactan bir tasa ucar, onu oklava / bomba / kasik (cok hamle kaldiysa surahi) yapar;
    // sonra tahtadaki butun ozel taslar gittikce hizlanarak patlar. Dokununca hizli gecer.
    bool finale;
    const float FastFinale = 3.2f;

    IEnumerator Finale()
    {
        yield return new WaitForSeconds(0.35f);
        finale = true;
        int n = B.moves, k = 0;
        var hud = LUApp.I.Hud;
        if (n > 0)
        {
            hud.ShowFeast();
            yield return new WaitForSeconds(0.5f);
            var cand = new List<LUPiece>();
            foreach (var cl in B.c) if (cl.Movable && cl.p.Normal && !cl.p.bird) cand.Add(cl.p);
            k = Mathf.Min(n, cand.Count);
            var from = cam.ScreenToWorldPoint(new Vector3(hud.MovesPoint.x, hud.MovesPoint.y, -cam.transform.position.z));
            from = root.InverseTransformPoint(from); from.z = 0;
            float gap = Mathf.Clamp(1.6f / k, 0.06f, 0.17f);
            sown = 0;
            for (int i = 0; i < k; i++)
            {
                int q = UnityEngine.Random.Range(0, cand.Count);
                var p = cand[q]; cand.RemoveAt(q);
                float r = UnityEngine.Random.value;
                var sp = k >= 8 && i == k - 1 ? LUSpecial.Rainbow : r < 0.24f ? LUSpecial.LineH : r < 0.48f ? LUSpecial.LineV : r < 0.82f ? LUSpecial.Bomb : LUSpecial.Spoon;
                StartCoroutine(Sow(p, sp, from, i));
                hud.movesOverride = n - i - 1;
                hud.Refresh();
                yield return new WaitForSeconds(gap);
            }
            hud.movesOverride = 0; hud.Refresh();
            for (float t = 0; t < 2f && sown < k; t += Time.deltaTime) yield return null;
            yield return new WaitForSeconds(0.25f);
        }
        // patlat: yeni olusan ozel taslar da katilir ama solen uzayip gitmesin
        int limit = k + 14;
        for (int i = 0; i < limit; i++)
        {
            var cells = new List<Vector2Int>();
            for (int y = 0; y < B.N; y++) for (int x = 0; x < B.N; x++)
                { var cl = B.c[x, y]; if (cl.Movable && cl.p.sp != LUSpecial.None) cells.Add(new Vector2Int(x, y)); }
            LUStep st = cells.Count > 0 ? B.TapSpecial(cells[UnityEngine.Random.Range(0, cells.Count)]) : B.ResolveMatches();
            if (st == null) break;
            if (Time.timeScale < FastFinale) Time.timeScale = Mathf.Min(2.2f, 1.1f + i * 0.07f);
            yield return PlayStep(st);
            var falls = B.Collapse();
            if (falls.Count > 0) yield return AnimateFalls(falls);
        }
        int guard = 0;
        LUStep rest;
        while (guard++ < 30 && (rest = B.ResolveMatches()) != null)
        {
            yield return PlayStep(rest);
            var falls = B.Collapse();
            if (falls.Count > 0) yield return AnimateFalls(falls);
        }
        EndFinale();
        SyncPieces();
        yield return new WaitForSeconds(0.35f);
    }

    void EndFinale() { finale = false; Time.timeScale = 1f; }

    int sown;
    IEnumerator Sow(LUPiece p, LUSpecial sp, Vector3 from, int i)
    {
        var sr = Sr(root, "Hamle", LUSprites.Soft, OFx + 1, from, cell * 0.6f, new Color(1f, 0.84f, 0.35f));
        sr.maskInteraction = SpriteMaskInteraction.None;
        const float dur = 0.42f;
        float side = UnityEngine.Random.Range(-2.2f, 2.2f) * cell, puff = 0f;
        var at = FindCell(p);
        Vector3 to = at.HasValue ? Pos(at.Value.x, at.Value.y) : from;
        for (float t = 0; t < dur; t += Time.deltaTime)
        {
            float e = LUUI.EaseInOut(t / dur);
            var pos = Vector3.Lerp(from, to, e) + new Vector3(side, cell * 0.8f) * Mathf.Sin(e * Mathf.PI);
            sr.transform.localPosition = pos;
            if ((puff += Time.deltaTime) > 0.045f) { puff = 0f; StartCoroutine(Particle(pos, new Color(1f, 0.88f, 0.5f))); }
            yield return null;
        }
        Destroy(sr.gameObject);
        p.sp = sp;
        if (sp == LUSpecial.Rainbow) p.color = -1;
        if (views.TryGetValue(p.id, out var v)) { Refresh(v); StartCoroutine(Punch(v.t)); }
        Burst(to, new Color(1f, 0.84f, 0.35f), 7);
        LUAudio.Sow(i);
        sown++;
    }

#if UNITY_EDITOR
    public void FinishDebug()
    {
        if (!Active || Busy) return;
        foreach (var g in B.goals) g.done = g.need;
        Select(null); StopHint(); Busy = true;
        StartCoroutine(Settle());
    }
#endif

    IEnumerator AnimateFalls(List<LUFall> falls)
    {
        float longest = 0f;
        var list = new List<(PieceView v, Vector3 from, Vector3 to, float dur, float delay)>();
        foreach (var f in falls)
        {
            if (!views.TryGetValue(f.p.id, out var v)) v = MakeView(f.p, f.fx, f.fy);
            v.p = f.p;
            var from = Pos(f.fx, f.fy);
            var to = Pos(f.tx, f.ty);
            float dist = Mathf.Max(1f, Vector3.Distance(from, to) / cell);
            float dur = 0.09f + Mathf.Sqrt(dist) * 0.075f;
            float delay = f.spawned ? 0f : 0f;
            v.t.localPosition = from;
            list.Add((v, from, to, dur, delay));
            longest = Mathf.Max(longest, dur + delay);
        }
        for (float t = 0; t < longest + 0.08f; t += Time.deltaTime)
        {
            foreach (var it in list)
            {
                if (it.v.t == null) continue;
                float k = Mathf.Clamp01((t - it.delay) / it.dur);
                float e = k * k;   // yercekimi gibi hizlanir
                it.v.t.localPosition = Vector3.LerpUnclamped(it.from, it.to, e);
                // inince kucuk ezilme
                float after = (t - it.delay - it.dur);
                float sq = after > 0 && after < 0.08f ? Mathf.Sin(after / 0.08f * Mathf.PI) * 0.08f : 0f;
                it.v.t.localScale = new Vector3(PS * (1f + sq), PS * (1f - sq), 1);
            }
            yield return null;
        }
        foreach (var it in list) if (it.v.t != null) { it.v.t.localPosition = it.to; it.v.t.localScale = Vector3.one * PS; }
    }

    // ---------- Kucuk animasyonlar ----------

    IEnumerator MoveTwo(PieceView a, Vector3 pa, PieceView b, Vector3 pb, float dur)
    {
        Vector3 fa = a.t.localPosition, fb = b.t.localPosition;
        for (float t = 0; t < dur; t += Time.deltaTime)
        {
            float e = LUUI.EaseInOut(t / dur);
            a.t.localPosition = Vector3.Lerp(fa, pa, e);
            b.t.localPosition = Vector3.Lerp(fb, pb, e);
            yield return null;
        }
        a.t.localPosition = pa;
        b.t.localPosition = pb;
    }

    IEnumerator PopOut(PieceView v, int color)
    {
        var col = color >= 0 ? LUSprites.Palette[color][0] : Color.white;
        Burst(v.t.localPosition, col, 6);
        float s = v.t.localScale.x;
        const float dur = 0.18f;
        for (float t = 0; t < dur; t += Time.deltaTime)
        {
            if (v.t == null) yield break;
            float k = t / dur;
            v.t.localScale = Vector3.one * s * (k < 0.35f ? 1f + k * 0.6f : (1f - k) * 1.6f);
            yield return null;
        }
        if (v.t != null) Destroy(v.t.gameObject);
    }

    IEnumerator SpillOut(PieceView v)
    {
        Vector3 from = v.t.localPosition;
        Vector3 to = from + new Vector3(0, -cell * 2.2f, 0);
        v.body.maskInteraction = SpriteMaskInteraction.None;
        v.mark.maskInteraction = SpriteMaskInteraction.None;
        const float dur = 0.4f;
        for (float t = 0; t < dur; t += Time.deltaTime)
        {
            if (v.t == null) yield break;
            float k = t / dur;
            v.t.localPosition = Vector3.Lerp(from, to, k * k);
            v.body.color = new Color(1, 1, 1, 1f - k);
            v.mark.color = new Color(1, 1, 1, 1f - k);
            yield return null;
        }
        if (v.t != null) Destroy(v.t.gameObject);
    }

    IEnumerator PopIn(Transform t)
    {
        float s = PS;
        const float dur = 0.25f;
        for (float e = 0; e < dur; e += Time.deltaTime)
        {
            if (t == null) yield break;
            t.localScale = Vector3.one * s * LUUI.BackOut(e / dur);
            yield return null;
        }
        if (t != null) t.localScale = Vector3.one * s;
    }

    IEnumerator Punch(Transform t)
    {
        float s = PS;
        const float dur = 0.22f;
        for (float e = 0; e < dur; e += Time.deltaTime)
        {
            if (t == null) yield break;
            t.localScale = Vector3.one * s * (1f + Mathf.Sin(e / dur * Mathf.PI) * 0.25f);
            yield return null;
        }
        if (t != null) t.localScale = Vector3.one * s;
    }

    void Burst(Vector3 localPos, Color col, int count)
    {
        for (int i = 0; i < count; i++) StartCoroutine(Particle(localPos, col));
    }

    IEnumerator Particle(Vector3 localPos, Color col)
    {
        var sr = Sr(fxRoot, "Kirinti", LUSprites.Soft, OFx, root.TransformPoint(localPos), cell * UnityEngine.Random.Range(0.18f, 0.32f), col);
        var vel = (Vector3)(UnityEngine.Random.insideUnitCircle.normalized * UnityEngine.Random.Range(2.5f, 5.5f) * cell);
        float life = UnityEngine.Random.Range(0.3f, 0.5f);
        for (float t = 0; t < life; t += Time.deltaTime)
        {
            if (sr == null) yield break;
            sr.transform.position += vel * Time.deltaTime;
            vel += Vector3.down * 9f * cell * Time.deltaTime;
            var c = col; c.a = 1f - t / life;
            sr.color = c;
            yield return null;
        }
        if (sr != null) Destroy(sr.gameObject);
    }

    IEnumerator Beam(int x, int y, bool horizontal)
    {
        var sr = Sr(root, "Isin", LUSprites.Soft, OFx, Pos(x, y), 1f, new Color(1f, 0.97f, 0.8f, 0.95f));
        float len = B.N * cell * 1.1f;
        const float dur = 0.3f;
        for (float t = 0; t < dur; t += Time.deltaTime)
        {
            if (sr == null) yield break;
            float k = t / dur;
            float along = len * LUUI.EaseOut(Mathf.Min(1f, k * 2.2f));
            float across = cell * (0.9f - k * 0.7f);
            sr.transform.localScale = horizontal ? new Vector3(along, across, 1) : new Vector3(across, along, 1);
            sr.color = new Color(1f, 0.97f, 0.8f, 1f - k * k);
            yield return null;
        }
        if (sr != null) Destroy(sr.gameObject);
    }

    IEnumerator Shock(Vector3 localPos, float size, Color col)
    {
        var sr = Sr(root, "Halka", LUSprites.Ring, OFx, localPos, cell, col);
        const float dur = 0.35f;
        for (float t = 0; t < dur; t += Time.deltaTime)
        {
            if (sr == null) yield break;
            float k = t / dur;
            sr.transform.localScale = Vector3.one * cell * Mathf.Lerp(0.6f, size, LUUI.EaseOut(k));
            var c = col; c.a = 1f - k;
            sr.color = c;
            yield return null;
        }
        if (sr != null) Destroy(sr.gameObject);
    }

    IEnumerator SpoonFly(Vector3 from, Vector3 to)
    {
        var sr = Sr(root, "Kasik", LUSprites.SpoonMark, OFx, from, cell * 0.9f);
        const float dur = 0.32f;
        for (float t = 0; t < dur; t += Time.deltaTime)
        {
            if (sr == null) yield break;
            float k = LUUI.EaseInOut(t / dur);
            var p = Vector3.Lerp(from, to, k) + Vector3.up * Mathf.Sin(k * Mathf.PI) * cell * 1.2f;
            sr.transform.localPosition = p;
            sr.transform.localRotation = Quaternion.Euler(0, 0, k * 540f);
            yield return null;
        }
        if (sr != null) Destroy(sr.gameObject);
        Burst(to, Color.white, 6);
    }

    IEnumerator Served(Vector3 localPos, Sprite sprite = null)
    {
        var sr = Sr(root, "Servis", sprite != null ? sprite : LUSprites.Pastry(3), OFx, localPos, cell * 0.8f);
        sr.maskInteraction = SpriteMaskInteraction.None;
        Burst(localPos, LUUI.Hex("FFD36A"), 10);
        const float dur = 0.7f;
        for (float t = 0; t < dur; t += Time.deltaTime)
        {
            if (sr == null) yield break;
            float k = t / dur;
            sr.transform.localPosition = localPos + Vector3.up * cell * 3f * LUUI.EaseOut(k);
            sr.transform.localScale = Vector3.one * cell * (0.8f + Mathf.Sin(k * Mathf.PI) * 0.5f);
            sr.color = new Color(1, 1, 1, k < 0.7f ? 1f : 1f - (k - 0.7f) / 0.3f);
            yield return null;
        }
        if (sr != null) Destroy(sr.gameObject);
    }

    // ---------- Ipucu ----------

    IEnumerator Hint()
    {
        var mv = B.HintMove();
        if (mv == null) { hintCo = null; yield break; }
        var p1 = B.c[mv[0].x, mv[0].y].p; var p2 = B.c[mv[1].x, mv[1].y].p;
        views.TryGetValue(p1.id, out var v1);
        views.TryGetValue(p2.id, out var v2);
        var dir = (Vector3)(Vector2)(mv[1] - mv[0]);
        // ilk iki bolumde hamleyi parmakla goster
        if (Def.number <= 2 && LUSkin.Art("Icons/el") != null)
        {
            if (hand == null) hand = Sr(fxRoot, "El", LUArt.World("Icons/el", 1f, new Vector2(0.32f, 0.94f)), OFx + 2, Vector3.zero, cell * 1.25f);
            for (int loop = 0; loop < 2 && !Busy; loop++)
            {
                for (float t = 0; t < 1.1f; t += Time.deltaTime)
                {
                    float k = LUUI.EaseInOut(Mathf.Clamp01((t - 0.25f) / 0.55f));
                    hand.transform.localPosition = root.localPosition + Pos(mv[0].x, mv[0].y) + dir * (k * cell);
                    hand.color = new Color(1, 1, 1, Mathf.Clamp01(t / 0.2f) * Mathf.Clamp01((1.1f - t) / 0.2f));
                    float b = k * cell * 0.22f;
                    if (v1 != null && v1.t != null) v1.t.localPosition = Pos(mv[0].x, mv[0].y) + dir * b;
                    if (v2 != null && v2.t != null) v2.t.localPosition = Pos(mv[1].x, mv[1].y) - dir * b;
                    yield return null;
                }
            }
            hand.color = new Color(1, 1, 1, 0);
            hintCo = null; idleTime = Def.number == 1 ? 0.4f : 0f;
            SyncPieces();
            yield break;
        }
        for (int loop = 0; loop < 3 && !Busy; loop++)
        {
            for (float t = 0; t < 0.5f; t += Time.deltaTime)
            {
                float k = Mathf.Sin(t / 0.5f * Mathf.PI) * cell * 0.12f;
                if (v1 != null && v1.t != null) v1.t.localPosition = Pos(mv[0].x, mv[0].y) + dir * k;
                if (v2 != null && v2.t != null) v2.t.localPosition = Pos(mv[1].x, mv[1].y) - dir * k;
                yield return null;
            }
            yield return new WaitForSeconds(0.3f);
        }
        hintCo = null;
        idleTime = 0f;
    }

    SpriteRenderer hand;

    void StopHint()
    {
        if (hand != null) hand.color = new Color(1, 1, 1, 0);
        idleTime = 0f;
        if (hintCo != null) { StopCoroutine(hintCo); hintCo = null; SyncPieces(); }
    }
}
