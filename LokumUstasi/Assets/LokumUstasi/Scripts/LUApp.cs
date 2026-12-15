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
    public LUSettings Settings { get; private set; }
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

    void Start()
    {
        Application.targetFrameRate = 60;
        Screen.orientation = ScreenOrientation.Portrait;
        LUSave.Load();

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
        Board.gameObject.SetActive(false);

        BuildScreens();
        BuildToast();
        BuildFader();

        Menu.Show(0f);
        LUAudio.Music("muzik_anasayfa");
        StartCoroutine(LUUI.Fade(fader, 0f, 0.6f));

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
        Dukkan = LUScreen.Make<LUDukkan>(UIRoot, "Dukkan");
        Carsi = LUScreen.Make<LUCarsi>(UIRoot, "Carsi");
        StartPanel = LUScreen.Make<LUStart>(UIRoot, "BolumBaslangic");
        Settings = LUScreen.Make<LUSettings>(UIRoot, "Ayarlar");
    }

    // dil degisince ekranlar yeniden kurulur
    public void RebuildScreens()
    {
        FadeThrough(() =>
        {
            bool inGame = Hud.Visible;
            Destroy(Hud.gameObject); Destroy(Result.gameObject); Destroy(Menu.gameObject); Destroy(StartPanel.gameObject);
            Destroy(Dukkan.gameObject); Destroy(Carsi.gameObject); Destroy(Settings.gameObject);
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
        cam.orthographic = true;
        cam.orthographicSize = 10f;
        cam.transform.position = new Vector3(0, 0, -10);
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = LUUI.Walnut;
        foreach (var v in FindObjectsByType<UnityEngine.Rendering.Volume>()) v.enabled = false;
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
        sc.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        sc.matchWidthOrHeight = 0f;
        go.AddComponent<GraphicRaycaster>();
        UIRoot = (RectTransform)go.transform;
    }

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
        rt.sizeDelta = new Vector2(940, 130);
        toastText = LUUI.Txt(rt, "Yazi", "", 40, LUUI.Gold, true);
        LUUI.Stretch(toastText.rectTransform, 24, 0, 24, 0);
        toastGroup = LUUI.Group(bg.gameObject);
        toastGroup.alpha = 0;
        toastGroup.blocksRaycasts = false;
    }

    public void Toast(string msg, float seconds = 2.2f)
    {
        toastText.text = msg;
        toastUntil = Time.unscaledTime + seconds;
        toastGroup.transform.SetAsLastSibling();
        fader.transform.SetAsLastSibling();
    }

    void Update()
    {
        LUCloud.Tick();
#if UNITY_EDITOR
        DebugKeys();
#endif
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
            foreach (var g in Board.B.goals) g.done = g.need;
            Board.InputEnabled = false;
            OnLevelEnded(true);
        }
        if (k.f3Key.wasPressedThisFrame && Board.Active) { Board.B.rotateMeter = Board.B.rotateMax; Hud.Refresh(); Toast("Gösterge dolu (test)"); }
        if (k.f5Key.wasPressedThisFrame && Board.Active && !Board.Busy) { Board.B.moves = 0; Board.InputEnabled = false; OnLevelEnded(false); }
        if (k.f4Key.wasPressedThisFrame) { LUSave.level++; LUSave.Save(); Menu.Refresh(); Toast("Bölüm " + (LUSave.level + 1) + " (test)"); }
    }
#endif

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
    public void OpenStart() => StartPanel.Open(LUSave.level + 1);

    public void StartLevel(List<LUSpecial> boosters = null)
    {
        pendingBoosters = boosters;
        FadeThrough(() =>
        {
            Menu.Hide(0);
            Result.Hide(0);
            BeginLevel();
        }, 0.3f, 0.45f);
    }

    void BeginLevel()
    {
        int number = LUSave.level + 1;
        var def = LULevels.Get(number);
        // seri odulu: art arda kazanilan her bolum icin baslangicta bir ozel tas (en fazla 3)
        def.startSpecials = Mathf.Min(3, LUSave.winStreak);
        def.startBoosters = pendingBoosters;
        pendingBoosters = null;
        uint seed = (uint)(number * 2654435761u) ^ (uint)DateTime.UtcNow.Ticks;
        Board.Begin(def, seed);
        Hud.Show(0);
        Hud.SetupLevel();
        LUAudio.Music("muzik_oyun");
        RefreshInput();
        LUAnalytics.Event("level_start", "level", number);
        StartCoroutine(FirstTips(def));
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
        if (tip != null) { LUSave.MarkTip(bit); Hud.ShowTip(LULoc.T(tip)); }
    }

    static bool HasGoal(LULevelDef d, LUGoalKind k) { foreach (var g in d.goals) if (g.kind == k) return true; return false; }

    void OnLevelEnded(bool won)
    {
        int number = Board.Def.number;
        if (won)
        {
            int movesLeft = Board.B.moves;
            levelCoins = 20 + movesLeft * 3;
            LUSave.level = Mathf.Max(LUSave.level, number);
            LUSave.coins += levelCoins;
            LUSave.stars += 1;
            LUSave.winStreak++;
            LUSave.Save();
            LUCloud.SaveSoon();
            LUAudio.Win();
            LUAnalytics.Event("level_win", new System.Collections.Generic.Dictionary<string, object>
            {
                { "level", number }, { "moves_left", movesLeft }, { "undos", Board.UndosUsed }
            });
            Result.OpenWin(levelCoins, movesLeft);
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

    public void RetryLevel()
    {
        LUAnalytics.Event("level_fail", "level", Board.Def.number);
        LoseStreak();
        FadeThrough(() =>
        {
            Result.Hide(0);
            Hud.Hide(0);
            Board.End();
            Menu.Show(0);
            StartPanel.Open(LUSave.level + 1);
        });
    }

    public void NextLevel()
    {
        Result.Hide(0.2f);
        LUAds.MaybeInterstitial(() => FadeThrough(() =>
        {
            Hud.Hide(0);
            Board.End();
            Menu.Show(0);
            LUAudio.Music("muzik_anasayfa");
        }));
    }

    public void QuitLevel()
    {
        if (Board.Active && !Board.B.Won) { LoseStreak(); LUAnalytics.Event("level_quit", "level", Board.Def.number); }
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
        Board.InputEnabled = Board.Active && Hud.Visible && !Result.Visible && !Hud.Blocking && !Settings.Visible;
    }

    // arka plana alininca kaydet
    void OnApplicationPause(bool pause)
    {
        if (pause) { LUSave.Save(); LUCloud.SaveNow(); }
    }

    void OnApplicationQuit() => LUSave.Save();

    void OnDestroy() { if (I == this) I = null; }
}
