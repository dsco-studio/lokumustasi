using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Arayuz yardimcilari: renkler, yazi tipleri, kod ile uretilen yuvarlak koseli gorseller,
// buton/panel/yazi fabrikalari ve kucuk animasyon yardimcilari.
public static class LUUI
{
    // ---------- Renk paleti (tasarim dosyasindaki ile ayni) ----------
    public static readonly Color Walnut = Hex("2B1620");
    public static readonly Color WalnutPanel = Hex("4A2536");
    public static readonly Color DarkPill = Hex("1E0E16");
    public static readonly Color PillBorder = Hex("6B3A4E");
    public static readonly Color Cream = Hex("FFF3E2");
    public static readonly Color CreamDark = Hex("F3DFC4");
    public static readonly Color CreamShadow = Hex("D2B38E");
    public static readonly Color Copper = Hex("C8743A");
    public static readonly Color CopperDark = Hex("8A4A1F");
    public static readonly Color Gold = Hex("F5B83D");
    public static readonly Color GoldDark = Hex("C98A16");
    public static readonly Color Green = Hex("3FB8A8");
    public static readonly Color GreenDark = Hex("23857A");
    public static readonly Color Emerald = Hex("2E9A3A");   // satin alma / onay
    public static readonly Color Ink = Hex("3A1F2B");
    public static readonly Color InkSoft = Hex("6E5060");
    public static readonly Color Muted = Hex("D8BFA8");
    public static readonly Color Rose = Hex("E8608A");
    public static readonly Color RoseDark = Hex("B03C64");
    public static readonly Color Disabled = Hex("CDB89A");

    public static Color Hex(string hex)
    {
        ColorUtility.TryParseHtmlString("#" + hex, out var c);
        return c;
    }

    public static Color A(Color c, float a) { c.a = a; return c; }

    // ---------- Yazi tipleri ----------
    static Font titleFont, bodyFont, fancyFont;

    // Resources/Fonts/ altina Caladea-Bold.ttf (Osmanli havasinda kalem serifli) ve Nunito-Bold.ttf
    // konursa onlar kullanilir; yoksa Unity'nin yerlesik yazi tipine duser.
    public static Font TitleFont
    {
        get
        {
            if (titleFont == null)
                titleFont = Resources.Load<Font>("Fonts/Sansita-ExtraBold") ?? Builtin();
            return titleFont;
        }
    }

    // sancak basliklari ve buyuk oyna dugmesi: logodaki gibi kivrimli
    public static Text Fancy(Text t)
    {
        if (fancyFont == null) fancyFont = Resources.Load<Font>("Fonts/SansitaSwashed-ExtraBold") ?? TitleFont;
        t.font = fancyFont;
        // sancaklarda kutu payi elle ayarli; dugmelerde genel ortalama gecerli
        if (t.transform.parent == null || t.transform.parent.name != "Yuz") t.GetComponent<LUOptical>().enabled = false;
        return t;
    }

    // dikey kaydirilan liste (Carsi, rehber)
    public static RectTransform ScrollList(RectTransform safe, float top, out ScrollRect scroll)
    {
        var view = Node(safe, "Liste");
        view.anchorMin = Vector2.zero; view.anchorMax = Vector2.one;
        view.offsetMin = new Vector2(0, 20); view.offsetMax = new Vector2(0, -top);
        view.gameObject.AddComponent<RectMask2D>();
        view.gameObject.AddComponent<Image>().color = new Color(0, 0, 0, 0);
        scroll = view.gameObject.AddComponent<ScrollRect>();
        scroll.horizontal = false;
        scroll.scrollSensitivity = 30;
        var content = Node(view, "Icerik");
        content.anchorMin = new Vector2(0, 1); content.anchorMax = new Vector2(1, 1);
        content.pivot = new Vector2(0.5f, 1);
        content.offsetMin = content.offsetMax = Vector2.zero;
        var vl = content.gameObject.AddComponent<VerticalLayoutGroup>();
        vl.spacing = 12;
        vl.padding = new RectOffset(18, 18, 10, 160);
        vl.childControlWidth = true; vl.childControlHeight = true;
        vl.childForceExpandWidth = true; vl.childForceExpandHeight = false;
        content.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        scroll.content = content;
        scroll.viewport = view;
        return content;
    }

    public static Font BodyFont
    {
        get
        {
            if (bodyFont == null)
                bodyFont = Resources.Load<Font>("Fonts/Sansita-Bold") ?? Builtin();
            return bodyFont;
        }
    }

    static Font Builtin() => Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

    // ---------- Kodla uretilen gorseller ----------
    static Sprite rounded, circle, softCircle, gradient, softSquare, gear;

    // 9 dilimli yuvarlak koseli kare (kose yaricapi 48 piksel)
    public static Sprite Rounded
    {
        get
        {
            if (rounded) return rounded;
            const int S = 128, R = 48;
            var tex = NewTex(S, S);
            var px = new Color32[S * S];
            for (int y = 0; y < S; y++)
                for (int x = 0; x < S; x++)
                {
                    float cx = Mathf.Clamp(x + 0.5f, R, S - R);
                    float cy = Mathf.Clamp(y + 0.5f, R, S - R);
                    float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(cx, cy));
                    float a = Mathf.Clamp01(R - d + 0.5f);
                    px[y * S + x] = new Color32(255, 255, 255, (byte)(a * 255));
                }
            tex.SetPixels32(px);
            tex.Apply();
            rounded = Sprite.Create(tex, new Rect(0, 0, S, S), new Vector2(0.5f, 0.5f), 100f, 0,
                                    SpriteMeshType.FullRect, new Vector4(R, R, R, R));
            return rounded;
        }
    }

    public static Sprite Circle
    {
        get
        {
            if (circle) return circle;
            circle = RadialSprite(128, false);
            return circle;
        }
    }

    // ayarlar simgesi: disli carki (kenarlari yumusatilmis)
    public static Sprite Gear
    {
        get
        {
            if (gear) return gear;
            const int S = 128;
            var tex = NewTex(S, S);
            var px = new Color32[S * S];
            float c = S / 2f;
            for (int y = 0; y < S; y++)
                for (int x = 0; x < S; x++)
                {
                    float dx = x + 0.5f - c, dy = y + 0.5f - c;
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    float ang = Mathf.Atan2(dy, dx);
                    // 8 dis: yumusak kare dalga
                    float wave = Mathf.Clamp01(Mathf.Cos(ang * 8f) * 3f + 0.5f);
                    float outer = 44f + 14f * wave;
                    float a = Mathf.Clamp01(outer - d + 0.5f) * Mathf.Clamp01(d - 20f + 0.5f);
                    px[y * S + x] = new Color32(255, 255, 255, (byte)(a * 255f));
                }
            tex.SetPixels32(px);
            tex.Apply();
            gear = Sprite.Create(tex, new Rect(0, 0, S, S), new Vector2(0.5f, 0.5f), 100f);
            return gear;
        }
    }

    // ortasi dolu, kenarlara dogru yumusakca kaybolan daire (isik, toz, parlama icin)
    public static Sprite SoftCircle
    {
        get
        {
            if (softCircle) return softCircle;
            softCircle = RadialSprite(64, true);
            return softCircle;
        }
    }

    static Sprite RadialSprite(int S, bool soft)
    {
        var tex = NewTex(S, S);
        var px = new Color32[S * S];
        float r = S / 2f;
        for (int y = 0; y < S; y++)
            for (int x = 0; x < S; x++)
            {
                float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(r, r));
                float a = soft ? Mathf.Pow(Mathf.Clamp01(1f - d / r), 2f) : Mathf.Clamp01(r - d);
                px[y * S + x] = new Color32(255, 255, 255, (byte)(a * 255));
            }
        tex.SetPixels32(px);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, S, S), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect);
    }

    // yukarida seffaf, asagida opak dikey gecis (altyazi ve karartma icin)
    public static Sprite Gradient
    {
        get
        {
            if (gradient) return gradient;
            const int H = 128;
            var tex = NewTex(4, H);
            var px = new Color32[4 * H];
            for (int y = 0; y < H; y++)
            {
                float t = 1f - y / (float)(H - 1);
                byte a = (byte)(Mathf.SmoothStep(0f, 1f, t) * 255);
                for (int x = 0; x < 4; x++) px[y * 4 + x] = new Color32(255, 255, 255, a);
            }
            tex.SetPixels32(px);
            tex.Apply();
            gradient = Sprite.Create(tex, new Rect(0, 0, 4, H), new Vector2(0.5f, 0.5f), 100f);
            return gradient;
        }
    }

    // kenarlari yumusak kare (hali golgesi icin)
    public static Sprite SoftSquare
    {
        get
        {
            if (softSquare) return softSquare;
            const int S = 128;
            var tex = NewTex(S, S);
            var px = new Color32[S * S];
            for (int y = 0; y < S; y++)
                for (int x = 0; x < S; x++)
                {
                    float ex = Mathf.Min(x, S - 1 - x) / (S * 0.18f);
                    float ey = Mathf.Min(y, S - 1 - y) / (S * 0.18f);
                    float a = Mathf.Clamp01(Mathf.Min(ex, ey));
                    a = a * a * (3f - 2f * a);
                    px[y * S + x] = new Color32(255, 255, 255, (byte)(a * 255));
                }
            tex.SetPixels32(px);
            tex.Apply();
            softSquare = Sprite.Create(tex, new Rect(0, 0, S, S), new Vector2(0.5f, 0.5f), S);
            return softSquare;
        }
    }

    static Texture2D NewTex(int w, int h)
    {
        var t = new Texture2D(w, h, TextureFormat.RGBA32, false);
        t.wrapMode = TextureWrapMode.Clamp;
        t.filterMode = FilterMode.Bilinear;
        return t;
    }

    // ---------- Yerlesim yardimcilari ----------

    public static RectTransform Node(Transform parent, string name)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.layer = 5; // UI
        var rt = (RectTransform)go.transform;
        rt.SetParent(parent, false);
        return rt;
    }

    public static RectTransform Stretch(RectTransform rt, float l = 0, float b = 0, float r = 0, float t = 0)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = new Vector2(l, b);
        rt.offsetMax = new Vector2(-r, -t);
        return rt;
    }

    // anchor: ekranin neresine baglanacagi (0..1), pos: o noktadan uzaklik, size: boyut
    public static RectTransform Place(RectTransform rt, Vector2 anchor, Vector2 pos, Vector2 size, Vector2? pivot = null)
    {
        rt.anchorMin = rt.anchorMax = anchor;
        rt.pivot = pivot ?? anchor;
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        return rt;
    }

    // yatayda iki kenara yapisik, dikeyde sabit yukseklik
    public static RectTransform Band(RectTransform rt, float anchorY, float y, float height, float side = 0, float pivotY = 0.5f)
    {
        rt.anchorMin = new Vector2(0, anchorY);
        rt.anchorMax = new Vector2(1, anchorY);
        rt.pivot = new Vector2(0.5f, pivotY);
        rt.anchoredPosition = new Vector2(0, y);
        rt.sizeDelta = new Vector2(-side * 2, height);
        return rt;
    }

    // ---------- Gorsel ve yazi fabrikalari ----------

    public static Image Img(Transform parent, string name, Sprite sprite, Color color, bool raycast = false)
    {
        var rt = Node(parent, name);
        var img = rt.gameObject.AddComponent<Image>();
        img.sprite = sprite;
        img.color = color;
        img.raycastTarget = raycast;
        img.preserveAspect = sprite != null && sprite != Rounded;
        return img;
    }

    public static Image Panel(Transform parent, string name, Color color, float radius = 32f, bool raycast = false)
    {
        var img = Img(parent, name, Rounded, color, raycast);
        img.type = Image.Type.Sliced;
        img.pixelsPerUnitMultiplier = 48f / Mathf.Max(1f, radius);
        img.preserveAspect = false;
        LUSkin.ApplyPanel(img, color);   // cizim varsa 9 dilimli gorsel
        return img;
    }

    public static Text Txt(Transform parent, string name, string text, int size, Color color,
                           bool title = false, TextAnchor align = TextAnchor.MiddleCenter)
    {
        if (LUSave.bigText && size <= 46) size = Mathf.RoundToInt(size * 1.15f);   // buyuk yazi: kucuk yazilar buyur, sigmazsa LUSigdir kucultur
        var rt = Node(parent, name);
        var t = rt.gameObject.AddComponent<Text>();
        t.font = title ? TitleFont : BodyFont;
        t.fontSize = size;
        t.color = color;
        t.text = text;
        t.alignment = align;
        t.supportRichText = true;
        t.raycastTarget = false;
        t.horizontalOverflow = HorizontalWrapMode.Wrap;
        t.verticalOverflow = VerticalWrapMode.Overflow;
        t.lineSpacing = 1.05f;
        rt.gameObject.AddComponent<LUOptical>();   // golge/kenar eklenmeden once: onlar da kayar
        if (LULoc.Wide || LUSave.bigText) rt.gameObject.AddComponent<LUSigdir>();
        return t;
    }

    public static void Outline(Graphic g, Color c, float dist = 3f)
    {
        if (g.GetComponent<LUSkinFit>() != null) return;   // cizimin kendi kenari var
        var o = g.gameObject.AddComponent<Outline>();
        o.effectColor = c;
        o.effectDistance = new Vector2(dist, -dist);
    }

    public static void DropShadow(Graphic g, Color c, float dist = 6f)
    {
        var s = g.gameObject.AddComponent<Shadow>();
        s.effectColor = c;
        s.effectDistance = new Vector2(0, -dist);
    }

    // tam ekran kaplayan (gerekirse kirpilan) arka plan gorseli
    public static Image Cover(Transform parent, string name, Sprite sprite)
    {
        var holder = Stretch(Node(parent, name));
        var img = Img(holder, "Gorsel", sprite, Color.white);
        img.preserveAspect = false;
        var fit = img.gameObject.AddComponent<AspectRatioFitter>();
        fit.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
        fit.aspectRatio = sprite != null ? sprite.rect.width / sprite.rect.height : 0.6667f;
        return img;
    }

    // ---------- Butonlar ----------

    public class ButtonParts
    {
        public RectTransform root;
        public Button button;
        public Image face, shadow;
        public Text label;
        public Image icon;
    }

    // kabarik oyun butonu: alttaki koyu golge + ustteki renkli yuz, basinca hafif cokme
    public static ButtonParts Btn(Transform parent, string name, string label, Color face, Color shadow,
                                  Color textColor, int fontSize, UnityAction onClick, float radius = 36f, float depth = 10f)
    {
        var p = new ButtonParts();
        p.root = Node(parent, name);

        p.shadow = Panel(p.root, "Golge", shadow, radius);
        Stretch(p.shadow.rectTransform, 0, 0, 0, depth);

        p.face = Panel(p.root, "Yuz", face, radius, true);
        Stretch(p.face.rectTransform, 0, depth, 0, 0);

        p.label = Txt(p.face.rectTransform, "Yazi", label, fontSize, textColor, true);
        Stretch(p.label.rectTransform, 12, 0, 12, 0);

        p.button = p.root.gameObject.AddComponent<Button>();
        p.button.targetGraphic = p.face;
        p.button.transition = Selectable.Transition.None;
        var nav = new Navigation { mode = Navigation.Mode.None };
        p.button.navigation = nav;
        if (onClick != null) p.button.onClick.AddListener(onClick);
        p.button.onClick.AddListener(() => LUAudio.Click());

        var press = p.root.gameObject.AddComponent<LUPress>();
        press.face = p.face.rectTransform;
        press.depth = depth;
        // cizim varsa: parlak 3B dugme gorseli (golge ve dudak icinde)
        if (LUSkin.ApplyButton(p.face, face))
        {
            p.shadow.enabled = false;
            bool light = textColor.r * 0.3f + textColor.g * 0.59f + textColor.b * 0.11f > 0.6f;
            if (light)
            {
                var ol = p.label.gameObject.AddComponent<Outline>();
                ol.effectColor = A(Color.black, 0.28f);
                ol.effectDistance = new Vector2(2f, -2f);
            }
            var sh = p.label.gameObject.AddComponent<Shadow>();
            sh.effectColor = A(Color.black, light ? 0.35f : 0.12f);
            sh.effectDistance = new Vector2(0, -3);
        }
        return p;
    }

    // baslik sancagi: kavisli ipek serit (dilimlenmez, kutuya oturur; en/boy ~4.3)
    public static void Ribbon(Image img, bool blue = false)
    {
        var s = LUSkin.Art(blue ? "UI/sancak_mavi" : "UI/sancak_pembe");
        if (s == null) return;
        var fit = img.GetComponent<LUSkinFit>();
        if (fit != null) fit.off = true;
        img.sprite = s; img.type = Image.Type.Simple; img.color = Color.white; img.preserveAspect = true;
    }

    // son cumle bolunmesin: "Bugun kalan: 3" satir sonunda tek basina "3" birakmaz
    public static string SonCumle(string s) { int i = s.LastIndexOf(". "); return i < 0 ? s : s.Substring(0, i + 2) + s.Substring(i + 2).Replace(' ', '\u00A0'); }

    // kurdele yazisi: iki uctaki papatyalarin arasinda kalir (resim oranini korudugu icin cizilen en hesaba katilir), sigmazsa kuculur
    public static Text RibbonText(Text t, float w, float h, float bir, float iki, int enaz = 30)
    {
        float en = Mathf.Min(w, h * 4.255f), ic = (w - en) * 0.5f + en * 0.183f, pay = Mathf.Max(0f, (h - bir - iki - t.fontSize * 1.36f) * 0.5f);   // pay: kutu tek satirlik kalsin, iki satira bolunmesin
        Stretch(t.rectTransform, ic, bir + pay, ic, iki + pay);
        return OneLine(t, enaz);
    }

    // yesil cini madalyon icinde tik
    public static Image CheckMark(Transform parent, string name)
    {
        var s = LUSkin.Art("UI/onay");
        return Img(parent, name, s != null ? s : Circle, s != null ? Color.white : Green);
    }

    // dugmeye ust tarafta ikon ekler, yaziyi alta kaydirir
    public static Image AddIcon(ButtonParts p, Sprite icon, float size, float y = 0.62f, float labelSize = -1)
    {
        if (icon == null) return null;
        var img = Img(p.face.rectTransform, "Ikon", icon, Color.white);
        img.preserveAspect = true;
        Place(img.rectTransform, new Vector2(0.5f, y), Vector2.zero, new Vector2(size, size));
        if (labelSize > 0)
        {
            p.label.fontSize = (int)labelSize;
            p.label.alignment = TextAnchor.LowerCenter;
            p.label.rectTransform.offsetMin = new Vector2(4, 22);
        }
        return img;
    }

    // tam ekran arka plan cizimi ya da duz renk
    public static Image Backdrop(Transform parent, string art, Color fallback)
    {
        if (LUArt.Exists(art))
        {
            var c = Cover(parent, "Zemin", LUArt.Get(art));
            c.raycastTarget = true;
            LUTente.Ekle(parent, 170f);
            return c;
        }
        var bg = Img(parent, "Zemin", null, fallback, true);
        Stretch(bg.rectTransform);
        return bg;
    }

    // acik sayfa zemininde baslik yazisi: koyu yazi, krem kalin kenar
    public static Text SayfaYazi(Text t) { t.color = Ink; return LUHale.Ekle(t, Cream, 5f, 0f); }

    // dugmenin rengini degistir (cizim varsa gorselini)
    public static void Recolor(ButtonParts p, Color c)
    {
        if (!LUSkin.ApplyButton(p.face, c)) p.face.color = c;
    }

    // ikonlu kucuk kare buton (dukkan dugmesi vb.)
    public static ButtonParts IconBtn(Transform parent, string name, Sprite icon, Color face, Color shadow,
                                      UnityAction onClick, float iconScale = 0.8f)
    {
        var p = Btn(parent, name, "", face, shadow, Color.white, 10, onClick, 30f, 8f);
        p.icon = Img(p.face.rectTransform, "Ikon", icon, Color.white);
        float m = (1f - iconScale) * 0.5f;
        p.icon.rectTransform.anchorMin = new Vector2(m, m);
        p.icon.rectTransform.anchorMax = new Vector2(1 - m, 1 - m);
        p.icon.rectTransform.offsetMin = p.icon.rectTransform.offsetMax = Vector2.zero;
        return p;
    }

    // yuvarlak pembe rozet: sayi, "+" ya da "!" tam ortada (cizimin altindaki golge payi dusulur)
    public static Text Badge(Transform parent, string name, string text, int size, float box, out RectTransform root)
    {
        root = Panel(parent, name, Rose, 36f).rectTransform;
        root.sizeDelta = new Vector2(box, box);
        var t = OneLine(Txt(root, "Sayi", text, size, Color.white, true), 16);
        Stretch(t.rectTransform, box * 0.12f, box * 0.07f, box * 0.12f, box * 0.03f);
        return t;
    }

    // ---------- Coin gostergesi ----------

    // tek satirlik yazi: sigmazsa kuculur, ikinci satira gecmez ve tasmaz (kutu yuksekligi tek satirlik olmali)
    public static Text OneLine(Text t, int min = 20)
    {
        t.resizeTextForBestFit = true; t.resizeTextMinSize = min; t.resizeTextMaxSize = t.fontSize;
        t.verticalOverflow = VerticalWrapMode.Truncate;
        return t;
    }

    // para / yildiz kutusu (butun ekranlarda ayni): solda ikon, sayi kalan boslugun tam ortasinda
    public static Text StatPill(Transform parent, string icon, Vector2 anchor, Vector2 pos, float width, out RectTransform root, float rightPad = 34f)
    {
        var bg = Img(parent, icon == "ikon_yildiz" ? "YildizKutusu" : "AltinKutusu", null, Color.white);
        LUSkin.Use(bg, "UI/kapsul_sade", new Vector4(66, 59, 66, 59));
        root = bg.rectTransform;
        Place(root, anchor, pos, new Vector2(width, 92));
        var ic = Img(root, "Ikon", LUSkin.Icon(icon, Circle), Color.white);
        Place(ic.rectTransform, new Vector2(0, 0.5f), new Vector2(-4, 2), new Vector2(96, 96), new Vector2(0, 0.5f));
        var t = OneLine(Txt(root, "Sayi", "0", 46, Cream, true), 24);
        bool yil = icon == "ikon_yildiz"; Stretch(t.rectTransform, yil ? 98 : 92, 15, yil ? 24 : rightPad, 15);   // dar yildiz kutusunda uc haneli sayi yildiza degmesin
        var st = root.gameObject.AddComponent<LUStat>();
        st.label = t; st.icon = ic.rectTransform;
        if (icon == "ikon_yildiz") st.get = () => LUSave.stars; else st.get = () => LUSave.coins;
        st.Snap();
        return t;
    }

    // ---------- Animasyon yardimcilari ----------

    public static float EaseOut(float t) => 1f - (1f - t) * (1f - t) * (1f - t);
    public static float EaseInOut(float t) => t * t * (3f - 2f * t);
    public static float BackOut(float t)
    {
        const float s = 1.70158f;
        t -= 1f;
        return t * t * ((s + 1f) * t + s) + 1f;
    }

    public static IEnumerator Fade(CanvasGroup cg, float to, float dur)
    {
        float from = cg.alpha;
        for (float t = 0; t < dur; t += Time.unscaledDeltaTime)
        {
            cg.alpha = Mathf.Lerp(from, to, EaseInOut(t / dur));
            yield return null;
        }
        cg.alpha = to;
    }

    public static IEnumerator Pop(Transform tr, float dur = 0.45f, float from = 0.4f)
    {
        if (LUSave.calm) { tr.localScale = Vector3.one; yield break; }
        for (float t = 0; t < dur; t += Time.unscaledDeltaTime)
        {
            tr.localScale = Vector3.one * Mathf.LerpUnclamped(from, 1f, BackOut(t / dur));
            yield return null;
        }
        tr.localScale = Vector3.one;
    }

    public static CanvasGroup Group(GameObject go)
    {
        var cg = go.GetComponent<CanvasGroup>();
        if (cg == null) cg = go.AddComponent<CanvasGroup>();
        return cg;
    }
}

// Basinca butonun yuzunu golgesinin uzerine "gommek" icin
public class LUPress : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    public RectTransform face;
    public float depth = 10f;
    bool down;

    public void OnPointerDown(PointerEventData e) { Set(true); }
    public void OnPointerUp(PointerEventData e) { Set(false); }
    public void OnPointerExit(PointerEventData e) { Set(false); }

    void Set(bool d)
    {
        if (face == null || d == down) return;
        down = d;
        var b = GetComponent<Button>();
        if (d && b != null && !b.interactable) { down = false; return; }
        float off = d ? depth * 0.7f : 0f;
        face.offsetMin = new Vector2(face.offsetMin.x, depth - off);
        face.offsetMax = new Vector2(face.offsetMax.x, -off);
    }
}
