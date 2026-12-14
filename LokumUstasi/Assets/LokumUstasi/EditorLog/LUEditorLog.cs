using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEditor.Compilation;
using UnityEngine;

// Derleme hatalarini ve Play modundaki hata/uyarilari proje klasorundeki Build/ altina yazar:
//   Build/derleme.txt  : son derlemenin sonucu (hata sayisi + mesajlar)
//   Build/konsol.txt   : Play modunda gelen hata ve istisnalar (her Play'de sifirlanir)
// Bu sayede Console'a bakmadan da (bilgisayar kontrolu ya da dosya okuyarak) durum gorulur.
// Ayri bir derleme birimidir: oyun kodunda hata olsa bile calisir.
[InitializeOnLoad]
public static class LUEditorLog
{
    static readonly List<string> lines = new List<string>();
    static int errors, warnings;

    static string Dir => Path.Combine(Directory.GetCurrentDirectory(), "Build");

    static LUEditorLog()
    {
        CompilationPipeline.compilationStarted += _ => { lines.Clear(); errors = 0; warnings = 0; };
        CompilationPipeline.assemblyCompilationFinished += OnAssembly;
        CompilationPipeline.compilationFinished += _ => Write();
        EditorApplication.playModeStateChanged += s =>
        {
            if (s == PlayModeStateChange.EnteredPlayMode)
            {
                Directory.CreateDirectory(Dir);
                File.WriteAllText(Path.Combine(Dir, "konsol.txt"), Stamp() + " Play basladi\n", Encoding.UTF8);
            }
        };
        Application.logMessageReceived -= OnLog;
        Application.logMessageReceived += OnLog;
    }

    static string Stamp() => DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

    static void OnAssembly(string asm, CompilerMessage[] msgs)
    {
        foreach (var m in msgs)
        {
            if (m.type == CompilerMessageType.Error) { errors++; lines.Add("HATA  " + Short(m.file) + ":" + m.line + "  " + m.message); }
            else if (m.type == CompilerMessageType.Warning && m.file.Contains("LokumUstasi")) { warnings++; lines.Add("uyari " + Short(m.file) + ":" + m.line + "  " + m.message); }
        }
    }

    static string Short(string f) => string.IsNullOrEmpty(f) ? "" : f.Replace('\\', '/').Replace("Assets/LokumUstasi/", "");

    static void Write()
    {
        try
        {
            Directory.CreateDirectory(Dir);
            var sb = new StringBuilder();
            sb.AppendLine(Stamp());
            sb.AppendLine("HATA: " + errors + "  UYARI: " + warnings);
            foreach (var l in lines) sb.AppendLine(l);
            File.WriteAllText(Path.Combine(Dir, "derleme.txt"), sb.ToString(), Encoding.UTF8);
        }
        catch (Exception) { }
    }

    static void OnLog(string msg, string stack, LogType type)
    {
        if (!Application.isPlaying) return;
        if (type != LogType.Error && type != LogType.Exception && type != LogType.Assert && type != LogType.Warning) return;
        try
        {
            string first = stack == null ? "" : stack.Split('\n')[0];
            File.AppendAllText(Path.Combine(Dir, "konsol.txt"),
                Stamp() + " " + type + ": " + msg + (type == LogType.Warning ? "" : "\n    " + first) + "\n", Encoding.UTF8);
        }
        catch (Exception) { }
    }
}
