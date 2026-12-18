using UnityEditor;
using UnityEditor.Android;
using UnityEditor.Build;
using UnityEngine;

// Uygulama ikonu, Android katmanli (adaptive) ikon, acilis ekrani (D&S Co. logosu, Unity logosu yok) ve surum.
// Proje her acildiginda/derlendiginde kontrol eder; ayarlar zaten dogruysa dokunmaz.
//   Ikon/ikon.png       : ana ikon (iOS + eski Android), 1024
//   Ikon/ikon_on.png    : Android katmanli ikon on katman (seffaf kenarli)
//   Ikon/ikon_arka.png  : Android katmanli ikon arka katman
//   Marka/dsco_amblem.png : acilis ekrani logosu
//   Marka/acilis_arka.png : acilis ekrani arka plani (dikey)
[InitializeOnLoad]
public static class LUIcon
{
    const string Main = "Assets/LokumUstasi/Ikon/ikon.png";
    const string Fore = "Assets/LokumUstasi/Ikon/ikon_on.png";
    const string Back = "Assets/LokumUstasi/Ikon/ikon_arka.png";
    // Logo arka plana gomulu (Resources/Art/Acilis/acilis_tam.png): yukleme uzasa da ekranda kalir, oyun ayni
    // resimle baslar (LUApp.BootCover). Unity'nin logo listesine yalniz gorunmez bir kare konur (sure icin).
    const string Logo = "Assets/LokumUstasi/Marka/bos.png";
    const string SplashBg = "Assets/LokumUstasi/Resources/Art/Acilis/acilis_tam.png";
    public const string Version = "1.0.0";
    static readonly Color Navy = new Color32(14, 24, 56, 255);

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

    static bool Splash()
    {
        var logo = AsSprite(Logo, 1024);
        if (logo == null) return false;
        var bg = AsSprite(SplashBg, 2048);

        bool ok = PlayerSettings.SplashScreen.show
            && !PlayerSettings.SplashScreen.showUnityLogo
            && PlayerSettings.SplashScreen.backgroundColor == Navy
            && PlayerSettings.SplashScreen.background == bg
            && PlayerSettings.SplashScreen.backgroundPortrait == bg
            && PlayerSettings.SplashScreen.animationMode == PlayerSettings.SplashScreen.AnimationMode.Static
            && PlayerSettings.SplashScreen.logos != null && PlayerSettings.SplashScreen.logos.Length == 1
            && PlayerSettings.SplashScreen.logos[0].logo == logo;
        if (ok) return false;

        PlayerSettings.SplashScreen.show = true;
        PlayerSettings.SplashScreen.showUnityLogo = false;
        PlayerSettings.SplashScreen.drawMode = PlayerSettings.SplashScreen.DrawMode.AllSequential;
        PlayerSettings.SplashScreen.animationMode = PlayerSettings.SplashScreen.AnimationMode.Static;
        PlayerSettings.SplashScreen.backgroundColor = Navy;
        PlayerSettings.SplashScreen.background = bg;
        PlayerSettings.SplashScreen.backgroundPortrait = bg;
        PlayerSettings.SplashScreen.overlayOpacity = 0f;
        PlayerSettings.SplashScreen.blurBackgroundImage = false;
        PlayerSettings.SplashScreen.logos = new[] { PlayerSettings.SplashScreenLogo.Create(2f, logo) };
        return true;
    }
}
