using System;
using System.Collections.Generic;
using UnityEngine;
#if LU_UGS || LU_IAP
using Unity.Services.Core;
#endif
#if LU_UGS
using Unity.Services.Authentication;
using Unity.Services.CloudSave;
using Unity.Services.Analytics;
using UnityEngine.UnityConsent;
#endif

// Unity Gaming Services: baslatma, bulut kaydi ve analitik.
// LU_UGS tanimli degilse hicbiri calismaz, oyun yerel kayitla devam eder.
// Kurulum: Unity Dashboard'da projeyi bagla; Package Manager'dan Authentication, Cloud Save ve Analytics paketlerini kur;
// Scripting Define Symbols'a LU_UGS ekle.
public static class LUCloud
{
    const string Key = "save";
    public static bool SignedIn { get; private set; }

    // ayarlarda gosterilir; veri silme taleplerinde oyuncuyu bulmak icin
    public static string PlayerId
    {
        get
        {
#if LU_UGS
            try { return SignedIn ? AuthenticationService.Instance.PlayerId : null; } catch { return null; }
#else
            return null;
#endif
        }
    }
    static float saveAt = -1f;
#if LU_UGS
    static bool saving;
#endif

    // oyun acilisinda bir kez
    public static async void Init()
    {
#if LU_UGS || LU_IAP
        try
        {
            await UnityServices.InitializeAsync();
        }
        catch (Exception e)
        {
            Debug.LogWarning("Lokum Ustasi: Unity Services baslatilamadi: " + e.Message);
            return;
        }
#endif
#if LU_UGS
        LUAnalytics.ApplyConsent();
        try
        {
            try { await SignIn(); }
            catch (Exception e)
            {
                Debug.LogWarning("Lokum Ustasi: Game Center girisi olmadi, anonim devam: " + e.Message);
                if (!AuthenticationService.Instance.IsSignedIn) await AuthenticationService.Instance.SignInAnonymouslyAsync();
            }
            SignedIn = AuthenticationService.Instance.IsSignedIn;
            if (SignedIn) await Sync();
        }
        catch (Exception e)
        {
            Debug.LogWarning("Lokum Ustasi: bulut kaydi kullanilamiyor: " + e.Message);
        }
#endif
#if !LU_UGS && !LU_IAP
        await System.Threading.Tasks.Task.CompletedTask;   // servis paketleri yokken CS1998 uyarisini onler
#endif
        LUIAP.Init();   // satin alma, servisler hazir olduktan sonra
    }

#if LU_UGS
    // Giris: iOS'ta Game Center (cihaz degisince ilerleme ayni hesaba gelir), olmazsa anonim.
    // Daha once anonim girilmisse Game Center hesaba baglanir; Game Center baska bir hesaba bagliysa o hesaba gecilir
    // (Sync daha ileri olan ilerlemeyi korur).
    static async System.Threading.Tasks.Task SignIn()
    {
        var auth = AuthenticationService.Instance;
        var gc = await LUGameCenter.Fetch();
        if (gc == null)
        {
            if (!auth.IsSignedIn) await auth.SignInAnonymouslyAsync();
            return;
        }
        const string K = "lu1_gcLinked";
        if (!auth.IsSignedIn && !auth.SessionTokenExists)
        {
            await auth.SignInWithAppleGameCenterAsync(gc.sig, gc.id, gc.url, gc.salt, gc.ts);
            PlayerPrefs.SetString(K, gc.id); PlayerPrefs.Save();
            return;
        }
        if (!auth.IsSignedIn) await auth.SignInAnonymouslyAsync();   // kayitli oturum (anonim ya da Game Center)
        if (PlayerPrefs.GetString(K, "") == gc.id) return;           // bu oturum zaten bu Game Center hesabina bagli
        try { await auth.LinkWithAppleGameCenterAsync(gc.sig, gc.id, gc.url, gc.salt, gc.ts); }
        catch (AuthenticationException e) when (e.ErrorCode == AuthenticationErrorCodes.AccountAlreadyLinked)
        {
            auth.SignOut(true);
            await auth.SignInWithAppleGameCenterAsync(gc.sig, gc.id, gc.url, gc.salt, gc.ts);
        }
        PlayerPrefs.SetString(K, gc.id); PlayerPrefs.Save();
    }

    // buluttaki kayit daha ilerideyse onu yukle, degilse yereli buluta yaz
    static async System.Threading.Tasks.Task Sync()
    {
        var data = await CloudSaveService.Instance.Data.Player.LoadAsync(new HashSet<string> { Key });
        string cloud = null;
        if (data.TryGetValue(Key, out var item)) cloud = item.Value.GetAs<string>();
        if (!string.IsNullOrEmpty(cloud) && LUSave.ProgressOf(cloud) > LUSave.level)
        {
            if (LUSave.FromJson(cloud))
            {
                LUApp.I.Toast(LULoc.T("cloud.loaded"), 3f);
                if (LUApp.I.Menu.Visible) LUApp.I.Menu.Refresh();
            }
        }
        else await Upload();
    }

    static async System.Threading.Tasks.Task Upload()
    {
        if (!SignedIn || saving) return;
        saving = true;
        try
        {
            await CloudSaveService.Instance.Data.Player.SaveAsync(new Dictionary<string, object> { { Key, LUSave.ToJson() } });
        }
        catch (Exception e) { Debug.LogWarning("Lokum Ustasi: buluta yazilamadi: " + e.Message); }
        saving = false;
    }
#endif

    // birkac saniye icinde buluta yaz (ust uste cagrilar birlesir)
    public static void SaveSoon(float delay = 15f)
    {
        float t = Time.realtimeSinceStartup + delay;
        if (saveAt < 0f || t < saveAt) saveAt = t;
    }

    // LUApp her kare cagirir
    public static void Tick()
    {
        if (saveAt < 0f || Time.realtimeSinceStartup < saveAt) return;
        saveAt = -1f;
#if LU_UGS
        _ = Upload();
#endif
    }

    // arka plana alinirken hemen yaz
    public static void SaveNow()
    {
        saveAt = -1f;
#if LU_UGS
        _ = Upload();
#endif
    }
}

// Analitik: oyuncunun nerede zorlandigini, nerede biraktigini gormek icin.
public static class LUAnalytics
{
    public static void ApplyConsent()
    {
        LUOlay.Izin(LUSave.analyticsOn);
#if LU_UGS
        try
        {
            EndUserConsent.SetConsentState(new ConsentState
            {
                AnalyticsIntent = LUSave.analyticsOn ? ConsentStatus.Granted : ConsentStatus.Denied,
                AdsIntent = ConsentStatus.Denied
            });
        }
        catch (Exception e) { Debug.LogWarning("Lokum Ustasi: analitik izni: " + e.Message); }
#endif
    }

    // Firebase'e de gider; bolum olaylarini LUApp dogrudan LUOlay ile yazar, "session_start" ve "purchase" Firebase'in kendi adlaridir
    static string FbAd(string n) => n == "session_start" || n.StartsWith("level_") || n == "daily_start" || n == "daily_quit" ? null : n == "purchase" ? "iap_result" : n;

    public static void Event(string name, string key = null, object value = null)
    {
        string fb = FbAd(name); if (fb != null) { if (key != null) LUOlay.Gonder(fb, key, value); else LUOlay.Gonder(fb); }
#if LU_UGS
        if (!LUSave.analyticsOn || UnityServices.State != ServicesInitializationState.Initialized) return;
        try
        {
            var e = new CustomEvent(name);
            if (key != null) e[key] = value;
            AnalyticsService.Instance.RecordEvent(e);
        }
        catch (Exception ex) { Debug.LogWarning("Lokum Ustasi: analitik: " + ex.Message); }
#endif
    }

    public static void Event(string name, Dictionary<string, object> values)
    {
#if LU_UGS
        if (!LUSave.analyticsOn || UnityServices.State != ServicesInitializationState.Initialized) return;
        try
        {
            var e = new CustomEvent(name);
            foreach (var kv in values) e[kv.Key] = kv.Value;
            AnalyticsService.Instance.RecordEvent(e);
        }
        catch (Exception ex) { Debug.LogWarning("Lokum Ustasi: analitik: " + ex.Message); }
#endif
    }
}

// iOS Game Center kimlik dogrulama imzasi (Plugins/iOS/LUGameCenter.mm). Diger platformlarda null doner.
public static class LUGameCenter
{
    [Serializable] public class Creds { public bool ok; public string id, url, sig, salt, ts; }
    public class Result { public string id, url, sig, salt; public ulong ts; }

#if UNITY_IOS && !UNITY_EDITOR
    delegate void Callback(string json);
    [System.Runtime.InteropServices.DllImport("__Internal")] static extern void LU_GCAuth(Callback cb);
    static volatile string reply;

    [AOT.MonoPInvokeCallback(typeof(Callback))]
    static void OnReply(string json) { reply = json ?? "{}"; }
#endif

    // Game Center girisini bekler (en fazla ~25 sn; oyuncu giris penceresini kapatirsa anonim devam edilir)
    public static async System.Threading.Tasks.Task<Result> Fetch()
    {
#if UNITY_IOS && !UNITY_EDITOR
        reply = null;
        try { LU_GCAuth(OnReply); } catch (Exception e) { Debug.LogWarning("Game Center: " + e.Message); return null; }
        float until = Time.realtimeSinceStartup + 25f;
        while (reply == null && Time.realtimeSinceStartup < until) await System.Threading.Tasks.Task.Yield();
        if (reply == null) return null;
        var c = JsonUtility.FromJson<Creds>(reply);
        if (c == null || !c.ok || string.IsNullOrEmpty(c.sig) || !ulong.TryParse(c.ts, out var ts)) return null;
        return new Result { id = c.id, url = c.url, sig = c.sig, salt = c.salt, ts = ts };
#else
        await System.Threading.Tasks.Task.CompletedTask;
        return null;
#endif
    }
}
