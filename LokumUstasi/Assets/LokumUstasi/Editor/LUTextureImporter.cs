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
    }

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
