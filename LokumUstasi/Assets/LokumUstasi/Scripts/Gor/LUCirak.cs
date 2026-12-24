using UnityEngine;

// 3B lokum ciragi: tek orgu, tek cizim. Kol, goz, agiz, sapka, ayak ve elindeki alet LKCirak golgelendiricisinde oynar; burada yalniz acilar verilir.
public class LUCirak : MonoBehaviour
{
    public enum Is { Dur, Karistir, Ele, Tasi, Ac, Paketle, Sun }
    static readonly int iGov = Shader.PropertyToID("uGov"), iYuz = Shader.PropertyToID("uYuz"), iBak = Shader.PropertyToID("uBak"), iKol = Shader.PropertyToID("uKol"), iAlet = Shader.PropertyToID("uAlet"), iAyak = Shader.PropertyToID("uAyak"), iSap = Shader.PropertyToID("uSap");
    public Transform T; Material m; public Is Isi; public string Ad;
    public Vector3 Yer; public float Aci, Yatik = 24, Olcek = 1;                     // ayaklarinin dunyadaki yeri, donusu, yuzu kameraya donsun diye geriye yatma
    public float Hiz = 1, Yuru;                                                       // is temposu; yurume (0 durur, 1 yurur)
    public float Faz; public Vector2 Bakis; public bool BakisVar;                     // is dongusunun fazi (radyan); bakilan yon (-1..1)
    float zaman, kirpT, kirp, sevT, telas, telasH, uzT, sev, uz, bakT, zip = 1, zipV, ziplaT = -1, ziplaG, sapV, sap, terT, kas; Vector2 bak, bakH; Vector4 kol;

    public static LUCirak Kur(Transform ust, string model, Is isi)
    {
        var t = LUModel.Bos(model, ust); var c = t.gameObject.AddComponent<LUCirak>(); c.T = t; c.Ad = model; c.Isi = isi; c.m = LUModel.Malzeme("LKCirak"); c.m.SetVector(LUModel.iTon, Vector4.one); LUModel.Koy(t, "Govde", LUModel.Orgu(model), c.m); c.zaman = Random.value * 20; c.kirpT = Random.Range(.6f, 3.5f); c.bakT = Random.Range(.5f, 2f); c.Uygula(0); return c;
    }
    void OnDestroy() { if (m != null) Destroy(m); }

    public void Sevin(float s = 1.3f, float zipla = 1) { sevT = Mathf.Max(sevT, s); uzT = 0; if (zipla > 0 && ziplaT < 0) { ziplaT = 0; ziplaG = zipla; } }
    public void Uzul(float s = 1.6f) { uzT = Mathf.Max(uzT, s); sevT = 0; }
    public void Esne(float g) { zipV -= g * 4.4f; }                                   // jole gibi titreme
    public bool Telas { set => telasH = value ? 1 : 0; }
    public bool Sevincli => sev > .5f; public float Zipkin { get; private set; }      // o anki ziplama yuksekligi

    void LateUpdate() { Uygula(Mathf.Min(Time.deltaTime, .05f)); }
    void Uygula(float dt)
    {
        bool sakin = LUSave.calm; zaman += dt; float t = zaman; sevT -= dt; uzT -= dt; telas = Mathf.MoveTowards(telas, telasH, dt * 2.5f); sev = Mathf.MoveTowards(sev, sevT > 0 ? 1 : 0, dt * 8); uz = Mathf.MoveTowards(uz, uzT > 0 ? 1 : 0, dt * 6);
        float tempo = Hiz * (1 + telas * .75f) * (1 - uz * .85f) * (sakin ? .55f : 1), calis = 1 - sev; Faz += dt * tempo * 5.4f * Mathf.Lerp(.25f, 1, calis);
        kirpT -= dt; if (kirpT <= 0) { kirpT = Random.value < .22f ? .18f : Random.Range(1.8f, 4.4f); kirp = 1; } kirp = Mathf.MoveTowards(kirp, 0, dt * 7);
        bakT -= dt; if (bakT <= 0) { bakT = Random.Range(1.0f, 3.2f); bakH = Random.value < .45f ? Vector2.zero : new Vector2(Random.Range(-1f, 1f), Random.Range(-1f, .8f)); kas = Random.value < .25f ? 1 : 0; } bak = Vector2.Lerp(bak, BakisVar ? Bakis : bakH, 1 - Mathf.Exp(-8 * dt));
        // jole titremesi + ziplama
        if (dt > 0) { zipV += ((1 - zip) * 250 - zipV * 13) * dt; zip = Mathf.Clamp(zip + zipV * dt, .66f, 1.36f); } float hy = 0;
        if (ziplaT >= 0) { ziplaT += dt * 2.6f; float k = ziplaT % 1f; if (ziplaT > (sevT > .35f ? 99 : 1)) { ziplaT = -1; zipV -= 3.2f; } else { hy = Mathf.Sin(k * Mathf.PI) * .46f * ziplaG * (sakin ? .4f : 1); if (k < dt * 3.2f) zipV -= 1.6f; } } Zipkin = hy * Olcek;
        float sf = Mathf.Sin(Faz), cf = Mathf.Cos(Faz), nefes = Mathf.Sin(t * 2.1f) * .012f, yana = 0, one = 0, sagaDon = 0, bob = 0; var kolH = Vector4.zero; var alet = Vector4.zero; var ayak = Vector4.zero;
        switch (Isi)
        {
            case Is.Karistir: kolH = new Vector4(.12f + sf * .20f, cf * .10f, .12f + sf * .20f, -cf * .10f); alet = new Vector4(cf * .15f, 0, sf * .15f, cf * .07f); yana = cf * .035f; one = -sf * .03f; sagaDon = cf * 4; break;
            case Is.Ele: float el = Mathf.Sin(Faz * 2.6f); kolH = new Vector4(0, el * .07f, 0, -el * .07f); alet = new Vector4(el * .06f, Mathf.Abs(el) * .02f, 0, -el * .05f); yana = -el * .018f; bob = Mathf.Abs(el) * .012f; break;
            case Is.Ac: kolH = new Vector4(sf * .16f, 0, sf * .16f, 0); one = sf * .07f; bob = sf * .01f; break;
            case Is.Paketle: float p = Mathf.Max(0, sf); kolH = new Vector4(-.05f + p * .30f, .10f - p * .22f, -.05f + p * .30f, .16f - p * .26f); one = p * .05f; yana = cf * .02f; break;
            case Is.Tasi: kolH = new Vector4(sf * .03f, 0, -sf * .03f, 0); break;
            case Is.Sun: float su = Mathf.Sin(t * 1.7f); kolH = new Vector4(.02f + su * .045f, 0, .02f + su * .045f, 0); sagaDon = Mathf.Sin(t * .8f) * 4; yana = Mathf.Sin(t * .8f) * .02f; break;   // ikram tepsisini uzatir
        }
        if (Yuru > .01f) { float a = Faz * 1.5f; ayak = new Vector4(Mathf.Max(0, Mathf.Sin(a)) * .15f, Mathf.Cos(a) * .15f, Mathf.Max(0, -Mathf.Sin(a)) * .15f, -Mathf.Cos(a) * .15f) * Yuru; bob += Mathf.Abs(Mathf.Sin(a)) * .055f * Yuru; yana += Mathf.Sin(a) * .035f * Yuru; }
        // sevinc: kollar havada (tasiyanlar tepsiyi biraz kaldirir) · uzgun: kollar iner
        if (sev > .01f) { float s = Mathf.Sin(t * 15) * .16f; var yk = Isi == Is.Tasi || Isi == Is.Sun ? new Vector4(.28f, 0, .28f, 0) : new Vector4(2.05f + s, .34f, 2.05f - s, .34f); kolH = Vector4.Lerp(kolH, yk, sev); if (Isi != Is.Tasi && Isi != Is.Sun) yana = Mathf.Lerp(yana, Mathf.Sin(t * 9) * .05f, sev); }
        if (uz > .01f && Isi != Is.Tasi && Isi != Is.Sun) kolH = Vector4.Lerp(kolH, new Vector4(-.35f, -.12f, -.35f, -.12f), uz); one += uz * .06f;
        kol = Vector4.Lerp(kol, kolH, dt > 0 ? 1 - Mathf.Exp(-16 * dt) : 1); if (sev > .3f && Isi != Is.Tasi) alet = Vector4.zero;
        if (Isi == Is.Sun) alet = new Vector4(0, Mathf.Sin(kol.x) * .93f, (1 - Mathf.Cos(kol.x)) * .93f, 0);   // tepsi ellerle birlikte kalkar
        // sapka: gecikerek gelir
        float sh = -(yana * 2.2f); sapV += ((sh - sap) * 120 - sapV * 11) * dt; sap += sapV * dt; float sk = Mathf.Clamp((zip - 1) * .5f, 0, .10f) + hy * .10f;
        float ys = zip + nefes, xs = 1 / Mathf.Sqrt(Mathf.Max(.45f, zip));
        m.SetVector(iGov, new Vector4(ys, xs, yana, one)); m.SetVector(iYuz, new Vector4(sev > .5f ? 0 : Mathf.Sin(Mathf.Clamp01(kirp) * Mathf.PI), sev, Mathf.Clamp01(Mathf.Max(telas * (1 - sev), uz)), .55f + .45f * Mathf.Sin(t * 1.3f)));
        m.SetVector(iBak, new Vector4(bak.x * .032f, bak.y * .024f - uz * .012f, kas * (1 - telas) + sev, sk)); m.SetVector(iKol, kol); m.SetVector(iAlet, alet); m.SetVector(iAyak, ayak); m.SetVector(iSap, new Vector4(-one * .5f, sap, Mathf.Sin(t * 3.3f) * .12f + sap * 2.4f, 0));
        T.localScale = Vector3.one * Olcek; T.localRotation = Quaternion.Euler(Yatik, Aci + sagaDon, 0); T.position = Yer + new Vector3(0, hy + bob, 0) * Olcek;
        // telasta ter damlalari
        if (telas > .6f && sev < .1f && (terT -= dt) <= 0) { terT = Random.Range(.35f, .8f); float y = Random.value < .5f ? -1 : 1; LUEfekt.Damla(T.TransformPoint(new Vector3(y * .52f, 1.42f, -.2f)), new Vector3(y * Random.Range(.7f, 1.3f), Random.Range(1.4f, 2.2f), 0) * Olcek, Olcek, Color.white); }
    }
    public Vector3 Nokta(float x, float y, float z) => T.TransformPoint(new Vector3(x, y, z));
}
