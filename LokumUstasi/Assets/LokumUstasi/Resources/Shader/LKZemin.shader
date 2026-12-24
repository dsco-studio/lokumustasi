// URETILDI: Araclar/art3/cevir_lk.py
Shader "LK/Zemin"
{
    Properties { uTon ("Ton", Vector) = (1,1,1,1) uPen ("Pencere", Vector) = (1.4,-1,1,0.4) tZem ("Zemin", 2D) = "white" {} }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry" }
        HLSLINCLUDE
        #include "LKOrtak.hlsl"
        CBUFFER_START(UnityPerMaterial) float4 uTon; float4 uPen; CBUFFER_END
        TEXTURE2D(tZem); SAMPLER(sampler_tZem);
        void sekil(inout float3 p, inout float3 n, float4 c, float4 e){}
        ENDHLSL
        Pass
        {
            Name "Ileri" Tags { "LightMode"="UniversalForward" } Cull Back
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_instancing
            
            V2F vert(Giris i) { UNITY_SETUP_INSTANCE_ID(i); float3 p=i.p, n=i.n; sekil(p,n,i.c,i.e); return koseler(i,p,n,TransformObjectToWorld(p)); }
            float4 frag(V2F gir) : SV_Target { float4 cikti; float4 t=SAMPLE_TEXTURE2D(tZem, sampler_tZem, gir.vW.xz*uPen.w); float3 a=kareT(t.rgb); float4 g=SAMPLE_TEXTURE2D(tGur, sampler_tGur, gir.vW.xz*0.11), h=SAMPLE_TEXTURE2D(tGur, sampler_tGur, gir.vW.xz*0.9); a*=(0.93+0.10*g.r+0.06*h.g)*uTon.rgb;
  float3 N=normalize(float3((h.r-0.5)*0.05,1.0,(h.g-0.5)*0.05)), V=normalize(uGoz-gir.vW); float gol=golge(gir.vW,float3(0.0,1.0,0.0)); float3 is=dot(uGun,float3(0.33,0.33,0.33))*float3(1.05,1.0,0.92); float2 q=float2(0.90*gir.vW.x+0.43*gir.vW.z,-0.43*gir.vW.x+0.90*gir.vW.z)+uPen.xy; float2 e=abs(frac(q*float2(0.150,0.105)+0.5)-0.5); float ps=smoothstep(0.04,0.12,e.x)*smoothstep(0.03,0.10,e.y); float isi=lerp(1.0,lerp(0.74,1.10,ps),uPen.z); float3 c=a*(is*(0.80*gol*isi)+uGok*0.60); float fr=0.04+0.6*gpow(1.0-max(dot(N,V),0.0),4.0); c+=ortam(reflect(-V,N),0.30)*(fr*0.55*lerp(0.6,1.0,gol)*t.a); cikti=float4(c,1.0);  return float4(bitir(cikti.rgb),1.0); }
            ENDHLSL
        }
    }
}
