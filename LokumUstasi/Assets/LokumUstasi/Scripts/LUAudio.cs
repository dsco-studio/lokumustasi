using System.Collections.Generic;
using UnityEngine;

// Sesler, muzik ve titresim. Dosyalar: Resources/Audio/sfx_<ad> (cesitleri _2, _3) ve muzik_<ad>.
// Dosya yoksa o ses sessiz gecer. Kaynak ve isleme: ArtAI/ses/ (OKU.txt).
public class LUAudio : MonoBehaviour
{
    static LUAudio I;

    const int Voices = 12;
    const float MusicBase = 0.5f, FadeTime = 0.9f, DuckTo = 0.22f;
    AudioSource[] pool;
    int next;
    readonly AudioSource[] music = new AudioSource[2];
    int active;
    string track;
    float duck = 1f, duckUntil;
    bool paused;

    readonly Dictionary<string, AudioClip[]> clips = new Dictionary<string, AudioClip[]>();
    readonly Dictionary<string, float> last = new Dictionary<string, float>();
    readonly Dictionary<string, int> turn = new Dictionary<string, int>();

    static readonly string[] Names =
    {
        "tik", "kaydir", "gecersiz", "patla", "ozel", "oklava", "bomba", "kasik", "surahi", "cevir", "firin", "kutu", "kavanoz", "bal", "serbet",
        "sandik", "kumas", "semaver", "guvercin", "degirmen", "buhar", "bant", "paket", "altin", "yildiz", "onarim", "bulut", "hedef", "uyari",
        "tokmak", "kepce", "karistir", "gerial", "hediye", "kazan", "kaybet", "bolge"
    };

#if UNITY_EDITOR
    public static readonly SortedDictionary<string, int> Log = new SortedDictionary<string, int>();   // deneme turlari: hangi ses kac kez caldi
    public static System.Action<string, float, float> Heard;   // LUCekim: video icin calan sesler
    public static void WriteLog()
    {
        var sb = new System.Text.StringBuilder();
        foreach (var kv in Log) sb.AppendLine(kv.Key + " " + kv.Value);
        sb.AppendLine("muzik: " + I.track + " sesi " + I.music[I.active].volume.ToString("0.00") + " caliyor " + I.music[I.active].isPlaying);
        System.IO.File.WriteAllText(System.IO.Path.Combine(Application.dataPath, "../Build/ses_kaydi.txt"), sb.ToString());
    }
#endif

    public static void Create(Transform parent)
    {
        var go = new GameObject("Ses");
        go.transform.SetParent(parent, false);
        I = go.AddComponent<LUAudio>();
        I.pool = new AudioSource[Voices];
        for (int i = 0; i < Voices; i++) { I.pool[i] = go.AddComponent<AudioSource>(); I.pool[i].playOnAwake = false; }
        for (int i = 0; i < 2; i++)
        {
            var m = I.music[i] = go.AddComponent<AudioSource>();
            m.loop = true; m.playOnAwake = false; m.volume = 0f; m.priority = 0;
        }
        foreach (var n in Names) I.Load(n);   // ilk calista takilma olmasin
    }

    AudioClip[] Load(string name)
    {
        if (clips.TryGetValue(name, out var c)) return c;
        var l = new List<AudioClip>();
        var first = Resources.Load<AudioClip>("Audio/sfx_" + name);
        if (first != null)
        {
            l.Add(first);
            for (int k = 2; k < 6; k++)
            {
                var more = Resources.Load<AudioClip>("Audio/sfx_" + name + "_" + k);
                if (more == null) break;
                l.Add(more);
            }
        }
        return clips[name] = l.ToArray();
    }

    // gap: ayni ses bu sureden sik calmaz (bir dalgada on kutu kirilinca on kez binmesin)
    static float Play(string name, float vol = 1f, float pitch = 1f, float gap = 0.06f)
    {
        if (I == null || !LUSave.soundOn || LUSave.sfxVol <= 0f) return 0f;
        float now = Time.unscaledTime;
        if (I.last.TryGetValue(name, out float t) && now >= t && now - t < gap) return 0f;
        var set = I.Load(name);
        if (set.Length == 0) return 0f;
        I.last[name] = now;
        I.turn.TryGetValue(name, out int k);
        I.turn[name] = k + 1;
        // bos kanal yoksa siradaki kanal kesilir
        AudioSource s = null;
        for (int i = 0; i < Voices && s == null; i++) { var c = I.pool[(I.next + i) % Voices]; if (!c.isPlaying) { s = c; I.next = (I.next + i + 1) % Voices; } }
        if (s == null) { s = I.pool[I.next]; I.next = (I.next + 1) % Voices; }
        s.clip = set[k % set.Length];
        s.volume = vol * LUSave.sfxVol;
        s.pitch = pitch;
        s.Play();
#if UNITY_EDITOR
        Log.TryGetValue(s.clip.name, out int played); Log[s.clip.name] = played + 1;
        Heard?.Invoke(s.clip.name, s.volume, pitch);
#elif UNITY_WEBGL
        if (LUTest.Ses) Debug.Log("VSES|" + s.clip.name + "|" + s.volume.ToString("0.000", System.Globalization.CultureInfo.InvariantCulture) + "|" + pitch.ToString("0.000", System.Globalization.CultureInfo.InvariantCulture));
#endif
        return s.clip.length / Mathf.Max(0.1f, pitch);
    }

    // kucuk perde oynamasi: art arda gelen ayni ses makine gibi durmasin
    static float Vary(float k = 0.04f) => 1f + Random.Range(-k, k);

    // muzik bu kadar sure geri cekilir (kisa muzikler one ciksin)
    static void Jingle(string name, float vol)
    {
        float len = Play(name, vol, 1f, 0.3f);
        if (len > 0f) I.duckUntil = Mathf.Max(I.duckUntil, Time.unscaledTime + len * 0.85f);
    }

    // ---------- Arayuz ----------
    public static void Click() => Play("tik", 0.7f);
    public static void Coin() => Play("altin", 0.75f);
    public static void Unlock() => Play("altin", 0.9f);
    public static void Star() => Play("yildiz", 0.85f);
    public static void Hop() => Play("tik", 0.6f, 0.82f);
    public static void Repair() => Play("onarim", 0.9f);
    public static void Clouds() => Play("bulut", 0.9f);
    public static void Gift() => Play("hediye", 0.9f);
    public static void Region() { Jingle("bolge", 0.95f); Vibe(); }
    public static void Win() { Jingle("kazan", 0.95f); Vibe(); }
    public static void Lose() => Jingle("kaybet", 0.85f);

    // ---------- Tahta ----------
    public static void Swap() => Play("kaydir", 0.6f, Vary());
    public static void Invalid() => Play("gecersiz", 0.7f);
    public static void Special() => Play("ozel", 0.7f, Vary());
    public static void Sow(int i) => Play("ozel", 0.5f, 0.88f + Mathf.Min(i, 14) * 0.035f, 0.03f);   // kalan hamle tasa donusuyor
    public static void Rotate() => Play("cevir", 0.9f);
    public static void Goal() => Play("hedef", 0.8f, 1f, 0.15f);
    public static void FewMoves() => Play("uyari", 0.7f);
    public static void Hammer() => Play("tokmak", 0.9f);
    public static void Ladle() => Play("kepce", 0.9f);
    public static void Mix() => Play("karistir", 0.85f);
    public static void Undo() => Play("gerial", 0.75f);

    // zincir ilerledikce perde yukselir
    public static void Pop(int cascade) => Play("patla", 0.75f, 1f + Mathf.Min(cascade, 9) * 0.06f);

    public static void Effect(LUSpecial sp)
    {
        switch (sp)
        {
            case LUSpecial.LineH: case LUSpecial.LineV: Play("oklava", 0.8f, Vary(), 0.1f); break;
            case LUSpecial.Bomb: Play("bomba", 0.95f, Vary(), 0.1f); break;
            case LUSpecial.Spoon: Play("kasik", 0.75f, Vary(), 0.1f); break;
            case LUSpecial.Rainbow: Play("surahi", 0.85f, 1f, 0.2f); break;
        }
    }

    public static void Box() => Play("kutu", 0.75f, Vary());
    public static void Jar() => Play("kavanoz", 0.7f, Vary(0.06f));
    public static void Honey(bool grow = false) => Play("bal", grow ? 0.45f : 0.75f, grow ? 0.85f : Vary(0.06f));
    public static void Syrup() => Play("serbet", 0.6f, Vary(0.08f));
    public static void Oven() => Play("firin", 0.8f);
    public static void Package() => Play("paket", 0.85f);
    public static void Steam() => Play("buhar", 0.65f, Vary());
    public static void Bird(bool hop = false) => Play("guvercin", hop ? 0.4f : 0.8f, hop ? 1.12f : 1f, 0.12f);
    public static void Boil() => Play("semaver", 0.9f);
    public static void Beans() => Play("degirmen", 0.6f);
    public static void Belt() => Play("bant", 0.6f);

    public static void Obstacle(LUObs kind, bool gone)
    {
        switch (kind)
        {
            case LUObs.Chest: if (gone) Play("sandik", 0.85f); else Play("kutu", 0.7f, 0.85f); break;
            case LUObs.Fabric: Play("kumas", 0.85f, Vary()); break;
            case LUObs.Samovar: if (gone) Play("paket", 0.85f, 0.9f); else Play("kutu", 0.6f, 1.25f); break;
            case LUObs.Mill: if (gone) Play("kutu", 0.85f, 0.8f); else Play("degirmen", 0.75f, 1.1f); break;
            default: Play("kutu", 0.5f, 1.4f); break;
        }
    }

    // ---------- Muzik ----------

    // aksam ve gece bolgelerinde sakin parca (LUMap'teki gun vakti: 8 bolgede bir degisir)
    public static string TrackFor(int level)
    {
        int tour = (Mathf.Max(1, level) - 1) / 96 % 6;
        return tour == 1 || tour == 2 ? "muzik_gece" : "muzik_oyun";
    }

    public static void Music(string name)
    {
        if (I == null || I.track == name) return;
        var c = Resources.Load<AudioClip>("Audio/" + name);
        if (c == null) return;
        I.track = name;
        I.active = 1 - I.active;
        var m = I.music[I.active];
        m.clip = c;
        m.volume = 0f;
        m.Play();
        if (I.paused) m.Pause();
    }

    static float MusicVol => MusicBase * LUSave.musicVol * (LUSave.soundOn ? 1f : 0f);

    void Update()
    {
        if (paused) return;
        float dt = Mathf.Min(0.1f, Time.unscaledDeltaTime);
        duck = Mathf.MoveTowards(duck, Time.unscaledTime < duckUntil ? DuckTo : 1f, dt / (Time.unscaledTime < duckUntil ? 0.15f : 0.8f));
        for (int i = 0; i < 2; i++)
        {
            var m = music[i];
            if (m == null || m.clip == null) continue;
            float target = i == active ? MusicVol * duck : 0f;
            m.volume = Mathf.MoveTowards(m.volume, target, dt * MusicBase / (i == active && duck < 1f ? 0.15f : FadeTime));
            if (i != active && m.volume <= 0f) { m.Stop(); m.clip = null; }
        }
    }

    public static void RefreshVolume() { if (I != null) I.music[I.active].volume = MusicVol * I.duck; }

    // reklam oynarken her sey susar
    public static void Pause()
    {
        if (I == null) return;
        I.paused = true;
        foreach (var m in I.music) m.Pause();
        foreach (var s in I.pool) s.Stop();
    }

    public static void Resume()
    {
        if (I == null) return;
        I.paused = false;
        foreach (var m in I.music) if (m.clip != null) m.UnPause();
    }

    public static void Vibe()
    {
#if (UNITY_ANDROID || UNITY_IOS) && !UNITY_EDITOR
        if (LUSave.vibrateOn) Handheld.Vibrate();
#endif
    }
}
