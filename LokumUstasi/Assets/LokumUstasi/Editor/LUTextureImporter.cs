#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

// Resources/Art ve Resources/Audio altina konan dosyalari otomatik olarak dogru ayarlarla ice aktarir.
public class LUTextureImporter : AssetPostprocessor
{
    // Gorseller: Sprite, mipmap yok, yuksek kaliteli sikistirma, seffaflik korunur
    void OnPreprocessTexture()
    {
        string p = assetPath.Replace('\\', '/');
        if (!p.Contains("/Resources/Art/")) return;

        var ti = (TextureImporter)assetImporter;
        ti.textureType = TextureImporterType.Sprite;
        ti.spriteImportMode = SpriteImportMode.Single;
        ti.mipmapEnabled = false;
        ti.alphaIsTransparency = true;
        ti.wrapMode = TextureWrapMode.Clamp;
        ti.filterMode = FilterMode.Bilinear;
        ti.maxTextureSize = 2048;
        ti.textureCompression = TextureImporterCompression.CompressedHQ;
        // telefonda ASTC: buyuk sahneler 6x6 (gozle fark yok, ~2,2 kat kucuk), kucuk parcalar 4x4 (keskin kalsin).
        // 18.12: 4x4 ile Android paketi 191 MB oluyordu (Play siniri 200 MB).
        ti.GetSourceTextureWidthAndHeight(out int w, out int h);
        var fmt = Mathf.Max(w, h) > 768 ? TextureImporterFormat.ASTC_6x6 : TextureImporterFormat.ASTC_4x4;
        foreach (var plat in new[] { "Android", "iPhone" })
        {
            var s = ti.GetPlatformTextureSettings(plat);
            s.overridden = true; s.maxTextureSize = 2048; s.format = fmt; s.compressionQuality = 100;
            ti.SetPlatformTextureSettings(s);
        }
    }

    // surum degisince Unity butun gorselleri bu kurallarla yeniden ice aktarir
    public override uint GetVersion() => 2;

    // Sesler: muzik ve ortam sesi akista (bellek dostu), kisa efektler bellekte hazir
    void OnPreprocessAudio()
    {
        string p = assetPath.Replace('\\', '/');
        if (!p.Contains("/Resources/Audio/")) return;

        var ai = (AudioImporter)assetImporter;
        string file = System.IO.Path.GetFileNameWithoutExtension(p);
        bool longClip = file.StartsWith("muzik") || file.StartsWith("amb");
        var s = ai.defaultSampleSettings;
        s.compressionFormat = AudioCompressionFormat.Vorbis;
        s.loadType = longClip ? AudioClipLoadType.Streaming : AudioClipLoadType.DecompressOnLoad;
        s.quality = longClip ? 0.6f : 0.8f;
        ai.defaultSampleSettings = s;
        ai.loadInBackground = longClip;
    }
}
#endif
