using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.Callbacks;
using UnityEngine;

// 2.0.1: reklam olcumu (Firebase Analytics + Facebook Core) yapilandirmasi.
// Bagimliliklar: Editor/LUOlcumDependencies.xml (EDM). Baslatma: Plugins/iOS/LUOlcum.mm (iOS);
// Android'de iki SDK da kendi ContentProvider'i ile otomatik baslar (kimlikler res/values'tan okunur).
public static class LUOlcum
{
    public const string Dir = "Assets/LokumUstasi/Editor/Olcum";
    public static string IosPlist => Dir + "/GoogleService-Info.plist";
    public static string AndroidJson => Dir + "/google-services.json";

    [System.Serializable] class PInfo { public string project_number; public string project_id; public string storage_bucket; }
    [System.Serializable] class AInfo { public string package_name; }
    [System.Serializable] class CInfo { public string mobilesdk_app_id; public AInfo android_client_info; }
    [System.Serializable] class Key { public string current_key; }
    [System.Serializable] class Client { public CInfo client_info; public Key[] api_key; }
    [System.Serializable] class GS { public PInfo project_info; public Client[] client; }

    static string X(string s) => System.Security.SecurityElement.Escape(s ?? "");

    // google-services.json -> Firebase'in okudugu Android kaynaklari (google-services eklentisinin yaptigi is)
    public static string AndroidValuesXml(string package)
    {
        var sb = new System.Text.StringBuilder();
        sb.Append("<?xml version=\"1.0\" encoding=\"utf-8\"?>\n<!-- Editor/LUOlcum.cs tarafindan uretilir; elle degistirme. -->\n<resources>\n");
        if (File.Exists(AndroidJson))
        {
            var gs = JsonUtility.FromJson<GS>(File.ReadAllText(AndroidJson));
            Client c = null;
            if (gs != null && gs.client != null)
                foreach (var k in gs.client)
                    if (k?.client_info?.android_client_info?.package_name == package) { c = k; break; }
            if (c != null)
            {
                sb.Append("  <string name=\"google_app_id\" translatable=\"false\">" + X(c.client_info.mobilesdk_app_id) + "</string>\n");
                sb.Append("  <string name=\"gcm_defaultSenderId\" translatable=\"false\">" + X(gs.project_info.project_number) + "</string>\n");
                sb.Append("  <string name=\"project_id\" translatable=\"false\">" + X(gs.project_info.project_id) + "</string>\n");
                if (!string.IsNullOrEmpty(gs.project_info.storage_bucket))
                    sb.Append("  <string name=\"google_storage_bucket\" translatable=\"false\">" + X(gs.project_info.storage_bucket) + "</string>\n");
                if (c.api_key != null && c.api_key.Length > 0)
                {
                    sb.Append("  <string name=\"google_api_key\" translatable=\"false\">" + X(c.api_key[0].current_key) + "</string>\n");
                    sb.Append("  <string name=\"google_crash_reporting_api_key\" translatable=\"false\">" + X(c.api_key[0].current_key) + "</string>\n");
                }
                Debug.Log("Lokum Ustasi: Firebase Android kaynaklari yazildi (" + gs.project_info.project_id + ")");
            }
            else Debug.LogWarning("Lokum Ustasi: google-services.json icinde " + package + " yok; Firebase Android baslamayacak.");
        }
        else Debug.LogWarning("Lokum Ustasi: " + AndroidJson + " yok; Firebase Android baslamayacak.");
        if (LUOlcumAyar.FacebookVar)
        {
            sb.Append("  <string name=\"facebook_app_id\" translatable=\"false\">" + X(LUOlcumAyar.FacebookAppId) + "</string>\n");
            sb.Append("  <string name=\"facebook_client_token\" translatable=\"false\">" + X(LUOlcumAyar.FacebookClientToken) + "</string>\n");
        }
        // Crashlytics: Gradle eklentisi kullanilmadigi icin derleme kimligi elle verilir (Unity'nin Firebase paketi de boyle yapar)
        sb.Append("  <string name=\"com.google.firebase.crashlytics.mapping_file_id\" translatable=\"false\">00000000000000000000000000000000</string>\n");
        sb.Append("  <string name=\"com.google.firebase.crashlytics.unity_version\" translatable=\"false\">" + X(Application.unityVersion) + "</string>\n");
        sb.Append("</resources>\n");
        return sb.ToString();
    }

    // Manifest'e eklenecek Facebook satirlari (LUAndroidManifest kullanir)
    public static string AndroidManifestMeta()
    {
        if (!LUOlcumAyar.FacebookVar) return "";
        return
"    <meta-data android:name=\"com.facebook.sdk.ApplicationId\" android:value=\"@string/facebook_app_id\" />\n" +
"    <meta-data android:name=\"com.facebook.sdk.ClientToken\" android:value=\"@string/facebook_client_token\" />\n" +
"    <meta-data android:name=\"com.facebook.sdk.AutoLogAppEventsEnabled\" android:value=\"true\" />\n" +
"    <meta-data android:name=\"com.facebook.sdk.AdvertiserIDCollectionEnabled\" android:value=\"true\" />\n";
    }
}

public class LUOlcumAndroid : IPreprocessBuildWithReport
{
    public int callbackOrder => 11;
    public void OnPreprocessBuild(BuildReport report)
    {
        if (report.summary.platform != BuildTarget.Android) return;
        string res = "Assets/Plugins/Android/LokumUstasiAyar.androidlib/res/values";
        Directory.CreateDirectory(res);
        string xml = LUOlcum.AndroidValuesXml(PlayerSettings.GetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.Android));
        string p = res + "/lu_olcum.xml";
        if (!File.Exists(p) || File.ReadAllText(p) != xml) File.WriteAllText(p, xml);
    }
}

#if UNITY_IOS
public static class LUOlcumIos
{
    // EDM Podfile'da FB pod'unu yalnizca UnityFramework hedefine koyuyor; FBSDK dinamik cerceveleri uygulamaya
    // gomulmezse uygulama acilista coker (Cay 2.0.1 build 10). Ana hedefe de ekle.
    [PostProcessBuild(999)]
    public static void PodfileUnityIphone(BuildTarget target, string path)
    {
        if (target != BuildTarget.iOS) return;
        var p = Path.Combine(path, "Podfile");
        if (!File.Exists(p)) return;
        var s = File.ReadAllText(p);
        if (!s.Contains("FBSDKCoreKit") || s.Contains("target 'Unity-iPhone'")) return;
        string block = "target 'Unity-iPhone' do\n  pod 'FBSDKCoreKit', '~> 18.0'\nend\n";
        int i = s.IndexOf("use_frameworks!");
        s = i >= 0 ? s.Insert(i, block) : s + block;
        File.WriteAllText(p, s);
        Debug.Log("Lokum Ustasi: Podfile'a Unity-iPhone hedefi (FBSDKCoreKit) eklendi");
    }

    [PostProcessBuild(110)]
    public static void OnPostBuild(BuildTarget target, string path)
    {
        if (target != BuildTarget.iOS) return;
        var plistPath = Path.Combine(path, "Info.plist");
        var plist = new UnityEditor.iOS.Xcode.PlistDocument();
        plist.ReadFromFile(plistPath);
        var root = plist.root;
        if (LUOlcumAyar.FacebookVar)
        {
            root.SetString("FacebookAppID", LUOlcumAyar.FacebookAppId);
            root.SetString("FacebookClientToken", LUOlcumAyar.FacebookClientToken);
            root.SetString("FacebookDisplayName", "Lokum Ustası");
            root.SetBoolean("FacebookAutoLogAppEventsEnabled", true);
            root.SetBoolean("FacebookAdvertiserIDCollectionEnabled", true);
            // Facebook SDK URL semasi (fb<kimlik>) ve sorgu semalari
            var types = root.values.ContainsKey("CFBundleURLTypes") ? root["CFBundleURLTypes"].AsArray() : root.CreateArray("CFBundleURLTypes");
            var d = types.AddDict(); d.CreateArray("CFBundleURLSchemes").AddString("fb" + LUOlcumAyar.FacebookAppId);
        }
        // SKAdNetwork: Meta'nin iki kimligi (Google'inkiler AdMob eklentisinden gelir)
        var sk = root.values.ContainsKey("SKAdNetworkItems") ? root["SKAdNetworkItems"].AsArray() : root.CreateArray("SKAdNetworkItems");
        var have = new System.Collections.Generic.HashSet<string>();
        foreach (var v in sk.values) { var dd = v.AsDict(); if (dd.values.ContainsKey("SKAdNetworkIdentifier")) have.Add(dd["SKAdNetworkIdentifier"].AsString().ToLowerInvariant()); }
        foreach (var id in new[] { "v9wttpbfk9.skadnetwork", "n38lu8286q.skadnetwork", "cstr6suwn9.skadnetwork" })
            if (!have.Contains(id)) sk.AddDict().SetString("SKAdNetworkIdentifier", id);
        plist.WriteToFile(plistPath);

        string projPath = UnityEditor.iOS.Xcode.PBXProject.GetPBXProjectPath(path);
        var proj = new UnityEditor.iOS.Xcode.PBXProject();
        proj.ReadFromFile(projPath);
        string main = proj.GetUnityMainTargetGuid(), fw = proj.GetUnityFrameworkTargetGuid();
        if (File.Exists(LUOlcum.IosPlist))
        {
            File.Copy(LUOlcum.IosPlist, Path.Combine(path, "GoogleService-Info.plist"), true);
            string g = proj.AddFile("GoogleService-Info.plist", "GoogleService-Info.plist", UnityEditor.iOS.Xcode.PBXSourceTree.Source);
            proj.AddFileToBuild(main, g);
            Debug.Log("Lokum Ustasi: GoogleService-Info.plist Xcode projesine eklendi");
        }
        else Debug.LogWarning("Lokum Ustasi: " + LUOlcum.IosPlist + " yok; Firebase iOS baslamayacak.");
        // Facebook SDK'nin Swift parcalari icin
        proj.SetBuildProperty(main, "ALWAYS_EMBED_SWIFT_STANDARD_LIBRARIES", "YES");
        proj.SetBuildProperty(fw, "ALWAYS_EMBED_SWIFT_STANDARD_LIBRARIES", "NO");
        proj.AddBuildProperty(fw, "LD_RUNPATH_SEARCH_PATHS", "/usr/lib/swift");
        proj.SetBuildProperty(fw, "CLANG_ENABLE_MODULES", "YES");
        proj.WriteToFile(projPath);
    }
}
#endif
