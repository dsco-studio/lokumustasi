using System;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

// Yayin derlemeleri (Cay Ocagi COBuild.cs'den uyarlandi).
//  - Menu: "Lokum Ustasi/Android AAB üret (Google Play)", "iOS Xcode projesi üret (TestFlight)", "Derleme desteğini kontrol et"
//  - Deneme: "Lokum Ustasi/WebGL derle (tek tik)" -> C:\LokumUstasi\Build\WebGL (index.html); telefon tarayicisi icin ASTC secenegi
//  - Istek dosyasi: proje kokunde Build/istek.txt ("kontrol", "webgl", "webgl astc", "android" ya da "ios"); editor 2 sn'de bir bakar,
//    isi yapar, sonucu Build/durum.txt'ye yazar (bilgisayar kontrolu ile menu tiklamadan derlemek icin).
//  - Surum kodlari: Build/android_build.txt ve Build/ios_build.txt (varsa). Her magaza yuklemesinde 1 artir.
// Imzalama anahtari ve sifreler REPO DISINDA: C:\LokumUstasi\gizli\keystore.txt (anahtar=deger satirlari:
// keystore, alias, storepass, keypass). Sifreler proje ayarlarina KAYDEDILMEZ.
[InitializeOnLoad]
public static class LUBuild
{
    public const string AndroidId = "com.dsco.lokumustasi";
    public const string TeamId = "CCC3VNUUXP";
    const string SecretFile = "C:/LokumUstasi/gizli/keystore.txt";
    const string OutDir = "C:/LokumUstasi/Build";
    public const string IosOut = "C:/LokumUstasi/Build/iOS";
    static double next;

    static LUBuild()
    {
        EditorApplication.update += Poll;
    }

    static string ReqPath => Path.Combine(Directory.GetCurrentDirectory(), "Build/istek.txt");
    static string StatusPath => Path.Combine(Directory.GetCurrentDirectory(), "Build/durum.txt");

    static void Poll()
    {
        if (EditorApplication.timeSinceStartup < next) return;
        next = EditorApplication.timeSinceStartup + 2.0;
        if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling || EditorApplication.isUpdating) return;
        if (!File.Exists(ReqPath)) return;
        string req;
        try { req = File.ReadAllText(ReqPath).Trim().ToLowerInvariant(); File.Delete(ReqPath); }
        catch (Exception) { return; }
        EditorApplication.delayCall += () =>
        {
            if (req.StartsWith("webgl")) WebGL(req.Contains("astc"));
            else if (req.StartsWith("android")) BuildAndroid();
            else if (req.StartsWith("ios")) BuildIOS();
            else Check();
        };
    }

    internal static void Status(string s)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(StatusPath));
        File.WriteAllText(StatusPath, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\n" + s + "\n", Encoding.UTF8);
        Debug.Log("Lokum Ustasi derleme: " + s);
    }

    [MenuItem("Lokum Ustasi/Derleme desteğini kontrol et")]
    public static void Check()
    {
        var sb = new StringBuilder();
        sb.AppendLine("Unity " + Application.unityVersion);
        sb.AppendLine("Android destegi: " + (BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Android, BuildTarget.Android) ? "VAR" : "YOK"));
        sb.AppendLine("iOS destegi: " + (BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.iOS, BuildTarget.iOS) ? "VAR" : "YOK"));
        sb.AppendLine("Aktif hedef: " + EditorUserBuildSettings.activeBuildTarget);
        sb.AppendLine("Anahtar dosyasi: " + (File.Exists(SecretFile) ? "VAR" : "YOK"));
        sb.AppendLine("Paket adi (Android): " + PlayerSettings.GetApplicationIdentifier(NamedBuildTarget.Android));
        sb.AppendLine("Paket adi (iOS): " + PlayerSettings.GetApplicationIdentifier(NamedBuildTarget.iOS));
        sb.AppendLine("Tanimlar (Android): " + PlayerSettings.GetScriptingDefineSymbols(NamedBuildTarget.Android));
        sb.AppendLine("Tanimlar (iOS): " + PlayerSettings.GetScriptingDefineSymbols(NamedBuildTarget.iOS));
        sb.AppendLine("Surum: " + PlayerSettings.bundleVersion + " (Android " + PlayerSettings.Android.bundleVersionCode + ", iOS " + PlayerSettings.iOS.buildNumber + ")");
        Status(sb.ToString());
    }

    static bool LoadSecrets(out string keystore, out string alias, out string storePass, out string keyPass)
    {
        keystore = alias = storePass = keyPass = null;
        if (!File.Exists(SecretFile)) return false;
        foreach (var line in File.ReadAllLines(SecretFile))
        {
            int i = line.IndexOf('=');
            if (i <= 0) continue;
            string k = line.Substring(0, i).Trim(), v = line.Substring(i + 1).Trim();
            if (k == "keystore") keystore = v;
            else if (k == "alias") alias = v;
            else if (k == "storepass") storePass = v;
            else if (k == "keypass") keyPass = v;
        }
        return !string.IsNullOrEmpty(keystore) && File.Exists(keystore) && !string.IsNullOrEmpty(alias) && !string.IsNullOrEmpty(storePass);
    }

    static string[] Scenes() => Array.ConvertAll(EditorBuildSettings.scenes, s => s.path);

    static string Report(BuildReport rep, Func<string> okLine)
    {
        var sum = rep.summary;
        var sb = new StringBuilder();
        sb.AppendLine("SONUC: " + sum.result + "  sure: " + sum.totalTime + "  hata: " + sum.totalErrors + "  uyari: " + sum.totalWarnings);
        if (sum.result == BuildResult.Succeeded) sb.AppendLine(okLine());
        foreach (var step in rep.steps)
            foreach (var m in step.messages)
                if (m.type == LogType.Error || m.type == LogType.Exception)
                    sb.AppendLine("- " + m.content.Split('\n')[0]);
        return sb.ToString();
    }


    // ---- deneme derlemesi: tarayicida acilir, magaza ve reklam kodu yoktur (tanimlar yalniz Android/iOS'ta) ----
    [MenuItem("Lokum Ustasi/WebGL derle (tek tik)", false, 0)] public static void WebGLMenu() => WebGL(false);
    [MenuItem("Lokum Ustasi/WebGL derle (telefon tarayicisi, ASTC)", false, 1)] public static void WebGLTelefon() => WebGL(true);
    // komut satiri: Unity -batchmode -quit -projectPath C:\LokumUstasi\LokumUstasi -buildTarget WebGL -executeMethod LUBuild.WebGLKomut [-astc]
    public static void WebGLKomut() { bool ok = WebGL(Array.IndexOf(Environment.GetCommandLineArgs(), "-astc") >= 0); if (Application.isBatchMode && !ok) EditorApplication.Exit(1); }
    static bool WebGL(bool astc)
    {
        if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.WebGL, BuildTarget.WebGL)) { Status("HATA: Unity'de WebGL Build Support modulu kurulu degil."); return false; }
        string sorun = LUKurulum.Uygula(); if (sorun.Contains("HATA")) { Status("WebGL derlenmedi, once su sorunlar:\n" + sorun); return false; }
        Status("WebGL derlemesi basladi (ilk seferde dokular yeniden ice aktarilir, 10-40 dakika surebilir)...");
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Disabled; PlayerSettings.WebGL.decompressionFallback = false; PlayerSettings.WebGL.dataCaching = false; PlayerSettings.WebGL.exceptionSupport = WebGLExceptionSupport.ExplicitlyThrownExceptionsOnly;
        PlayerSettings.SetManagedStrippingLevel(NamedBuildTarget.WebGL, ManagedStrippingLevel.Low); EditorUserBuildSettings.webGLBuildSubtarget = astc ? WebGLTextureSubtarget.ASTC : WebGLTextureSubtarget.Generic;
        string dir = (Directory.Exists("C:/LokumUstasi") ? OutDir : Path.Combine(Directory.GetCurrentDirectory(), "Build")) + (astc ? "/WebGL_telefon" : "/WebGL"); Directory.CreateDirectory(dir);
        BuildReport rep;
        try { rep = BuildPipeline.BuildPlayer(new BuildPlayerOptions { scenes = Scenes(), locationPathName = dir, target = BuildTarget.WebGL, targetGroup = BuildTargetGroup.WebGL, options = BuildOptions.None }); }
        catch (Exception e) { Status("HATA (istisna): " + e.Message); return false; }
        Status(Report(rep, () => "KLASOR: " + dir + "  (index.html; dosyadan degil bir sunucudan acilir)")); return rep.summary.result == BuildResult.Succeeded;
    }

    [MenuItem("Lokum Ustasi/Android AAB üret (Google Play)")]
    public static void BuildAndroid()
    {
        if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Android, BuildTarget.Android))
        {
            Status("HATA: Unity'de Android Build Support modulu kurulu degil.");
            return;
        }
        if (!LoadSecrets(out var ks, out var alias, out var sp, out var kp))
        {
            Status("HATA: imzalama anahtari ya da sifresi bulunamadi: " + SecretFile);
            return;
        }
        Status("Android derlemesi basladi...");

        // Google Play gereksinimleri: IL2CPP + 64 bit, AAB, en yuksek hedef API
        var nt = NamedBuildTarget.Android;
        PlayerSettings.SetApplicationIdentifier(nt, AndroidId);
        PlayerSettings.SetScriptingBackend(nt, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;   // EDM armeabi-v7a kutuphanelerini disliyor
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
        PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevelAuto;
        PlayerSettings.SetManagedStrippingLevel(nt, ManagedStrippingLevel.Low);
        PlayerSettings.Android.useCustomKeystore = true;
        PlayerSettings.Android.keystoreName = ks;
        PlayerSettings.Android.keystorePass = sp;
        PlayerSettings.Android.keyaliasName = alias;
        PlayerSettings.Android.keyaliasPass = string.IsNullOrEmpty(kp) ? sp : kp;
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
        EditorUserBuildSettings.buildAppBundle = true;

        string vcFile = Path.Combine(Directory.GetCurrentDirectory(), "Build/android_build.txt");
        if (File.Exists(vcFile) && int.TryParse(File.ReadAllText(vcFile).Trim(), out var vc)) PlayerSettings.Android.bundleVersionCode = vc;
        Directory.CreateDirectory(OutDir);
        string file = $"{OutDir}/LokumUstasi-{PlayerSettings.bundleVersion}-{PlayerSettings.Android.bundleVersionCode}.aab";
        var opts = new BuildPlayerOptions
        {
            scenes = Scenes(),
            locationPathName = file,
            target = BuildTarget.Android,
            targetGroup = BuildTargetGroup.Android,
            options = BuildOptions.None,
        };
        // Android Resolver'i elle cagirmiyoruz (Cay Ocagi'nda ResolveSync kilitlendi); EDM derlemede kendisi cozer.
        BuildReport rep;
        try { rep = BuildPipeline.BuildPlayer(opts); }
        catch (Exception e) { Status("HATA (istisna): " + e.Message); return; }
        finally
        {
            // sifreler proje ayarlarina kaydedilmesin
            PlayerSettings.Android.keystorePass = "";
            PlayerSettings.Android.keyaliasPass = "";
        }
        Status(Report(rep, () => "DOSYA: " + file + "  (" + (new FileInfo(file).Length / (1024f * 1024f)).ToString("0.0") + " MB)"));
    }

    // iOS -> Xcode projesi (Mac yok; derleme/imza/TestFlight GitHub Actions bulut Mac'inde, depo dsco-studio/lokumustasi-ios).
    // Aktif hedef iOS degilse once gecer (domain reload sonrasi UNITY_IOS ile post-build derlensin), istegi yeniden yazar.
    [MenuItem("Lokum Ustasi/iOS Xcode projesi üret (TestFlight)")]
    public static void BuildIOS()
    {
        if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.iOS, BuildTarget.iOS))
        {
            Status("HATA: Unity'de iOS Build Support modulu kurulu degil.");
            return;
        }
        if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.iOS)
        {
            Status("Hedef iOS'a geciliyor (yeniden ice aktarma birkac dakika surebilir)...");
            File.WriteAllText(ReqPath, "ios");
            EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.iOS, BuildTarget.iOS);
            return;
        }
#if !UNITY_IOS
        // Hedef iOS ama editor kodu henuz iOS icin derlenmedi: #if UNITY_IOS post-build'ler (AdMob PListProcessor,
        // EDM Podfile, LUiOSPostBuild) CALISMAZ ve Info.plist/Podfile eksik kalir (11 Ara build 3 hatasi). Derleme bitince tekrar dene.
        Status("iOS icin betik derlemesi bekleniyor, istek yeniden yazildi...");
        File.WriteAllText(ReqPath, "ios");
        UnityEditor.Compilation.CompilationPipeline.RequestScriptCompilation();
        return;
#else
        Status("iOS (Xcode) derlemesi basladi...");
        var nt = NamedBuildTarget.iOS;
        PlayerSettings.SetScriptingBackend(nt, ScriptingImplementation.IL2CPP);
        PlayerSettings.SetManagedStrippingLevel(nt, ManagedStrippingLevel.Low);
        PlayerSettings.iOS.sdkVersion = iOSSdkVersion.DeviceSDK;
        PlayerSettings.iOS.appleEnableAutomaticSigning = true;
        PlayerSettings.iOS.appleDeveloperTeamID = TeamId;
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
        PlayerSettings.iOS.targetDevice = iOSTargetDevice.iPhoneOnly;   // ilk surum yalniz iPhone (Cay Ocagi gibi)
        string bnFile = Path.Combine(Directory.GetCurrentDirectory(), "Build/ios_build.txt");
        if (File.Exists(bnFile)) { var bn = File.ReadAllText(bnFile).Trim(); if (bn.Length > 0) PlayerSettings.iOS.buildNumber = bn; }

        var opts = new BuildPlayerOptions
        {
            scenes = Scenes(),
            locationPathName = IosOut,
            target = BuildTarget.iOS,
            targetGroup = BuildTargetGroup.iOS,
            options = BuildOptions.None,
        };
        BuildReport rep;
        try { rep = BuildPipeline.BuildPlayer(opts); }
        catch (Exception e) { Status("HATA (istisna): " + e.Message); return; }
        string check = rep.summary.result == BuildResult.Succeeded ? CheckXcode() : "";
        Status(Report(rep, () => "KLASOR: " + IosOut + "  surum " + PlayerSettings.bundleVersion + " (" + PlayerSettings.iOS.buildNumber + ")") + check);
#endif
    }

    // Xcode cikti denetimi: post-build'ler calismis mi? Eksik varsa TestFlight'a GONDERME.
    static string CheckXcode()
    {
        var sb = new StringBuilder("\nXCODE DENETIMI:\n");
        string plist = File.Exists(IosOut + "/Info.plist") ? File.ReadAllText(IosOut + "/Info.plist") : "";
        string pod = File.Exists(IosOut + "/Podfile") ? File.ReadAllText(IosOut + "/Podfile") : "";
        bool ok = true;
        void C(string name, bool v) { sb.AppendLine((v ? "  TAMAM  " : "  EKSIK  ") + name); ok &= v; }
        C("GADApplicationIdentifier (AdMob iOS kimligi)", plist.Contains("GADApplicationIdentifier") && plist.Contains(LUAds.IosAppId));
        C("ITSAppUsesNonExemptEncryption (sifreleme beyani)", plist.Contains("ITSAppUsesNonExemptEncryption"));
        C("NSUserTrackingUsageDescription (ATT metni)", plist.Contains("NSUserTrackingUsageDescription"));
        C("SKAdNetworkItems", plist.Contains("SKAdNetworkItems"));
        string pbx = File.Exists(IosOut + "/Unity-iPhone.xcodeproj/project.pbxproj") ? File.ReadAllText(IosOut + "/Unity-iPhone.xcodeproj/project.pbxproj") : "";
        C("AppTrackingTransparency.framework (ATT izni)", pbx.Contains("AppTrackingTransparency.framework"));
        C("AdMob iOS SDK (Swift paketi ya da pod)", pbx.Contains("swift-package-manager-google-mobile-ads") || pod.Contains("Google-Mobile-Ads-SDK"));
        sb.AppendLine(ok ? "SONUC: Xcode projesi gonderilebilir." : "HATA: Xcode projesi EKSIK — paketleyip gonderme!");
        return sb.ToString();
    }
}
