using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
#if UNITY_ANDROID || UNITY_IOS
using Unity.Notifications;
#endif
#if UNITY_ANDROID
using Unity.Notifications.Android;
#endif
#if UNITY_IOS
using Unity.Notifications.iOS;
#endif

// Yerel bildirimler (sunucu yok, gizlilik beyani degismez). Oyun arka plana gecince planlanir, acilinca hepsi iptal edilir:
// yani oynayan kisiye bosuna bildirim gelmez.
// Kural: gunde en fazla 1 bildirim, hep 19:00'da (gece asla).
//   - Bugunun hediyesi alinmadiysa ve saat 18:00'den onceyse: bugun 19:00 "hediyen hazir"
//   - Ertesi gun 19:00: "hediyen hazir" (takvimde sandik gunuyse "bugun buyuk gun")
//   - 3. gun ve 7. gun 19:00: "seni ozledik". Sonra susar.
// Izin acilista sorulmaz: ilk gunluk hediye alinip pencere kapaninca ciragin kartiyla sorulur (Offer). Ayarlar'dan acilip kapanir.
// Editor'de bildirim gitmez; plan Build/bildirim_plan.txt'ye yazilir.
public static class LUNotify
{
    public const string Channel = "lu_gunluk";
    public const int Hour = 19;

    public static bool Supported => Application.platform == RuntimePlatform.Android || Application.platform == RuntimePlatform.IPhonePlayer;
    public static bool Available => Supported || Application.isEditor;

    static bool inited;
    static void Init()
    {
#if (UNITY_ANDROID || UNITY_IOS) && !UNITY_EDITOR
        if (inited) return;
        inited = true;
        NotificationCenter.Initialize(new NotificationCenterArgs
        {
            AndroidChannelId = Channel,
            AndroidChannelName = LULoc.T("not.channel"),
            AndroidChannelDescription = LULoc.T("not.channelDesc"),
#if UNITY_IOS
            PresentationOptions = NotificationPresentation.Alert | NotificationPresentation.Sound,
#else
            PresentationOptions = NotificationPresentation.Sound | NotificationPresentation.Vibrate,
#endif
        });
#endif
    }

    // telefonda izin verilmis mi
    public static bool Allowed
    {
        get
        {
#if UNITY_EDITOR
            return true;
#elif UNITY_ANDROID
            return AndroidNotificationCenter.UserPermissionToPost == PermissionStatus.Allowed;
#elif UNITY_IOS
            var s = iOSNotificationCenter.GetNotificationSettings().AuthorizationStatus;
            return s == AuthorizationStatus.Authorized || s == AuthorizationStatus.Provisional;
#else
            return false;
#endif
        }
    }

    public static bool On => LUSave.notifyOn && Allowed;

    // telefonun izin penceresi (daha once reddedildiyse hemen sonuc doner)
    public static IEnumerator Ask(Action<bool> done)
    {
        bool ok = true;
#if (UNITY_ANDROID || UNITY_IOS) && !UNITY_EDITOR
        Init();
        var r = NotificationCenter.RequestPermission();
        yield return r;
        ok = r.Status == NotificationsPermissionStatus.Granted;
#else
        yield return null;
#endif
        done?.Invoke(ok);
    }

    public static void OpenSystemSettings()
    {
#if (UNITY_ANDROID || UNITY_IOS) && !UNITY_EDITOR
        Init();
        NotificationCenter.OpenNotificationSettings();
#endif
    }

    // ilk gunluk hediyeden sonra bir kez: cirak sorar, "olur" denirse telefonun izni istenir
    public static void Offer()
    {
        if (LUSave.notifyAsked || LUApp.Touring || !Available) return;
        LUSave.notifyAsked = true;
        LUSave.Save();
        if (Supported && Allowed) return;   // izin zaten var (yeniden kurulum vb.)
        LUApp.I.StartCoroutine(OfferSoon());
    }

    static IEnumerator OfferSoon()
    {
        yield return new WaitForSecondsRealtime(0.45f);
        while (LUApp.I.Card.Visible || LUApp.I.Gift.Visible) yield return null;
        LUApp.I.Card.Open(new LUCard.Page
        {
            title = LULoc.T("not.ask"), text = LULoc.T("not.ask.d"), guy = "sunum",
            button = LULoc.T("not.yes"), no = LULoc.T("not.no"),
            onNo = () => { LUSave.notifyOn = false; LUSave.Save(); },
        }, () => LUApp.I.StartCoroutine(Ask(ok =>
        {
            LUSave.notifyOn = ok; LUSave.Save();
            LUApp.I.Toast(LULoc.T(ok ? "not.thanks" : "not.denied"), 3f);
        })));
    }

    // ---------- Planlama ----------

    public struct Item { public int id; public DateTime at; public string title, text; }

    // simdi arka plana gecilse hangi bildirimler kurulur
    public static List<Item> Schedule(DateTime now)
    {
        var list = new List<Item>();
        var today = now.Date;
        int next = LUSave.giftCount % LUGiftData.Days;            // siradaki alinmamis hediye
        bool big = LUGiftData.IsBig(next);
        string gt = big ? "not.big" : "not.gift";
        if (LUGiftData.Available && now.Hour < Hour - 1) list.Add(Make(1, today.AddHours(Hour), gt));
        list.Add(Make(2, today.AddDays(1).AddHours(Hour), gt));
        list.Add(Make(3, today.AddDays(3).AddHours(Hour), "not.miss"));
        list.Add(Make(4, today.AddDays(7).AddHours(Hour), "not.miss2"));
        return list;
    }

    static Item Make(int id, DateTime at, string key) => new Item { id = id, at = at, title = LULoc.T(key), text = LULoc.T(key + ".d") };

    // oyun arka plana gecince / kapanirken
    public static void Plan()
    {
        try
        {
            Clear();
            if (!LUSave.notifyOn || !Allowed) { WriteLog(null); return; }
            var list = Schedule(DateTime.Now);
            WriteLog(list);
#if (UNITY_ANDROID || UNITY_IOS) && !UNITY_EDITOR
            foreach (var it in list)
            {
#if UNITY_ANDROID
                var n = new AndroidNotification(it.title, it.text, it.at) { SmallIcon = "lu_kucuk", LargeIcon = "lu_buyuk" };
                AndroidNotificationCenter.SendNotificationWithExplicitID(n, Channel, it.id);
#else
                NotificationCenter.ScheduleNotification(new Notification { Identifier = it.id, Title = it.title, Text = it.text, ShowInForeground = false },
                    new NotificationDateTimeSchedule(it.at));
#endif
            }
#endif
        }
        catch (Exception e) { Debug.LogWarning("Lokum Ustasi: bildirim planlanamadi: " + e.Message); }
    }

    // oyun acilinca: bekleyen ve ekranda duran bildirimler silinir
    public static void Clear()
    {
#if (UNITY_ANDROID || UNITY_IOS) && !UNITY_EDITOR
        try
        {
            Init();
            NotificationCenter.CancelAllScheduledNotifications();
            NotificationCenter.CancelAllDeliveredNotifications();
            NotificationCenter.ClearBadge();
        }
        catch (Exception e) { Debug.LogWarning("Lokum Ustasi: bildirimler temizlenemedi: " + e.Message); }
#endif
    }

    static void WriteLog(List<Item> list)
    {
#if UNITY_EDITOR
        var sb = new System.Text.StringBuilder(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " plan (acik: " + LUSave.notifyOn + ")\n");
        if (list != null) foreach (var it in list) sb.AppendLine(it.id + "  " + it.at.ToString("yyyy-MM-dd ddd HH:mm") + "  " + it.title + " | " + it.text);
        try { System.IO.File.WriteAllText(System.IO.Path.Combine(Application.dataPath, "../Build/bildirim_plan.txt"), sb.ToString()); } catch { }
#endif
    }
}
