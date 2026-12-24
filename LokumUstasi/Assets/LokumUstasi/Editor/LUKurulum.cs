using System.Text;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

// 2.0: proje acilinca 3B dunyanin ihtiyac duydugu ayarlari denetler, eksik ya da bozulmus olani kendisi duzeltir (elle adim yok).
// Render hatti: Assets/Settings/UniversalRP.asset -> Lokum_Renderer.asset (3B). Kalite duzeylerinin hepsi ayni hatti kullanir. Renk uzayi: dogrusal.
[InitializeOnLoad]
public static class LUKurulum
{
    const string Hat = "Assets/Settings/UniversalRP.asset", Cizici = "Assets/Settings/Lokum_Renderer.asset", Doku = "Assets/LokumUstasi/Resources/Doku/", Golge = "Assets/LokumUstasi/Resources/Shader/", Model = "Assets/LokumUstasi/Resources/Model/";
    static readonly string[] Golgeler = { "LKNesne", "LKCirak", "LKZemin", "LKSeker", "LKEfekt" }, Dokular = { "gurultu", "ortam", "zemin", "dovme", "parca", "atlas", "kabart" }, Modeller = { "tepsi8", "tepsi9", "hucre", "izgara", "yer", "ocak", "kazan", "surup", "c_usta", "c_kazan", "c_kazan2", "c_elek", "c_tasi1", "c_tasi2", "c_hamur", "c_paket", "ev_duvar", "ev_sehir" };

    static LUKurulum() { EditorApplication.delayCall += () => { if (!EditorApplication.isPlayingOrWillChangePlaymode) { string s = Uygula(); if (s.Contains("HATA")) Debug.LogError("Lokum Ustasi kurulum:\n" + s); } }; }

    [MenuItem("Lokum Ustasi/Kurulumu denetle ve duzelt", false, 20)] public static void Menu() { string s = Uygula(); Debug.Log("Lokum Ustasi kurulum:\n" + s); LUBuild.Status(s); }

    public static string Uygula()
    {
        var b = new StringBuilder(); bool yaz = false; void Satir(bool ok, string ne) => b.AppendLine((ok ? "  TAMAM  " : "  HATA   ") + ne);
        // render hatti
        var rp = AssetDatabase.LoadAssetAtPath<RenderPipelineAsset>(Hat); var ci = AssetDatabase.LoadMainAssetAtPath(Cizici); Satir(rp != null, "render hatti " + Hat); Satir(ci != null, "3B cizici " + Cizici);
        if (rp != null)
        {
            if (GraphicsSettings.defaultRenderPipeline != rp) { GraphicsSettings.defaultRenderPipeline = rp; yaz = true; b.AppendLine("  DUZELDI varsayilan render hatti"); }
            int son = QualitySettings.GetQualityLevel(); for (int i = 0; i < QualitySettings.names.Length; i++) { QualitySettings.SetQualityLevel(i, false); if (QualitySettings.renderPipeline != null && QualitySettings.renderPipeline != rp) { QualitySettings.renderPipeline = rp; yaz = true; b.AppendLine("  DUZELDI kalite duzeyi: " + QualitySettings.names[i]); } } QualitySettings.SetQualityLevel(son, false);
            if (ci != null)
            {
                var so = new SerializedObject(rp); var l = so.FindProperty("m_RendererDataList"); var v = so.FindProperty("m_DefaultRendererIndex");
                if (l != null && v != null && (l.arraySize == 0 || v.intValue >= l.arraySize || l.GetArrayElementAtIndex(v.intValue).objectReferenceValue != ci)) { if (l.arraySize == 0) l.arraySize = 1; l.GetArrayElementAtIndex(0).objectReferenceValue = ci; v.intValue = 0; so.ApplyModifiedPropertiesWithoutUndo(); EditorUtility.SetDirty(rp); yaz = true; b.AppendLine("  DUZELDI hattin cizicisi: Lokum_Renderer"); }
            }
        }
        if (PlayerSettings.colorSpace != ColorSpace.Linear) { PlayerSettings.colorSpace = ColorSpace.Linear; yaz = true; b.AppendLine("  DUZELDI renk uzayi: dogrusal"); }
        if (PlayerSettings.defaultInterfaceOrientation != UIOrientation.Portrait) { PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait; yaz = true; }
        // golgelendirici, doku ve modeller yerinde ve hatasiz mi
        foreach (var g in Golgeler) { var s = AssetDatabase.LoadAssetAtPath<Shader>(Golge + g + ".shader"); bool ok = s != null && !ShaderUtil.ShaderHasError(s); Satir(ok, "golgelendirici " + g + (s == null ? " YOK" : "")); if (s != null && !ok) foreach (var m in ShaderUtil.GetShaderMessages(s)) if (m.severity == UnityEditor.Rendering.ShaderCompilerMessageSeverity.Error) b.AppendLine("         " + m.platform + " satir " + m.line + ": " + m.message); }
        foreach (var d in Dokular)
        {
            var ti = AssetImporter.GetAtPath(Doku + d + ".png") as TextureImporter; bool veri = d == "gurultu" || d == "dovme" || d == "kabart"; if (ti != null && (ti.textureType != TextureImporterType.Default || ti.sRGBTexture == veri)) { ti.SaveAndReimport(); b.AppendLine("  DUZELDI doku ayari: " + d); }
            Satir(ti != null, "doku " + d);
        }
        int eksik = 0; foreach (var m in Modeller) if (AssetDatabase.LoadAssetAtPath<TextAsset>(Model + m + ".bytes") == null) { eksik++; Satir(false, "model " + m); } if (eksik == 0) Satir(true, "modeller");
        if (yaz) AssetDatabase.SaveAssets(); return b.ToString();
    }
}
