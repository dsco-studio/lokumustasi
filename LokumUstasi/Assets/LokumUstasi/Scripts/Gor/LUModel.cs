using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Rendering;

// 2.0: modeller Araclar/art3/lk_*.py ciktisi (Resources/Model/*.bytes, PVM1).
// Uc nokta: yer, normal, renk + seker maskesi, (yumusak golge, parca numarasi, parlaklik, malzeme).
[StructLayout(LayoutKind.Sequential, Pack = 1)] public struct LUUc { public float x, y, z; public sbyte nx, ny, nz, nw; public byte r, g, b, m, ao, w, par, mal; }
public class LUKalip { public LUUc[] v; public int[] ix; public Vector3 lo, hi; }

public static class LUModel
{
    public static readonly VertexAttributeDescriptor[] Duzen =
    {
        new VertexAttributeDescriptor(VertexAttribute.Position, VertexAttributeFormat.Float32, 3), new VertexAttributeDescriptor(VertexAttribute.Normal, VertexAttributeFormat.SNorm8, 4),
        new VertexAttributeDescriptor(VertexAttribute.Color, VertexAttributeFormat.UNorm8, 4), new VertexAttributeDescriptor(VertexAttribute.TexCoord0, VertexAttributeFormat.UNorm8, 4),
    };
    public const MeshUpdateFlags Sessiz = MeshUpdateFlags.DontRecalculateBounds | MeshUpdateFlags.DontValidateIndices | MeshUpdateFlags.DontNotifyMeshUsers;
    static readonly Dictionary<string, LUKalip> kalip = new Dictionary<string, LUKalip>(); static readonly Dictionary<string, Mesh> orgu = new Dictionary<string, Mesh>();
    static readonly Dictionary<string, Shader> golg = new Dictionary<string, Shader>(); static Material nesne;
    public static readonly int iTon = Shader.PropertyToID("uTon"), iCull = Shader.PropertyToID("_Cull");
    // Editorde alan yeniden yuklemesi kapali: Play'ler arasinda silinmis orgu/malzeme kalmasin
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Sifirla() { kalip.Clear(); orgu.Clear(); golg.Clear(); nesne = null; }

    public static LUKalip Kalip(string ad)
    {
        if (kalip.TryGetValue(ad, out var k)) return k;
        var ta = Resources.Load<TextAsset>("Model/" + ad); if (ta == null) { Debug.LogError("Lokum Ustasi: model yok: " + ad); return kalip[ad] = null; }
        var b = ta.bytes; int n = BitConverter.ToInt32(b, 4), t = BitConverter.ToInt32(b, 8); const int bas = 12, adim = 24;
        k = new LUKalip { v = MemoryMarshal.Cast<byte, LUUc>(new ReadOnlySpan<byte>(b, bas, n * adim)).ToArray(), ix = new int[t] }; int o = bas + n * adim;
        if (n < 65535) for (int i = 0; i < t; i++) k.ix[i] = b[o + 2 * i] | b[o + 2 * i + 1] << 8; else for (int i = 0; i < t; i++) k.ix[i] = BitConverter.ToInt32(b, o + 4 * i);
        k.lo = Vector3.one * 1e9f; k.hi = -k.lo; foreach (var u in k.v) { var p = new Vector3(u.x, u.y, u.z); k.lo = Vector3.Min(k.lo, p); k.hi = Vector3.Max(k.hi, p); }
        Resources.UnloadAsset(ta); return kalip[ad] = k;
    }
    public static Mesh Orgu(string ad)
    {
        if (orgu.TryGetValue(ad, out var m) && m != null) return m; var k = Kalip(ad); if (k == null) return null;
        m = new Mesh { name = ad }; Yukle(m, k.v, k.v.Length, k.ix, k.ix.Length, new Bounds((k.lo + k.hi) / 2, k.hi - k.lo + Vector3.one * .8f)); m.UploadMeshData(true); return orgu[ad] = m;
    }
    public static void Yukle(Mesh m, LUUc[] v, int nv, int[] ix, int ni, Bounds b)
    {
        m.SetVertexBufferParams(nv, Duzen); m.SetVertexBufferData(v, 0, 0, nv, 0, Sessiz); m.SetIndexBufferParams(ni, IndexFormat.UInt32); m.SetIndexBufferData(ix, 0, 0, ni, Sessiz);
        m.subMeshCount = 1; m.SetSubMesh(0, new SubMeshDescriptor(0, ni) { bounds = b, firstVertex = 0, vertexCount = nv }, Sessiz); m.bounds = b;
    }

    public static Shader Golgelendirici(string ad) { if (golg.TryGetValue(ad, out var s) && s != null) return s; s = Resources.Load<Shader>("Shader/" + ad); if (s == null) Debug.LogError("Lokum Ustasi: golgelendirici yok: " + ad); return golg[ad] = s; }
    public static Material Malzeme(string ad, int kuyruk = -1) { var m = new Material(Golgelendirici(ad)) { name = ad }; if (kuyruk > 0) m.renderQueue = kuyruk; return m; }
    // hareketsiz her sey bu malzemeyle cizilir
    public static Material Nesne { get { if (nesne == null) { nesne = Malzeme("LKNesne"); nesne.SetVector(iTon, Vector4.one); nesne.SetFloat(iCull, 2); } return nesne; } }
    public static Texture2D Doku(string ad) { var t = Resources.Load<Texture2D>("Doku/" + ad); if (t == null) Debug.LogError("Lokum Ustasi: doku yok: " + ad); return t; }

    public static Transform Bos(string ad, Transform ust) { var g = new GameObject(ad); g.transform.SetParent(ust, false); return g.transform; }
    public static MeshRenderer Koy(Transform ust, string ad, Mesh m, Material mal, bool golge = true)
    {
        var t = Bos(ad, ust); t.gameObject.AddComponent<MeshFilter>().sharedMesh = m; var r = t.gameObject.AddComponent<MeshRenderer>(); r.sharedMaterial = mal; r.shadowCastingMode = golge ? ShadowCastingMode.On : ShadowCastingMode.Off; r.receiveShadows = true;
        r.lightProbeUsage = LightProbeUsage.Off; r.reflectionProbeUsage = ReflectionProbeUsage.Off; r.motionVectorGenerationMode = MotionVectorGenerationMode.ForceNoMotion; return r;
    }
    public static Transform Koy(Transform ust, string model, bool golge = true) => Koy(ust, model, Orgu(model), Nesne, golge).transform;
}

// Cok sayida hareketsiz modeli tek orguye toplar (tek cizim)
public sealed class LUYigin
{
    LUUc[] v = new LUUc[8192]; int[] ix = new int[16384]; int nv, ni; Mesh orgu;
    public int Ucgen => ni / 3; public Mesh Orgu { get { if (orgu == null) orgu = new Mesh { name = "Yigin" }; return orgu; } }
    public void Temizle() { nv = ni = 0; }
    public void Ekle(string model, Vector3 yer, float aci = 0, float olcek = 1, Color? ton = null) => Ekle(model, Matrix4x4.TRS(yer, Quaternion.Euler(0, aci, 0), Vector3.one * olcek), ton);
    public void Ekle(string model, Matrix4x4 m, Color? ton = null)
    {
        var k = LUModel.Kalip(model); if (k == null) return; int n = k.v.Length, t = k.ix.Length;
        if (nv + n > v.Length) Array.Resize(ref v, Mathf.Max(v.Length * 2, nv + n)); if (ni + t > ix.Length) Array.Resize(ref ix, Mathf.Max(ix.Length * 2, ni + t));
        for (int i = 0; i < t; i++) ix[ni + i] = k.ix[i] + nv; ni += t;
        float a = m.m00, b = m.m01, c = m.m02, d = m.m10, e = m.m11, f = m.m12, g = m.m20, h = m.m21, l = m.m22, tx = m.m03, ty = m.m13, tz = m.m23;
        // normal: ters-devrik (kofaktor)
        float A = e * l - f * h, B = f * g - d * l, C = d * h - e * g, D = c * h - b * l, E = a * l - c * g, F = b * g - a * h, G = b * f - c * e, H = c * d - a * f, I = a * e - b * d; Color q = ton ?? Color.white; bool boya = ton.HasValue;
        for (int j = 0; j < n; j++)
        {
            var u = k.v[j]; float x = u.x, y = u.y, z = u.z; u.x = a * x + b * y + c * z + tx; u.y = d * x + e * y + f * z + ty; u.z = g * x + h * y + l * z + tz;
            float nx = u.nx, ny = u.ny, nz = u.nz, X = A * nx + B * ny + C * nz, Y = D * nx + E * ny + F * nz, Z = G * nx + H * ny + I * nz, r = X * X + Y * Y + Z * Z; r = r > 1e-12f ? 127f / Mathf.Sqrt(r) : 0; u.nx = (sbyte)(X * r); u.ny = (sbyte)(Y * r); u.nz = (sbyte)(Z * r);
            if (boya) { u.r = (byte)(u.r * q.r); u.g = (byte)(u.g * q.g); u.b = (byte)(u.b * q.b); }
            v[nv + j] = u;
        }
        nv += n;
    }
    // orguyu gonderir; islemci kopyasi bir sonraki bolum icin durur
    public Mesh Yukle()
    {
        var m = Orgu; m.Clear(); if (nv == 0) return m; Vector3 lo = Vector3.one * 1e9f, hi = -lo; for (int i = 0; i < nv; i++) { var p = new Vector3(v[i].x, v[i].y, v[i].z); lo = Vector3.Min(lo, p); hi = Vector3.Max(hi, p); }
        LUModel.Yukle(m, v, nv, ix, ni, new Bounds((lo + hi) / 2, hi - lo + Vector3.one * .4f)); return m;
    }
    public void Yoket() { if (orgu != null) UnityEngine.Object.Destroy(orgu); orgu = null; }
}
