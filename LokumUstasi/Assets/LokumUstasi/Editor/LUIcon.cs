using UnityEditor;
using UnityEditor.Build;
using UnityEngine;

// Uygulama ikonunu (Assets/LokumUstasi/Ikon/ikon.png) varsayilan ikon olarak ayarlar.
// Proje her acildiginda/derlendiginde kontrol eder; ikon zaten ayarliysa dokunmaz.
[InitializeOnLoad]
public static class LUIcon
{
    const string Path = "Assets/LokumUstasi/Ikon/ikon.png";

    static LUIcon()
    {
        EditorApplication.delayCall += Apply;
    }

    [MenuItem("Lokum Ustasi/Uygulama ikonunu ayarla")]
    public static void Apply()
    {
        var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(Path);
        if (tex == null) return;
        var current = PlayerSettings.GetIcons(NamedBuildTarget.Unknown, IconKind.Any);
        if (current != null && current.Length > 0 && current[0] == tex) return;
        PlayerSettings.SetIcons(NamedBuildTarget.Unknown, new[] { tex }, IconKind.Any);
        AssetDatabase.SaveAssets();
        Debug.Log("Lokum Ustasi: uygulama ikonu ayarlandi -> " + Path);
    }
}
