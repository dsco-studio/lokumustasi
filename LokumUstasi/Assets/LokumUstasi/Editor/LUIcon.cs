using UnityEditor;
#if UNITY_ANDROID   // Android modulu kurulu olmayan bulut derlemesinde (web, iOS) bu ad alani yok
using UnityEditor.Android;
#endif
using UnityEditor.Build;
using UnityEngine;

// Uygulama ikonu, Android katmanli (adaptive) ikon, acilis ekrani (D&S Co. logosu, Unity logosu yok) ve surum.
// Proje her acildiginda/derlendiginde kontrol eder; ayarlar zaten dogruysa dokunmaz.
//   Ikon/ikon.png       : ana ikon (iOS + eski Android), 1024
//   Ikon/ikon_on.png    : Android katmanli ikon on katman (seffaf kenarli)
//   Ikon/ikon_arka.png  : Android katmanli ikon arka katman
//   Resources/Art/Acilis/acilis_tam.png, Marka/acilis_yatay.png : acilis gorseli (3B ana sayfa + D&S amblemi; Araclar/art3/lk_acilis.py)
[InitializeOnLoad]
public static class LUIcon
{
    const string Main = "Assets/LokumUstasi/Ikon/ikon.png";
    const string Fore = "Assets/LokumUstasi/Ikon/ikon_on.png";
    const string Back = "Assets/LokumUstasi/Ikon/ikon_arka.png";
    // Amblem gorsele gomulu; ayrica logo konmaz (ust uste iki amblem olurdu). Oyun ilk karede ayni gorselle baslar (LUApp.BootCover).
    const string SplashBg = "Assets/LokumUstasi/Resources/Art/Acilis/acilis_tam.png", SplashYatay = "Assets/LokumUstasi/Marka/acilis_yatay.png", BgAndroid = "Assets/LokumUstasi/Marka/acilis_android.png";
    public const string Version = "2.0.0";
    static readonly Color Nane = new Color32(191, 234, 223, 255);

    static LUIcon()
    {
        EditorApplication.delayCall += Apply;
    }

    [MenuItem("Lokum Ustasi/Ikon ve acilis ekranini ayarla")]
    public static void Apply()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        bool changed = false;
        changed |= Icons();
        changed |= Splash();
        if (PlayerSettings.bundleVersion == "1.0" || PlayerSettings.bundleVersion == "0.1")
        {
            PlayerSettings.bundleVersion = Version;
            changed = true;
        }
        if (changed)
        {
            AssetDatabase.SaveAssets();
            Debug.Log("Lokum Ustasi: ikon / acilis ekrani / surum ayarlandi");
        }
    }

    static bool Icons()
    {
        bool changed = false;
        var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(Main);
        if (tex == null) return false;
        var current = PlayerSettings.GetIcons(NamedBuildTarget.Unknown, IconKind.Any);
        if (current == null || current.Length == 0 || current[0] != tex)
        {
            PlayerSettings.SetIcons(NamedBuildTarget.Unknown, new[] { tex }, IconKind.Any);
            changed = true;
        }

#if UNITY_ANDROID
        var fg = AssetDatabase.LoadAssetAtPath<Texture2D>(Fore);
        var bg = AssetDatabase.LoadAssetAtPath<Texture2D>(Back);
        if (fg != null && bg != null)
        {
            var icons = PlayerSettings.GetPlatformIcons(NamedBuildTarget.Android, AndroidPlatformIconKind.Adaptive);
            bool need = false;
            foreach (var ic in icons)
            {
                var t = ic.GetTextures();
                if (t == null || t.Length < 2 || t[0] != bg || t[1] != fg) { need = true; break; }
            }
            if (need)
            {
                foreach (var ic in icons) ic.SetTextures(bg, fg); // 0 = arka, 1 = on
                PlayerSettings.SetPlatformIcons(NamedBuildTarget.Android, AndroidPlatformIconKind.Adaptive, icons);
                changed = true;
            }

        }
#endif
        return changed;
    }

    static Sprite AsSprite(string path, int max)
    {
        var ti = AssetImporter.GetAtPath(path) as TextureImporter;
        if (ti == null) return null;
        if (ti.textureType != TextureImporterType.Sprite || ti.maxTextureSize != max || ti.mipmapEnabled)
        {
            ti.textureType = TextureImporterType.Sprite;
            ti.spriteImportMode = SpriteImportMode.Single;
            ti.mipmapEnabled = false;
            ti.alphaIsTransparency = true;
            ti.maxTextureSize = max;
            ti.textureCompression = TextureImporterCompression.CompressedHQ;
            ti.SaveAndReimport();
        }
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    // Android: motor acilana kadar da (ilk ~1 sn, onceden bos koyu ekran) ayni resim dursun; ekrani kaplar, ortadan kirpilir (oyunun ilk karesiyle ayni kirpma)
    static void AndroidResmi()
    {
        var ti = AssetImporter.GetAtPath(BgAndroid) as TextureImporter; if (ti == null) { Debug.LogWarning("SplashSetup: Android acilis resmi yok"); return; }
        if (ti.textureCompression != TextureImporterCompression.Uncompressed || !ti.isReadable || ti.npotScale != TextureImporterNPOTScale.None)
        { ti.textureType = TextureImporterType.Default; ti.npotScale = TextureImporterNPOTScale.None; ti.mipmapEnabled = false; ti.isReadable = true; ti.textureCompression = TextureImporterCompression.Uncompressed; ti.maxTextureSize = 2048; ti.SaveAndReimport(); }
        var ps = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset"); if (ps.Length == 0) return;
        var so = new SerializedObject(ps[0]); var p = so.FindProperty("androidSplashScreen"); if (p == null) { Debug.LogWarning("SplashSetup: androidSplashScreen alani yok"); return; }
        p.objectReferenceValue = AssetDatabase.LoadAssetAtPath<Texture2D>(BgAndroid); so.ApplyModifiedPropertiesWithoutUndo(); PlayerSettings.Android.splashScreenScale = AndroidSplashScreenScale.ScaleToFill;
        Debug.Log("SplashSetup: Android acilis resmi " + (p.objectReferenceValue != null));
    }

    static bool Splash()
    {
        var bg = AsSprite(SplashBg, 2048); var by = AsSprite(SplashYatay, 2048);
        if (bg == null) return false;
        if (by == null) by = bg;
        // iPhone: sistemin acilis resmi ilk oyun karesine kadar durur, araya Unity acilisi girmez (LUiOSPostBuild ayni gorseli LaunchScreen'e koyar)
        // Android: Unity acilisi amblemsizken yalniz duz renk gosteriyordu; yerine duragan resim (AndroidResmi) + oyunun ilk karesi (LUApp.Start) var
        var hedef = EditorUserBuildSettings.activeBuildTarget; bool goster = hedef != BuildTarget.iOS && hedef != BuildTarget.Android; if (hedef == BuildTarget.Android) AndroidResmi();

        bool ok = PlayerSettings.SplashScreen.show == goster
            && !PlayerSettings.SplashScreen.showUnityLogo
            && PlayerSettings.SplashScreen.backgroundColor == Nane
            && PlayerSettings.SplashScreen.background == by
            && PlayerSettings.SplashScreen.backgroundPortrait == bg
            && PlayerSettings.SplashScreen.animationMode == PlayerSettings.SplashScreen.AnimationMode.Static
            && (PlayerSettings.SplashScreen.logos == null || PlayerSettings.SplashScreen.logos.Length == 0);
        if (ok) return false;

        PlayerSettings.SplashScreen.show = goster;
        PlayerSettings.SplashScreen.showUnityLogo = false;
        PlayerSettings.SplashScreen.drawMode = PlayerSettings.SplashScreen.DrawMode.AllSequential;
        PlayerSettings.SplashScreen.animationMode = PlayerSettings.SplashScreen.AnimationMode.Static;
        PlayerSettings.SplashScreen.backgroundColor = Nane;
        PlayerSettings.SplashScreen.background = by;
        PlayerSettings.SplashScreen.backgroundPortrait = bg;
        PlayerSettings.SplashScreen.overlayOpacity = 0f;
        PlayerSettings.SplashScreen.blurBackgroundImage = false;
        PlayerSettings.SplashScreen.logos = new PlayerSettings.SplashScreenLogo[0];
        return true;
    }
}
