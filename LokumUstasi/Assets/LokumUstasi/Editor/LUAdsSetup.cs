using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

// AdMob ayarlari ve Unity 6.6 Android manifest duzeltmeleri (Dedemin Deposu DDAdsSetup.cs'den uyarlandi).
// Kimlikler LUAds.AndroidAppId / LUAds.IosAppId'den gelir.
[InitializeOnLoad]
public static class LUAdsSetup
{
    const string AttText = "Sana daha uygun reklamlar gösterebilmek için. / To show you more relevant ads.";

    static LUAdsSetup()
    {
        EditorApplication.delayCall += () => Apply(false);
    }

    [MenuItem("Lokum Ustasi/Reklam kimliklerini uygula (AdMob)")]
    public static void ApplyMenu() => Apply(true);

    // GoogleMobileAdsSettings'e uygulama kimliklerini ve iOS izleme izni metnini yazar.
    // Eklentinin ayar sinifi "internal" oldugu icin SerializedObject ile yapilir.
    static void Apply(bool verbose)
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        var type = TypeCache.GetTypesDerivedFrom<ScriptableObject>()
            .FirstOrDefault(t => t.FullName == "GoogleMobileAds.Editor.GoogleMobileAdsSettings");
        if (type == null) { if (verbose) Debug.LogWarning("Lokum Ustasi: Google Mobile Ads paketi bulunamadi"); return; }
        Object inst = null;
        var load = type.GetMethod("LoadInstance", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic);
        if (load != null) inst = load.Invoke(null, null) as Object;
        if (inst == null)
        {
            var guid = AssetDatabase.FindAssets("t:GoogleMobileAdsSettings").FirstOrDefault();
            if (guid != null) inst = AssetDatabase.LoadAssetAtPath<Object>(AssetDatabase.GUIDToAssetPath(guid));
        }
        if (inst == null) { if (verbose) Debug.LogWarning("Lokum Ustasi: GoogleMobileAdsSettings bulunamadi"); return; }
        var so = new SerializedObject(inst);
        bool changed = false;
        changed |= Set(so, "adMobAndroidAppId", LUAds.AndroidAppId);
        changed |= Set(so, "adMobIOSAppId", LUAds.IosAppId);
        changed |= Set(so, "userTrackingUsageDescription", AttText, true);
        if (changed)
        {
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(inst);
            AssetDatabase.SaveAssets();
        }
        if (verbose || changed) Debug.Log("Lokum Ustasi: AdMob ayarlari uygulandi (Android " + LUAds.AndroidAppId + ", iOS " + LUAds.IosAppId + ")");
    }

    static bool Set(SerializedObject so, string field, string value, bool onlyIfEmpty = false)
    {
        var p = so.FindProperty(field);
        if (p == null || p.propertyType != SerializedPropertyType.String) return false;
        if (p.stringValue == value || (onlyIfEmpty && !string.IsNullOrEmpty(p.stringValue))) return false;
        p.stringValue = value;
        return true;
    }
}

// Unity 6.6'da AdMob eklentisinin manifest eklemesi AAB'ye girmiyor (APPLICATION_ID yok -> acilista cokme).
// Cozum: kendi androidlib'imiz; her Android derlemesinden once LUAds sabitinden yeniden yazilir.
public class LUAndroidManifest : IPreprocessBuildWithReport
{
    public int callbackOrder => 10;
    const string Dir = "Assets/Plugins/Android/LokumUstasiAyar.androidlib";

    // Google yedegi: yalniz oyun kaydi (PlayerPrefs) yedeklenir; reklam/olcum kimlikleri yeni telefona tasinmaz, 25 MB sinirina takilmaz.
    static void Yedek()
    {
        const string kayit = "<include domain=\"sharedpref\" path=\"com.dsco.lokumustasi.v2.playerprefs.xml\"/>", bas = "<?xml version=\"1.0\" encoding=\"utf-8\"?>\n";
        string d = Dir + "/res/xml"; System.IO.Directory.CreateDirectory(d);
        void Yaz(string ad, string t) { string p = d + "/" + ad; if (!System.IO.File.Exists(p) || System.IO.File.ReadAllText(p) != t) System.IO.File.WriteAllText(p, t); }
        Yaz("yedek_eski.xml", bas + "<full-backup-content>\n  " + kayit + "\n</full-backup-content>\n");
        Yaz("yedek_kurallari.xml", bas + "<data-extraction-rules>\n  <cloud-backup>\n    " + kayit + "\n  </cloud-backup>\n  <device-transfer>\n    " + kayit + "\n  </device-transfer>\n</data-extraction-rules>\n");
    }

    public void OnPreprocessBuild(BuildReport report)
    {
        if (report.summary.platform != BuildTarget.Android) return;
        System.IO.Directory.CreateDirectory(Dir);
        Yedek();
        string xml =
"<?xml version=\"1.0\" encoding=\"utf-8\"?>\n" +
"<!-- Lokum Ustasi: derleme oncesi Editor/LUAdsSetup.cs (LUAndroidManifest) tarafindan yazilir; elle degistirme. -->\n" +
"<manifest xmlns:android=\"http://schemas.android.com/apk/res/android\" package=\"com.dsco.lokumustasi.ayar\">\n" +
"  <application android:allowBackup=\"true\" android:fullBackupContent=\"@xml/yedek_eski\" android:dataExtractionRules=\"@xml/yedek_kurallari\">\n" +
"    <meta-data android:name=\"com.google.android.gms.ads.APPLICATION_ID\" android:value=\"" + LUAds.AndroidAppId + "\" />\n" +
LUOlcum.AndroidManifestMeta() +
"  </application>\n" +
"</manifest>\n";
        WriteIfChanged(Dir + "/AndroidManifest.xml", xml);
        WriteIfChanged(Dir + "/project.properties", "android.library=true\n");
        Debug.Log("Lokum Ustasi: Android manifest eklemesi yazildi (AdMob " + LUAds.AndroidAppId + ")");
    }

    static void WriteIfChanged(string path, string text)
    {
        if (!System.IO.File.Exists(path) || System.IO.File.ReadAllText(path) != text)
            System.IO.File.WriteAllText(path, text);
    }
}

// Google eklentisinin kendi androidlib'i Gradle projesine eski kimlikle kopyalanabiliyor ->
// "Colliding Attributes" hatasi. Gradle projesi uretildikten sonra tum APPLICATION_ID degerleri esitlenir.
public class LUAdMobGradleFix : UnityEditor.Android.IPostGenerateGradleAndroidProject
{
    public int callbackOrder => 999;

    public void OnPostGenerateGradleAndroidProject(string path)
    {
        string id = LUAds.AndroidAppId;
        var rx = new System.Text.RegularExpressions.Regex(
            "(android:name=\"com\\.google\\.android\\.gms\\.ads\\.APPLICATION_ID\"\\s+android:value=\")[^\"]*(\")");
        int n = 0;
        foreach (var f in System.IO.Directory.GetFiles(path, "AndroidManifest.xml", System.IO.SearchOption.AllDirectories))
        {
            if (f.Replace('\\', '/').Contains("/build/")) continue;
            string t = System.IO.File.ReadAllText(f);
            if (!t.Contains("gms.ads.APPLICATION_ID")) continue;
            string u = rx.Replace(t, "${1}" + id + "${2}");
            if (u != t) { System.IO.File.WriteAllText(f, u); n++; }
        }
        Debug.Log("Lokum Ustasi: Gradle manifestlerinde AdMob kimligi esitlendi (" + n + " dosya) -> " + id);
    }
}
