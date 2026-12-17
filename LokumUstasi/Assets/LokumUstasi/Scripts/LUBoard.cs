using System.Collections.Generic;
using UnityEngine;

// Tahtanin bütün kurallari (gorselden bagimsiz). Gorunum (LUBoardView) her adimi buradan ister ve canlandirir.
// Koordinat: x soldan saga, y ALTTAN USTE (y = 0 en alt sira). Yercekimi her zaman asagi dogru.
//
// Akis: TrySwap -> (ActivateSwap ya da ResolveMatches) -> Collapse -> ResolveMatches -> Collapse ... -> EnsureMoves
// "Tepsiyi Cevir": Rotate -> SpillBottom -> Collapse -> ResolveMatches ...

public enum LUSpecial { None = 0, LineH = 1, LineV = 2, Bomb = 3, Spoon = 4, Rainbow = 5 }
public enum LUGoalKind { Color = 0, Baklava = 1, Box = 2, Syrup = 3, Jar = 4, Package = 5, Honey = 6, Chest = 7, Fabric = 8, Samovar = 9, Pigeon = 10, Mill = 11, Steam = 12 }
// kutu yerine gecen engeller (hucreyi kaplar, can sayisi LUCell.box): Chest yalniz ozel tasla, Fabric yalniz kendi renginden eslemeyle
public enum LUObs { None = 0, Chest = 1, Fabric = 2, Samovar = 3, Mill = 4, Bean = 5 }

public class LUPiece
{
    public int id;
    public int color;          // 0..5, Seker Surahisi (Rainbow) icin -1
    public LUSpecial sp;
    public bool pkg;           // siparis paketi: eslesmez, patlamaz; en alta inince toplanir
    public bool bird;          // ustunde guvercin var: tas patlayinca yakalanir, yoksa her hamlede baska tasa ucar
    public bool Normal => sp == LUSpecial.None && !pkg;
    public LUPiece Clone() => new LUPiece { id = id, color = color, sp = sp, pkg = pkg, bird = bird };
}

public class LUCell
{
    public bool on;            // tahtanin parcasi mi (bosluk = false)
    public LUPiece p;
    public int box;            // karton kutu katmani (0 = yok)
    public bool jar;           // kavanoz: icindeki tas hareket edemez
    public int syrup;          // serbet lekesi (zemin)
    public bool oven;          // bakir ocak (zemin)
    public int ovenStage;      // 0 bos, 1 hamur, 2 yufka (3'te baklava servis edilir)
    public bool honey;         // bal: box = 1 olan ve her hamle yayilabilen engel

    public LUObs obs;          // box > 0 iken engelin turu (None = karton kutu ya da bal)
    public int tint;           // kumasin rengi
    public int timer;          // semaver: tasmaya kalan hamle · degirmen: cekirdege kalan hamle
    public bool fog;           // hamam buhari: tasin rengini gizler, yayilir
    public int belt = -1;      // yuruyen tezgah yonu: 0 sag, 1 yukari, 2 sol, 3 asagi
    public int gate;           // carsi gecidi: 1 ve 2, her hamlede taslari degis tokus eder

    public bool Blocked => box > 0 || jar;                 // tas dusmesini engeller
    public bool Movable => on && box == 0 && !jar && p != null;
    public bool CanHold => on && box == 0;

    public LUCell Clone() => new LUCell
    {
        on = on, p = p?.Clone(), box = box, jar = jar, syrup = syrup, oven = oven, ovenStage = ovenStage, honey = honey,
        obs = obs, tint = tint, timer = timer, fog = fog, belt = belt, gate = gate
    };
}

public class LUGoal
{
    public LUGoalKind kind;
    public int color;
    public int need, done;
    public bool Met => done >= need;
    public int Left => Mathf.Max(0, need - done);
    public LUGoal Clone() => new LUGoal { kind = kind, color = color, need = need, done = done };
}

// Bir patlama dalgasinda olan her sey (gorunum bunu canlandirir)
public class LUStep
{
    public struct Gone { public int x, y; public LUPiece p; }
    public struct Made { public int x, y; public LUPiece p; }
    public struct Fx { public LUSpecial sp; public int x, y; public int tx, ty; }   // tx,ty: kasigin hedefi
    public struct Oven { public int x, y, stage; public bool served; }

    public readonly List<Gone> destroyed = new List<Gone>();
    public readonly List<Made> created = new List<Made>();
    public readonly List<Fx> effects = new List<Fx>();
    public readonly List<Vector2Int> boxHit = new List<Vector2Int>();
    public readonly List<Vector2Int> jarHit = new List<Vector2Int>();
    public readonly List<Vector2Int> syrupHit = new List<Vector2Int>();
    public readonly List<Oven> ovenHit = new List<Oven>();
    public readonly List<LUPiece> converted = new List<LUPiece>();   // surahi + ozel tas: donusen taslar
    public readonly List<Vector2Int> honeyHit = new List<Vector2Int>();
    public struct Obs { public int x, y; public LUObs kind; public bool gone; }
    public readonly List<Obs> obsHit = new List<Obs>();
    public readonly List<Vector2Int> fogHit = new List<Vector2Int>();
    public readonly List<Vector2Int> birdHit = new List<Vector2Int>();
    public int matchGroups;
    public bool Empty => destroyed.Count == 0 && boxHit.Count == 0 && jarHit.Count == 0 && created.Count == 0;
}

// Hamle bitince engellerin yaptiklari (gorunum sirayla canlandirir)
public class LUTurn
{
    public struct Hop { public LUPiece from, to; public Vector2Int a, b; }
    public struct Throw { public Vector2Int from, to; }
    public struct Slide { public LUPiece p; public Vector2Int a, b; public bool wrap; }
    public Vector2Int? honey, fog;
    public readonly List<Hop> hops = new List<Hop>();
    public readonly List<Vector2Int> ticks = new List<Vector2Int>();   // semaver sayaci
    public readonly List<Vector2Int> boils = new List<Vector2Int>();   // tasan semaver
    public readonly List<Vector2Int> spilled = new List<Vector2Int>(); // serbet bulasan hucreler
    public readonly List<Throw> beans = new List<Throw>();
    public readonly List<Slide> slides = new List<Slide>();            // tezgah ve gecit
    public bool Moved => slides.Count > 0;
}

public class LUFall
{
    public LUPiece p;
    public int fx, fy, tx, ty;
    public bool spawned;
}

// Kucuk, durumu kaydedilebilen rastgele sayi ureteci (Geri Al ayni sonucu versin diye)
public class LURng
{
    public uint s;
    public LURng(uint seed) { s = seed == 0 ? 0x9E3779B9u : seed; }
    public uint Next() { s ^= s << 13; s ^= s >> 17; s ^= s << 5; return s; }
    public int Range(int min, int maxExcl) => maxExcl <= min ? min : min + (int)(Next() % (uint)(maxExcl - min));
    public float Value() => (Next() & 0xFFFFFF) / 16777216f;
}

public class LUBoard
{
    public int N { get; private set; }
    public LUCell[,] c;
    public int colors;
    public int moves;
    public int rotateMeter, rotateMax;
    public readonly List<LUGoal> goals = new List<LUGoal>();
    public LURng rng;
    public int cascadeDepth;          // ayni hamledeki kacinci zincir
    int nextId = 1;
    public int pkgToSpawn;            // daha tahtaya girecek paket sayisi
    public int pkgMaxOnBoard = 2;
    bool honeyHitThisMove, fogHitThisMove, turnDone = true;
    public const int BoilEvery = 7, BeanEvery = 2;

    public bool Won { get { foreach (var g in goals) if (!g.Met) return false; return goals.Count > 0; } }
    public bool CanRotate => rotateMax > 0 && rotateMeter >= rotateMax;

    // ---------- Kurulum ----------

    public LUBoard(LULevelDef def, uint seed)
    {
        N = def.n;
        colors = Mathf.Clamp(def.colors, 3, 6);
        moves = def.moves;
        rotateMax = def.rotateMax;
        rotateMeter = def.rotateStart;
        rng = new LURng(seed);
        foreach (var g in def.goals) goals.Add(g.Clone());
        c = new LUCell[N, N];
        for (int y = 0; y < N; y++)
        {
            string row = def.rows[N - 1 - y];   // satirlar yukaridan asagi yazilir
            for (int x = 0; x < N; x++)
            {
                char ch = x < row.Length ? row[x] : '.';
                var cell = new LUCell { on = ch != '_' };
                switch (ch)
                {
                    case '1': cell.box = 1; break;
                    case '2': cell.box = 2; break;
                    case '3': cell.box = 3; break;
                    case 'j': cell.jar = true; break;
                    case 's': cell.syrup = 1; break;
                    case 'o': cell.oven = true; break;
                    case 'q': cell.oven = true; cell.syrup = 1; break;
                    case 'k': cell.jar = true; cell.syrup = 1; break;
                    case 'h': cell.box = 1; cell.honey = true; break;
                    case 'z': cell.box = cell.timer = 1; cell.obs = LUObs.Chest; break;   // sandikta timer = tam can
                    case 'c': cell.box = cell.timer = 2; cell.obs = LUObs.Chest; break;
                    case 'A': case 'B': case 'C': case 'D': case 'E': cell.box = 1; cell.obs = LUObs.Fabric; cell.tint = ch - 'A'; break;
                    case 'm': cell.box = 3; cell.obs = LUObs.Samovar; cell.timer = BoilEvery; break;
                    case 'f': cell.box = 4; cell.obs = LUObs.Mill; cell.timer = BeanEvery; break;
                    case 'v': cell.fog = true; break;
                    case '>': cell.belt = 0; break;
                    case '<': cell.belt = 2; break; case '^': cell.belt = 1; break; case 'u': cell.belt = 3; break;
                    case 'x': cell.gate = 1; break;
                    case 'y': cell.gate = 2; break;
                }
                c[x, y] = cell;
            }
        }
        FillInitial();
        // baslangic paketleri ('p') ve sonradan gelecekler
        int pkgNeed = 0;
        foreach (var g in goals) if (g.kind == LUGoalKind.Package) pkgNeed += g.need;
        int placed = 0;
        for (int y = 0; y < N; y++)
        {
            string row = def.rows[N - 1 - y];
            for (int x = 0; x < N; x++)
                if (x < row.Length && row[x] == 'p' && c[x, y].p != null && placed < pkgNeed)
                {
                    c[x, y].p = new LUPiece { id = nextId++, color = -1, pkg = true };
                    placed++;
                }
        }
        for (int y = 0; y < N; y++)
            for (int x = 0; x < N; x++)
                if (x < def.rows[N - 1 - y].Length && def.rows[N - 1 - y][x] == 'g' && c[x, y].p != null) c[x, y].p.bird = true;
        pkgToSpawn = pkgNeed - placed;
        pkgMaxOnBoard = Mathf.Max(1, def.pkgOnBoard);
        if (def.startSpecials > 0) PlaceRandomSpecials(def.startSpecials);
        if (def.startBoosters != null) foreach (var sp in def.startBoosters) PlaceRandomSpecials(1, sp);
        EnsureMoves(out _);
    }

    LUPiece NewPiece(int color, LUSpecial sp = LUSpecial.None) => new LUPiece { id = nextId++, color = color, sp = sp };

    public bool In(int x, int y) => x >= 0 && y >= 0 && x < N && y < N;
    public LUCell At(int x, int y) => In(x, y) ? c[x, y] : null;
    int ColorAt(int x, int y)
    {
        if (!In(x, y)) return -2;
        var p = c[x, y].p;
        if (!c[x, y].on || c[x, y].box > 0 || p == null || p.color < 0) return -2;
        return p.color;
    }

    void FillInitial()
    {
        for (int y = 0; y < N; y++)
            for (int x = 0; x < N; x++)
            {
                var cell = c[x, y];
                if (!cell.CanHold) continue;
                int tries = 0, col;
                do { col = rng.Range(0, colors); cell.p = new LUPiece { color = col }; tries++; }
                while (tries < 30 && MatchAt(x, y));
                cell.p = NewPiece(col);
            }
    }

    // bolum basi guclendiricisi / seri odulu: rastgele normal taslari ozel tasa cevirir
    public List<LUPiece> PlaceRandomSpecials(int count, LUSpecial forced = LUSpecial.None)
    {
        var made = new List<LUPiece>();
        var cand = new List<LUCell>();
        foreach (var cell in c) if (cell.Movable && cell.p.Normal) cand.Add(cell);
        for (int i = 0; i < count && cand.Count > 0; i++)
        {
            int k = rng.Range(0, cand.Count);
            var cell = cand[k];
            cand.RemoveAt(k);
            var sp = forced;
            if (sp == LUSpecial.None) { int r = rng.Range(0, 3); sp = r == 0 ? LUSpecial.Bomb : (r == 1 ? LUSpecial.LineH : LUSpecial.LineV); }
            cell.p.sp = sp;
            if (sp == LUSpecial.Rainbow) cell.p.color = -1;
            made.Add(cell.p);
        }
        return made;
    }

    // ---------- Eslesme bulma ----------

    // (x,y)'deki tas 3'lu ya da 2x2 kare olusturuyor mu
    public bool MatchAt(int x, int y)
    {
        int k = ColorAt(x, y);
        if (k < 0) return false;
        int h = 1;
        for (int i = x - 1; ColorAt(i, y) == k; i--) h++;
        for (int i = x + 1; ColorAt(i, y) == k; i++) h++;
        if (h >= 3) return true;
        int v = 1;
        for (int j = y - 1; ColorAt(x, j) == k; j--) v++;
        for (int j = y + 1; ColorAt(x, j) == k; j++) v++;
        if (v >= 3) return true;
        for (int dx = -1; dx <= 0; dx++)
            for (int dy = -1; dy <= 0; dy++)
                if (ColorAt(x + dx, y + dy) == k && ColorAt(x + dx + 1, y + dy) == k &&
                    ColorAt(x + dx, y + dy + 1) == k && ColorAt(x + dx + 1, y + dy + 1) == k) return true;
        return false;
    }

    public class Group
    {
        public int color;
        public readonly List<Vector2Int> cells = new List<Vector2Int>();
        public int maxH, maxV;
        public bool square;
        public LUSpecial Special
        {
            get
            {
                if (maxH >= 5 || maxV >= 5) return LUSpecial.Rainbow;
                if (maxH >= 3 && maxV >= 3) return LUSpecial.Bomb;
                if (maxH >= 4) return LUSpecial.LineV;
                if (maxV >= 4) return LUSpecial.LineH;
                if (square) return LUSpecial.Spoon;
                return LUSpecial.None;
            }
        }
    }

    public List<Group> FindMatches()
    {
        var hLen = new int[N, N];
        var vLen = new int[N, N];
        var mark = new bool[N, N];
        var sq = new bool[N, N];
        // yatay
        for (int y = 0; y < N; y++)
        {
            int x = 0;
            while (x < N)
            {
                int k = ColorAt(x, y);
                int e = x + 1;
                if (k >= 0) while (e < N && ColorAt(e, y) == k) e++;
                int len = e - x;
                if (k >= 0 && len >= 3) for (int i = x; i < e; i++) { hLen[i, y] = len; mark[i, y] = true; }
                x = e;
            }
        }
        // dikey
        for (int x = 0; x < N; x++)
        {
            int y = 0;
            while (y < N)
            {
                int k = ColorAt(x, y);
                int e = y + 1;
                if (k >= 0) while (e < N && ColorAt(x, e) == k) e++;
                int len = e - y;
                if (k >= 0 && len >= 3) for (int j = y; j < e; j++) { vLen[x, j] = len; mark[x, j] = true; }
                y = e;
            }
        }
        // 2x2 kareler
        for (int y = 0; y < N - 1; y++)
            for (int x = 0; x < N - 1; x++)
            {
                int k = ColorAt(x, y);
                if (k < 0) continue;
                if (ColorAt(x + 1, y) == k && ColorAt(x, y + 1) == k && ColorAt(x + 1, y + 1) == k)
                {
                    mark[x, y] = mark[x + 1, y] = mark[x, y + 1] = mark[x + 1, y + 1] = true;
                    sq[x, y] = sq[x + 1, y] = sq[x, y + 1] = sq[x + 1, y + 1] = true;
                }
            }
        // ayni renkteki komsu isaretli hucreleri grupla
        var groups = new List<Group>();
        var seen = new bool[N, N];
        var stack = new Stack<Vector2Int>();
        for (int y = 0; y < N; y++)
            for (int x = 0; x < N; x++)
            {
                if (!mark[x, y] || seen[x, y]) continue;
                var g = new Group { color = ColorAt(x, y) };
                stack.Push(new Vector2Int(x, y));
                seen[x, y] = true;
                while (stack.Count > 0)
                {
                    var q = stack.Pop();
                    g.cells.Add(q);
                    g.maxH = Mathf.Max(g.maxH, hLen[q.x, q.y]);
                    g.maxV = Mathf.Max(g.maxV, vLen[q.x, q.y]);
                    g.square |= sq[q.x, q.y];
                    foreach (var d in Dirs)
                    {
                        int nx = q.x + d.x, ny = q.y + d.y;
                        if (In(nx, ny) && mark[nx, ny] && !seen[nx, ny] && ColorAt(nx, ny) == g.color)
                        {
                            seen[nx, ny] = true;
                            stack.Push(new Vector2Int(nx, ny));
                        }
                    }
                }
                groups.Add(g);
            }
        return groups;
    }

    public static readonly Vector2Int[] Dirs = { new Vector2Int(1, 0), new Vector2Int(-1, 0), new Vector2Int(0, 1), new Vector2Int(0, -1) };

    // ---------- Hamle ----------

    public bool CanSwap(Vector2Int a, Vector2Int b)
    {
        if (!In(a.x, a.y) || !In(b.x, b.y)) return false;
        if (Mathf.Abs(a.x - b.x) + Mathf.Abs(a.y - b.y) != 1) return false;
        return c[a.x, a.y].Movable && c[b.x, b.y].Movable;
    }

    void SwapPieces(Vector2Int a, Vector2Int b)
    {
        var t = c[a.x, a.y].p;
        c[a.x, a.y].p = c[b.x, b.y].p;
        c[b.x, b.y].p = t;
    }

    // gecerli bir hamle mi; gecerliyse taslar yer degistirmis kalir
    public bool TrySwap(Vector2Int a, Vector2Int b)
    {
        if (!CanSwap(a, b)) return false;
        var pa = c[a.x, a.y].p; var pb = c[b.x, b.y].p;
        if (pa.sp != LUSpecial.None || pb.sp != LUSpecial.None) { SwapPieces(a, b); return true; }
        SwapPieces(a, b);
        if (MatchAt(a.x, a.y) || MatchAt(b.x, b.y)) return true;
        SwapPieces(a, b);
        return false;
    }

    public void SpendMove() { moves = Mathf.Max(0, moves - 1); cascadeDepth = 0; honeyHitThisMove = fogHitThisMove = turnDone = false; }

    // ---------- Dalga cozumleme ----------

    LUStep step;
    HashSet<int> hitThisWave;
    HashSet<int> triggered;
    Queue<(int x, int y, LUPiece p, LUSpecial carry)> triggers;

    void BeginWave()
    {
        step = new LUStep();
        hitThisWave = new HashSet<int>();
        triggered = new HashSet<int>();
        triggers = new Queue<(int, int, LUPiece, LUSpecial)>();
    }

    void Count(LUGoalKind kind, int color = -1)
    {
        foreach (var g in goals)
            if (g.kind == kind && (kind != LUGoalKind.Color || g.color == color) && g.done < g.need) { g.done++; return; }
    }

    // hucreye bir darbe: kutu katman kaybeder, kavanoz kirilir, tas patlar (ozelse tetiklenir)
    // match: eslesmenin yanindan gelen darbe (color = eslesen renk) · tool: tokmak/kepce (her engele isler)
    static bool Immune(LUCell cell, bool match, int color, bool tool)
    {
        if (tool || cell.box == 0) return false;
        if (cell.obs == LUObs.Chest) return match;
        if (cell.obs == LUObs.Fabric) return !(match && color == cell.tint);
        return false;
    }
    bool toolHit;

    void Hit(int x, int y, bool match = false, int color = -1)
    {
        if (!In(x, y)) return;
        var cell = c[x, y];
        if (!cell.on || Immune(cell, match, color, toolHit)) return;
        int idx = y * N + x;
        if (!hitThisWave.Add(idx)) return;
        if (cell.box > 0)
        {
            cell.box--;
            if (cell.honey)
            {
                cell.honey = false;
                honeyHitThisMove = true;
                step.honeyHit.Add(new Vector2Int(x, y));
                Count(LUGoalKind.Honey);
                return;
            }
            if (cell.obs != LUObs.None)
            {
                var kind = cell.obs;
                bool gone = cell.box == 0;
                if (gone)
                {
                    cell.obs = LUObs.None;
                    if (kind == LUObs.Chest) Count(LUGoalKind.Chest);
                    else if (kind == LUObs.Fabric) Count(LUGoalKind.Fabric);
                    else if (kind == LUObs.Samovar) Count(LUGoalKind.Samovar);
                    else if (kind == LUObs.Mill) Count(LUGoalKind.Mill);
                }
                step.obsHit.Add(new LUStep.Obs { x = x, y = y, kind = kind, gone = gone });
                return;
            }
            step.boxHit.Add(new Vector2Int(x, y));
            if (cell.box == 0) Count(LUGoalKind.Box);
            return;
        }
        if (cell.jar)
        {
            cell.jar = false;
            step.jarHit.Add(new Vector2Int(x, y));
            Count(LUGoalKind.Jar);
            return;
        }
        var p = cell.p;
        if (p == null || p.pkg) return;     // paketler darbeden etkilenmez
        if (p.sp != LUSpecial.None && triggered.Add(p.id)) triggers.Enqueue((x, y, p, LUSpecial.None));
        cell.p = null;
        step.destroyed.Add(new LUStep.Gone { x = x, y = y, p = p });
        if (p.color >= 0) Count(LUGoalKind.Color, p.color);
        if (p.bird) { p.bird = false; step.birdHit.Add(new Vector2Int(x, y)); Count(LUGoalKind.Pigeon); }
        ClearFog(x, y);
        if (cell.syrup > 0)
        {
            cell.syrup = 0;
            step.syrupHit.Add(new Vector2Int(x, y));
            Count(LUGoalKind.Syrup);
        }
        if (cell.oven)
        {
            cell.ovenStage++;
            bool served = cell.ovenStage >= 3;
            if (served) { cell.ovenStage = 0; Count(LUGoalKind.Baklava); }
            step.ovenHit.Add(new LUStep.Oven { x = x, y = y, stage = served ? 3 : cell.ovenStage, served = served });
        }
    }

    // eslesmenin yanindaki kutu ve kavanozlar da bir darbe alir (her dalgada bir kez)
    HashSet<int> adjHit;
    void HitAdjacent(int x, int y, int color)
    {
        if (!In(x, y)) return;
        var cell = c[x, y];
        if (cell.on && cell.fog) ClearFog(x, y);
        if (!cell.on || (cell.box == 0 && !cell.jar)) return;
        if (Immune(cell, true, color, false)) return;
        if (!adjHit.Add(y * N + x)) return;
        Hit(x, y, true, color);
    }

    void ClearFog(int x, int y)
    {
        var cell = c[x, y];
        if (!cell.fog) return;
        cell.fog = false;
        fogHitThisMove = true;
        step.fogHit.Add(new Vector2Int(x, y));
        Count(LUGoalKind.Steam);
    }

    void Area(int cx, int cy, int r) { for (int y = cy - r; y <= cy + r; y++) for (int x = cx - r; x <= cx + r; x++) Hit(x, y); }
    void Row(int y) { for (int x = 0; x < N; x++) Hit(x, y); }
    void Col(int x) { for (int y = 0; y < N; y++) Hit(x, y); }

    // kasik hedefi: once hedefe yarayan hucreler
    Vector2Int SpoonTarget(int fromX, int fromY)
    {
        var best = new List<Vector2Int>();
        var any = new List<Vector2Int>();
        for (int y = 0; y < N; y++)
            for (int x = 0; x < N; x++)
            {
                var cell = c[x, y];
                if (!cell.on || hitThisWave.Contains(y * N + x) || Immune(cell, false, -1, false)) continue;
                if (Mathf.Abs(x - fromX) + Mathf.Abs(y - fromY) <= 1) continue;
                bool useful = false;
                foreach (var g in goals)
                {
                    if (g.Met) continue;
                    if (g.kind == LUGoalKind.Box && cell.box > 0 && cell.obs == LUObs.None && !cell.honey) useful = true;
                    if (g.kind == LUGoalKind.Honey && cell.honey) useful = true;
                    if (g.kind == LUGoalKind.Chest && cell.box > 0 && cell.obs == LUObs.Chest) useful = true;
                    if (g.kind == LUGoalKind.Samovar && cell.box > 0 && cell.obs == LUObs.Samovar) useful = true;
                    if (g.kind == LUGoalKind.Mill && cell.box > 0 && cell.obs == LUObs.Mill) useful = true;
                    if (g.kind == LUGoalKind.Pigeon && cell.p != null && cell.p.bird) useful = true;
                    if (g.kind == LUGoalKind.Steam && cell.fog) useful = true;
                    if (g.kind == LUGoalKind.Jar && cell.jar) useful = true;
                    if (g.kind == LUGoalKind.Syrup && cell.syrup > 0) useful = true;
                    if (g.kind == LUGoalKind.Baklava && cell.oven) useful = true;
                    if (g.kind == LUGoalKind.Color && cell.box == 0 && cell.p != null && cell.p.color == g.color) useful = true;
                }
                if (useful) best.Add(new Vector2Int(x, y));
                else if (cell.p != null || cell.box > 0) any.Add(new Vector2Int(x, y));
            }
        var list = best.Count > 0 ? best : any;
        if (list.Count == 0) return new Vector2Int(fromX, fromY);
        return list[rng.Range(0, list.Count)];
    }

    int MostCommonColor()
    {
        var cnt = new int[6];
        foreach (var cell in c) if (cell.on && cell.box == 0 && cell.p != null && cell.p.color >= 0) cnt[cell.p.color]++;
        int best = 0;
        for (int i = 1; i < 6; i++) if (cnt[i] > cnt[best]) best = i;
        return best;
    }

    void HitColor(int color)
    {
        for (int y = 0; y < N; y++)
            for (int x = 0; x < N; x++)
            {
                var cell = c[x, y];
                if (cell.on && cell.box == 0 && cell.p != null && cell.p.color == color) Hit(x, y);
            }
    }

    // tetiklenen ozel taslarin etkisi (zincirleme)
    void ProcessTriggers()
    {
        while (triggers.Count > 0)
        {
            var (x, y, p, carry) = triggers.Dequeue();
            var sp = p.sp;
            var fx = new LUStep.Fx { sp = sp, x = x, y = y, tx = x, ty = y };
            switch (sp)
            {
                case LUSpecial.LineH: Row(y); break;
                case LUSpecial.LineV: Col(x); break;
                case LUSpecial.Bomb: Area(x, y, 1); break;
                case LUSpecial.Rainbow: HitColor(MostCommonColor()); break;
                case LUSpecial.Spoon:
                    foreach (var d in Dirs) Hit(x + d.x, y + d.y);
                    var t = SpoonTarget(x, y);
                    fx.tx = t.x; fx.ty = t.y;
                    if (carry != LUSpecial.None) ApplyAt(carry, t.x, t.y);
                    else Hit(t.x, t.y);
                    break;
            }
            step.effects.Add(fx);
        }
    }

    void ApplyAt(LUSpecial sp, int x, int y)
    {
        Hit(x, y);
        switch (sp)
        {
            case LUSpecial.LineH: Row(y); break;
            case LUSpecial.LineV: Col(x); break;
            case LUSpecial.Bomb: Area(x, y, 1); break;
        }
        step.effects.Add(new LUStep.Fx { sp = sp, x = x, y = y, tx = x, ty = y });
    }

    // Ozel tas iceren takas: birlesim etkileri. a = oyuncunun cektigi tasin ilk yeri, b = gittigi yer.
    // TrySwap taslari zaten yer degistirmis durumda: pa simdi b'de, pb simdi a'da.
    public LUStep ActivateSwap(Vector2Int a, Vector2Int b)
    {
        var pa = c[b.x, b.y].p;   // cekilen tas
        var pb = c[a.x, a.y].p;
        BeginWave();
        adjHit = new HashSet<int>();
        bool sa = pa.sp != LUSpecial.None, sb = pb.sp != LUSpecial.None;

        if (!(sa && sb))
        {
            // tek ozel tas
            if (pa.sp == LUSpecial.Rainbow || pb.sp == LUSpecial.Rainbow)
            {
                var rb = pa.sp == LUSpecial.Rainbow ? pa : pb;
                var other = rb == pa ? pb : pa;
                var rbPos = rb == pa ? b : a;
                triggered.Add(rb.id);
                Hit(rbPos.x, rbPos.y);
                step.effects.Add(new LUStep.Fx { sp = LUSpecial.Rainbow, x = rbPos.x, y = rbPos.y, tx = rbPos.x, ty = rbPos.y });
                HitColor(other.pkg ? MostCommonColor() : other.color);
            }
            else
            {
                // normal eslesme varsa onu da coz; ozel tas yeni yerinde patlar
                var groups = FindMatches();
                MatchGroups(groups, a, b);
                var sPos = sa ? b : a;
                Hit(sPos.x, sPos.y);
            }
            ProcessTriggers();
            CreateSpecials();
            return step;
        }

        // iki ozel tas
        triggered.Add(pa.id); triggered.Add(pb.id);
        c[a.x, a.y].p = null; c[b.x, b.y].p = null;
        step.destroyed.Add(new LUStep.Gone { x = b.x, y = b.y, p = pa });
        step.destroyed.Add(new LUStep.Gone { x = a.x, y = a.y, p = pb });
        hitThisWave.Add(a.y * N + a.x); hitThisWave.Add(b.y * N + b.x);
        CountFloor(a.x, a.y); CountFloor(b.x, b.y);

        var s1 = pa.sp; var s2 = pb.sp;
        bool Has(LUSpecial s) => s1 == s || s2 == s;
        bool IsLine(LUSpecial s) => s == LUSpecial.LineH || s == LUSpecial.LineV;
        var fx = new LUStep.Fx { x = b.x, y = b.y, tx = b.x, ty = b.y };

        if (s1 == LUSpecial.Rainbow && s2 == LUSpecial.Rainbow)
        {
            fx.sp = LUSpecial.Rainbow;
            step.effects.Add(fx);
            for (int y = 0; y < N; y++) for (int x = 0; x < N; x++) Hit(x, y);
        }
        else if (Has(LUSpecial.Rainbow))
        {
            // surahi + ozel: o rengin butun taslari o ozel tasa doner ve patlar
            var other = s1 == LUSpecial.Rainbow ? pb : pa;
            fx.sp = LUSpecial.Rainbow;
            step.effects.Add(fx);
            int col = other.color >= 0 ? other.color : MostCommonColor();
            for (int y = 0; y < N; y++)
                for (int x = 0; x < N; x++)
                {
                    var cell = c[x, y];
                    if (cell.on && cell.box == 0 && cell.p != null && cell.p.color == col && cell.p.sp == LUSpecial.None)
                    {
                        var sp = other.sp;
                        if (IsLine(sp)) sp = rng.Range(0, 2) == 0 ? LUSpecial.LineH : LUSpecial.LineV;
                        cell.p.sp = sp;
                        step.converted.Add(cell.p);
                    }
                }
            for (int y = 0; y < N; y++)
                for (int x = 0; x < N; x++)
                {
                    var cell = c[x, y];
                    if (cell.on && cell.box == 0 && cell.p != null && cell.p.color == col) Hit(x, y);
                }
        }
        else if (Has(LUSpecial.Spoon))
        {
            var other = s1 == LUSpecial.Spoon ? s2 : s1;
            if (other == LUSpecial.Spoon)
            {
                for (int i = 0; i < 3; i++)
                {
                    var t = SpoonTarget(b.x, b.y);
                    step.effects.Add(new LUStep.Fx { sp = LUSpecial.Spoon, x = b.x, y = b.y, tx = t.x, ty = t.y });
                    Hit(t.x, t.y);
                }
                foreach (var d in Dirs) Hit(b.x + d.x, b.y + d.y);
            }
            else
            {
                foreach (var d in Dirs) Hit(b.x + d.x, b.y + d.y);
                var t = SpoonTarget(b.x, b.y);
                step.effects.Add(new LUStep.Fx { sp = LUSpecial.Spoon, x = b.x, y = b.y, tx = t.x, ty = t.y });
                ApplyAt(other, t.x, t.y);
            }
        }
        else if (Has(LUSpecial.Bomb) && (IsLine(s1) || IsLine(s2)))
        {
            fx.sp = LUSpecial.Bomb; step.effects.Add(fx);
            for (int d = -1; d <= 1; d++) { Row(b.y + d); Col(b.x + d); }
            step.effects.Add(new LUStep.Fx { sp = LUSpecial.LineH, x = b.x, y = b.y, tx = b.x, ty = b.y });
            step.effects.Add(new LUStep.Fx { sp = LUSpecial.LineV, x = b.x, y = b.y, tx = b.x, ty = b.y });
        }
        else if (s1 == LUSpecial.Bomb && s2 == LUSpecial.Bomb)
        {
            fx.sp = LUSpecial.Bomb; step.effects.Add(fx);
            Area(b.x, b.y, 2);
        }
        else
        {
            // cizgi + cizgi: arti
            Row(b.y); Col(b.x);
            step.effects.Add(new LUStep.Fx { sp = LUSpecial.LineH, x = b.x, y = b.y, tx = b.x, ty = b.y });
            step.effects.Add(new LUStep.Fx { sp = LUSpecial.LineV, x = b.x, y = b.y, tx = b.x, ty = b.y });
        }
        ProcessTriggers();
        CreateSpecials();
        return step;
    }

    // iki ozel tasin kendi hucresindeki zemin (serbet, ocak) sayilir
    void CountFloor(int x, int y)
    {
        var cell = c[x, y];
        ClearFog(x, y);
        if (cell.syrup > 0) { cell.syrup = 0; step.syrupHit.Add(new Vector2Int(x, y)); Count(LUGoalKind.Syrup); }
        if (cell.oven)
        {
            cell.ovenStage++;
            bool served = cell.ovenStage >= 3;
            if (served) { cell.ovenStage = 0; Count(LUGoalKind.Baklava); }
            step.ovenHit.Add(new LUStep.Oven { x = x, y = y, stage = served ? 3 : cell.ovenStage, served = served });
        }
    }

    readonly List<(int x, int y, int color, LUSpecial sp)> pendingSpecials = new List<(int, int, int, LUSpecial)>();

    void MatchGroups(List<Group> groups, Vector2Int? s1, Vector2Int? s2)
    {
        step.matchGroups += groups.Count;
        foreach (var g in groups)
        {
            var sp = g.Special;
            Vector2Int spawn = g.cells[g.cells.Count / 2];
            if (s1.HasValue && g.cells.Contains(s1.Value)) spawn = s1.Value;
            else if (s2.HasValue && g.cells.Contains(s2.Value)) spawn = s2.Value;
            else
            {
                // en alttaki (dusen taslarin buluştugu) hucre
                foreach (var q in g.cells) if (q.y < spawn.y) spawn = q;
            }
            foreach (var q in g.cells) Hit(q.x, q.y);
            foreach (var q in g.cells) foreach (var d in Dirs) HitAdjacent(q.x + d.x, q.y + d.y, g.color);
            if (sp != LUSpecial.None) pendingSpecials.Add((spawn.x, spawn.y, sp == LUSpecial.Rainbow ? -1 : g.color, sp));
        }
    }

    void CreateSpecials()
    {
        foreach (var (x, y, color, sp) in pendingSpecials)
        {
            var cell = c[x, y];
            if (!cell.CanHold || cell.p != null) continue;
            var p = NewPiece(color, sp);
            cell.p = p;
            step.created.Add(new LUStep.Made { x = x, y = y, p = p });
        }
        pendingSpecials.Clear();
    }

    // eslesmeleri patlat (s1/s2: oyuncunun takas ettigi hucreler; ozel tas oraya cikar)
    public LUStep ResolveMatches(Vector2Int? s1 = null, Vector2Int? s2 = null)
    {
        var groups = FindMatches();
        if (groups.Count == 0) return null;
        BeginWave();
        adjHit = new HashSet<int>();
        MatchGroups(groups, s1, s2);
        ProcessTriggers();
        CreateSpecials();
        cascadeDepth++;
        // ucuncu zincirden itibaren cevirme gostergesi dolar; yeni ozel taslar da katki verir
        if (rotateMax > 0)
        {
            if (cascadeDepth >= 3) rotateMeter++;
            rotateMeter += step.created.Count;
            rotateMeter = Mathf.Min(rotateMeter, rotateMax);
        }
        return step;
    }

    // dokunarak ozel tasi patlatma (hamle harcar)
    public LUStep TapSpecial(Vector2Int a)
    {
        var cell = At(a.x, a.y);
        if (cell == null || !cell.Movable || cell.p.sp == LUSpecial.None) return null;
        BeginWave();
        adjHit = new HashSet<int>();
        Hit(a.x, a.y);
        ProcessTriggers();
        return step;
    }

    // ---------- Guclendiriciler ----------

    public LUStep UseHammer(Vector2Int a)
    {
        if (!In(a.x, a.y) || !c[a.x, a.y].on) return null;
        BeginWave();
        adjHit = new HashSet<int>();
        toolHit = true; Hit(a.x, a.y); toolHit = false;
        ProcessTriggers();
        return step;
    }

    public LUStep UseLadle(int y)
    {
        if (y < 0 || y >= N) return null;
        BeginWave();
        adjHit = new HashSet<int>();
        toolHit = true; Row(y); toolHit = false;
        step.effects.Add(new LUStep.Fx { sp = LUSpecial.LineH, x = N / 2, y = y, tx = N / 2, ty = y });
        ProcessTriggers();
        return step;
    }

    // ---------- Dusme ----------

    public List<LUFall> Collapse()
    {
        var falls = new Dictionary<int, LUFall>();
        var spawnCount = new int[N];
        bool changed = true;
        int guard = 0;
        while (changed && guard++ < 200)
        {
            changed = false;
            // 1) dik dusme ve yukaridan yeni tas
            for (int x = 0; x < N; x++)
                for (int y = 0; y < N; y++)
                {
                    var cell = c[x, y];
                    if (!cell.CanHold || cell.p != null) continue;
                    int y2 = y + 1;
                    bool blocked = false, moved = false;
                    for (; y2 < N; y2++)
                    {
                        var up = c[x, y2];
                        if (!up.on) continue;                   // bosluktan gecer
                        if (up.Blocked) { blocked = true; break; }
                        if (up.p != null)
                        {
                            Move(falls, up.p, x, y2, x, y, false);
                            cell.p = up.p; up.p = null;
                            moved = true;
                            break;
                        }
                    }
                    if (moved) { changed = true; continue; }
                    if (!blocked)
                    {
                        var p = SpawnPiece();
                        int sy = N + spawnCount[x]++;
                        Move(falls, p, x, sy, x, y, true);
                        cell.p = p;
                        changed = true;
                    }
                }
            if (changed) continue;
            // 2) engelin altinda kalan bosluga capraz kayma
            for (int y = 0; y < N && !changed; y++)
                for (int x = 0; x < N && !changed; x++)
                {
                    var cell = c[x, y];
                    if (!cell.CanHold || cell.p != null) continue;
                    for (int s = 0; s < 2 && !changed; s++)
                    {
                        int dx = (s == 0) == ((x + y) % 2 == 0) ? -1 : 1;
                        var src = At(x + dx, y + 1);
                        if (src != null && src.Movable)
                        {
                            Move(falls, src.p, x + dx, y + 1, x, y, false);
                            cell.p = src.p; src.p = null;
                            changed = true;
                        }
                    }
                }
        }
        return new List<LUFall>(falls.Values);
    }

    int PackagesOnBoard()
    {
        int k = 0;
        foreach (var cell in c) if (cell.on && cell.p != null && cell.p.pkg) k++;
        return k;
    }

    // yukaridan gelen yeni tas: bazen siparis paketi
    LUPiece SpawnPiece()
    {
        if (pkgToSpawn > 0)
        {
            int onBoard = PackagesOnBoard();
            if (onBoard < pkgMaxOnBoard && (onBoard == 0 || rng.Value() < 0.25f))
            {
                pkgToSpawn--;
                return new LUPiece { id = nextId++, color = -1, pkg = true };
            }
        }
        return NewPiece(rng.Range(0, colors));
    }

    // en alttaki hucresine inmis paketleri toplar (Collapse'tan sonra cagrilir)
    public List<(int x, int y, LUPiece p)> CollectPackages()
    {
        var got = new List<(int, int, LUPiece)>();
        for (int x = 0; x < N; x++)
            for (int y = 0; y < N; y++)
            {
                var cell = c[x, y];
                if (!cell.on) continue;
                // sutunun en alttaki hucresi
                if (cell.p != null && cell.p.pkg && cell.box == 0)
                {
                    got.Add((x, y, cell.p));
                    cell.p = null;
                    Count(LUGoalKind.Package);
                }
                break;
            }
        return got;
    }

    // Bal: bu hamlede hic bal kirilmadiysa bir bal komsu bir tasin ustune yayilir
    public Vector2Int? SpreadHoney()
    {
        if (honeyHitThisMove) return null;
        var cand = new List<Vector2Int>();
        for (int y = 0; y < N; y++)
            for (int x = 0; x < N; x++)
            {
                if (!c[x, y].honey) continue;
                foreach (var d in Dirs)
                {
                    var n = At(x + d.x, y + d.y);
                    if (n != null && n.on && n.box == 0 && !n.jar && n.p != null && n.p.Normal) cand.Add(new Vector2Int(x + d.x, y + d.y));
                }
            }
        honeyHitThisMove = true;   // ayni hamlede ikinci kez yayilmasin
        if (cand.Count == 0) return null;
        int free = 0;
        foreach (var cell in c) if (cell.Movable && cell.p.Normal) free++;
        if (free <= N * 3) return null;   // tahtanin cogu kapandiysa daha fazla yayilmaz
        var q = cand[rng.Range(0, cand.Count)];
        var cl = c[q.x, q.y];
        cl.p = null;
        cl.box = 1;
        cl.honey = true;
        return q;
    }

    // Hamle sonu: bal ve buhar yayilir, guvercinler ucar, semaver sayar, degirmen cekirdek sacar, tezgah ve gecit taslari tasir.
    // Hamle basina bir kez calisir; yapacak sey yoksa null.
    public LUTurn EndTurn()
    {
        if (turnDone) return null;
        turnDone = true;
        var t = new LUTurn { honey = SpreadHoney(), fog = SpreadFog() };
        HopBirds(t);
        for (int y = 0; y < N; y++)
            for (int x = 0; x < N; x++)
            {
                var cell = c[x, y];
                if (cell.box <= 0) continue;
                if (cell.obs == LUObs.Samovar)
                {
                    t.ticks.Add(new Vector2Int(x, y));
                    if (--cell.timer <= 0) { cell.timer = BoilEvery; Boil(x, y, t); }
                }
                else if (cell.obs == LUObs.Mill && --cell.timer <= 0) { cell.timer = BeanEvery; ThrowBean(x, y, t); }
            }
        RunBelts(t);
        SwapGates(t);
        return t;
    }

    int FreeCount() { int k = 0; foreach (var cell in c) if (cell.Movable && cell.p.Normal) k++; return k; }

    Vector2Int? SpreadFog()
    {
        if (fogHitThisMove) return null;
        var cand = new List<Vector2Int>(); int fogs = 0;
        for (int y = 0; y < N; y++)
            for (int x = 0; x < N; x++)
            {
                if (!c[x, y].fog) continue;
                fogs++;
                foreach (var d in Dirs)
                {
                    var n = At(x + d.x, y + d.y);
                    if (n != null && n.on && n.box == 0 && !n.jar && !n.fog) cand.Add(new Vector2Int(x + d.x, y + d.y));
                }
            }
        if (cand.Count == 0 || fogs > N * 2) return null;
        var q = cand[rng.Range(0, cand.Count)];
        c[q.x, q.y].fog = true;
        return q;
    }

    void HopBirds(LUTurn t)
    {
        var birds = new List<Vector2Int>();
        for (int y = 0; y < N; y++) for (int x = 0; x < N; x++) if (c[x, y].p != null && c[x, y].box == 0 && c[x, y].p.bird) birds.Add(new Vector2Int(x, y));
        foreach (var q in birds)
        {
            var cand = new List<Vector2Int>();
            for (int dy = -2; dy <= 2; dy++)
                for (int dx = -2; dx <= 2; dx++)
                {
                    var n = At(q.x + dx, q.y + dy);
                    if ((dx != 0 || dy != 0) && n != null && n.Movable && n.p.Normal && !n.p.bird) cand.Add(new Vector2Int(q.x + dx, q.y + dy));
                }
            if (cand.Count == 0) continue;
            var to = cand[rng.Range(0, cand.Count)];
            var pa = c[q.x, q.y].p; var pb = c[to.x, to.y].p;
            pa.bird = false; pb.bird = true;
            t.hops.Add(new LUTurn.Hop { from = pa, to = pb, a = q, b = to });
        }
    }

    // tasan semaver: cevresindeki 3x3 serbet olur; serbet hedefi o kadar buyur
    void Boil(int x, int y, LUTurn t)
    {
        t.boils.Add(new Vector2Int(x, y));
        int added = 0;
        for (int dy = -1; dy <= 1; dy++)
            for (int dx = -1; dx <= 1; dx++)
            {
                var n = At(x + dx, y + dy);
                if (n == null || !n.on || n.box > 0 || n.syrup > 0) continue;
                n.syrup = 1; added++;
                t.spilled.Add(new Vector2Int(x + dx, y + dy));
            }
        foreach (var g in goals) if (g.kind == LUGoalKind.Syrup) { g.need += added; break; }
    }

    void ThrowBean(int x, int y, LUTurn t)
    {
        if (FreeCount() <= N * 3) return;
        var cand = new List<Vector2Int>();
        for (int j = 0; j < N; j++)
            for (int i = 0; i < N; i++)
            {
                var n = c[i, j];
                if (n.Movable && n.p.Normal && !n.p.bird && n.belt < 0 && n.gate == 0 && !n.fog && Mathf.Abs(i - x) + Mathf.Abs(j - y) <= 4) cand.Add(new Vector2Int(i, j));
            }
        if (cand.Count == 0) return;
        var q = cand[rng.Range(0, cand.Count)];
        var cl = c[q.x, q.y];
        cl.p = null; cl.box = 1; cl.obs = LUObs.Bean;
        t.beans.Add(new LUTurn.Throw { from = new Vector2Int(x, y), to = q });
    }

    static readonly Vector2Int[] BeltDir = { new Vector2Int(1, 0), new Vector2Int(0, 1), new Vector2Int(-1, 0), new Vector2Int(0, -1) };

    // her bant seridi: taslar bir kare ilerler, sondaki basa doner
    void RunBelts(LUTurn t)
    {
        for (int y = 0; y < N; y++)
            for (int x = 0; x < N; x++)
            {
                int dir = c[x, y].belt;
                if (dir < 0) continue;
                var d = BeltDir[dir];
                var prev = At(x - d.x, y - d.y);
                if (prev != null && prev.belt == dir) continue;   // seridin basi degil
                var line = new List<Vector2Int>();
                for (var q = new Vector2Int(x, y); In(q.x, q.y) && c[q.x, q.y].belt == dir; q += d) line.Add(q);
                bool ok = line.Count > 1;
                foreach (var q in line) if (!c[q.x, q.y].Movable) ok = false;
                if (!ok) continue;
                var last = c[line[line.Count - 1].x, line[line.Count - 1].y].p;
                for (int i = line.Count - 1; i > 0; i--)
                {
                    var p = c[line[i - 1].x, line[i - 1].y].p;
                    c[line[i].x, line[i].y].p = p;
                    t.slides.Add(new LUTurn.Slide { p = p, a = line[i - 1], b = line[i] });
                }
                c[line[0].x, line[0].y].p = last;
                t.slides.Add(new LUTurn.Slide { p = last, a = line[line.Count - 1], b = line[0], wrap = true });
            }
    }

    void SwapGates(LUTurn t)
    {
        Vector2Int? g1 = null, g2 = null;
        for (int y = 0; y < N; y++) for (int x = 0; x < N; x++) { if (c[x, y].gate == 1) g1 = new Vector2Int(x, y); else if (c[x, y].gate == 2) g2 = new Vector2Int(x, y); }
        if (!g1.HasValue || !g2.HasValue) return;
        Vector2Int a = g1.Value, b = g2.Value;
        if (!c[a.x, a.y].Movable || !c[b.x, b.y].Movable) return;
        SwapPieces(a, b);
        t.slides.Add(new LUTurn.Slide { p = c[b.x, b.y].p, a = a, b = b, wrap = true });
        t.slides.Add(new LUTurn.Slide { p = c[a.x, a.y].p, a = b, b = a, wrap = true });
    }

    // karistirsan bile hamle yok: bolum kaybedilir (kilitlenmeyi onler)
    public bool Stuck => !HasMove();

    public bool HasHoney { get { foreach (var cell in c) if (cell.honey) return true; return false; } }

    static void Move(Dictionary<int, LUFall> falls, LUPiece p, int fx, int fy, int tx, int ty, bool spawned)
    {
        if (falls.TryGetValue(p.id, out var f)) { f.tx = tx; f.ty = ty; return; }
        falls[p.id] = new LUFall { p = p, fx = fx, fy = fy, tx = tx, ty = ty, spawned = spawned };
    }

    // ---------- Hamle kaldi mi, karistirma ----------

    public bool HasMove()
    {
        for (int y = 0; y < N; y++)
            for (int x = 0; x < N; x++)
            {
                var cell = c[x, y];
                if (!cell.Movable) continue;
                if (cell.p.sp != LUSpecial.None)
                {
                    foreach (var d in Dirs) if (CanSwap(new Vector2Int(x, y), new Vector2Int(x + d.x, y + d.y))) return true;
                    continue;
                }
                for (int k = 0; k < 2; k++)
                {
                    var a = new Vector2Int(x, y);
                    var b = k == 0 ? new Vector2Int(x + 1, y) : new Vector2Int(x, y + 1);
                    if (!CanSwap(a, b)) continue;
                    SwapPieces(a, b);
                    bool ok = MatchAt(a.x, a.y) || MatchAt(b.x, b.y);
                    SwapPieces(a, b);
                    if (ok) return true;
                }
            }
        return false;
    }

    public Vector2Int[] HintMove()
    {
        // once hedefe yarayan rengi goster, yoksa herhangi bir hamle
        return FindHint(true) ?? FindHint(false);
    }

    bool GoalColor(int k)
    {
        foreach (var g in goals) if (!g.Met && g.kind == LUGoalKind.Color && g.color == k) return true;
        return false;
    }

    Vector2Int[] FindHint(bool forGoal)
    {
        for (int y = 0; y < N; y++)
            for (int x = 0; x < N; x++)
                for (int k = 0; k < 2; k++)
                {
                    var a = new Vector2Int(x, y);
                    var b = k == 0 ? new Vector2Int(x + 1, y) : new Vector2Int(x, y + 1);
                    if (!CanSwap(a, b)) continue;
                    if (c[x, y].p.sp != LUSpecial.None || c[b.x, b.y].p.sp != LUSpecial.None) { if (forGoal) continue; return new[] { a, b }; }
                    SwapPieces(a, b);
                    bool ok = (MatchAt(a.x, a.y) && (!forGoal || GoalColor(ColorAt(a.x, a.y)))) || (MatchAt(b.x, b.y) && (!forGoal || GoalColor(ColorAt(b.x, b.y))));
                    SwapPieces(a, b);
                    if (ok) return new[] { a, b };
                }
        return null;
    }

    bool AnyMatch()
    {
        for (int y = 0; y < N; y++) for (int x = 0; x < N; x++) if (MatchAt(x, y)) return true;
        return false;
    }

    // hamle yoksa karistirir; true = karistirildi
    public bool EnsureMoves(out List<LUPiece> shuffled)
    {
        shuffled = null;
        if (HasMove()) return false;
        var cells = new List<LUCell>();
        foreach (var cell in c) if (cell.Movable && cell.p.Normal) cells.Add(cell);
        var cols = new List<int>();
        foreach (var cell in cells) cols.Add(cell.p.color);
        for (int attempt = 0; attempt < 200; attempt++)
        {
            for (int i = cols.Count - 1; i > 0; i--) { int j = rng.Range(0, i + 1); (cols[i], cols[j]) = (cols[j], cols[i]); }
            if (attempt > 100) for (int i = 0; i < cols.Count; i++) cols[i] = rng.Range(0, colors);
            for (int i = 0; i < cells.Count; i++) cells[i].p.color = cols[i];
            if (!AnyMatch() && HasMove()) break;
        }
        shuffled = new List<LUPiece>();
        foreach (var cell in cells) shuffled.Add(cell.p);
        return true;
    }

    // Karistir guclendiricisi
    public List<LUPiece> ForceShuffle()
    {
        var cells = new List<LUCell>();
        foreach (var cell in c) if (cell.Movable && cell.p.Normal) cells.Add(cell);
        var cols = new List<int>();
        foreach (var cell in cells) cols.Add(cell.p.color);
        for (int attempt = 0; attempt < 200; attempt++)
        {
            for (int i = cols.Count - 1; i > 0; i--) { int j = rng.Range(0, i + 1); (cols[i], cols[j]) = (cols[j], cols[i]); }
            for (int i = 0; i < cells.Count; i++) cells[i].p.color = cols[i];
            if (!AnyMatch() && HasMove()) break;
        }
        var list = new List<LUPiece>();
        foreach (var cell in cells) list.Add(cell.p);
        return list;
    }

    // ---------- Tepsiyi Cevir ----------

    // tum tahta (taslar, kutular, zemin) 90 derece doner. cw = saat yonu
    public void Rotate(bool cw)
    {
        var n = new LUCell[N, N];
        for (int ny = 0; ny < N; ny++)
            for (int nx = 0; nx < N; nx++)
                n[nx, ny] = cw ? c[N - 1 - ny, nx] : c[ny, N - 1 - nx];
        c = n;
        foreach (var cell in c) if (cell.belt >= 0) cell.belt = (cell.belt + (cw ? 3 : 1)) % 4;
        // cizgili taslar tahtayla birlikte doner: yatay olan dikey olur
        foreach (var cell in c)
        {
            if (cell.p == null) continue;
            if (cell.p.sp == LUSpecial.LineH) cell.p.sp = LUSpecial.LineV;
            else if (cell.p.sp == LUSpecial.LineV) cell.p.sp = LUSpecial.LineH;
        }
        rotateMeter = 0;
        cascadeDepth = 0;
    }

    // cevirince her sutunun en altindaki tas tabaga dokulur (sayilir, ozel taslar patlar)
    public LUStep SpillBottom()
    {
        BeginWave();
        adjHit = new HashSet<int>();
        for (int x = 0; x < N; x++)
            for (int y = 0; y < N; y++)
            {
                var cell = c[x, y];
                if (!cell.on) continue;
                Hit(x, y);
                break;
            }
        ProcessTriggers();
        return step;
    }

    // ---------- Geri Al icin anlik goruntu ----------

    public class Snapshot
    {
        public LUCell[,] c;
        public int moves, rotateMeter, nextId, pkgToSpawn;
        public uint rng;
        public List<LUGoal> goals;
    }

    public Snapshot Take()
    {
        var s = new Snapshot { c = new LUCell[N, N], moves = moves, rotateMeter = rotateMeter, nextId = nextId, pkgToSpawn = pkgToSpawn, rng = rng.s, goals = new List<LUGoal>() };
        for (int y = 0; y < N; y++) for (int x = 0; x < N; x++) s.c[x, y] = c[x, y].Clone();
        foreach (var g in goals) s.goals.Add(g.Clone());
        return s;
    }

    public void Restore(Snapshot s)
    {
        for (int y = 0; y < N; y++) for (int x = 0; x < N; x++) c[x, y] = s.c[x, y].Clone();
        moves = s.moves; rotateMeter = s.rotateMeter; nextId = s.nextId; pkgToSpawn = s.pkgToSpawn; rng.s = s.rng;
        goals.Clear();
        foreach (var g in s.goals) goals.Add(g.Clone());
        cascadeDepth = 0;
    }

    public void AddMoves(int k) { moves += k; }

    // ---------- Animasyonsuz oynatma (zorluk botu ve testler icin) ----------

    // gorunumdeki akisin aynisi: dusme -> paket toplama -> eslesme ... -> bal -> karistirma
    public void SettleHeadless()
    {
        for (int round = 0; round < 2; round++)
        {
            for (int guard = 0; guard < 80; guard++)
            {
                Collapse();
                if (CollectPackages().Count > 0) continue;
                if (ResolveMatches() == null) break;
            }
            if (Won || moves <= 0) break;
            var t = EndTurn();
            if (t == null || !t.Moved) break;
        }
        EnsureMoves(out _);
    }

    public bool PlayHeadless(Vector2Int a, Vector2Int b)
    {
        if (!TrySwap(a, b)) return false;
        SpendMove();
        bool special = c[a.x, a.y].p.sp != LUSpecial.None || c[b.x, b.y].p.sp != LUSpecial.None;
        if (special) ActivateSwap(a, b); else ResolveMatches(b, a);
        SettleHeadless();
        return true;
    }

    public void RotateHeadless(bool cw)
    {
        Rotate(cw);
        SpillBottom();
        SettleHeadless();
    }

    public bool TapHeadless(Vector2Int a)
    {
        var cell = At(a.x, a.y);
        if (cell == null || !cell.Movable || cell.p.sp == LUSpecial.None) return false;
        SpendMove();
        TapSpecial(a);
        SettleHeadless();
        return true;
    }

    // hedeflere ne kadar yaklasildi (0..1 arasi her hedefin ortalamasi)
    public float Progress()
    {
        if (goals.Count == 0) return 0;
        float t = 0;
        foreach (var g in goals) t += g.need <= 0 ? 1f : Mathf.Clamp01(g.done / (float)g.need);
        return t / goals.Count;
    }

    // butun gecerli takaslar (her cift bir kez)
    public List<(Vector2Int a, Vector2Int b)> ValidMoves()
    {
        var list = new List<(Vector2Int, Vector2Int)>();
        for (int y = 0; y < N; y++)
            for (int x = 0; x < N; x++)
                for (int k = 0; k < 2; k++)
                {
                    var a = new Vector2Int(x, y);
                    var b = k == 0 ? new Vector2Int(x + 1, y) : new Vector2Int(x, y + 1);
                    if (!CanSwap(a, b)) continue;
                    if (c[a.x, a.y].p.sp != LUSpecial.None || c[b.x, b.y].p.sp != LUSpecial.None) { list.Add((a, b)); continue; }
                    SwapPieces(a, b);
                    bool ok = MatchAt(a.x, a.y) || MatchAt(b.x, b.y);
                    SwapPieces(a, b);
                    if (ok) list.Add((a, b));
                }
        return list;
    }
}
