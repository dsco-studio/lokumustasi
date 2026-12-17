#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEngine;

// Test ilerlemesini dosyadan yukler: Build/ilerleme.txt icine "level=2" gibi satirlar yaz, derleme/odaklanma sonrasi
// (Play kapaliyken) PlayerPrefs'e islenir ve dosya ilerleme_yuklendi.txt olur. Anahtarlar: LUSave (lu1_ onekiyle).
public static class LUProgress
{
    [InitializeOnLoadMethod]
    static void Run()
    {
        string f = Path.Combine(Application.dataPath, "../Build/ilerleme.txt");
        if (EditorApplication.isPlayingOrWillChangePlaymode || !File.Exists(f)) return;
        foreach (var line in File.ReadAllLines(f))
        {
            var kv = line.Split('=');
            if (kv.Length == 2 && int.TryParse(kv[1].Trim(), out int v)) PlayerPrefs.SetInt("lu1_" + kv[0].Trim(), v);
        }
        PlayerPrefs.Save();
        File.Copy(f, f.Replace("ilerleme.txt", "ilerleme_yuklendi.txt"), true);
        File.WriteAllText(f, "");
    }
}
#endif
