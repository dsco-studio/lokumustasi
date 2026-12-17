using System.Collections.Generic;
using UnityEngine;

// Resources/Art altindaki gorselleri yukler ve onbellekte tutar.
// Gorsel "Sprite" olarak ice aktarilmissa onu kullanir; degilse dokudan sprite uretir.
public static class LUArt
{
    static readonly Dictionary<string, Sprite> sprites = new Dictionary<string, Sprite>();
    static readonly Dictionary<string, Texture2D> textures = new Dictionary<string, Texture2D>();

    public static Texture2D Tex(string path)
    {
        if (textures.TryGetValue(path, out var t) && t != null) return t;
        t = Resources.Load<Texture2D>("Art/" + path);
        if (t == null)
        {
            var s = Resources.Load<Sprite>("Art/" + path);
            if (s != null) t = s.texture;
        }
        if (t == null) Debug.LogWarning("Lokum Ustasi: gorsel bulunamadi -> Resources/Art/" + path);
        textures[path] = t;
        return t;
    }

    // gorsel projede var mi (uyari yazmadan)
    static readonly Dictionary<string, bool> exists = new Dictionary<string, bool>();

    // Editorde "alan yeniden yuklemesi" kapali: Play'ler arasinda onbellek kalmasin
    // (yeni ice aktarilan gorsel eski "yok" kaydi yuzunden gorunmez olmasin)
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetCache() { sprites.Clear(); textures.Clear(); exists.Clear(); }
    public static bool Exists(string path)
    {
        if (exists.TryGetValue(path, out bool e)) return e;
        e = Resources.Load<Texture2D>("Art/" + path) != null || Resources.Load<Sprite>("Art/" + path) != null;
        exists[path] = e;
        return e;
    }

    // UI icin (100 piksel = 1 birim, ortadan pivot)
    public static Sprite Get(string path)
    {
        if (sprites.TryGetValue(path, out var s) && s != null) return s;
        s = Resources.Load<Sprite>("Art/" + path);
        if (s == null)
        {
            var t = Tex(path);
            if (t == null) return null;
            s = Sprite.Create(t, new Rect(0, 0, t.width, t.height), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect);
        }
        sprites[path] = s;
        return s;
    }

    // dunya icin: genisligi tam olarak worldWidth birim olacak sekilde, istenen pivotla
    public static Sprite World(string path, float worldWidth, Vector2 pivot)
    {
        var t = Tex(path);
        if (t == null) return null;
        float ppu = t.width / Mathf.Max(0.01f, worldWidth);
        return Sprite.Create(t, new Rect(0, 0, t.width, t.height), pivot, ppu, 0, SpriteMeshType.FullRect);
    }

    public static float Aspect(string path)
    {
        var t = Tex(path);
        return t == null ? 1.5f : t.height / (float)t.width;
    }
}
