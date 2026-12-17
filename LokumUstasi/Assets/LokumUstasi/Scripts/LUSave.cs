using UnityEngine;

// Oyuncunun ilerlemesi. Cihazda saklanir (PlayerPrefs).
public static class LUSave
{
    public static int level;                          // gecilen bolum sayisi (oynanacak bolum = level + 1)
    public static int coins;
    public static int stars;                          // harcanmamis yildiz (dukkan gorevleri icin)
    public static int tasksDone;                      // tamamlanan dukkan gorevi
    public static int winStreak;                      // art arda kazanilan bolum
    public static int[] boosters = new int[6];        // LUBooster sirasiyla
    public static int tipsSeen;                       // bit maskesi: gosterilen ipuclari
    public static string lang = "tr";

    public static bool soundOn = true;
    public static float musicVol = 1f, sfxVol = 1f;
    public static bool vibrateOn = true, analyticsOn = true, noAds, masterPack;
    public static long lastAdTicks;
    public static int levelsSinceAd;
    public static long saveStamp;

    const string P = "lu1_";

    public static void Load()
    {
        level = PlayerPrefs.GetInt(P + "level", 0);
        coins = PlayerPrefs.GetInt(P + "coins", 200);
        stars = PlayerPrefs.GetInt(P + "stars", 0);
        tasksDone = PlayerPrefs.GetInt(P + "tasks", 0);
        winStreak = PlayerPrefs.GetInt(P + "streak", 0);
        for (int i = 0; i < boosters.Length; i++) boosters[i] = PlayerPrefs.GetInt(P + "b" + i, i < 3 ? 1 : 2);
        tipsSeen = PlayerPrefs.GetInt(P + "tips", 0);
        lang = PlayerPrefs.GetString(P + "lang", LULoc.DefaultLang());
        soundOn = PlayerPrefs.GetInt(P + "sound", 1) == 1;
        musicVol = PlayerPrefs.GetFloat(P + "musicVol", 1f);
        sfxVol = PlayerPrefs.GetFloat(P + "sfxVol", 1f);
        vibrateOn = PlayerPrefs.GetInt(P + "vib", 1) == 1;
        analyticsOn = PlayerPrefs.GetInt(P + "analytics", 1) == 1;
        noAds = PlayerPrefs.GetInt(P + "noAds", 0) == 1;
        masterPack = PlayerPrefs.GetInt(P + "master", 0) == 1;
        long.TryParse(PlayerPrefs.GetString(P + "lastAd", "0"), out lastAdTicks);
        long.TryParse(PlayerPrefs.GetString(P + "stamp", "0"), out saveStamp);
        levelsSinceAd = PlayerPrefs.GetInt(P + "sinceAd", 0);
    }

    // Editor ekran turu sirasinda kayit yazilmaz (tur yarida kesilirse test ilerlemesi bozulmasin)
    public static bool Frozen;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetFrozen() { Frozen = false; }

    public static void Save()
    {
        if (Frozen) return;
        PlayerPrefs.SetInt(P + "level", level);
        PlayerPrefs.SetInt(P + "coins", coins);
        PlayerPrefs.SetInt(P + "stars", stars);
        PlayerPrefs.SetInt(P + "tasks", tasksDone);
        PlayerPrefs.SetInt(P + "streak", winStreak);
        for (int i = 0; i < boosters.Length; i++) PlayerPrefs.SetInt(P + "b" + i, boosters[i]);
        PlayerPrefs.SetInt(P + "tips", tipsSeen);
        PlayerPrefs.SetString(P + "lang", lang);
        PlayerPrefs.SetInt(P + "sound", soundOn ? 1 : 0);
        PlayerPrefs.SetFloat(P + "musicVol", musicVol);
        PlayerPrefs.SetFloat(P + "sfxVol", sfxVol);
        PlayerPrefs.SetInt(P + "vib", vibrateOn ? 1 : 0);
        PlayerPrefs.SetInt(P + "analytics", analyticsOn ? 1 : 0);
        PlayerPrefs.SetInt(P + "noAds", noAds ? 1 : 0);
        PlayerPrefs.SetInt(P + "master", masterPack ? 1 : 0);
        PlayerPrefs.SetString(P + "lastAd", lastAdTicks.ToString());
        saveStamp = System.DateTime.UtcNow.Ticks;
        PlayerPrefs.SetString(P + "stamp", saveStamp.ToString());
        PlayerPrefs.SetInt(P + "sinceAd", levelsSinceAd);
        PlayerPrefs.Save();
    }

    // dil ve ses tercihi korunur, oyun ilerlemesi silinir (satin alinanlar kalir)
    public static void ResetAll()
    {
        string keepLang = lang;
        foreach (var k in new[] { "level", "coins", "stars", "tasks", "streak", "tips", "lastAd", "sinceAd" })
            PlayerPrefs.DeleteKey(P + k);
        for (int i = 0; i < boosters.Length; i++) PlayerPrefs.DeleteKey(P + "b" + i);
        PlayerPrefs.Save();
        Load();
        lang = keepLang;
        Save();
    }

    // ---------- Bulut kaydi icin tek parca anlik goruntu ----------
    [System.Serializable]
    class Snapshot
    {
        public int v = 1, level, coins, stars, tasks, streak, tips;
        public int[] boosters;
        public bool noAds, master;
        public string stamp;
    }

    public static string ToJson()
    {
        var s = new Snapshot
        {
            level = level, coins = coins, stars = stars, tasks = tasksDone, streak = winStreak, tips = tipsSeen,
            boosters = boosters, noAds = noAds, master = masterPack, stamp = saveStamp.ToString()
        };
        return JsonUtility.ToJson(s);
    }

    public static bool FromJson(string json)
    {
        Snapshot s;
        try { s = JsonUtility.FromJson<Snapshot>(json); } catch { return false; }
        if (s == null || s.v < 1) return false;
        level = s.level; coins = s.coins; stars = s.stars; tasksDone = s.tasks; winStreak = s.streak; tipsSeen = s.tips;
        if (s.boosters != null) for (int i = 0; i < boosters.Length && i < s.boosters.Length; i++) boosters[i] = s.boosters[i];
        noAds |= s.noAds; masterPack |= s.master;   // satin alinanlar asla geri alinmaz
        Save();
        return true;
    }

    public static int ProgressOf(string json)
    {
        try { var s = JsonUtility.FromJson<Snapshot>(json); return s == null ? -1 : s.level; } catch { return -1; }
    }

    public static bool TipSeen(int bit) => (tipsSeen & (1 << bit)) != 0;
    public static void MarkTip(int bit) { tipsSeen |= 1 << bit; Save(); }
}
