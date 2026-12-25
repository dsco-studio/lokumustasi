using System.Collections.Generic;
using UnityEngine;

// Ana sayfa: seker atolyesinin ici. Onde elinde ikram tepsisiyle usta, arkasinda kazan, elek, hamur ve paket basinda calisan ciraklar; duvarda pencere, raflar, asili sucuklar.
// Oda ve esyalar tek orgu (bir cizim). Dikey bakis acisi sabittir: genis ekranda (tablet) yanlardaki raflar, tavalar ve cuvallar da gorunur.
public class LUEv : MonoBehaviour
{
    public static LUEv I { get; private set; }
    readonly LUYigin yigin = new LUYigin(), yOda = new LUYigin(); MeshRenderer oda, esya; int genis = -1; readonly List<LUCirak> hepsi = new List<LUCirak>(); LUCirak usta, kazanci, elekci, hamurcu, paketci; Transform surup, merdane, hamur; float buharT, sekerT, oyunT = 3.5f; Vector3 tezgah;
    const float Mesafe = 9f, GozY = 3.3f, Egim = 12.2f, YariTan = .65f;            // 2340 piksellik ekranda ustanin onunde 1 birim = 200 piksel
    static readonly Vector3 Kazan = new Vector3(-1.60f, 0, 2.85f), Masa = new Vector3(1.62f, 0, 2.35f), Hamur = new Vector3(-2.18f, 0, .20f);

    public static LUEv Kur(Transform ust)
    {
        var t = LUModel.Bos("Ev", ust); var e = I = t.gameObject.AddComponent<LUEv>();
        e.oda = LUModel.Koy(t, "Oda", e.yOda.Orgu, LUModel.Nesne, false); e.esya = LUModel.Koy(t, "Esya", e.yigin.Orgu, LUModel.Nesne);
        e.surup = LUModel.Koy(t, "surup", false); e.surup.position = Kazan + Vector3.up * .46f; e.surup.localScale = Vector3.one * .92f; e.merdane = LUModel.Koy(t, "merdane"); e.hamur = LUModel.Koy(t, "hamur", false); e.tezgah = Hamur + new Vector3(0, .62f, .04f); e.hamur.position = e.tezgah;
        LUCirak C(string ad, LUCirak.Is isi, float x, float yy, float z, float aci, float o, float yat) { var c = LUCirak.Kur(t, ad, isi); c.Yer = new Vector3(x, yy, z); c.Aci = aci; c.Olcek = o; c.Yatik = yat; e.hepsi.Add(c); return c; }
        e.kazanci = C("c_kazan2", LUCirak.Is.Karistir, Kazan.x - .10f, .52f, Kazan.z + 1.20f, 8, 1.0f, 5); e.elekci = C("c_elek", LUCirak.Is.Ele, Masa.x, .32f, Masa.z + 1.18f, -6, 1.0f, 5);
        e.hamurcu = C("c_hamur", LUCirak.Is.Ac, Hamur.x, 0, Hamur.z + 1.02f, 6, 1.0f, 5); e.paketci = C("c_paket", LUCirak.Is.Paketle, 2.28f, 0, 1.02f, -4, .98f, 5); e.usta = C("c_usta", LUCirak.Is.Sun, 0, 0, -.40f, 0, 1.20f, 6);
        t.gameObject.SetActive(false); return e;
    }

    // oda + esyalar; telefonda gorunmeyecek kenar esyalari yalniz genis ekranda eklenir. Golgeyi yalniz esyalar dusurur (duvar ve raflar dusurmez)
    void Diz(bool gen, bool cok)
    {
        int bic = cok ? 2 : gen ? 1 : 0; if (genis == bic) return; genis = bic; var o = yOda; var y = yigin; o.Temizle(); y.Temizle();
        foreach (var ad in new[] { "ev_duvar", "ev_asili", "ev_sehir" }) o.Ekle(ad, Vector3.zero); if (gen) o.Ekle("ev_tava", Vector3.zero); if (cok) o.Ekle("ev_duvar_yan", Vector3.zero);      // yatay pencere (bilgisayar, tablet): duvar iki yana uzar
        string[] kv = { "kav_1", "kav_2", "kav_3" }; int k = 0; foreach (float x in cok ? new[] { -3.42f, 3.42f, -6.75f, 6.75f, -10.35f, 10.35f, -13.75f, 13.75f, -17.15f, 17.15f } : gen ? new[] { -3.42f, 3.42f, -6.75f, 6.75f } : new[] { -3.42f, 3.42f }) for (int r = 0; r < 2; r++) for (int i = 0; i < 2; i++) o.Ekle(kv[k++ % 3], new Vector3(x + (i - .5f) * .95f, 2.84f + r * 1.34f, 4.62f), k * 53, .86f);
        y.Ekle("ocak", Kazan, 0, .92f); y.Ekle("kazan", Kazan + Vector3.up * .46f, 8, .92f); y.Ekle("masa", Masa, 0, .95f); y.Ekle("lokumlar", Masa + Vector3.up * .70f, 0, .95f); y.Ekle("basamak", Masa + new Vector3(0, -.10f, 1.25f), 0, 1.05f);
        y.Ekle("masa_k", Hamur, 0, .98f); y.Ekle("hamur_top", Hamur + new Vector3(.62f, .62f, .18f), 0, .98f);
        // paket kosesi ve cuvallar
        y.Ekle("kutu_n", new Vector3(1.50f, 0, -.05f), 10, .84f); y.Ekle("kutu_s", new Vector3(2.52f, 0, -.10f), -14, .80f); y.Ekle("cuval_f", new Vector3(-3.10f, 0, 1.75f), 30, .98f); y.Ekle("cuval_s", new Vector3(3.10f, 0, 2.05f), 0, 1.0f);
        if (gen) for (int s = -1; s <= 1; s += 2) { y.Ekle(s < 0 ? "cuval_s" : "cuval_f", new Vector3(s * 3.75f, 0, 3.35f), 80, 1.05f); y.Ekle("masa", new Vector3(s * 5.35f, 0, 3.45f), 0, .95f); y.Ekle("lokumlar", new Vector3(s * 5.35f, .70f, 3.45f), 0, .95f); y.Ekle("basamak", new Vector3(s * 4.35f, 0, 1.15f), 0, 1.1f); y.Ekle(s < 0 ? "kav_2" : "kav_1", new Vector3(s * 4.35f, .46f, 1.15f), 20, 1.0f); y.Ekle(s < 0 ? "kutu_p" : "kutu_n", new Vector3(s * 5.55f, 0, 1.75f), s * 16, 1.05f); y.Ekle(s < 0 ? "kutu_s" : "kutu_p", new Vector3(s * 5.50f, .76f, 1.75f), s * -9, .86f); y.Ekle(s < 0 ? "cuval_s" : "cuval_f", new Vector3(s * 6.95f, 0, 2.55f), 0, 1.05f); }
        if (cok) for (int s = -1; s <= 1; s += 2)
        {
            y.Ekle("masa", new Vector3(s * 9.6f, 0, 3.45f), 0, .95f); y.Ekle("lokumlar", new Vector3(s * 9.6f, .70f, 3.45f), 0, .95f); y.Ekle("cuval_f", new Vector3(s * 11.3f, 0, 3.55f), s * 40, 1.0f); y.Ekle("cuval_s", new Vector3(s * 7.9f, 0, 3.5f), s * 70, .95f);
            y.Ekle("masa_k", new Vector3(s * 13.3f, 0, 3.45f), 0, 1.0f); y.Ekle("hamur_top", new Vector3(s * 13.3f, .62f, 3.45f), 0, 1.0f); y.Ekle("kutu_n", new Vector3(s * 10.4f, 0, 2.3f), s * 16, .9f); y.Ekle("kutu_s", new Vector3(s * 14.9f, 0, 3.1f), s * -12, .95f); y.Ekle("cuval_f", new Vector3(s * 16.4f, 0, 3.5f), 10, 1.05f);
        }
        var rr = new System.Random(5); string[] sp = { "yaprak_g", "yaprak_p", "fistik", "yaprak_g" }; for (int i = 0; i < 26; i++) y.Ekle(sp[rr.Next(4)], new Vector3((float)(rr.NextDouble() - .5) * (gen ? 11f : 7f), 0, -3.2f + (float)rr.NextDouble() * 4.6f), rr.Next(360), .8f + (float)rr.NextDouble() * .4f);
        oda.GetComponent<MeshFilter>().sharedMesh = o.Yukle(); esya.GetComponent<MeshFilter>().sharedMesh = y.Yukle();
    }

    // Acilis = 1: acilis resminin cekildigi bakis (Araclar/art3/lk_acilis.py ile ayni sayilar), 0: ana sayfa. Resim solarken kamera geriye suzulur, goruntu atlamaz
    public float Acilis;
    public void Kamera(Camera k, out Vector3 yer, out Quaternion bak)
    {
        Diz(Screen.width > Screen.height * .52f, Screen.width > Screen.height * .98f); float e = Acilis, oran = Screen.width / (float)Mathf.Max(1, Screen.height); bak = Quaternion.Euler(Mathf.Lerp(Egim, 15f, e), 0, 0); yer = new Vector3(0, Mathf.Lerp(GozY, 2.92f, e), -Mathf.Lerp(Mesafe, 7.2f, e));
        k.fieldOfView = 2 * Mathf.Atan(Mathf.Lerp(YariTan, .62f * Mathf.Min(1, .5625f / oran), e)) * Mathf.Rad2Deg; k.nearClipPlane = 2f; k.farClipPlane = 26f;
    }

    // ekranda bir ciraga dokununca ziplar (bosluga dokununca usta sevinir)
    public bool Dokun(Vector2 piksel)
    {
        var kam = LUDunya.I.Kam; LUCirak e = null; float u = 1e9f; foreach (var c in hepsi) { var s = kam.WorldToScreenPoint(c.Nokta(0, .95f, 0)); float r = Vector2.Distance(piksel, new Vector2(s.x, s.y)) / (Screen.height * .095f * c.Olcek * Mesafe / Mathf.Max(1, s.z)); if (r < u) { u = r; e = c; } }
        if (e == null || u > 1f) return false; e.Sevin(1.0f, 1f); e.Esne(.5f); LUEfekt.Kalp(e.Nokta(0, 1.9f, -.2f), e.Olcek); LUEfekt.Kalp(e.Nokta(.3f, 1.7f, -.2f), e.Olcek * .8f); return true;
    }
    public void Sevin() { foreach (var c in hepsi) c.Sevin(1.4f, .9f); }

    void Update()
    {
        float dt = Time.deltaTime, t = Time.time, hz = LUSave.calm ? .5f : 1; surup.localRotation = Quaternion.Euler(0, kazanci.Faz * 14, 0);
        if ((buharT -= dt * hz) <= 0) { buharT = .40f; LUEfekt.Buhar(Kazan + Vector3.up * 1.42f, .95f); }
        sekerT -= dt * hz; int kac = 0; while (sekerT <= 0 && kac++ < 4) { sekerT += .05f; if (!elekci.Sevincli) LUEfekt.At(elekci.Nokta(Random.Range(-.33f, .33f), .60f, -.98f + Random.Range(-.25f, .25f)), new Vector3(Random.Range(-.08f, .08f), -.3f, 0), LUEfekt.Goz.Nokta, Random.Range(.035f, .070f), .03f, .5f, Color.white, .5f, 0, 0, 0, LUEfekt.Tur.Kamera, -999, .80f); }
        float sf = Mathf.Sin(hamurcu.Faz); merdane.position = tezgah + new Vector3(0, .19f, -.02f - sf * .16f); merdane.localRotation = Quaternion.Euler(sf * 70, 4, 0); float hs = .90f + .10f * Mathf.Sin(t * .5f); hamur.localScale = new Vector3((hs + sf * .015f) * .98f, .98f, (hs - sf * .02f) * .98f);
        // arada bir usta ikram eder gibi ziplar, digerlerinden biri de ona katilir
        if ((oyunT -= dt) <= 0) { oyunT = Random.Range(5.5f, 9f); var c = Random.value < .55f ? usta : hepsi[Random.Range(0, hepsi.Count)]; c.Sevin(.9f, .75f); if (Random.value < .5f) LUEfekt.Kalp(c.Nokta(.25f, 1.8f, -.2f), c.Olcek * .8f); if (Random.value < .6f) LUEfekt.Pirilti(usta.Nokta(Random.Range(-.4f, .4f), .85f, -1.1f), .7f); }
    }
    void OnDestroy() { yigin.Yoket(); yOda.Yoket(); if (I == this) I = null; }
}
