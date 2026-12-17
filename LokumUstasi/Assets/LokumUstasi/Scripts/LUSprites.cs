using System;
using System.Collections.Generic;
using UnityEngine;

// Tahta gorselleri kodla uretilir (gercek cizimler gelene kadar; Resources/Art/Pieces/<ad> varsa o kullanilir).
// Her sprite 1 dunya birimi genisligindedir; gorunum hucre boyutuna gore olcekler.
public static class LUSprites
{
    const int S = 128;
    static readonly Dictionary<string, Sprite> cache = new Dictionary<string, Sprite>();
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetCache() { cache.Clear(); }

    // tatli renkleri: govde, acik, koyu
    public static readonly Color[][] Palette =
    {
        new[] { LUUI.Hex("E8508A"), LUUI.Hex("FF9CC0"), LUUI.Hex("9E2353") },   // gul lokumu
        new[] { LUUI.Hex("5DBB4A"), LUUI.Hex("B2EC98"), LUUI.Hex("2C7327") },   // fistikli lokum
        new[] { LUUI.Hex("F7C531"), LUUI.Hex("FFEE99"), LUUI.Hex("B7800C") },   // limon akidesi
        new[] { LUUI.Hex("2EC4C9"), LUUI.Hex("A4F4F2"), LUUI.Hex("137582") },   // naneli akide
        new[] { LUUI.Hex("F28A2E"), LUUI.Hex("FFC583"), LUUI.Hex("A84C15") },   // cezerye
        new[] { LUUI.Hex("EFE0C6"), LUUI.Hex("FFFFFF"), LUUI.Hex("B29470") },   // pismaniye
    };

    public static readonly string[] PieceArt = { "lokum_gul", "lokum_fistik", "akide_limon", "akide_nane", "cezerye", "pismaniye" };

    // ---------- cizimler (Resources/Art) ----------
    public static bool HasArt => LUArt.Exists("Pieces/lokum_gul");

    // Resources/Art altindaki cizimi dunya sprite'i olarak (1 birim genislik) verir; yoksa null
    static Sprite ArtOr(string path)
    {
        if (cache.TryGetValue("art:" + path, out var s)) return s;
        s = LUArt.Exists(path) ? LUArt.World(path, 1f, new Vector2(0.5f, 0.5f)) : null;
        cache["art:" + path] = s;
        return s;
    }

    public static Sprite TileArt(bool odd) => ArtOr(odd ? "Board/karo_b" : "Board/karo_a");
    public static Sprite OvenTop => ArtOr("Board/ocak_ust");
    public static Sprite SyrupTop => ArtOr("Board/serbet_ust");
    public static Sprite WinEmblem => ArtOr("UI/kazandi") ?? Pastry(3);
    public static Sprite Select => ArtOr("Board/secim") ?? Ring;

    // ---------- yardimcilar ----------

    static Sprite Make(string key, Func<float, float, Color> shader, int size = S)
    {
        if (cache.TryGetValue(key, out var sp) && sp != null) return sp;
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.filterMode = FilterMode.Bilinear;
        var px = new Color[size * size];
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float u = (x + 0.5f) / size * 2f - 1f;
                float v = (y + 0.5f) / size * 2f - 1f;
                px[y * size + x] = shader(u, v);
            }
        tex.SetPixels(px);
        tex.Apply(false, true);
        sp = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size, 0, SpriteMeshType.FullRect);
        cache[key] = sp;
        return sp;
    }

    static float Px => 2f / S;   // bir pikselin uv boyu
    static float Cover(float d) => Mathf.Clamp01(0.5f - d / Px);
    static float Smooth(float a, float b, float x) { float t = Mathf.Clamp01((x - a) / (b - a)); return t * t * (3f - 2f * t); }

    static float RoundBox(float x, float y, float bx, float by, float r)
    {
        float qx = Mathf.Abs(x) - bx + r, qy = Mathf.Abs(y) - by + r;
        float ox = Mathf.Max(qx, 0), oy = Mathf.Max(qy, 0);
        return Mathf.Sqrt(ox * ox + oy * oy) + Mathf.Min(Mathf.Max(qx, qy), 0f) - r;
    }

    static float Circle(float x, float y, float cx, float cy, float r) => Mathf.Sqrt((x - cx) * (x - cx) + (y - cy) * (y - cy)) - r;

    static float SMin(float a, float b, float k)
    {
        float h = Mathf.Clamp01(0.5f + 0.5f * (b - a) / k);
        return Mathf.Lerp(b, a, h) - k * h * (1f - h);
    }

    static float Hexagon(float x, float y, float r)
    {
        const float kx = -0.866025f, ky = 0.5f, kz = 0.57735f;
        x = Mathf.Abs(x); y = Mathf.Abs(y);
        float d = 2f * Mathf.Min(kx * x + ky * y, 0f);
        x -= d * kx; y -= d * ky;
        x -= Mathf.Clamp(x, -kz * r, kz * r);
        y -= r;
        return Mathf.Sqrt(x * x + y * y) * Mathf.Sign(y);
    }

    static float Hash(float x, float y)
    {
        float h = Mathf.Sin(x * 127.1f + y * 311.7f) * 43758.5453f;
        return h - Mathf.Floor(h);
    }

    // sekle hacim veren boyama: kenarda koyu cizgi, ustte acik, sol ustte parlama
    static Color Shade(float d, float u, float v, Color body, Color light, Color dark, float gloss = 1f)
    {
        float a = Cover(d);
        if (a <= 0f) return new Color(0, 0, 0, 0);
        float inner = Smooth(0f, 0.16f, -d);
        float grad = Mathf.Clamp01((v + 1f) * 0.5f);
        Color c = Color.Lerp(body, light, grad * 0.55f * inner);
        c = Color.Lerp(dark, c, Smooth(0f, 0.07f, -d) * 0.85f + 0.15f);
        // alt kenarda koyu golge
        c = Color.Lerp(c, dark, Smooth(-0.1f, -0.75f, v) * 0.35f * inner);
        // parlama
        float hx = (u + 0.32f) / 0.34f, hy = (v - 0.36f) / 0.2f;
        float hl = Mathf.Clamp01(1f - (hx * hx + hy * hy)) * gloss;
        c = Color.Lerp(c, Color.white, hl * 0.75f * inner);
        c.a = a;
        return c;
    }

    static float PieceShape(int color, float u, float v)
    {
        switch (color)
        {
            case 0: return RoundBox(u, v, 0.74f, 0.74f, 0.26f);                                   // kup lokum
            case 1: return Hexagon(u, v, 0.74f) - 0.06f;                                           // altigen fistikli
            case 2: { float ru = (u + v) * 0.7071f, rv = (v - u) * 0.7071f; return RoundBox(ru, rv, 0.6f, 0.6f, 0.18f); } // elmas akide
            case 3: return SMin(Circle(u, v, 0, -0.2f, 0.6f), RoundBox((u - v + 0.4f) * 0.7071f, (u + v - 0.4f) * 0.7071f, 0.32f, 0.32f, 0.08f), 0.2f); // damla
            case 4: return RoundBox(u, v, 0.48f, 0.86f, 0.32f);                                    // cubuk cezerye
            default:
            {
                float d = Circle(u, v, -0.4f, -0.15f, 0.42f);
                d = SMin(d, Circle(u, v, 0.4f, -0.15f, 0.42f), 0.12f);
                d = SMin(d, Circle(u, v, 0f, 0.2f, 0.5f), 0.12f);
                d = SMin(d, Circle(u, v, 0f, -0.35f, 0.42f), 0.12f);
                return d;                                                                          // bulut pismaniye
            }
        }
    }

    // ---------- Taslar ----------

    public static Sprite Piece(int color)
    {
        if (color < 0) return Rainbow;
        var art = ArtOr("Pieces/" + PieceArt[color]);
        if (art != null) return art;
        var pal = Palette[color];
        return Make("piece" + color, (u, v) =>
        {
            float d = PieceShape(color, u * 1.08f, v * 1.08f);
            var c = Shade(d, u, v, pal[0], pal[1], pal[2]);
            // lokum ve pismaniyede seker tozu
            if ((color == 0 || color == 1 || color == 5) && c.a > 0.5f && -d > 0.08f)
            {
                float h = Hash(Mathf.Floor(u * 22f), Mathf.Floor(v * 22f));
                if (h > 0.9f) c = Color.Lerp(c, Color.white, 0.55f);
            }
            // cezeryede hindistan cevizi cizgileri
            if (color == 4 && c.a > 0.5f && -d > 0.08f && Mathf.Repeat(v * 6f + u * 1.5f, 1f) < 0.12f)
                c = Color.Lerp(c, pal[1], 0.5f);
            return c;
        });
    }

    // Serbet Surahisi: renk carki kure
    public static Sprite Rainbow => ArtOr("Pieces/surahi") ?? Make("rainbow", (u, v) =>
    {
        float d = Circle(u, v, 0, 0, 0.82f);
        float a = Cover(d);
        if (a <= 0) return new Color(0, 0, 0, 0);
        float ang = Mathf.Atan2(v, u) / (Mathf.PI * 2f) + 0.5f;
        Color c = Color.HSVToRGB(Mathf.Repeat(ang + 0.05f, 1f), 0.6f, 1f);
        float r = Mathf.Sqrt(u * u + v * v);
        c = Color.Lerp(Color.white, c, Smooth(0.05f, 0.55f, r));
        c = Color.Lerp(LUUI.Hex("8A4A1F"), c, Smooth(0f, 0.08f, -d));
        float hx = (u + 0.3f) / 0.3f, hy = (v - 0.38f) / 0.18f;
        c = Color.Lerp(c, Color.white, Mathf.Clamp01(1f - (hx * hx + hy * hy)) * 0.8f);
        c.a = a;
        return c;
    });

    // cizgili tas uzerindeki serit (yatay); dikey icin 90 derece dondurulur
    public static Sprite Stripes => ArtOr("Pieces/ozel_cizgi") ?? Make("stripes", (u, v) =>
    {
        float band = Mathf.Min(Mathf.Abs(v - 0.2f), Mathf.Abs(v + 0.2f)) - 0.07f;
        float d = Mathf.Max(band, Mathf.Abs(u) - 0.62f);
        // ok uclari
        float ax = Mathf.Abs(u) - 0.62f;
        float arrow = Mathf.Max(ax - 0.22f + Mathf.Abs(v) * 0.9f, -ax);
        d = Mathf.Min(d, arrow);
        float a = Cover(d) * 0.92f;
        float sh = Cover(d - 0.05f) * 0.35f;
        var c = Color.Lerp(new Color(0.25f, 0.1f, 0.15f, sh), new Color(1, 1, 1, a), a);
        c.a = Mathf.Max(a, sh);
        return c;
    });

    // bomba: beyaz halka + ortada yildiz
    public static Sprite BombMark => ArtOr("Pieces/ozel_bomba") ?? Make("bomb", (u, v) =>
    {
        float r = Mathf.Sqrt(u * u + v * v);
        float ring = Mathf.Abs(r - 0.58f) - 0.075f;
        float ang = Mathf.Atan2(v, u);
        float star = r - (0.2f + 0.12f * Mathf.Cos(ang * 5f));
        float d = Mathf.Min(ring, star);
        float a = Cover(d) * 0.95f;
        float sh = Cover(d - 0.05f) * 0.35f;
        var c = new Color(1, 1, 1, Mathf.Max(a, sh));
        if (a < sh) c = new Color(0.25f, 0.1f, 0.15f, sh);
        return c;
    });

    // kasik isareti
    public static Sprite SpoonMark => ArtOr("Pieces/ozel_kasik") ?? Make("spoon", (u, v) =>
    {
        float ru = (u + v) * 0.7071f, rv = (v - u) * 0.7071f;
        float bowl = Mathf.Sqrt((ru / 0.26f) * (ru / 0.26f) + ((rv - 0.3f) / 0.34f) * ((rv - 0.3f) / 0.34f)) - 1f;
        bowl *= 0.26f;
        float handle = RoundBox(ru, rv + 0.32f, 0.07f, 0.38f, 0.07f);
        float d = Mathf.Min(bowl, handle);
        float a = Cover(d) * 0.95f;
        float sh = Cover(d - 0.05f) * 0.35f;
        var c = new Color(1, 1, 1, Mathf.Max(a, sh));
        if (a < sh) c = new Color(0.25f, 0.1f, 0.15f, sh);
        return c;
    });

    // ---------- Engeller ve zemin ----------

    public static Sprite Box(int layers)
    {
        layers = Mathf.Clamp(layers, 1, 3);
        var art = ArtOr("Board/kutu" + layers);
        if (art != null) return art;
        return Make("box" + layers, (u, v) =>
        {
            float d = RoundBox(u, v, 0.9f, 0.9f, 0.16f);
            var body = layers == 1 ? LUUI.Hex("D9A66B") : layers == 2 ? LUUI.Hex("B9844B") : LUUI.Hex("94653A");
            var c = Shade(d, u, v, body, LUUI.Hex("F0C890"), LUUI.Hex("5E3B1E"), 0.4f);
            if (c.a <= 0) return c;
            // bant
            if (Mathf.Abs(v) < 0.12f) c = Color.Lerp(c, LUUI.Hex("E8D3A8"), 0.8f);
            if (layers >= 2 && Mathf.Abs(u) < 0.12f) c = Color.Lerp(c, LUUI.Hex("E8D3A8"), 0.8f);
            if (layers >= 3 && (Mathf.Abs(u - v) < 0.07f || Mathf.Abs(u + v) < 0.07f)) c = Color.Lerp(c, LUUI.Hex("C0392B"), 0.85f);
            return c;
        });
    }

    public static Sprite Jar => ArtOr("Board/kavanoz") ?? Make("jar", (u, v) =>
    {
        float d = RoundBox(u, v * 0.95f, 0.86f, 0.9f, 0.3f);
        float edge = Mathf.Abs(d + 0.05f) - 0.05f;
        float a = Cover(edge) * 0.85f;
        var c = new Color(0.82f, 0.95f, 1f, a);
        // cam ici hafif
        if (d < 0) { float fill = 0.16f; if (c.a < fill) c = new Color(0.8f, 0.94f, 1f, fill); }
        // parlama seridi
        if (d < -0.05f && Mathf.Abs(u + 0.5f - v * 0.2f) < 0.07f && v > -0.4f) c = new Color(1, 1, 1, 0.55f);
        // kapak
        if (v > 0.72f && Mathf.Abs(u) < 0.6f && d < 0.02f) c = Color.Lerp(LUUI.Hex("C8743A"), LUUI.Hex("8A4A1F"), (v - 0.72f) * 4f);
        return c;
    });

    public static Sprite Syrup => ArtOr("Board/serbet") ?? Make("syrup", (u, v) =>
    {
        float d = RoundBox(u, v, 0.94f, 0.94f, 0.22f);
        d += Mathf.Sin(u * 9f) * 0.015f + Mathf.Cos(v * 7f) * 0.015f;
        float a = Cover(d);
        if (a <= 0) return new Color(0, 0, 0, 0);
        var c = Color.Lerp(LUUI.Hex("D9822B"), LUUI.Hex("F7B955"), (v + 1f) * 0.5f);
        float hx = (u - 0.3f) / 0.4f, hy = (v - 0.5f) / 0.2f;
        c = Color.Lerp(c, Color.white, Mathf.Clamp01(1f - (hx * hx + hy * hy)) * 0.5f);
        c.a = a * 0.85f;
        return c;
    });

    public static Sprite Oven => ArtOr("Board/ocak") ?? Make("oven", (u, v) =>
    {
        float r = Mathf.Sqrt(u * u + v * v);
        float d = r - 0.94f;
        float a = Cover(d);
        if (a <= 0) return new Color(0, 0, 0, 0);
        var c = Color.Lerp(LUUI.Hex("8A4A1F"), LUUI.Hex("E0985A"), Smooth(0.95f, 0.75f, r));
        c = Color.Lerp(c, LUUI.Hex("A65A28"), Smooth(0.7f, 0.2f, r) * 0.7f);
        // dovme halkalar
        if (Mathf.Abs(Mathf.Repeat(r * 9f, 1f) - 0.5f) < 0.08f && r < 0.7f) c = Color.Lerp(c, LUUI.Hex("F3B57A"), 0.35f);
        c.a = a;
        return c;
    });

    // ocak asamalari: 1 hamur, 2 yufka, 3 baklava (hedef simgesi de bu)
    public static Sprite Pastry(int stage)
    {
        stage = Mathf.Clamp(stage, 1, 3);
        var art = ArtOr(stage == 1 ? "Board/hamur" : stage == 2 ? "Board/yufka" : "Board/baklava");
        if (art != null) return art;
        return Make("pastry" + stage, (u, v) =>
        {
            if (stage == 1)
            {
                float d = SMin(Circle(u, v, -0.2f, -0.05f, 0.45f), Circle(u, v, 0.25f, 0.05f, 0.4f), 0.2f);
                return Shade(d, u, v, LUUI.Hex("F6E2B8"), LUUI.Hex("FFF8E8"), LUUI.Hex("C9A46A"), 0.6f);
            }
            if (stage == 2)
            {
                float d = RoundBox(u, v, 0.78f, 0.5f, 0.16f);
                var c = Shade(d, u, v, LUUI.Hex("F3D48C"), LUUI.Hex("FFF1C4"), LUUI.Hex("B88A35"), 0.5f);
                if (c.a > 0.5f && Mathf.Repeat(v * 5f, 1f) < 0.12f) c = Color.Lerp(c, LUUI.Hex("C99A45"), 0.6f);
                return c;
            }
            {
                float ru = (u + v) * 0.7071f, rv = (v - u) * 0.7071f;
                float d = RoundBox(ru, rv, 0.62f, 0.62f, 0.1f);
                var c = Shade(d, u, v, LUUI.Hex("E9A93A"), LUUI.Hex("FFDC85"), LUUI.Hex("9A5E12"), 0.8f);
                if (c.a > 0.5f && -d > 0.08f)
                {
                    if (Mathf.Repeat((ru + rv) * 3.5f, 1f) < 0.08f) c = Color.Lerp(c, LUUI.Hex("B47318"), 0.6f);
                    if (Circle(u, v, 0, 0, 0.18f) < 0) c = Color.Lerp(LUUI.Hex("6FBF4A"), LUUI.Hex("3E8A2C"), (0.18f - Mathf.Sqrt(u * u + v * v)) * 3f);
                }
                return c;
            }
        });
    }

    // siparis paketi: kurdeleli pembe-beyaz tatli kutusu
    public static Sprite Package => ArtOr("Pieces/paket") ?? Make("package", (u, v) =>
    {
        float d = RoundBox(u, v + 0.06f, 0.78f, 0.66f, 0.14f);
        // kapak
        float lid = RoundBox(u, v - 0.5f, 0.86f, 0.18f, 0.1f);
        float body = Mathf.Min(d, lid);
        var c = Shade(body, u, v, LUUI.Hex("FFF1F4"), LUUI.Hex("FFFFFF"), LUUI.Hex("C98A9C"), 0.5f);
        if (c.a <= 0) return c;
        // pembe seritler
        if (lid > 0 && Mathf.Repeat(u * 3f + 10f, 1f) < 0.45f) c = Color.Lerp(c, LUUI.Hex("F07AA0"), 0.75f);
        if (lid <= 0) c = Color.Lerp(c, LUUI.Hex("E8508A"), 0.8f);
        // kurdele
        if (Mathf.Abs(u) < 0.1f) c = Color.Lerp(c, LUUI.Hex("F5B83D"), 0.9f);
        float bow = Mathf.Min(Circle(u, v, -0.2f, 0.78f, 0.16f), Circle(u, v, 0.2f, 0.78f, 0.16f));
        if (bow < 0) c = Color.Lerp(LUUI.Hex("F5B83D"), LUUI.Hex("C98A16"), Mathf.Clamp01(-bow * 4f));
        return c;
    });

    // bal: parlak, damlayan altin renk
    public static Sprite Honey => ArtOr("Board/bal") ?? Make("honey", (u, v) =>
    {
        float d = RoundBox(u, v, 0.92f, 0.9f, 0.3f);
        d = SMin(d, Circle(u, v, -0.45f, -0.95f, 0.14f), 0.12f);
        d = SMin(d, Circle(u, v, 0.35f, -1.0f, 0.1f), 0.1f);
        d += Mathf.Sin(u * 7f + 1f) * 0.02f;
        var c = Shade(d, u, v, LUUI.Hex("EFA21E"), LUUI.Hex("FFD970"), LUUI.Hex("9A5A08"), 1.2f);
        if (c.a > 0) c.a *= 0.96f;
        // petek deseni
        float hx = Mathf.Repeat(u * 3.2f, 1f) - 0.5f, hy = Mathf.Repeat(v * 3.2f + (Mathf.Floor(u * 3.2f) % 2) * 0.5f, 1f) - 0.5f;
        if (c.a > 0.5f && Mathf.Abs(Hexagon(hx, hy, 0.42f)) < 0.03f) c = Color.Lerp(c, LUUI.Hex("C47A10"), 0.35f);
        return c;
    });

    // yeni engeller (ArtAI/engel.py)
    public static Sprite Obs(LUObs k, int hp, int tint, int timer)
    {
        switch (k)
        {
            case LUObs.Chest: return ArtOr(hp >= timer ? "Board/sandik2" : "Board/sandik1") ?? Box(2);
            case LUObs.Fabric: return ArtOr("Board/kumas" + tint) ?? Piece(tint);
            case LUObs.Samovar: return ArtOr(timer <= 2 ? "Board/semaver_kizgin" : "Board/semaver") ?? Box(3);
            case LUObs.Mill: return ArtOr(hp <= 2 ? "Board/degirmen_catlak" : "Board/degirmen") ?? Box(3);
            default: return ArtOr("Board/cekirdek") ?? Box(1);
        }
    }
    public static Sprite Chest => Obs(LUObs.Chest, 2, 0, 0);
    public static Sprite Bird => ArtOr("Board/guvercin") ?? Soft;
    public static Sprite BirdFly => ArtOr("Board/guvercin_ucan") ?? Bird;
    public static Sprite Fog => ArtOr("Board/buhar") ?? Soft;
    public static Sprite Belt => ArtOr("Board/bant") ?? Tile;
    public static Sprite BeltArrow => ArtOr("Board/bant_ok") ?? Soft;
    public static Sprite Gate(int i) => ArtOr(i == 1 ? "Board/kapi_mavi" : "Board/kapi_turuncu") ?? Ring;
    // oynanmayan kareler: mermer taslar
    public static Sprite Marble(bool rose) => ArtOr(rose ? "Board/dolgu_mermer1" : "Board/dolgu_mermer2");

    // tahta karosu (rengi gorunumde verilir)
    public static Sprite Tile => Make("tile", (u, v) =>
    {
        float d = RoundBox(u, v, 0.96f, 0.96f, 0.18f);
        return new Color(1, 1, 1, Cover(d));
    });

    public static Sprite Soft => ArtOr("Pieces/isilti") ?? Make("soft", (u, v) =>
    {
        float r = Mathf.Sqrt(u * u + v * v);
        float a = Mathf.Pow(Mathf.Clamp01(1f - r), 2f);
        return new Color(1, 1, 1, a);
    }, 64);

    public static Sprite Ring => ArtOr("Pieces/halka") ?? Make("ring", (u, v) =>
    {
        float r = Mathf.Sqrt(u * u + v * v);
        float a = Cover(Mathf.Abs(r - 0.85f) - 0.08f);
        return new Color(1, 1, 1, a);
    });

    // onay isareti (hedef tamam)
    public static Sprite Check => (LUArt.Exists("Icons/ikon_tik") ? LUArt.Get("Icons/ikon_tik") : null) ?? Make("check", (u, v) =>
    {
        float d1 = SegDist(u, v, -0.55f, 0.0f, -0.15f, -0.4f);
        float d2 = SegDist(u, v, -0.15f, -0.4f, 0.6f, 0.45f);
        return new Color(1, 1, 1, Cover(Mathf.Min(d1, d2) - 0.13f));
    });

    static float SegDist(float px, float py, float ax, float ay, float bx, float by)
    {
        float pax = px - ax, pay = py - ay, bax = bx - ax, bay = by - ay;
        float h = Mathf.Clamp01((pax * bax + pay * bay) / (bax * bax + bay * bay));
        float dx = pax - bax * h, dy = pay - bay * h;
        return Mathf.Sqrt(dx * dx + dy * dy);
    }

    public static Sprite Square => Make("square", (u, v) => Color.white, 8);
}
