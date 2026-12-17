using UnityEditor;
using UnityEngine;

// Resources/Audio altindaki seslerin ice aktarma ayari: muzik akisla (bellek harcamaz), efektler acilista hazir.
public class LUAudioImporter : AssetPostprocessor
{
    void OnPreprocessAudio()
    {
        if (!assetPath.Contains("/Resources/Audio/")) return;
        var imp = (AudioImporter)assetImporter;
        bool music = assetPath.Contains("muzik_");
        imp.forceToMono = !music;
        imp.loadInBackground = music;
        var s = imp.defaultSampleSettings;
        s.loadType = music ? AudioClipLoadType.Streaming : AudioClipLoadType.DecompressOnLoad;
        s.compressionFormat = AudioCompressionFormat.Vorbis;
        s.quality = music ? 0.62f : 0.75f;
        s.preloadAudioData = !music;
        imp.defaultSampleSettings = s;
    }
}
