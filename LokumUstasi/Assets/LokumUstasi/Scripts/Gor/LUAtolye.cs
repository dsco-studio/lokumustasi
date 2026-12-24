using System.Collections.Generic;
using UnityEngine;

// Bolum ekraninin atolyesi: tepsinin ustunde kazan, elek ve tasiyicilar; altinda hamur tezgahi ve paket bandi. Ciraklar gercekten calisir,
// buyuk eslesmede sevinip ziplar, hamle azalinca telaslanir. Olculer onaylanan taslaktan (1080x2340: serit 3,75 ve 3,0 birim); kisa ekranda seritler kuculur.
public class LUAtolye : MonoBehaviour
{
    public static LUAtolye I { get; private set; }
    readonly LUYigin yigin = new LUYigin(); Transform dekor, surup, cita, merdane, hamur, tepsi; readonly Transform[] kutu = new Transform[5]; readonly int[] kutuTur = new int[5]; readonly MeshFilter[] kutuM = new MeshFilter[5];
    LUCirak kazanci, elekci, tasi1, tasi2, hamurcu, paketci; readonly List<LUCirak> hepsi = new List<LUCirak>(); readonly LUOge[] yuk = new LUOge[3];
    float ku = 1, ka = 1, ex = 1, U, A, bantYer, buharT, sekerT, bakS, turS; Vector3 kazanYer, elekYer, tasYer, bantO, tezgahYer; int surum = -1, sonN; bool telas;
    static readonly string[] HEDIYE = { "kutu_p", "kutu_n", "kutu_s", "kutu_k" };

    public static LUAtolye Kur(Transform ust)
    {
        var t = LUModel.Bos("Atolye", ust); var a = I = t.gameObject.AddComponent<LUAtolye>(); a.dekor = LUModel.Koy(t, "Dekor", a.yigin.Orgu, LUModel.Nesne).transform; a.surup = LUModel.Koy(t, "surup", false); a.cita = LUModel.Koy(t, "bant_cita", false); a.merdane = LUModel.Koy(t, "merdane"); a.hamur = LUModel.Koy(t, "hamur", false); a.tepsi = LUModel.Koy(t, "tasima");
        for (int i = 0; i < a.kutu.Length; i++) { a.kutu[i] = LUModel.Koy(t, "kutu_acik"); a.kutuM[i] = a.kutu[i].GetComponent<MeshFilter>(); a.kutuTur[i] = i % 4; }
        LUCirak C(string ad, LUCirak.Is isi) { var c = LUCirak.Kur(t, ad, isi); a.hepsi.Add(c); return c; }
        a.kazanci = C("c_kazan", LUCirak.Is.Karistir); a.elekci = C("c_elek", LUCirak.Is.Ele); a.tasi1 = C("c_tasi1", LUCirak.Is.Tasi); a.tasi2 = C("c_tasi2", LUCirak.Is.Tasi); a.hamurcu = C("c_hamur", LUCirak.Is.Ac); a.paketci = C("c_paket", LUCirak.Is.Paketle);
        for (int i = 0; i < 3; i++) { var o = LUModel.Bos("Yuk" + i, t).gameObject.AddComponent<LUOge>(); o.sortingOrder = 1; a.yuk[i] = o; } t.gameObject.SetActive(false); return a;
    }

    static Vector3 Yer(float X, float Y, float h = 0) => LUDunya.Ekr(X, Y, h);
    // bolum basinda: ekran payina gore yerlesim ve hedef tatlilari
    public void Hazirla(LULevelDef d) { sonN = d.n; surum = -1; Yerlestir(); Telas(false); foreach (var c in hepsi) c.Esne(0); for (int i = 0; i < 3; i++) yuk[i].sprite = d.goals.Count > 0 ? LUHud.GoalSprite(d.goals[i % d.goals.Count]) : LUSprites.Piece(i); bantYer = 0; }
    void Yerlestir()
    {
        if (surum == LUDuzen.Surum && surum >= 0) return; surum = LUDuzen.Surum; float VW = LUDuzen.VW; U = LUDuzen.TepsiUst; A = LUDuzen.TepsiAlt; float hu = LUDuzen.HudAlt - U, ha = A - LUDuzen.GucUst; ex = Mathf.Clamp(VW / 9.23f, 1, 1.42f);
        ku = Mathf.Clamp(hu / 3.72f, .50f, 1.22f); ka = Mathf.Clamp(ha / 2.95f, .46f, 1.22f); yigin.Temizle(); float s = 1.05f * ku;
        void U_(string m, float X, float dy, float h, float aci, float o) => yigin.Ekle(m, Yer(X * ex, U + dy * ku, 0) + Vector3.up * (h * ku), aci, o * ku);
        void A_(string m, float X, float dy, float h, float aci, float o) => yigin.Ekle(m, Yer(X * ex, A + dy * ka, 0) + Vector3.up * (h * ka), aci, o * ka);
        LUCirak K(LUCirak c, float X, float Y, float h, float aci, float o, float yat) { c.Yer = Yer(X, Y, 0) + Vector3.up * h; c.Aci = aci; c.Olcek = o; c.Yatik = yat; return c; }
        // ---- ust: kazan, elek, tasiyicilar
        float kx = -3.14f, ko = .80f; U_("ocak", kx, .98f, 0, 0, ko); U_("kazan", kx, .98f, .50f * ko / .92f, 8, ko); kazanYer = Yer(kx * ex, U + .98f * ku) + Vector3.up * (.50f * ko / .92f * ku); surup.position = kazanYer; surup.localScale = Vector3.one * (ko * ku); K(kazanci, (kx - .12f) * ex, U + 1.98f * ku, .42f * ku, 10, .98f * ku, 24);
        U_("masa", -.02f, .76f, 0, 0, .94f); U_("lokumlar", -.02f, .78f, .71f, 0, .94f); U_("basamak", -.02f, 1.74f, -.12f, 0, 1); K(elekci, -.02f * ex, U + 1.72f * ku, .28f * ku, 0, .98f * ku, 24); elekYer = Yer(-.02f * ex, U + .92f * ku) + Vector3.up * (.92f * ku);
        U_("cuval_s", -1.62f, 2.55f, 0, 0, .74f); U_("cuval_f", -1.62f, 1.72f, 0, 20, .68f); U_("raf", 3.0f, 2.92f, 0, 0, .80f); string[] kv = { "kav_1", "kav_2", "kav_3", "kav_1" }; for (int i = 0; i < 4; i++) U_(kv[i], 3.0f + (i - 1.5f) * .835f / ex, 2.92f, .53f, i * 37, .74f); tasYer = Yer(2.92f * ex, U + .66f * ku);
        // ---- alt: hamur tezgahi, paket bandi
        float ya = -1.18f; bantO = Yer(.30f * ex, A + ya * ka); yigin.Ekle("bant", bantO, 0, .92f * ka); cita.localScale = Vector3.one * (.92f * ka); K(paketci, 3.52f * ex, A + (ya - .72f) * ka, 0, -10, 1.05f * ka, 22); if (ex > 1.05f) paketci.Yer = Yer(.30f * ex + 3.22f * ka, A + (ya - .72f) * ka);
        A_("masa_k", -3.32f, ya - 1.28f, 0, 0, .98f); A_("hamur_top", -3.32f, ya - 1.26f, .66f, 0, .98f); tezgahYer = Yer(-3.32f * ex, A + (ya - 1.26f) * ka) + Vector3.up * (.66f * ka); hamur.position = tezgahYer; K(hamurcu, -3.30f * ex, A + (ya - .36f) * ka, 0, 6, 1.05f * ka, 22);
        // kisa ve genis ekranda bant kuculur: iki yanina cuval ve hediye yigini
        {
            float so = -3.32f * ex + .95f * ka, sg = bantO.x - 2.72f * ka, px = paketci.Yer.x + .85f * ka, pg = VW * .5f - .15f, yy = A + (ya - .75f) * ka, b = 1.15f * ka;
            if (sg - so > 1.3f * ka) { float o = (so + sg) * .5f; yigin.Ekle("cuval_f", Yer(o - .50f * ka, yy - .18f * ka), 20, .74f * b); if (sg - so > 2.1f * ka) yigin.Ekle("cuval_s", Yer(o + .52f * ka, yy + .22f * ka), 0, .80f * b); }
            if (pg - px > 1.4f * ka) { float o = (px + pg) * .5f, kb = .98f * ka; yigin.Ekle("kutu_n", Yer(o - .52f * ka, yy), 8, kb); yigin.Ekle("kutu_p", Yer(o + .56f * ka, yy - .06f * ka), -10, kb); yigin.Ekle("kutu_s", Yer(o, yy) + new Vector3(0, .74f * ka, 0), 24, kb * .92f); if (pg - px > 3.2f * ka) yigin.Ekle("kav_1", Yer(o + 1.62f * ka, yy + .1f * ka), 40, .92f * ka); }
        }
        // genis ekranda (tablet) tepsinin iki yani bos kalmasin
        float bosluk = VW * .5f - (sonN + LUDuzen.Topuz) * LUDuzen.C * .5f; if (bosluk > 1.25f)
        {
            float x = VW * .5f - bosluk * .5f, y = (U + A) * .5f; string[] sol = { "cuval_f", "kav_2", "cuval_s", "kav_3" }, sag = { "kav_1", "cuval_s", "kav_3", "cuval_f" };
            for (int i = 0; i < 4; i++) { float yy = y + (1.5f - i) * 2.05f; yigin.Ekle("basamak", Yer(-x, yy), 0, 1.1f); yigin.Ekle(sol[i], Yer(-x, yy) + Vector3.up * .46f, i * 40, sol[i][0] == 'k' ? 1.0f : .82f); yigin.Ekle("basamak", Yer(x, yy), 0, 1.1f); yigin.Ekle(sag[i], Yer(x, yy) + Vector3.up * .46f, i * 40, sag[i][0] == 'k' ? 1.0f : .82f); }
        }
        // yere serpilmis yaprak ve fistik (tepsiye ve dugmelere girmeden)
        var r = new System.Random(7); float R(float a, float b) => a + (b - a) * (float)r.NextDouble(); string[] sp = { "yaprak_g", "yaprak_p", "fistik", "fistik" };
        for (int i = 0; i < 26; i++) { float x = R(-VW * .48f, VW * .48f), y = i % 3 == 0 ? R(U + .1f, U + 2.6f * ku) : R(-9.8f, A + (ya - 1.2f) * ka); yigin.Ekle(sp[r.Next(4)], Yer(x, y), R(0, 360), R(.8f, 1.3f)); }
        dekor.GetComponent<MeshFilter>().sharedMesh = yigin.Yukle();
    }

    // ---------- olaylar ----------
    public void Telas(bool v) { telas = v; foreach (var c in hepsi) c.Telas = v; }
    // guc 1: en yakindaki bakar ve ziplar · 2: hepsi sevinir · 3: solen
    public void Sevin(int guc, float x = 0)
    {
        if (guc <= 1) { LUCirak e = null; float u = 99; foreach (var c in hepsi) { float d = Mathf.Abs(c.Yer.x - x) + Random.value * 2.5f; if (d < u && !c.Sevincli) { u = d; e = c; } } if (e != null) { e.Sevin(.9f, .8f); LUEfekt.Kalp(e.Nokta(0, 1.9f, 0), e.Olcek); } return; }
        float g = 0; foreach (var c in hepsi) { StartCoroutine(Gecikmeli(c, g, guc >= 3 ? 2.4f : 1.2f, guc >= 3 ? 1.15f : .9f)); g += .07f; }
    }
    System.Collections.IEnumerator Gecikmeli(LUCirak c, float g, float s, float z) { yield return new WaitForSeconds(g); c.Sevin(s, z); if (Random.value < .6f) LUEfekt.Kalp(c.Nokta(0, 1.9f, 0), c.Olcek); }
    public void Uzul() { foreach (var c in hepsi) c.Uzul(2.4f); }
    public void Sarsil(float g) { foreach (var c in hepsi) c.Esne(g * Random.Range(.5f, 1f)); }
    // tahtada bir sey olunca oraya bakarlar (2B tahta noktasi)
    public void Bak(float x, float y) { bakS = 1.1f; foreach (var c in hepsi) { c.BakisVar = true; c.Bakis = new Vector2(Mathf.Clamp((x - c.Yer.x) * .35f, -1, 1), c.Yer.z > 0 ? -1 : .9f); } }

    void Update()
    {
        if (surum != LUDuzen.Surum) Yerlestir(); float dt = Time.deltaTime, t = Time.time, hz = telas ? 1.7f : 1; if (LUSave.calm) hz *= .5f; if (bakS > 0 && (bakS -= dt) <= 0) foreach (var c in hepsi) c.BakisVar = false;
        // surup doner, buhar cikar
        surup.localRotation = Quaternion.Euler(0, kazanci.Faz * 14, 0); if ((buharT -= dt * hz) <= 0) { buharT = .42f; LUEfekt.Buhar(kazanYer + Vector3.up * (1.0f * ku), .92f * ku); }
        // elekten dusen seker
        sekerT -= dt * hz; int kac = 0; while (sekerT <= 0 && kac++ < 4) { sekerT += .045f; var p = elekYer + new Vector3(Random.Range(-.33f, .33f), -.05f, Random.Range(-.20f, .20f)) * ku; if (!elekci.Sevincli) LUEfekt.At(p, new Vector3(Random.Range(-.1f, .1f), -.3f, -.35f * ku), LUEfekt.Goz.Nokta, Random.Range(.035f, .075f) * ku, .03f * ku, .52f, Color.white, .34f, 0, 0, 0, LUEfekt.Tur.Kamera, -999, .80f * ku); }
        // tasiyicilar: birlikte bir saga bir sola yurur, tepsi aralarinda
        float yol = Mathf.Sin(turS += dt * hz * .55f), h1 = Mathf.Cos(turS), ax = yol * .26f * ku, yur = Mathf.Clamp01(Mathf.Abs(h1) * 1.9f - .35f), ara = .90f * ku; var o = tasYer + new Vector3(ax, 0, 0); float zz = (.28f * ku) / LUDunya.SE;
        tasi1.Yer = o + new Vector3(-ara, 0, zz); tasi2.Yer = o + new Vector3(ara, 0, zz); tasi1.Aci = -12 + h1 * 6; tasi2.Aci = 12 + h1 * 6; tasi1.Olcek = tasi2.Olcek = .98f * ku; tasi1.Yatik = tasi2.Yatik = 22; tasi1.Yuru = tasi2.Yuru = yur; tasi2.Faz = tasi1.Faz + 1.1f;
        float ty = .72f * ku + (tasi1.Zipkin + tasi2.Zipkin) * .5f + Mathf.Abs(Mathf.Sin(tasi1.Faz * 1.5f)) * .04f * yur * ku; tepsi.position = o + new Vector3(0, ty, 0); tepsi.localScale = Vector3.one * (.98f * ku); float eg = Mathf.Sin(tasi1.Faz * 1.5f) * 2.4f * yur; tepsi.localRotation = Quaternion.Euler(6, 0, eg);
        var T = LUTahtaG.I; for (int i = 0; i < 3; i++) { float zip = Mathf.Max(0, Mathf.Sin(tasi1.Faz * 1.5f + i * 2.1f)) * .05f * yur; var w = o + new Vector3((i - 1) * .41f * ku, ty + (.10f + zip) * ku, (.02f + (i == 1 ? .03f : 0)) * ku); var q = yuk[i].transform; q.position = new Vector3(w.x, LUDuzen.TepsiY + (w.z - T.Z0) * LUDunya.SE, -(w.y - T.Yuz)); q.localScale = Vector3.one * (.54f * ku); q.localRotation = Quaternion.Euler(0, 0, eg); }
        // hamur
        float sf = Mathf.Sin(hamurcu.Faz); merdane.position = tezgahYer + new Vector3(0, .18f * ka, (-.02f - sf * .16f) * ka); merdane.localScale = Vector3.one * ka; merdane.localRotation = Quaternion.Euler(sf * 70, 4, 0); float hs = .90f + .10f * Mathf.Sin(t * .5f); hamur.localScale = new Vector3((hs + sf * .015f) * .98f, .98f, (hs - sf * .02f) * .98f) * ka;
        // paket bandi: bir adim yurur, durur; durunca paketci kurdeleyi baglar
        bantYer += dt * hz * .42f; float tam = Mathf.Floor(bantYer), kes = bantYer - tam, adim = tam + Mathf.SmoothStep(0, 1, Mathf.Clamp01(kes / .40f)); const float ara2 = 1.10f; float bo = .92f * ka, kay = adim * ara2; cita.position = bantO + new Vector3(Mathf.Repeat(kay, .36f) * bo, 0, 0); paketci.Hiz = kes > .40f ? 1.35f : .3f;
        for (int i = 0; i < 5; i++)
        {
            float x = Mathf.Repeat(i * ara2 + kay, 5 * ara2) - 2.75f; bool kapali = x > 1.0f; string ad = kapali ? HEDIYE[kutuTur[i]] : "kutu_acik"; var or = LUModel.Orgu(ad); if (kutuM[i].sharedMesh != or) { kutuM[i].sharedMesh = or; if (kapali) { LUEfekt.Pudra(kutu[i].position + Vector3.up * .5f * ka, .5f * ka, 3, new Color(1, .95f, .97f, .5f)); LUEfekt.Pirilti(kutu[i].position + Vector3.up * .9f * ka, ka); } else kutuTur[i] = (kutuTur[i] + 1) % 4; }
            float gir = Mathf.Clamp01((x + 2.60f) / .35f), cik = Mathf.Clamp01((2.62f - x) / .35f), pop = kapali ? 1 + .16f * Mathf.Sin(Mathf.Clamp01((x - 1.0f) / .5f) * Mathf.PI) : 1; float o2 = Mathf.Min(gir, cik) * .96f * ka; kutu[i].gameObject.SetActive(o2 > .02f); kutu[i].position = bantO + new Vector3(x * bo, .29f * ka, .03f); kutu[i].localScale = new Vector3(o2 / Mathf.Sqrt(pop), o2 * pop, o2 / Mathf.Sqrt(pop));
        }
    }
    void OnDestroy() { yigin.Yoket(); if (I == this) I = null; }
}
