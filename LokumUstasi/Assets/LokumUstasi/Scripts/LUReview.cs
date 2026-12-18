using System.Collections;
using UnityEngine;

// Magaza puanlama penceresi (sistemin kendi penceresi: iOS SKStoreReviewController, Android Play In-App Review).
// Yalniz sakin bir anda sorulur: bolum kazanildiktan sonra haritaya donulunce, 20 / 60 / 150. bolum esiklerinde,
// her uygulama surumunde en fazla bir kez. Sistem pencereyi gostermeyebilir (kota) - bu normaldir.
public static class LUReview
{
    static readonly int[] Steps = { 20, 60, 150 };
    const string KStep = "lu1_revStep", KVer = "lu1_revVer";

    public static void AfterWin(int level)
    {
        int step = PlayerPrefs.GetInt(KStep, 0);
        if (step >= Steps.Length || level < Steps[step]) return;
        if (PlayerPrefs.GetString(KVer, "") == Application.version) return;
        LUApp.I.StartCoroutine(AskSoon(level));
    }

    static IEnumerator AskSoon(int level)
    {
        yield return new WaitForSecondsRealtime(1.6f);
        var a = LUApp.I;
        if (LUApp.Touring || a.Card.Visible || a.Dukkan.Visible || a.StartPanel.Visible || a.Gift.Visible || !a.Map.Visible) yield break;
        int step = 0;
        while (step < Steps.Length && level >= Steps[step]) step++;
        PlayerPrefs.SetInt(KStep, step);
        PlayerPrefs.SetString(KVer, Application.version);
        PlayerPrefs.Save();
        LUAnalytics.Event("review_prompt", "level", level);
        Request();
    }

    static void Request()
    {
#if UNITY_EDITOR
        LUApp.I.Toast("Puanlama penceresi (test)");
#elif UNITY_IOS
        UnityEngine.iOS.Device.RequestStoreReview();
#elif UNITY_ANDROID
        try
        {
            var activity = new AndroidJavaClass("com.unity3d.player.UnityPlayer").GetStatic<AndroidJavaObject>("currentActivity");
            var manager = new AndroidJavaClass("com.google.android.play.core.review.ReviewManagerFactory")
                .CallStatic<AndroidJavaObject>("create", activity);
            var task = manager.Call<AndroidJavaObject>("requestReviewFlow");
            task.Call<AndroidJavaObject>("addOnCompleteListener", new Done(t =>
            {
                if (!t.Call<bool>("isSuccessful")) return;
                var info = t.Call<AndroidJavaObject>("getResult");
                manager.Call<AndroidJavaObject>("launchReviewFlow", activity, info);
            }));
        }
        catch (System.Exception e) { Debug.LogWarning("Puanlama: " + e.Message); }
#endif
    }

#if UNITY_ANDROID && !UNITY_EDITOR
    class Done : AndroidJavaProxy
    {
        readonly System.Action<AndroidJavaObject> cb;
        public Done(System.Action<AndroidJavaObject> cb) : base("com.google.android.gms.tasks.OnCompleteListener") { this.cb = cb; }
        void onComplete(AndroidJavaObject task)
        {
            try { cb(task); } catch (System.Exception e) { Debug.LogWarning("Puanlama: " + e.Message); }
        }
    }
#endif
}
