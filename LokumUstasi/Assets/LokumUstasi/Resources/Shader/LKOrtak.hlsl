// URETILDI: Araclar/art3/cevir_lk.py (kaynak: Araclar/art3/gl/*.glsl). Elle duzenleme.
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
  
  
float doy(float x){ return clamp(x,0.0,1.0); }
float3 kare(float3 c){ return c*(c*(c*0.305306011+0.682171111)+0.012522878); }
float3 kareT(float3 c){ return c; }
float3 ortam(float3 r, float puruz){ float4 t=SAMPLE_TEXTURE2D_LOD(tOrtam, sampler_tOrtam, float2(atan2(r.x,r.z)*0.15915494+0.5,asin(clamp(r.y,-1.0,1.0))*0.31830989+0.5),puruz*6.0); return kareT(t.rgb)*(t.a*t.a*4.0); }

#endif
