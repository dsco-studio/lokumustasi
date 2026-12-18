#if UNITY_EDITOR
using System.IO;
using Unity.Notifications;
using UnityEditor;
using UnityEngine;

// Bildirim paketinin proje ayarlari: Android'de beyaz siluet kucuk simge + buyuk simge, telefon yeniden baslayinca
// bildirimler korunur, tam zamanli alarm izni ISTENMEZ (Play kisitliyor); iOS'ta izin acilista SORULMAZ (LUNotify.Offer sorar).
[InitializeOnLoad]
public static class LUNotifySetup
{
    const string Dir = "Assets/LokumUstasi/Bildirim/";
    static LUNotifySetup() { EditorApplication.delayCall += Apply; }

    [MenuItem("Lokum Ustasi/Bildirim ayarlarını uygula")]
    static void Apply()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        foreach (var n in new[] { "lu_kucuk", "lu_buyuk" })
        {
            var ti = AssetImporter.GetAtPath(Dir + n + ".png") as TextureImporter;
            if (ti == null) return;
            if (!ti.isReadable || ti.textureType != TextureImporterType.Default || ti.mipmapEnabled || ti.textureCompression != TextureImporterCompression.Uncompressed)
            {
                ti.textureType = TextureImporterType.Default; ti.isReadable = true; ti.mipmapEnabled = false;
                ti.alphaIsTransparency = true; ti.npotScale = TextureImporterNPOTScale.None;
                ti.textureCompression = TextureImporterCompression.Uncompressed;
                ti.SaveAndReimport();
            }
        }
        if (NotificationSettings.iOSSettings.RequestAuthorizationOnAppLaunch) NotificationSettings.iOSSettings.RequestAuthorizationOnAppLaunch = false;
        if (NotificationSettings.iOSSettings.AddRemoteNotificationCapability) NotificationSettings.iOSSettings.AddRemoteNotificationCapability = false;
        if (!NotificationSettings.AndroidSettings.RescheduleOnDeviceRestart) NotificationSettings.AndroidSettings.RescheduleOnDeviceRestart = true;
        if ((int)NotificationSettings.AndroidSettings.ExactSchedulingOption != 0) NotificationSettings.AndroidSettings.ExactSchedulingOption = 0;
        string f = "ProjectSettings/NotificationsSettings.asset";
        if (!File.Exists(f) || !File.ReadAllText(f).Contains("lu_kucuk"))
        {
            NotificationSettings.AndroidSettings.ClearDrawableResources();
            NotificationSettings.AndroidSettings.AddDrawableResource("lu_kucuk", AssetDatabase.LoadAssetAtPath<Texture2D>(Dir + "lu_kucuk.png"), NotificationIconType.Small);
            NotificationSettings.AndroidSettings.AddDrawableResource("lu_buyuk", AssetDatabase.LoadAssetAtPath<Texture2D>(Dir + "lu_buyuk.png"), NotificationIconType.Large);
            Debug.Log("Lokum Ustasi: bildirim simgeleri ayarlandi");
        }
    }
}
#endif
