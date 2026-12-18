using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
#if LU_ADMOB
using GoogleMobileAds.Api;
using GoogleMobileAds.Ump.Api;
#endif

// Reklamlar: oduullu (oyuncunun sectigi) ve seyrek ara reklam.
// LU_ADMOB tanimli degilse (paket kurulmadan) "TEST REKLAMI" penceresi gosterilir, boylece oyun her durumda test edilebilir.
// Kurulum: Google Mobile Ads Unity eklentisini kur, Player Settings > Scripting Define Symbols'a LU_ADMOB ekle,
// asagidaki reklam birimi kimliklerini kendi AdMob kimliklerinle degistir.
public static class LUAds
{
    // ---------- AdMob reklam birimi kimlikleri ----------
    // D&S Co. yayinci kimligi: pub-3947173934640302
    // Uygulama kimlikleri (Google Mobile Ads > Settings'e girilecek):
    //   (Editor/LUAdsSetup.cs asagidaki sabitleri eklenti ayarina kendisi yazar)
    // Gelistirme (Development Build) ve Editor'de Google'in TEST kimlikleri kullanilir, boylece
    // kendi reklamlarina tiklayip hesabin askiya alinmaz. Yayin derlemesinde gercek kimlikler devreye girer.
    // Bir yayin derlemesinde de test reklami gormek istersen Scripting Define Symbols'a LU_ADS_TEST ekle.
    public const string AndroidAppId = "ca-app-pub-3947173934640302~4073150833";   // Lokum Ustasi (Android)
    public const string IosAppId = "ca-app-pub-3947173934640302~8583241486";       // Lokum Ustasi (iOS)

#if UNITY_IOS
    const string RealRewarded = "ca-app-pub-3947173934640302/2395080960";      // LU iOS Odullu
    const string RealInterstitial = "ca-app-pub-3947173934640302/9624860411";  // LU iOS Gecis
    const string TestRewarded = "ca-app-pub-3940256099942544/1712485313";
    const string TestInterstitial = "ca-app-pub-3940256099942544/4411468910";
#else
    const string RealRewarded = "ca-app-pub-3947173934640302/5438203390";      // LU Android Odullu
    const string RealInterstitial = "ca-app-pub-3947173934640302/6334325978";  // LU Android Gecis
    const string TestRewarded = "ca-app-pub-3940256099942544/5224354917";
    const string TestInterstitial = "ca-app-pub-3940256099942544/1033173712";
#endif

    static bool UseTestAds
    {
        get
        {
#if LU_ADS_TEST || UNITY_EDITOR
            return true;
#elif UNITY_IOS
            // iPhone'a dogrudan kurulan test derlemesi (ad-hoc): paketin icinde embedded.mobileprovision olur.
            // App Store ve TestFlight derlemelerinde bu dosya yoktur, orada gercek reklamlar gelir.
            if (Debug.isDebugBuild) return true;
            if (adHoc < 0)
            {
                try { adHoc = System.IO.File.Exists(System.IO.Path.Combine(Application.dataPath, "..", "embedded.mobileprovision")) ? 1 : 0; }
                catch { adHoc = 0; }
            }
            return adHoc == 1;
#else
            return Debug.isDebugBuild;
#endif
        }
    }
#if UNITY_IOS && !UNITY_EDITOR && !LU_ADS_TEST
    static int adHoc = -1;
#endif
    static string RewardedId => UseTestAds ? TestRewarded : RealRewarded;
    static string InterstitialId => UseTestAds ? TestInterstitial : RealInterstitial;

    // ---------- Ara reklam kurallari ----------
    const int InterstitialEveryLevels = 3;       // en az bu kadar bolumde bir
    const float InterstitialMinSeconds = 90f;    // en az bu kadar saniyede bir
    const int InterstitialFromLevel = 15;        // 15. bolumden once hic yok
    const float SessionGraceSeconds = 120f;      // oyun acildiktan sonraki ilk 2 dakika yok

    public static bool Busy { get; private set; }

    // AdMob/UMP geri cagrilari baska is parcaciginda gelebilir; Unity islerini ana is parcacigina tasiriz.
    // (Google'in MobileAdsEventExecutor'u reklam SDK'si baslamadan calismiyor; UMP ondan once geldigi icin
    // izin cevabi kuyrukta kaliyor ve SDK hic baslamiyordu. 18.12, iPhone testinde bulundu.)
    static readonly System.Collections.Generic.List<Action> mainQueue = new System.Collections.Generic.List<Action>();
    static void Main(Action a) { lock (mainQueue) mainQueue.Add(a); }

    // LUApp.Update her kare cagirir
    public static void Pump()
    {
        Action[] run;
        lock (mainQueue)
        {
            if (mainQueue.Count == 0) return;
            run = mainQueue.ToArray();
            mainQueue.Clear();
        }
        foreach (var a in run)
        {
            try { a(); } catch (Exception e) { Debug.LogWarning("Lokum Ustasi: reklam olayi: " + e.Message); }
        }
    }
    public static bool RemoveAds => LUSave.noAds || LUSave.masterPack;
    static float sessionStart;

#if UNITY_IOS && !UNITY_EDITOR
    [System.Runtime.InteropServices.DllImport("__Internal")] static extern int LU_ATTStatus();
    [System.Runtime.InteropServices.DllImport("__Internal")] static extern void LU_ATTRequest();
#endif

    // Sira: once Google izin akisi (UMP). iOS'ta AdMob'daki "IDFA aciklayici" mesaji once kisa bir aciklama,
    // ardindan Apple izleme iznini (ATT) gosterir. Akis bir sebeple ATT'yi sormadiysa (internet yok, form hatasi)
    // oyun izni kendisi sorar: App Store incelemesinde pencere her zaman gorunur. SDK, ATT yaniti gelmeden baslamaz.
    public static IEnumerator InitRoutine()
    {
#if UNITY_IOS && !UNITY_EDITOR
        // uygulama tam acilip etkin olsun (iOS etkin olmayan uygulamada pencereyi gostermez)
        yield return new WaitForSecondsRealtime(1.5f);
#endif
        Init();
        yield break;
    }

    static bool AttPending
    {
        get
        {
#if UNITY_IOS && !UNITY_EDITOR
            return LU_ATTStatus() == 0;
#else
            return false;
#endif
        }
    }

    // UMP bittiginde: ATT hala sorulmadiysa sor, yanit gelince (ya da 2 dk sonra) reklam SDK'sini baslat
    static IEnumerator AfterConsent()
    {
#if UNITY_IOS && !UNITY_EDITOR
        if (LU_ATTStatus() == 0)
        {
            LU_ATTRequest();
            float waited = 0f;
            while (LU_ATTStatus() == 0 && waited < 120f)
            {
                waited += 0.25f;
                yield return new WaitForSecondsRealtime(0.25f);
            }
        }
#endif
#if LU_ADMOB
        if (ConsentInformation.CanRequestAds()) StartSdk();
#endif
        yield break;
    }

    public static void Init()
    {
        sessionStart = Time.realtimeSinceStartup;
#if LU_ADMOB
        // once izin (GDPR / KVKK + iOS'ta IDFA aciklamasi ve ATT), sonra reklam SDK'si
        var request = new ConsentRequestParameters();
        ConsentInformation.Update(request, (FormError updateError) => Main(() =>
        {
            if (updateError != null) Debug.LogWarning("Lokum Ustasi: izin bilgisi alinamadi: " + updateError.Message);
            ConsentForm.LoadAndShowConsentFormIfRequired((FormError formError) => Main(() =>
            {
                if (formError != null) Debug.LogWarning("Lokum Ustasi: izin formu: " + formError.Message);
                LUApp.I.StartCoroutine(AfterConsent());
            }));
        }));
        // daha once izin verilmis ve ATT cevaplanmissa beklemeden basla
        if (ConsentInformation.CanRequestAds() && !AttPending) StartSdk();
#endif
    }

    // gizlilik ayarlari dugmesi gerekiyor mu (AB'deki oyuncular icin zorunlu)
    public static bool PrivacyOptionsRequired
    {
        get
        {
#if LU_ADMOB
            return ConsentInformation.PrivacyOptionsRequirementStatus == PrivacyOptionsRequirementStatus.Required;
#else
            return false;
#endif
        }
    }

    public static void ShowPrivacyOptions()
    {
#if LU_ADMOB
        ConsentForm.ShowPrivacyOptionsForm((FormError e) => Main(() => { if (e != null) Debug.LogWarning(e.Message); }));
#endif
    }

    // ---------- Oduullu reklam ----------

    public static bool RewardedReady
    {
        get
        {
#if LU_ADMOB
            return rewarded != null && rewarded.CanShowAd();
#else
            return true;
#endif
        }
    }

    // izlenirse onRewarded(true), kapatilir ya da yuklenemezse onRewarded(false)
    public static void ShowRewarded(string placement, Action<bool> onDone)
    {
        if (Busy) return;
        LUAnalytics.Event("ad_rewarded_start", "placement", placement);
        Action<bool> finish = ok =>
        {
            Busy = false;
            LUAudio.Resume();
            if (ok) LUAnalytics.Event("ad_rewarded_done", "placement", placement);
            onDone?.Invoke(ok);
        };
        Busy = true;
        LUAudio.Pause();
#if LU_ADMOB
        if (!RewardedReady) { finish(false); LUApp.I.Toast(LULoc.T("ads.notReady")); LoadRewarded(); return; }
        bool earned = false;
        var ad = rewarded;
        rewarded = null;
        ad.OnAdFullScreenContentClosed += () => Main(() => { ad.Destroy(); finish(earned); LoadRewarded(); });
        ad.OnAdFullScreenContentFailed += (AdError e) => Main(() => { ad.Destroy(); finish(false); LoadRewarded(); });
        ad.Show((Reward r) => Main(() => earned = true));
#else
        LUApp.I.StartCoroutine(FakeAd(true, finish));
#endif
    }

    // ---------- Ara reklam ----------

    // "Devam"a basinca cagrilir; uygunsa reklami gosterir, sonra devam eder
    public static void MaybeInterstitial(Action then)
    {
        LUSave.levelsSinceAd++;
        bool due = !RemoveAds
                   && LUSave.level >= InterstitialFromLevel
                   && LUSave.levelsSinceAd >= InterstitialEveryLevels
                   && Time.realtimeSinceStartup - sessionStart > SessionGraceSeconds
                   && (DateTime.UtcNow.Ticks - LUSave.lastAdTicks) / (double)TimeSpan.TicksPerSecond > InterstitialMinSeconds;
        if (!due || Busy) { then(); return; }

        Action finish = () =>
        {
            Busy = false;
            LUAudio.Resume();
            LUSave.levelsSinceAd = 0;
            LUSave.lastAdTicks = DateTime.UtcNow.Ticks;
            LUSave.Save();
            then();
        };
#if LU_ADMOB
        if (interstitial == null || !interstitial.CanShowAd()) { LoadInterstitial(); then(); return; }
        Busy = true;
        LUAudio.Pause();
        LUAnalytics.Event("ad_interstitial", "level", LUSave.level);
        var ad = interstitial;
        interstitial = null;
        ad.OnAdFullScreenContentClosed += () => Main(() => { ad.Destroy(); finish(); LoadInterstitial(); });
        ad.OnAdFullScreenContentFailed += (AdError e) => Main(() => { ad.Destroy(); finish(); LoadInterstitial(); });
        ad.Show();
#else
        Busy = true;
        LUAudio.Pause();
        LUApp.I.StartCoroutine(FakeAd(false, ok => finish()));
#endif
    }

    // satin alindiginda hazirdaki ara reklam birakilir
    public static void OnRemoveAdsPurchased()
    {
#if LU_ADMOB
        interstitial?.Destroy();
        interstitial = null;
#endif
    }

#if LU_ADMOB
    static RewardedAd rewarded;
    static InterstitialAd interstitial;
    static bool started;


    static void StartSdk()
    {
        if (started) return;
        started = true;
        MobileAds.Initialize(status => Main(() =>
        {
            LoadRewarded();
            if (!RemoveAds) LoadInterstitial();
        }));
    }

    static void LoadRewarded()
    {
        if (!started || rewarded != null) return;
        RewardedAd.Load(RewardedId, new AdRequest(), (RewardedAd ad, LoadAdError error) => Main(() =>
        {
            if (error != null || ad == null) { LUApp.I.StartCoroutine(Retry(LoadRewarded)); return; }
            rewarded = ad;
        }));
    }

    static void LoadInterstitial()
    {
        if (!started || interstitial != null || RemoveAds) return;
        InterstitialAd.Load(InterstitialId, new AdRequest(), (InterstitialAd ad, LoadAdError error) => Main(() =>
        {
            if (error != null || ad == null) { LUApp.I.StartCoroutine(Retry(LoadInterstitial)); return; }
            interstitial = ad;
        }));
    }

    static IEnumerator Retry(Action load)
    {
        yield return new WaitForSecondsRealtime(30f);
        load();
    }
#else
    // ---------- Test reklami: paket kurulmadan oyunu denemek icin ----------
    static IEnumerator FakeAd(bool rewardedAd, Action<bool> done)
    {
        var root = LUApp.I.UIRoot;
        var panel = LUUI.Img(root, "TestReklami", null, new Color(0.08f, 0.08f, 0.1f, 0.96f), true);
        LUUI.Stretch(panel.rectTransform);
        panel.transform.SetAsLastSibling();
        var t = LUUI.Txt(panel.rectTransform, "Yazi", "", 54, Color.white, true);
        LUUI.Stretch(t.rectTransform, 80, 0, 80, 0);
        bool closed = false;
        var close = LUUI.Btn(panel.rectTransform, "Kapat", "X", LUUI.WalnutPanel, LUUI.DarkPill, Color.white, 60, () => closed = true, 40, 6);
        LUUI.Place(close.root, new Vector2(1, 1), new Vector2(-40, -80), new Vector2(120, 120));
        float dur = rewardedAd ? 3f : 2f;
        for (float e = 0; e < dur && !closed; e += Time.unscaledDeltaTime)
        {
            t.text = LULoc.T(rewardedAd ? "ads.testRewarded" : "ads.testInterstitial") + "\n\n" + Mathf.CeilToInt(dur - e);
            yield return null;
        }
        UnityEngine.Object.Destroy(panel.gameObject);
        done(!closed);
    }
#endif
}
