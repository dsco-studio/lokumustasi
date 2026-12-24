using System;
using UnityEngine;
using UnityEngine.Rendering;

// 2.0: tepsinin 3B gorunusu. Bakir cerceve + cikolata kalip tek tek modeldir; ustundeki her sey (LUOge) atlas resmi + kabartma olarak TEK cizimde, sirali gonderilir.
// 2B tahta duzlemi (x sag, y yukari, -z yukseklik) -> dunya: once duzlemde doner, sonra derinlik 1/sin60 gerilir (60 derece tepeden bakinca kare gorunsun).
public sealed class LUTahtaG : MonoBehaviour
{
    public static LUTahtaG I { get; private set; }
    const int Cok = 720; static readonly int iEk = Shader.PropertyToID("_Ek"), iUv = Shader.PropertyToID("_Uv"), iAy = Shader.PropertyToID("_Ay"), iKe = Shader.PropertyToID("_Ke");
    readonly Matrix4x4[] mt = new Matrix4x4[Cok]; readonly Vector4[] ek = new Vector4[Cok], uv = new Vector4[Cok], ay = new Vector4[Cok], ke = new Vector4[Cok]; readonly int[] anahtar = new int[1024], sira = new int[1024]; int n;
    MaterialPropertyBlock blok; Material seker; Mesh izgara; Transform ger, don; MeshFilter cerceve; readonly LUYigin yigin = new LUYigin(); MeshRenderer hucre;
    public Transform Kok; public float C = 1, Yuz = .25f, Z0; int kn; float ky;

    public static LUTahtaG Kur(Transform ust)
    {
        var t = LUModel.Bos("TahtaG", ust); var g = I = t.gameObject.AddComponent<LUTahtaG>(); g.blok = new MaterialPropertyBlock(); g.izgara = LUModel.Orgu("izgara"); g.seker = LUModel.Malzeme("LKSeker"); g.seker.enableInstancing = true; g.seker.SetTexture("tEs", LUModel.Doku("atlas")); g.seker.SetTexture("tKb", LUModel.Doku("kabart"));
        g.ger = LUModel.Bos("Germe", t); g.ger.localScale = new Vector3(1, 1, 1 / LUDunya.SE); g.don = LUModel.Bos("Donme", g.ger); g.cerceve = LUModel.Koy(g.don, "Cerceve", null, LUModel.Nesne).GetComponent<MeshFilter>(); g.hucre = LUModel.Koy(g.don, "Hucreler", g.yigin.Orgu, LUModel.Nesne); g.hucre.shadowCastingMode = ShadowCastingMode.Off; t.gameObject.SetActive(false); return g;
    }
    static readonly Color H1 = new Color(.353f, .180f, .106f), H2 = new Color(.408f, .216f, .137f);
    public void Hazirla(LUBoard b, float c, float y)
    {
        kn = b.N; ky = y; C = c; Yuz = .16f + .09f * c; Z0 = LUDunya.Ekr(0, y, Yuz).z; cerceve.sharedMesh = LUModel.Orgu(kn >= 9 ? "tepsi9" : "tepsi8"); float o = (kn - 1) * .5f; yigin.Temizle();
        for (int j = 0; j < kn; j++) for (int i = 0; i < kn; i++) if (b.c[i, j].on) yigin.Ekle("hucre", new Vector3(i - o, 0, j - o), 0, 1, (i + j) % 2 == 0 ? H2 : H1); hucre.GetComponent<MeshFilter>().sharedMesh = yigin.Yukle(); Tepsi();
    }
    // 2B tahta noktasi (ekran birimi) -> dunya; h: tepsi yuzunden yukseklik
    public Vector3 D(float x, float y, float h = 0) => new Vector3(x, Yuz + h, Z0 + (y - ky) / LUDunya.SE);
    public Vector3 D(Vector3 p) => D(p.x, p.y, -p.z);
    // ekran pikseli -> 2B tahta noktasi
    public Vector3 Tahtada(Vector2 piksel, float h = .08f)
    {
        var r = LUDunya.I.Kam.ScreenPointToRay(new Vector3(piksel.x, piksel.y, 0)); float y = Yuz + h * C, k = Mathf.Abs(r.direction.y) > 1e-4f ? (y - r.origin.y) / r.direction.y : 0; var w = r.origin + r.direction * k; return new Vector3(w.x, ky + (w.z - Z0) * LUDunya.SE, 0);
    }
    void Tepsi()
    {
        if (Kok == null) return; var p = Kok.position; float s = Kok.lossyScale.x; ger.position = new Vector3(p.x, .16f - p.z, Z0 + (p.y - ky) / LUDunya.SE); don.localRotation = Quaternion.Euler(0, -Kok.eulerAngles.z, 0); don.localScale = Vector3.one * (C * s);
    }

    void LateUpdate()
    {
        if (Kok == null) return; Tepsi(); bool duz = Mathf.Abs(Mathf.DeltaAngle(Kok.eulerAngles.z, 0)) < .05f; float yar = kn * C * .5f; var kp = Kok.position;
        var L = LUOge.Hepsi; int s = 0, top = Mathf.Min(L.Count, anahtar.Length);
        for (int i = 0; i < top; i++) { var o = L[i]; if (o.Goz < 0 || o.color.a <= .003f) continue; anahtar[s] = o.sortingOrder * 100000 - Mathf.RoundToInt(o.transform.position.y * 400); sira[s++] = i; }
        Array.Sort(anahtar, sira, 0, s); n = 0; const float P = LUAtlas.Pay;
        for (int q = 0; q < s && n < Cok; q++)
        {
            var o = L[sira[q]]; var m = o.transform.localToWorldMatrix; var a = LUAtlas.Ayar[o.Goz]; float fx = o.flipX ? -P : P, ez = Mathf.Sqrt(m.m02 * m.m02 + m.m12 * m.m12 + m.m22 * m.m22), exl = Mathf.Sqrt(m.m00 * m.m00 + m.m10 * m.m10); if (exl < 1e-4f) continue;
            var w = new Matrix4x4(); w.m00 = m.m00 * fx; w.m10 = -m.m20 * fx; w.m20 = m.m10 * fx / LUDunya.SE; w.m02 = m.m01 * P; w.m12 = -m.m21 * P; w.m22 = m.m11 * P / LUDunya.SE; w.m01 = 0; w.m11 = Mathf.Max(ez, 1e-3f); w.m21 = 0; w.m03 = m.m03; w.m13 = Yuz + .012f - m.m23; w.m23 = Z0 + (m.m13 - ky) / LUDunya.SE; w.m33 = 1;
            mt[n] = w; var c = o.color; ek[n] = new Vector4(c.r, c.g, c.b, c.a); uv[n] = new Vector4(o.Goz & 7, 7 - (o.Goz >> 3), a.x, o.parla); ay[n] = new Vector4(a.y, a.z, a.w, o.gri);
            if (o.kes && duz) { float bx = 1 / (exl * P), by = 1 / (Mathf.Max(1e-4f, Mathf.Abs(m.m11)) * P); ke[n] = new Vector4((kp.x - yar - m.m03) * bx + .5f, (kp.x + yar - m.m03) * bx + .5f, (kp.y - yar - m.m13) * by + .5f, (kp.y + yar - m.m13) * by + .5f); } else ke[n] = new Vector4(-1, 2, -1, 2); n++;
        }
        if (n == 0) return; blok.SetVectorArray(iEk, ek); blok.SetVectorArray(iUv, uv); blok.SetVectorArray(iAy, ay); blok.SetVectorArray(iKe, ke);
        var rp = new RenderParams(seker) { worldBounds = new Bounds(new Vector3(0, 0, Z0), new Vector3(60, 20, 60)), matProps = blok, shadowCastingMode = ShadowCastingMode.Off, receiveShadows = true, lightProbeUsage = LightProbeUsage.Off, reflectionProbeUsage = ReflectionProbeUsage.Off, motionVectorMode = MotionVectorGenerationMode.ForceNoMotion };
        Graphics.RenderMeshInstanced(rp, izgara, 0, mt, n);
    }
    public int Sayi => n;
    void OnDestroy() { yigin.Yoket(); if (seker != null) Destroy(seker); if (I == this) I = null; }
}
