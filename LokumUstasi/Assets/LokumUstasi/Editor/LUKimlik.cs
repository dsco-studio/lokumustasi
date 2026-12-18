using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;

// Uygulama kimligi: sirket ve urun adi, paket adlari, LU_ADMOB / LU_IAP tanimlari, yalniz iPhone, dikey ekran.
// Proje her yuklendiginde bakar, dogruysa dokunmaz.
// Sirket/urun adi degisince Editor'deki test kaydi (PlayerPrefs) baska yere duser; eski degerler
// Build/kayit_tasima.txt'ye yazilir ve yeni yerde kayit yoksa oradan geri konur.
[InitializeOnLoad]
public static class LUKimlik
{
    public const string Company = "D&S Co.", Product = "Lokum Ustası", Id = "com.dsco.lokumustasi";
    static readonly string[] Defines = { "LU_ADMOB", "LU_IAP", "LU_UGS" };

    static readonly string[] Ints = { "level", "coins", "stars", "tasks", "streak", "b0", "b1", "b2", "b3", "b4", "b5", "tips", "map",
        "giftDay", "giftN", "chest", "adDay", "adB", "adC", "sound", "vib", "analytics", "noAds", "master", "sinceAd" };
    static readonly string[] Floats = { "musicVol", "sfxVol" };
    static readonly string[] Strings = { "lang", "lastAd", "stamp" };
    static string CarryFile => Path.Combine(Application.dataPath, "../Build/kayit_tasima.txt");

    static LUKimlik() { EditorApplication.delayCall += Apply; }

    static void Apply()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        bool changed = false;
        if (PlayerSettings.productName != Product || PlayerSettings.companyName != Company)
        {
            CarryOut();
            PlayerSettings.companyName = Company;
            PlayerSettings.productName = Product;
            changed = true;
        }
        CarryIn();
        foreach (var nt in new[] { NamedBuildTarget.Android, NamedBuildTarget.iOS })
        {
            if (PlayerSettings.GetApplicationIdentifier(nt) != Id) { PlayerSettings.SetApplicationIdentifier(nt, Id); changed = true; }
            var set = new List<string>(PlayerSettings.GetScriptingDefineSymbols(nt).Split(';'));
            set.RemoveAll(string.IsNullOrEmpty);
            int n = set.Count;
            foreach (var d in Defines) if (!set.Contains(d)) set.Add(d);
            if (set.Count != n) { PlayerSettings.SetScriptingDefineSymbols(nt, string.Join(";", set)); changed = true; }
        }
        if (PlayerSettings.iOS.targetDevice != iOSTargetDevice.iPhoneOnly) { PlayerSettings.iOS.targetDevice = iOSTargetDevice.iPhoneOnly; changed = true; }
        if (PlayerSettings.defaultInterfaceOrientation != UIOrientation.Portrait) { PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait; changed = true; }
        if (changed) { AssetDatabase.SaveAssets(); Debug.Log("Lokum Ustasi: uygulama kimligi ayarlandi (" + Id + ")"); }
    }

    static void CarryOut()
    {
        if (!PlayerPrefs.HasKey("lu1_level")) return;
        var lines = new List<string>();
        var ic = System.Globalization.CultureInfo.InvariantCulture;
        foreach (var k in Ints) if (PlayerPrefs.HasKey("lu1_" + k)) lines.Add("i|" + k + "|" + PlayerPrefs.GetInt("lu1_" + k));
        foreach (var k in Floats) if (PlayerPrefs.HasKey("lu1_" + k)) lines.Add("f|" + k + "|" + PlayerPrefs.GetFloat("lu1_" + k).ToString(ic));
        foreach (var k in Strings) if (PlayerPrefs.HasKey("lu1_" + k)) lines.Add("s|" + k + "|" + PlayerPrefs.GetString("lu1_" + k));
        File.WriteAllLines(CarryFile, lines);
    }

    static void CarryIn()
    {
        if (PlayerPrefs.HasKey("lu1_level") || !File.Exists(CarryFile)) return;
        var ic = System.Globalization.CultureInfo.InvariantCulture;
        foreach (var line in File.ReadAllLines(CarryFile))
        {
            var p = line.Split('|');
            if (p.Length != 3) continue;
            if (p[0] == "i") PlayerPrefs.SetInt("lu1_" + p[1], int.Parse(p[2], ic));
            else if (p[0] == "f") PlayerPrefs.SetFloat("lu1_" + p[1], float.Parse(p[2], ic));
            else PlayerPrefs.SetString("lu1_" + p[1], p[2]);
        }
        PlayerPrefs.Save();
        Debug.Log("Lokum Ustasi: test kaydi yeni kimlige tasindi");
    }
}

// Telefondaki uygulama adi: Turkce cihazda "Lokum Ustası", digerlerinde "Delight Master" (oyun ici baslikla ayni).
// iOS tarafi LUiOSPostBuild'de.
public class LUAndroidName : UnityEditor.Android.IPostGenerateGradleAndroidProject
{
    public int callbackOrder => 1000;
    public const string NameTR = "Lokum Ustası", NameEN = "Delight Master";

    public void OnPostGenerateGradleAndroidProject(string path)
    {
        string root = Directory.GetParent(path).FullName;
        var rx = new System.Text.RegularExpressions.Regex("(<string name=\"app_name\"[^>]*>)[^<]*(</string>)");
        int n = 0;
        foreach (var f in Directory.GetFiles(root, "strings.xml", SearchOption.AllDirectories))
        {
            string u = f.Replace('\\', '/');
            if (u.Contains("/build/") || !u.EndsWith("/res/values/strings.xml")) continue;
            string t = File.ReadAllText(f);
            if (!rx.IsMatch(t)) continue;
            File.WriteAllText(f, rx.Replace(t, "${1}" + NameEN + "${2}"));
            string tr = Path.Combine(Directory.GetParent(Path.GetDirectoryName(f)).FullName, "values-tr");
            Directory.CreateDirectory(tr);
            File.WriteAllText(Path.Combine(tr, "strings.xml"),
                "<?xml version=\"1.0\" encoding=\"utf-8\"?>\n<resources>\n  <string name=\"app_name\">" + NameTR + "</string>\n</resources>\n");
            n++;
        }
        Debug.Log("Lokum Ustasi: uygulama adi iki dilde yazildi (" + n + " dosya)");
    }
}
