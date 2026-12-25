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
        if (p.Contains("/Resources/Doku/")) { Doku((TextureImporter)assetImporter, System.IO.Path.GetFileNameWithoutExtension(p)); return; }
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
        Web(ti, TextureImporterFormat.ASTC_6x6);
    }

    // tarayici onizlemesi: DXT 4'e bolunmeyen gorselleri sikistiramiyor (veri dosyasi 174 MB oluyordu, GitHub siniri 100 MB); ASTC her boyu sikistirir
    static void Web(TextureImporter ti, TextureImporterFormat f) { var s = ti.GetPlatformTextureSettings("WebGL"); s.overridden = true; s.maxTextureSize = 2048; s.format = f; s.compressionQuality = 50; ti.SetPlatformTextureSettings(s); }

    // 2.0: 3B dunyanin dokulari (Araclar/art3/lk_doku.py). gurultu, dovme ve kabart renk degil sayi tasir: dogrusal okunur
    static void Doku(TextureImporter ti, string ad)
    {
        bool veri = ad == "gurultu" || ad == "dovme" || ad == "kabart", ham = ad == "gurultu" || ad == "ortam", doser = ad == "gurultu" || ad == "dovme" || ad == "zemin";
        ti.textureType = TextureImporterType.Default; ti.textureShape = TextureImporterShape.Texture2D; ti.sRGBTexture = !veri; ti.alphaSource = TextureImporterAlphaSource.FromInput; ti.alphaIsTransparency = false;
        ti.npotScale = TextureImporterNPOTScale.None; ti.mipmapEnabled = true; ti.mipmapFilter = TextureImporterMipFilter.BoxFilter; ti.isReadable = false; ti.filterMode = FilterMode.Trilinear; ti.anisoLevel = ad == "zemin" ? 4 : 1; ti.maxTextureSize = 2048;
        ti.wrapMode = doser ? TextureWrapMode.Repeat : TextureWrapMode.Clamp;
        if (ad == "ortam") { ti.wrapModeU = TextureWrapMode.Repeat; ti.wrapModeV = TextureWrapMode.Clamp; }
        ti.textureCompression = ham ? TextureImporterCompression.Uncompressed : TextureImporterCompression.CompressedHQ;
        foreach (var plat in new[] { "Android", "iPhone" })
        {
            var s = ti.GetPlatformTextureSettings(plat); s.overridden = true; s.maxTextureSize = 2048; s.format = ham ? TextureImporterFormat.RGBA32 : TextureImporterFormat.ASTC_4x4; s.compressionQuality = 100; ti.SetPlatformTextureSettings(s);
        }
        Web(ti, ham ? TextureImporterFormat.RGBA32 : TextureImporterFormat.ASTC_4x4);
    }

    // surum degisince Unity butun gorselleri bu kurallarla yeniden ice aktarir
    public override uint GetVersion() => 4;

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
