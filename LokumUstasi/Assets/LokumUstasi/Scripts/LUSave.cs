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
    public static int mapLevel;                       // haritada gosterilmis ilerleme (gecilen bolum); geride kalirsa yurume canlandirilir
    public static int giftDay, giftCount;             // gunluk hediye: son alinan gun (2020'den beri), toplam alinan
    public static int chest;                          // lokum sandigi dolulugu (LUChest)
    public static int adDay, adBoosters, adCoins;     // gunluk odullu reklam haklari (LUBonus)
    public static int tipsSeen;                       // bit maskesi: gosterilen ipuclari
    public static string lang = "tr";

    public static bool soundOn = true;
    public static float musicVol = 1f, sfxVol = 1f;
    public static bool vibrateOn = true, analyticsOn = true, noAds, masterPack;
    public static bool notifyOn = true, notifyAsked;   // LUNotify
    public static long lastAdTicks;
    public static int levelsSinceAd;
    public static long saveStamp;

    const string P = "lu1_";

    // Kayit okunmadan yazilmaz: Play sirasinda kod yenilenirse (alan yeniden yuklenir, degerler sifirlanir)
    // sifirlar ilerlemenin ustune yazilmasin.
    static bool loaded;

    public static void Load()
    {
        loaded = true;
        level = PlayerPrefs.GetInt(P + "level", 0);
        coins = PlayerPrefs.GetInt(P + "coins", 200);
        stars = PlayerPrefs.GetInt(P + "stars", 0);
        tasksDone = PlayerPrefs.GetInt(P + "tasks", 0);
        winStreak = PlayerPrefs.GetInt(P + "streak", 0);
        for (int i = 0; i < boosters.Length; i++) boosters[i] = PlayerPrefs.GetInt(P + "b" + i, i < 3 ? 1 : 2);
        tipsSeen = PlayerPrefs.GetInt(P + "tips", 0);
        mapLevel = PlayerPrefs.GetInt(P + "map", level);
        giftDay = PlayerPrefs.GetInt(P + "giftDay", 0); giftCount = PlayerPrefs.GetInt(P + "giftN", 0);
        chest = PlayerPrefs.GetInt(P + "chest", 0);
        adDay = PlayerPrefs.GetInt(P + "adDay", 0); adBoosters = PlayerPrefs.GetInt(P + "adB", 0); adCoins = PlayerPrefs.GetInt(P + "adC", 0);
        lang = PlayerPrefs.GetString(P + "lang", LULoc.DefaultLang());
        // 1.1: yeni diller geldi. Ingilizce kalmis Alman, Ispanyol, Fransiz... telefonlari bir kez kendi diline gecer
        if (PlayerPrefs.GetInt(P + "dil11", 0) == 0)
        {
            PlayerPrefs.SetInt(P + "dil11", 1);
            if (lang == "en") lang = LULoc.DefaultLang() == "tr" ? "en" : LULoc.DefaultLang();
        }
        if (System.Array.IndexOf(LULoc.Langs, lang) < 0) lang = "en";
        soundOn = PlayerPrefs.GetInt(P + "sound", 1) == 1;
        musicVol = PlayerPrefs.GetFloat(P + "musicVol", 1f);
        sfxVol = PlayerPrefs.GetFloat(P + "sfxVol", 1f);
        vibrateOn = PlayerPrefs.GetInt(P + "vib", 1) == 1;
        analyticsOn = PlayerPrefs.GetInt(P + "analytics", 1) == 1;
        noAds = PlayerPrefs.GetInt(P + "noAds", 0) == 1;
        masterPack = PlayerPrefs.GetInt(P + "master", 0) == 1;
        notifyOn = PlayerPrefs.GetInt(P + "notif", 1) == 1;
        notifyAsked = PlayerPrefs.GetInt(P + "notifAsk", 0) == 1;
        long.TryParse(PlayerPrefs.GetString(P + "lastAd", "0"), out lastAdTicks);
        long.TryParse(PlayerPrefs.GetString(P + "stamp", "0"), out saveStamp);
        levelsSinceAd = PlayerPrefs.GetInt(P + "sinceAd", 0);
#if UNITY_EDITOR
        // her Play basinda yedek: Build/kayit_yedek/ (geri koymak icin Build/ilerleme.txt, bkz. LUProgress)
        try
        {
            string dir = System.IO.Path.Combine(Application.dataPath, "../Build/kayit_yedek");
            System.IO.Directory.CreateDirectory(dir);
            System.IO.File.WriteAllText(System.IO.Path.Combine(dir, System.DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".json"), ToJson());
        }
        catch { }
#endif
    }

    // Editor ekran turu sirasinda kayit yazilmaz (tur yarida kesilirse test ilerlemesi bozulmasin)
    public static bool Frozen;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetFrozen() { Frozen = false; nested = false; loaded = false; }

    // Deneme turlari bunlari kullanir. Kayit zaten dondurulmusken baslayan tur bitince de kayit kapali kalir:
    // yoksa deneme degerleri gercek ilerlemenin ustune yazilir.
    static bool nested;
    public static void Freeze() { if (Frozen) { nested = true; return; } Save(); Frozen = true; nested = false; }
    public static void Thaw() { if (nested) { nested = false; return; } Frozen = false; Save(); }

    public static void Save()
    {
        if (Frozen || !loaded) return;
        PlayerPrefs.SetInt(P + "level", level);
        PlayerPrefs.SetInt(P + "coins", coins);
        PlayerPrefs.SetInt(P + "stars", stars);
        PlayerPrefs.SetInt(P + "tasks", tasksDone);
        PlayerPrefs.SetInt(P + "streak", winStreak);
        for (int i = 0; i < boosters.Length; i++) PlayerPrefs.SetInt(P + "b" + i, boosters[i]);
        PlayerPrefs.SetInt(P + "tips", tipsSeen);
        PlayerPrefs.SetInt(P + "map", mapLevel);
        PlayerPrefs.SetInt(P + "giftDay", giftDay); PlayerPrefs.SetInt(P + "giftN", giftCount);
        PlayerPrefs.SetInt(P + "chest", chest);
        PlayerPrefs.SetInt(P + "adDay", adDay); PlayerPrefs.SetInt(P + "adB", adBoosters); PlayerPrefs.SetInt(P + "adC", adCoins);
        PlayerPrefs.SetString(P + "lang", lang);
        PlayerPrefs.SetInt(P + "sound", soundOn ? 1 : 0);
        PlayerPrefs.SetFloat(P + "musicVol", musicVol);
        PlayerPrefs.SetFloat(P + "sfxVol", sfxVol);
        PlayerPrefs.SetInt(P + "vib", vibrateOn ? 1 : 0);
        PlayerPrefs.SetInt(P + "analytics", analyticsOn ? 1 : 0);
        PlayerPrefs.SetInt(P + "noAds", noAds ? 1 : 0);
        PlayerPrefs.SetInt(P + "master", masterPack ? 1 : 0);
        PlayerPrefs.SetInt(P + "notif", notifyOn ? 1 : 0);
        PlayerPrefs.SetInt(P + "notifAsk", notifyAsked ? 1 : 0);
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
        foreach (var k in new[] { "level", "coins", "stars", "tasks", "streak", "tips", "map", "lastAd", "sinceAd", "chest" })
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
        public int v = 1, level, coins, stars, tasks, streak, tips, giftDay, giftCount, chest;
        public int[] boosters;
        public bool noAds, master;
        public string stamp;
    }

    public static string ToJson()
    {
        var s = new Snapshot
        {
            level = level, coins = coins, stars = stars, tasks = tasksDone, streak = winStreak, tips = tipsSeen, giftDay = giftDay, giftCount = giftCount, chest = chest,
            boosters = boosters, noAds = noAds, master = masterPack, stamp = saveStamp.ToString()
        };
        return JsonUtility.ToJson(s);
    }

    public static bool FromJson(string json)
    {
        Snapshot s;
        try { s = JsonUtility.FromJson<Snapshot>(json); } catch { return false; }
        if (s == null || s.v < 1) return false;
        level = s.level; coins = s.coins; stars = s.stars; tasksDone = s.tasks; winStreak = s.streak; tipsSeen = s.tips; mapLevel = level; chest = s.chest;
        // hediye: iki kayittan ileride olan gecerli (baska cihazda ayni gun ikinci kez alinmasin)
        if (s.giftDay > giftDay) { giftDay = s.giftDay; giftCount = Mathf.Max(giftCount, s.giftCount); }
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
