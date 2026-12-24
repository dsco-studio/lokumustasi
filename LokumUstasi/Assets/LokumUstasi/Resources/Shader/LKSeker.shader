// URETILDI: Araclar/art3/cevir_lk.py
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
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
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
            float2 goz_(float2 u, float4 vUv){ return (vUv.xy+0.015625+clamp(u,0.0,1.0)*0.96875)*0.125; }
            E2F vert(Giris i)
            {
                UNITY_SETUP_INSTANCE_ID(i); E2F o; o.vEk=UNITY_ACCESS_INSTANCED_PROP(Ek_,_Ek); o.vEk.rgb=kare(o.vEk.rgb); o.vUv=UNITY_ACCESS_INSTANCED_PROP(Ek_,_Uv); o.vAy=UNITY_ACCESS_INSTANCED_PROP(Ek_,_Ay); o.vKe=UNITY_ACCESS_INSTANCED_PROP(Ek_,_Ke);
                o.vU=i.p.xz+0.5; float y=SAMPLE_TEXTURE2D_LOD(tKb,sampler_tKb,goz_(o.vU,o.vUv),1.0).b; float3 p=i.p; o.vZ=TransformObjectToWorld(p); p.y+=(y*1.3+0.02)*o.vUv.z; o.vW=TransformObjectToWorld(p); o.h=TransformWorldToHClip(o.vW);
                float4x4 m=GetObjectToWorldMatrix(); o.vX=normalize(m._m00_m10_m20); o.vY=normalize(m._m02_m12_m22); o.vYu=normalize(m._m01_m11_m21); return o;
            }
            float4 frag(E2F gir) : SV_Target { float4 cikti;
  float4 t=SAMPLE_TEXTURE2D(tEs, sampler_tEs, goz_(gir.vU,gir.vUv)); float4 k=SAMPLE_TEXTURE2D(tKb, sampler_tKb, goz_(gir.vU,gir.vUv)); float2 n2=(k.rg*2.0-1.0)*min(gir.vUv.z*7.0,1.30); float3 N=normalize(gir.vX*n2.x+gir.vY*n2.y+gir.vYu*sqrt(max(0.05,1.0-dot(n2,n2)))); float3 V=normalize(uGoz-gir.vW), L=uGunY; float gol=golge(gir.vZ,gir.vYu), nl=dot(N,L), nv=max(dot(N,V),0.0); float3 alb=kareT(t.rgb)*gir.vEk.rgb; float3 is=dot(uGun,float3(0.33,0.33,0.33))*float3(1.03,1.0,0.95);
  float d=doy((nl+0.55)/1.55); float3 c=alb*(is*(d*lerp(0.55,1.0,gol)*0.98)+0.34); float2 y2=normalize(float2(-L.x,-L.z)+0.0001); float kar=smoothstep(0.0,0.9,dot(N.xz,y2)); c+=gpow(alb,float3(0.75,0.75,0.75))*is*(kar*0.34*gir.vAy.y);
  float3 H=normalize(L+V); float nh=max(dot(N,H),0.0); c+=is*((gpow(nh,190.0)*1.25+gpow(nh,34.0)*0.11)*gol*gir.vAy.x); float fr=0.045+0.955*gpow(1.0-nv,5.0); c+=ortam(reflect(-V,N),0.12)*(fr*0.55*gir.vAy.x);
  float l=dot(c,float3(0.30,0.55,0.15)); c=lerp(c,float3(l,l,l)*float3(0.80,0.76,0.78),gir.vAy.w); c=lerp(c,float3(1.0,0.97,0.88),gir.vUv.w);
  float2 kay=float2(dot(L,gir.vX),dot(L,gir.vY))*(0.085/max(dot(L,gir.vYu),0.25)); float s=SAMPLE_TEXTURE2D(tKb, sampler_tKb, goz_(gir.vU+kay,gir.vUv)).a*gir.vAy.z*lerp(0.55,1.0,gol); float ke=doy((gir.vU.x-gir.vKe.x)*60.0)*doy((gir.vKe.y-gir.vU.x)*60.0)*doy((gir.vU.y-gir.vKe.z)*60.0)*doy((gir.vKe.w-gir.vU.y)*60.0); float a=t.a+(1.0-t.a)*s; float3 gr=float3(0.075,0.026,0.018)*((1.0-t.a)*s);
  cikti=float4(bitir(c)*t.a+gr,a)*(gir.vEk.a*ke);
 return cikti; }
            ENDHLSL
        }
    }
}
