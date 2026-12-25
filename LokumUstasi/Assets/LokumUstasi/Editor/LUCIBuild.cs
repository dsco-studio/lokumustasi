using System;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

// 2.0: bulut derlemesi (GitHub Actions, .github/workflows/derle.yml).
//   Unity -batchmode -quit -projectPath LokumUstasi -buildTarget WebGL -executeMethod LUCIBuild.Run -ciHedef webgl
// Cikti: <depo>/build/<Hedef>. Android imzasi yalniz ortam degiskenlerinden okunur, proje ayarlarina YAZILMAZ. Bilgisayardaki derleme: LUBuild.
public static class LUCIBuild
{
    static string Arg(string ad) { var a = Environment.GetCommandLineArgs(); for (int i = 0; i < a.Length - 1; i++) if (a[i] == ad) return a[i + 1]; return null; }
    static string Env(string k) => Environment.GetEnvironmentVariable(k);
    static string[] Scenes => Array.ConvertAll(EditorBuildSettings.scenes, s => s.path);
    static string Kok => Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), "..", "build"));

    // gizli bilgi kopyalanirken eklenen bosluk/satir/tirnak/"base64," oneki, certutil basliklari ve base64url karakterlerine dayanikli cozum
    static byte[] Coz(string ham)
    {
        string t = ham.Trim().Trim('"', '\''); int v = t.IndexOf("base64,", StringComparison.Ordinal); if (v >= 0) t = t.Substring(v + 7);
        var sb = new StringBuilder(t.Length); foreach (var satir in t.Split('\n')) if (!satir.Contains("-----")) foreach (char c in satir) { char h = c == '-' ? '+' : c == '_' ? '/' : c; if ((h >= 'A' && h <= 'Z') || (h >= 'a' && h <= 'z') || (h >= '0' && h <= '9') || h == '+' || h == '/') sb.Append(h); }
        while (sb.Length % 4 != 0) sb.Append('='); return Convert.FromBase64String(sb.ToString());
    }

    public static void Run()
    {
        string hedef = (Arg("-ciHedef") ?? "webgl").ToLowerInvariant(); Debug.Log("LUCIBuild: hedef = " + hedef);
        Debug.Log("LUCIBuild: kurulum\n" + LUKurulum.Uygula());   // "HATA" satirlari yalniz bilgi: goruntusuz kipte golgelendirici denetimi yanilabilir, son sozu derleme soyler
        BuildReport rep;
        try { rep = hedef == "android" ? Android() : hedef == "ios" ? Ios() : WebGL(); }
        catch (Exception e) { Debug.LogError("LUCIBuild: istisna: " + e); EditorApplication.Exit(2); return; }
        var s = rep.summary; Debug.Log($"LUCIBuild: SONUC {s.result}  sure {s.totalTime}  hata {s.totalErrors}  uyari {s.totalWarnings}  boyut {s.totalSize / 1048576f:0.0} MB");
        foreach (var a in rep.steps) foreach (var m in a.messages) if (m.type == LogType.Error || m.type == LogType.Exception) Debug.LogError("LUCIBuild hata: " + m.content.Split('\n')[0]);
        EditorApplication.Exit(s.result == BuildResult.Succeeded ? 0 : 1);
    }

    static BuildReport Uret(string yol, BuildTarget t, BuildTargetGroup g) => BuildPipeline.BuildPlayer(new BuildPlayerOptions { scenes = Scenes, locationPathName = yol, target = t, targetGroup = g, options = BuildOptions.None });

    static BuildReport WebGL()
    {
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Disabled; PlayerSettings.WebGL.decompressionFallback = false; PlayerSettings.WebGL.dataCaching = false; PlayerSettings.WebGL.exceptionSupport = WebGLExceptionSupport.ExplicitlyThrownExceptionsOnly;
        PlayerSettings.SetManagedStrippingLevel(NamedBuildTarget.WebGL, ManagedStrippingLevel.Low); if (Env("WEBGL_DOKU") == "astc") EditorUserBuildSettings.webGLBuildSubtarget = WebGLTextureSubtarget.ASTC;
        string d = Path.Combine(Kok, "WebGL"); Directory.CreateDirectory(d); return Uret(d, BuildTarget.WebGL, BuildTargetGroup.WebGL);
    }

    static BuildReport Android()
    {
        var nt = NamedBuildTarget.Android; PlayerSettings.SetApplicationIdentifier(nt, LUBuild.AndroidId); PlayerSettings.SetScriptingBackend(nt, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARMv7 | AndroidArchitecture.ARM64; PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26; PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevelAuto;
        PlayerSettings.SetManagedStrippingLevel(nt, ManagedStrippingLevel.Low); PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait; EditorUserBuildSettings.buildAppBundle = true;
        if (int.TryParse(Env("ANDROID_VERSION_CODE"), out var kod) && kod > 0) PlayerSettings.Android.bundleVersionCode = kod;
        string b64 = Env("ANDROID_KEYSTORE_BASE64"), ks = null;
        if (!string.IsNullOrEmpty(b64))
        {
            ks = Path.GetFullPath("dd-upload.keystore"); File.WriteAllBytes(ks, Coz(b64));   // Unity 6.6 proje disindaki anahtar yolunu bulamiyor; *.keystore git'te yok sayilir
            PlayerSettings.Android.useCustomKeystore = true; PlayerSettings.Android.keystoreName = "dd-upload.keystore"; PlayerSettings.Android.keystorePass = Env("ANDROID_KEYSTORE_PASS"); PlayerSettings.Android.keyaliasName = Env("ANDROID_KEYALIAS_NAME");
            string kp = Env("ANDROID_KEYALIAS_PASS"); PlayerSettings.Android.keyaliasPass = string.IsNullOrEmpty(kp) ? Env("ANDROID_KEYSTORE_PASS") : kp;
        }
        else { Debug.LogWarning("LUCIBuild: imza anahtari yok -> imzasiz deneme derlemesi (Play'e yuklenemez)"); PlayerSettings.Android.useCustomKeystore = false; }
        string d = Path.Combine(Kok, "Android"); Directory.CreateDirectory(d);
        try { return Uret(Path.Combine(d, $"LokumUstasi-{PlayerSettings.bundleVersion}-{PlayerSettings.Android.bundleVersionCode}.aab"), BuildTarget.Android, BuildTargetGroup.Android); }
        finally { PlayerSettings.Android.keystorePass = ""; PlayerSettings.Android.keyaliasPass = ""; if (ks != null && File.Exists(ks)) File.Delete(ks); }
    }

    static BuildReport Ios()
    {
        var nt = NamedBuildTarget.iOS; PlayerSettings.SetScriptingBackend(nt, ScriptingImplementation.IL2CPP); PlayerSettings.SetManagedStrippingLevel(nt, ManagedStrippingLevel.Low);
        PlayerSettings.iOS.sdkVersion = iOSSdkVersion.DeviceSDK; PlayerSettings.iOS.appleEnableAutomaticSigning = true; PlayerSettings.iOS.appleDeveloperTeamID = LUBuild.TeamId; PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
        PlayerSettings.iOS.targetDevice = iOSTargetDevice.iPhoneOnly; string bn = Env("IOS_BUILD_NUMBER"); if (!string.IsNullOrEmpty(bn)) PlayerSettings.iOS.buildNumber = bn;
        string d = Path.Combine(Kok, "iOS"); Directory.CreateDirectory(d); return Uret(d, BuildTarget.iOS, BuildTargetGroup.iOS);
    }
}
