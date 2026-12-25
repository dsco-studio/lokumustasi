#if UNITY_ANDROID && !UNITY_EDITOR
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

// Android geri tusu. Parmakla geri hareketinde basis ve birakis ayni karede gelir, klavye aygiti da ilk basista degisebilir; tus durumuna bakan
// eski yol ilk basisi kaciriyordu (deneme telefonunda goruldu). Burada girdi olaylari dinlenir: hicbir basis kaybolmaz.
public static class LUGeriTusu
{
    static bool kurulu, basili, geldi; static float son = -9;
    // her karede bir kez sorulur: son sorulandan beri geri tusuna basildi mi
    public static bool Al() { if (!kurulu) { kurulu = true; InputSystem.onEvent += Olay; } bool g = geldi; geldi = false; return g; }
    static void Olay(InputEventPtr p, InputDevice d)
    {
        if (!(d is Keyboard k) || !(p.IsA<StateEvent>() || p.IsA<DeltaStateEvent>()) || !k.escapeKey.ReadValueFromEvent(p, out float v)) return;
        bool b = v > .5f; if (b) { float t = Time.realtimeSinceStartup; if (!basili || t - son > .6f) geldi = true; son = t; }      // basili tutunca tekrar sayilmaz
        basili = b;
    }
}
#endif
