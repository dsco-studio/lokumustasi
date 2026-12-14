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
        plist.WriteToFile(plistPath);

        // ATT izni (Plugins/iOS/LUTracking.mm) icin AppTrackingTransparency cercevesi
        string projPath = PBXProject.GetPBXProjectPath(path);
        var proj = new PBXProject();
        proj.ReadFromFile(projPath);
        proj.AddFrameworkToProject(proj.GetUnityFrameworkTargetGuid(), "AppTrackingTransparency.framework", true);
        proj.WriteToFile(projPath);
    }
}
#endif
