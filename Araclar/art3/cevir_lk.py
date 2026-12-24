# GLSL kaynaklar (gl/*.glsl) -> Unity HLSL (Resources/Shader/LK*.shader). Kullanim: python3 cevir_lk.py
import re,sys,os
K=os.path.dirname(os.path.abspath(__file__)); KAY=K+'/gl/'; CIK=K+'/../../LokumUstasi/Assets/LokumUstasi/Resources/Shader'; os.makedirs(CIK,exist_ok=True)
def tex(s):
    out='';i=0
    while True:
        m=re.search(r'\btexture(Lod)?\(',s[i:])
        if not m: return out+s[i:]
        j=i+m.start(); k=i+m.end(); bas=k; d=1; out+=s[i:j]
        while d: d+={'(':1,')':-1}.get(s[k],0); k+=1
        ic=s[bas:k-1]; v=ic.index(','); ad=ic[:v].strip(); ek='_LOD' if m.group(1) else ''; out+=f'SAMPLE_TEXTURE2D{ek}({ad}, sampler_{ad}, {tex(ic[v+1:].strip())})'; i=k
def guvenli(s):   # pow(x,2.0) -> kare(x); diger pow -> gpow (Apple ekran kartlarinda pow(eksi, ..) NaN verir)
    out='';i=0
    while True:
        m=re.search(r'\bpow\(',s[i:])
        if not m: return out+s[i:]
        j=i+m.start(); k=i+m.end(); bas=k; d=1; v=-1; out+=s[i:j]
        while d:
            if s[k]==',' and d==1: v=k
            d+={'(':1,')':-1}.get(s[k],0); k+=1
        a,b=s[bas:v],s[v+1:k-1]; out+=(f'kare({guvenli(a)})' if re.fullmatch(r'\s*2\.0*\s*',b) else f'gpow({guvenli(a)},{guvenli(b)})'); i=k
def cev(s):
    s=re.sub(r'//[^\n]*','',s); s=tex(s)
    for a,b in (('vec2','float2'),('vec3','float3'),('vec4','float4'),('mix','lerp'),('fract','frac'),('atan','atan2')): s=re.sub(rf'\b{a}\b',b,s)
    return guvenli(s)
def oku(ad):
    s=open(KAY+ad+'.glsl').read(); m=re.search(r'//KOSE\{(.*?)//KOSE\}',s,re.S); ks=''
    if m: ks=m.group(1); s=s.replace(m.group(0),''); ks=cev(re.sub(r'uniform[^;]*;','',ks))
    s=re.sub(r'//[^\n]*','',s); s=re.sub(r'uniform[^;]*;','',s); s=re.sub(r'\bin (vec\d|float) [^;]*;','',s).replace('out vec4 cikti;',''); return cev(s),ks
o,_=oku('ortak'); o=re.sub(r'float golge\(.*?\n','',o,count=1); o=re.sub(r'float3 kareT\(.*?\}','float3 kareT(float3 c){ return c; }',o)
ORT='''// URETILDI: Araclar/art3/cevir_lk.py (kaynak: Araclar/art3/gl/*.glsl). Elle duzenleme.
#ifndef LK_ORTAK
#define LK_ORTAK
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"
float3 uGunY, uGun, uGok, uYer; float uZaman;
#define uGoz _WorldSpaceCameraPos
TEXTURE2D(tGur); SAMPLER(sampler_tGur); TEXTURE2D(tOrtam); SAMPLER(sampler_tOrtam); TEXTURE2D(tDov); SAMPLER(sampler_tDov);
float golge(float3 w, float3 n){ return MainLightRealtimeShadow(TransformWorldToShadowCoord(w)); }
float3 bitir(float3 c){ c=max(c,0.0); float m=max(c.r,max(c.g,c.b)); float k=m>0.70?(0.70+(1.0-exp(-(m-0.70)/0.36))*0.30)/m:1.0; return lerp(c*k,min(m,1.0).xxx,smoothstep(1.0,2.6,m)*0.45); }
float3 _LightDirection;
float4 golgeYer(float3 w, float3 n){ float4 h=TransformWorldToHClip(ApplyShadowBias(w,n,_LightDirection));
#if UNITY_REVERSED_Z
  h.z=min(h.z,UNITY_NEAR_CLIP_VALUE);
#else
  h.z=max(h.z,UNITY_NEAR_CLIP_VALUE);
#endif
  return h; }
float kare(float x){ return x*x; }
float gpow(float a, float b){ return pow(max(abs(a),1e-6),b); }
float3 gpow(float3 a, float3 b){ return pow(max(abs(a),1e-6),b); }
struct Giris { float3 p : POSITION; float3 n : NORMAL; float4 c : COLOR; float4 e : TEXCOORD0; UNITY_VERTEX_INPUT_INSTANCE_ID };
struct V2F { float4 h : SV_POSITION; float3 vW : TEXCOORD0; float3 vN : TEXCOORD1; float3 vM : TEXCOORD2; float3 vNo : TEXCOORD3; float4 vC : COLOR0; float4 vE : TEXCOORD4; };
V2F koseler(Giris i, float3 p, float3 n, float3 w){ V2F o; o.vW=w; o.h=TransformWorldToHClip(w); o.vN=TransformObjectToWorldNormal(n); o.vM=p; o.vNo=n; o.vC=i.c; o.vE=i.e; return o; }
'''
open(f'{CIK}/LKOrtak.hlsl','w').write(ORT+o+'\n#endif\n')
LMB='''#pragma multi_compile _ _MAIN_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH'''
def ana(s,son,degis=()):
    i=s.index('void main()'); on,g=s[:i].strip(),s[i:]; g=re.sub(r'void main\(\)\s*\{','{ float4 cikti;',g,count=1).rstrip(); assert g.endswith('}'); g=g[:-1]+' '+son+' }'
    for a,b in degis: g=re.sub(rf'\b{a}\b',b,g); on=re.sub(rf'\b{a}\b',b,on)
    for v in ('vW','vN','vM','vNo','vC','vE'): g=re.sub(rf'\b{v}\b','gir.'+v,g)
    return on,g
SAB='''// URETILDI: Araclar/art3/cevir_lk.py
Shader "LK/%(AD)s"
{
    Properties { %(PR)s }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="%(RT)s" "Queue"="%(Q)s" }
        HLSLINCLUDE
        #include "LKOrtak.hlsl"
        CBUFFER_START(UnityPerMaterial) %(CB)s CBUFFER_END
        %(TX)s
        %(KS)s
        ENDHLSL
        Pass
        {
            Name "Ileri" Tags { "LightMode"="UniversalForward" } %(DUR)s
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            %(LMB)s
            #pragma multi_compile_instancing
            %(ON)s
            V2F vert(Giris i) { UNITY_SETUP_INSTANCE_ID(i); float3 p=i.p, n=i.n; sekil(p,n,i.c,i.e); return koseler(i,p,n,TransformObjectToWorld(p)); }
            float4 frag(V2F gir) : SV_Target %(F)s
            ENDHLSL
        }
%(GP)s    }
}
'''
GOL='''        Pass
        {
            Name "Golge" Tags { "LightMode"="ShadowCaster" } ZWrite On ZTest LEqual ColorMask 0 Cull %(C)s
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            struct G2 { float4 h : SV_POSITION; };
            G2 vert(Giris i) { UNITY_SETUP_INSTANCE_ID(i); G2 o; float3 p=i.p, n=i.n; sekil(p,n,i.c,i.e); o.h=golgeYer(TransformObjectToWorld(p),TransformObjectToWorldNormal(n)); return o; }
            half4 frag(G2 i) : SV_Target { return 0; }
            ENDHLSL
        }
'''
BOS='void sekil(inout float3 p, inout float3 n, float4 c, float4 e){}'
def yaz(AD,src,PR,CB,TX='',RT='Opaque',Q='Geometry',DUR='Cull [_Cull]',GOLGE=None,say=False):
    s,ks=oku(src); on,f=ana(s,'return float4(bitir(cikti.rgb),cikti.a);' if say else 'return float4(bitir(cikti.rgb),1.0);'); tx=' '.join(f'TEXTURE2D({t}); SAMPLER(sampler_{t});' for t in TX.split())
    open(f'{CIK}/LK{AD}.shader','w').write(SAB%dict(AD=AD,PR=PR,RT=RT,Q=Q,CB=CB,TX=tx,KS=ks.strip() or BOS,DUR=DUR,LMB=LMB,ON=on,F=f,GP=GOL%dict(C=GOLGE) if GOLGE else ''))
TON='uTon ("Ton", Vector) = (1,1,1,1) '
yaz('Nesne','nesne',TON+'_Cull ("Yuz", Float) = 2','float4 uTon; float _Cull;',GOLGE='Off')
V4=['uGov','uYuz','uBak','uKol','uAlet','uAyak','uSap']; ilk=dict(uGov='(1,1,0,0)')
yaz('Cirak','cirak',TON+' '.join(f'{x} ("{x}", Vector) = {ilk.get(x,"(0,0,0,0)")}' for x in V4),'float4 uTon; '+' '.join(f'float4 {x};' for x in V4),DUR='Cull Back',GOLGE='Off')
yaz('Zemin','zemin',TON+'uPen ("Pencere", Vector) = (1.4,-1,1,0.4) tZem ("Zemin", 2D) = "white" {}','float4 uTon; float4 uPen;','tZem',DUR='Cull Back')
# tahta: ornekli cizim (atlas + kabartma)
s,_=oku('seker'); on,f=ana(s,'return float4(bitir(cikti.rgb),cikti.a);'); f=f.replace('cikti=float4(c*t.a+gr,a)*(vEk.a*ke);','cikti=float4(bitir(c)*t.a+gr,a)*(vEk.a*ke);').replace('return float4(bitir(cikti.rgb),cikti.a);','return cikti;'); assert 'bitir(c)*t.a' in f
for v in ('vU','vZ','vX','vY','vYu','vEk','vUv','vAy','vKe'): f=re.sub(rf'\b{v}\b','gir.'+v,f)
on=on.replace('float2 goz_(float2 u){','float2 goz_(float2 u, float4 vUv){'); f=re.sub(r'goz_\((gir\.vU(?:\+kay)?)\)',r'goz_(\1,gir.vUv)',f)
open(f'{CIK}/LKSeker.shader','w').write('''// URETILDI: Araclar/art3/cevir_lk.py
// Tepsideki butun resimler: atlas (tEs) + kabartma (tKb: rg egim, b yukseklik, a yayik saydamlik). Graphics.RenderMeshInstanced ile hepsi tek cizimde, sirali.
Shader "LK/Seker"
{
    Properties { tEs ("Atlas", 2D) = "white" {} tKb ("Kabartma", 2D) = "gray" {} }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent" }
        Pass
        {
            Name "Ileri" Tags { "LightMode"="UniversalForward" } Cull Off ZWrite Off ZTest LEqual Blend One OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            '''+LMB+'''
            #pragma multi_compile_instancing
            #include "LKOrtak.hlsl"
            TEXTURE2D(tEs); SAMPLER(sampler_tEs); TEXTURE2D(tKb); SAMPLER(sampler_tKb);
            CBUFFER_START(UnityPerMaterial) float4 uBos; CBUFFER_END
            UNITY_INSTANCING_BUFFER_START(Ek_)
                UNITY_DEFINE_INSTANCED_PROP(float4, _Ek)
                UNITY_DEFINE_INSTANCED_PROP(float4, _Uv)
                UNITY_DEFINE_INSTANCED_PROP(float4, _Ay)
                UNITY_DEFINE_INSTANCED_PROP(float4, _Ke)
            UNITY_INSTANCING_BUFFER_END(Ek_)
            struct E2F { float4 h : SV_POSITION; float3 vW : TEXCOORD0; float2 vU : TEXCOORD1; float3 vZ : TEXCOORD2; nointerpolation float3 vX : TEXCOORD3; nointerpolation float3 vY : TEXCOORD4; nointerpolation float3 vYu : TEXCOORD5; nointerpolation float4 vEk : TEXCOORD6; nointerpolation float4 vUv : TEXCOORD7; nointerpolation float4 vAy : TEXCOORD8; nointerpolation float4 vKe : TEXCOORD9; };
            '''+on.strip()+'''
            E2F vert(Giris i)
            {
                UNITY_SETUP_INSTANCE_ID(i); E2F o; o.vEk=UNITY_ACCESS_INSTANCED_PROP(Ek_,_Ek); o.vEk.rgb=kare(o.vEk.rgb); o.vUv=UNITY_ACCESS_INSTANCED_PROP(Ek_,_Uv); o.vAy=UNITY_ACCESS_INSTANCED_PROP(Ek_,_Ay); o.vKe=UNITY_ACCESS_INSTANCED_PROP(Ek_,_Ke);
                o.vU=i.p.xz+0.5; float y=SAMPLE_TEXTURE2D_LOD(tKb,sampler_tKb,goz_(o.vU,o.vUv),1.0).b; float3 p=i.p; o.vZ=TransformObjectToWorld(p); p.y+=(y*1.3+0.02)*o.vUv.z; o.vW=TransformObjectToWorld(p); o.h=TransformWorldToHClip(o.vW);
                float4x4 m=GetObjectToWorldMatrix(); o.vX=normalize(m._m00_m10_m20); o.vY=normalize(m._m02_m12_m22); o.vYu=normalize(m._m01_m11_m21); return o;
            }
            float4 frag(E2F gir) : SV_Target '''+f+'''
            ENDHLSL
        }
    }
}
''')
open(f'{CIK}/LKEfekt.shader','w').write('''// URETILDI: Araclar/art3/cevir_lk.py  parcaciklar: renk x atlas gozu (on carpimli). u.z: 0 ortucu, 1 isik gibi eklenir
Shader "LK/Efekt"
{
    Properties { tParca ("Atlas", 2D) = "white" {} }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" } Blend One OneMinusSrcAlpha ZWrite Off Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(tParca); SAMPLER(sampler_tParca);
            CBUFFER_START(UnityPerMaterial) float4 tParca_ST; CBUFFER_END
            struct A { float3 p : POSITION; float4 c : COLOR; float3 u : TEXCOORD0; };
            struct V2F { float4 h : SV_POSITION; float4 c : COLOR0; float3 u : TEXCOORD0; };
            V2F vert(A i) { V2F o; o.h=TransformObjectToHClip(i.p); o.c=float4(i.c.rgb*(i.c.rgb*(i.c.rgb*0.305306+0.682171)+0.0125229),i.c.a); o.u=i.u; return o; }
            half4 frag(V2F i) : SV_Target { half4 t=SAMPLE_TEXTURE2D(tParca,sampler_tParca,i.u.xy); half a=t.a*i.c.a; return half4(t.rgb*i.c.rgb*a,a*(1.0-i.u.z)); }
            ENDHLSL
        }
    }
}
''')
# iPhone guvencesi (Cay Ocagi 3.0 (37) dersi): uretilen hicbir golgelendiricide dizi, dongu ya da parca atma olmasin
for f in sorted(os.listdir(CIK)):
    if f.startswith('LK') and f.endswith(('.shader','.hlsl')):
        t=re.sub(r'//[^\n]*','',open(f'{CIK}/{f}').read()); assert not re.search(r'\b(for|while)\s*\(',t), f+': dongu var'; assert not re.search(r'\b(float|half|int)[234]?\s+\w+\[',t), f+': dizi var'; assert not re.search(r'\b(discard|clip)\b',t), f+': parca atma var'; assert 'gl_' not in t,f+': gl_ kaldi'
print([f for f in sorted(os.listdir(CIK)) if not f.endswith('.meta')])
