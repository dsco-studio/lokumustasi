#if UNITY_IOS
using System.IO;
using UnityEditor;
using UnityEditor.Callbacks;
using UnityEditor.iOS.Xcode;

// iOS derlemesinden sonra Xcode projesine kucuk ayarlar ekler.
// - AppTrackingTransparency.framework (ATT izni icin, zayif bagli).
// - ITSAppUsesNonExemptEncryption = false: Oyun ozel sifreleme kullanmiyor (sadece standart HTTPS).
//   Bu satir olmadan App Store Connect her yuklemede "sifreleme" sorusunu sorar ve TestFlight bekler.
public static class LUiOSPostBuild
{
    [PostProcessBuild(100)]
    public static void OnPostProcessBuild(BuildTarget target, string path)
    {
        if (target != BuildTarget.iOS) return;
        string plistPath = Path.Combine(path, "Info.plist");
        var plist = new PlistDocument();
        plist.ReadFromFile(plistPath);
        var root = plist.root;
        root.SetBoolean("ITSAppUsesNonExemptEncryption", false);
        // telefondaki ad: Turkce cihazda "Lokum Ustası", digerlerinde "Delight Master"
        root.SetString("CFBundleDisplayName", LUAndroidName.NameEN);
        root.SetString("CFBundleDevelopmentRegion", "en");
        var locs = root.CreateArray("CFBundleLocalizations");
        locs.AddString("en"); locs.AddString("tr");
        plist.WriteToFile(plistPath);
        WriteStrings(path, "en", LUAndroidName.NameEN, "This lets us show ads that are more relevant to you.");
        WriteStrings(path, "tr", LUAndroidName.NameTR, "Sana daha uygun reklamlar gösterebilmek için.");

        // ATT izni (Plugins/iOS/LUTracking.mm) icin AppTrackingTransparency cercevesi
        string projPath = PBXProject.GetPBXProjectPath(path);
        var proj = new PBXProject();
        proj.ReadFromFile(projPath);
        proj.AddFrameworkToProject(proj.GetUnityFrameworkTargetGuid(), "AppTrackingTransparency.framework", true);
        string main = proj.GetUnityMainTargetGuid();
        foreach (var l in new[] { "en", "tr" })
            proj.AddFileToBuild(main, proj.AddFolderReference(l + ".lproj", l + ".lproj", PBXSourceTree.Source));
        // Game Center (bulut kaydi icin oyuncu kimligi, Plugins/iOS/LUGameCenter.mm)
        proj.AddFrameworkToProject(proj.GetUnityFrameworkTargetGuid(), "GameKit.framework", false);
        proj.WriteToFile(projPath);
        var caps = new ProjectCapabilityManager(projPath, "Unity-iPhone/LokumUstasi.entitlements", null, main);
        caps.AddGameCenter();
        caps.WriteToFile();
    }

    static void WriteStrings(string path, string lang, string name, string att)
    {
        string dir = Path.Combine(path, lang + ".lproj");
        Directory.CreateDirectory(dir);
        File.WriteAllText(Path.Combine(dir, "InfoPlist.strings"),
            "CFBundleDisplayName = \"" + name + "\";\nNSUserTrackingUsageDescription = \"" + att + "\";\n", new System.Text.UTF8Encoding(false));
    }
}
#endif
