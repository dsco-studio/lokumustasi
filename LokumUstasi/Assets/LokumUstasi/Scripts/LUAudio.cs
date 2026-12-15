using System.Collections.Generic;
using UnityEngine;

// Sesler ve titresim. Resources/Audio/<ad> dosyasi yoksa sessiz kalir (oyun yine calisir).
// Beklenen dosya adlari: sfx_tik, sfx_kaydir, sfx_patla, sfx_ozel, sfx_cevir, sfx_kazan, sfx_kaybet, sfx_altin,
// sfx_firin, muzik_anasayfa, muzik_oyun
public class LUAudio : MonoBehaviour
{
    static LUAudio I;
    AudioSource sfx, music;
    readonly Dictionary<string, AudioClip> clips = new Dictionary<string, AudioClip>();
    readonly HashSet<string> missing = new HashSet<string>();
    float lastPop;

    public static void Create(Transform parent)
    {
        var go = new GameObject("Ses");
        go.transform.SetParent(parent, false);
        I = go.AddComponent<LUAudio>();
        I.sfx = go.AddComponent<AudioSource>();
        I.sfx.playOnAwake = false;
        I.music = go.AddComponent<AudioSource>();
        I.music.loop = true;
        I.music.playOnAwake = false;
    }

    AudioClip Clip(string name)
    {
        if (clips.TryGetValue(name, out var c)) return c;
        if (missing.Contains(name)) return null;
        c = Resources.Load<AudioClip>("Audio/" + name);
        if (c == null) { missing.Add(name); return null; }
        clips[name] = c;
        return c;
    }

    static void Play(string name, float vol = 1f, float pitch = 1f)
    {
        if (I == null || !LUSave.soundOn) return;
        var c = I.Clip(name);
        if (c == null) return;
        I.sfx.pitch = pitch;
        I.sfx.PlayOneShot(c, vol * LUSave.sfxVol);
    }

    public static void Click() => Play("sfx_tik", 0.6f);
    public static void Swap() => Play("sfx_kaydir", 0.5f);
    public static void Coin() => Play("sfx_altin", 0.7f);
    public static void Special() => Play("sfx_ozel", 0.8f);
    public static void Rotate() => Play("sfx_cevir", 0.9f);
    public static void Oven() => Play("sfx_firin", 0.8f);
    public static void Win() { Play("sfx_kazan"); Vibe(); }
    public static void Lose() => Play("sfx_kaybet", 0.8f);
    public static void Unlock() => Play("sfx_altin", 1f);

    // zincir ilerledikce perde yukselir
    public static void Pop(int cascade)
    {
        if (I == null || Time.unscaledTime - I.lastPop < 0.05f) return;
        I.lastPop = Time.unscaledTime;
        Play("sfx_patla", 0.7f, 1f + Mathf.Min(cascade, 8) * 0.06f);
    }

    public static void Music(string name)
    {
        if (I == null) return;
        var c = I.Clip(name);
        if (c == null || I.music.clip == c) return;
        I.music.clip = c;
        I.music.volume = 0.5f * LUSave.musicVol * (LUSave.soundOn ? 1f : 0f);
        I.music.Play();
    }

    public static void RefreshVolume()
    {
        if (I != null) I.music.volume = 0.5f * LUSave.musicVol * (LUSave.soundOn ? 1f : 0f);
    }

    public static void Pause() { if (I != null) I.music.Pause(); }
    public static void Resume() { if (I != null && I.music.clip != null) I.music.UnPause(); }

    public static void Vibe()
    {
#if (UNITY_ANDROID || UNITY_IOS) && !UNITY_EDITOR
        if (LUSave.vibrateOn) Handheld.Vibrate();
#endif
    }
}
