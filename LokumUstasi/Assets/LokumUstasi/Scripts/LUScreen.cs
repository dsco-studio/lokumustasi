using System.Collections;
using UnityEngine;

// Tum ekranlarin ortak temeli: ilk gosterimde kendini kurar, yumusakca acilip kapanir.
public abstract class LUScreen : MonoBehaviour
{
    public CanvasGroup Group { get; private set; }
    public RectTransform Rt => (RectTransform)transform;
    public bool Visible { get; private set; }
    bool built;

    public static T Make<T>(Transform parent, string name) where T : LUScreen
    {
        var rt = LUUI.Stretch(LUUI.Node(parent, name));
        var s = rt.gameObject.AddComponent<T>();
        s.Group = LUUI.Group(rt.gameObject);
        rt.gameObject.SetActive(false);
        return s;
    }

    protected abstract void Build();
    protected virtual void OnShow() { }
    protected virtual void OnHide() { }
    // Android geri tusu: ekran tusu kullandiysa true doner
    public virtual bool Back() => false;

    // centik ve alt cubuk gibi ekran kenarlarindan uzak duran icerik alani
    protected RectTransform SafeArea(string name = "Icerik")
    {
        var rt = LUUI.Stretch(LUUI.Node(transform, name));
        rt.gameObject.AddComponent<LUSafeArea>();
        return rt;
    }

    public void EnsureBuilt()
    {
        if (built) return;
        built = true;
        Build();
    }

    public void Show(float fade = 0.35f)
    {
        EnsureBuilt();
        gameObject.SetActive(true);
        StopAllCoroutines();
        Visible = true;
        Group.blocksRaycasts = true;
        Group.alpha = fade > 0 ? 0f : 1f;
        OnShow();
        if (fade > 0) StartCoroutine(LUUI.Fade(Group, 1f, fade));
    }

    public void Hide(float fade = 0.3f)
    {
        if (!Visible && !gameObject.activeSelf) return;
        Visible = false;
        Group.blocksRaycasts = false;
        OnHide();
        if (!gameObject.activeInHierarchy) { gameObject.SetActive(false); return; }
        StopAllCoroutines();
        StartCoroutine(HideCo(fade));
    }

    IEnumerator HideCo(float f)
    {
        if (f > 0) yield return LUUI.Fade(Group, 0f, f);
        gameObject.SetActive(false);
    }
}

// Telefonun centigi ve alt kenari icin icerigi guvenli alana sigdirir
public class LUSafeArea : MonoBehaviour
{
    Rect last;
    Vector2Int lastSize;

    void Update()
    {
        var sa = Screen.safeArea;
        var size = new Vector2Int(Screen.width, Screen.height);
        if (sa == last && size == lastSize) return;
        last = sa;
        lastSize = size;
        if (Screen.width <= 0 || Screen.height <= 0) return;
        var rt = (RectTransform)transform;
        rt.anchorMin = new Vector2(sa.xMin / Screen.width, sa.yMin / Screen.height);
        rt.anchorMax = new Vector2(sa.xMax / Screen.width, sa.yMax / Screen.height);
        rt.offsetMin = rt.offsetMax = Vector2.zero;
    }
}
