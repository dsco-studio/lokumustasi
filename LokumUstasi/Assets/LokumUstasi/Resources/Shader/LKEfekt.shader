// URETILDI: Araclar/art3/cevir_lk.py  parcaciklar: renk x atlas gozu (on carpimli). u.z: 0 ortucu, 1 isik gibi eklenir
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
