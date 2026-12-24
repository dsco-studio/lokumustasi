// URETILDI: Araclar/art3/cevir_lk.py
Shader "LK/Cirak"
{
    Properties { uTon ("Ton", Vector) = (1,1,1,1) uGov ("uGov", Vector) = (1,1,0,0) uYuz ("uYuz", Vector) = (0,0,0,0) uBak ("uBak", Vector) = (0,0,0,0) uKol ("uKol", Vector) = (0,0,0,0) uAlet ("uAlet", Vector) = (0,0,0,0) uAyak ("uAyak", Vector) = (0,0,0,0) uSap ("uSap", Vector) = (0,0,0,0) }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry" }
        HLSLINCLUDE
        #include "LKOrtak.hlsl"
        CBUFFER_START(UnityPerMaterial) float4 uTon; float4 uGov; float4 uYuz; float4 uBak; float4 uKol; float4 uAlet; float4 uAyak; float4 uSap; CBUFFER_END
        
        float doy_(float x){ return clamp(x,0.0,1.0); }
void don_(inout float2 v, float a){ float c=cos(a), s=sin(a); v=float2(v.x*c-v.y*s,v.x*s+v.y*c); }
void sekil(inout float3 p, inout float3 n, float4 c, float4 e){
  float k=floor(e.y*15.9375+0.5); float3 gz=float3(p.x<0.0?-0.235:0.235,1.105,-0.60), ag=float3(0.0,0.90,-0.56);
  if(k>4.5&&k<5.5) p.xy+=uBak.xy;
  if(k>3.5&&k<5.5){ p.y=1.10+(p.y-1.10)*(1.0-0.94*uYuz.x); p=lerp(p,gz+float3(0.0,0.0,0.16),uYuz.y); }
  if(k>5.5&&k<6.5) p=lerp(gz+float3(0.0,0.0,0.16),p,uYuz.y);
  if(k>6.5&&k<7.5){ p.y+=uBak.z*0.06+uYuz.z*(0.235-abs(p.x))*0.42+uYuz.y*0.035; }
  if(k>7.5&&k<8.5){ p.y=0.945+(p.y-0.945)*(0.72+0.28*uYuz.w+0.35*uYuz.y); p.x*=1.0+0.16*uYuz.y; p=lerp(p,ag+float3(0.0,0.0,0.16),uYuz.z); }
  if(k>8.5&&k<9.5) p=lerp(ag+float3(0.0,0.0,0.16),p,uYuz.z);
  if(k>12.5&&k<13.5){ float2 q=p.xy-float2(-0.41,1.59); don_(q,uSap.z); don_(n.xy,uSap.z); p.xy=q+float2(-0.41,1.59); }
  if((k>9.5&&k<10.5)||(k>12.5&&k<13.5)){ float3 q=p-float3(0.0,1.40,0.0); don_(q.yz,uSap.x); don_(n.yz,uSap.x); don_(q.xy,uSap.y); don_(n.xy,uSap.y); p=q+float3(0.0,1.40+uBak.w,0.0); }
  if(k>1.5&&k<2.5){ float3 q=p-float3(-0.55,0.87,-0.05); don_(q.yz,uKol.x); don_(n.yz,uKol.x); don_(q.xy,-uKol.y); don_(n.xy,-uKol.y); p=q+float3(-0.55,0.87,-0.05); }
  if(k>2.5&&k<3.5){ float3 q=p-float3(0.55,0.87,-0.05); don_(q.yz,uKol.z); don_(n.yz,uKol.z); don_(q.xy,uKol.w); don_(n.xy,uKol.w); p=q+float3(0.55,0.87,-0.05); }
  if(k>13.5&&k<14.5){ float3 q=p-float3(0.0,0.62,-0.98); don_(q.xy,uAlet.w); don_(n.xy,uAlet.w); p=q+float3(0.0,0.62,-0.98)+uAlet.xyz; }
  if(k>10.5&&k<11.5){ float a=1.0-doy_(p.y*2.2); p.y+=uAyak.x*a; p.z-=uAyak.y*a; }
  if(k>11.5&&k<12.5){ float a=1.0-doy_(p.y*2.2); p.y+=uAyak.z*a; p.z-=uAyak.w*a; }
  if(k<10.5||k>12.5){ float t=max(p.y-0.30,0.0); p.y=min(p.y,0.30)+t*uGov.x; p.xz*=uGov.y; p.x+=t*uGov.z; p.z-=t*uGov.w; }
}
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
            float4 frag(V2F gir) : SV_Target { float4 cikti;
  int m=int(gir.vE.w*255.0+0.5); float3 alb=kare(gir.vC.rgb)*uTon.rgb; float sek=gir.vC.a, ao=gir.vE.x, par=gir.vE.z; float3 an=abs(gir.vNo); float2 uv; float3 T1,T2;
  if(an.y>max(an.x,an.z)){ uv=gir.vM.xz; T1=float3(1.0,0.0,0.0); T2=float3(0.0,0.0,1.0); } else if(an.x>an.z){ uv=gir.vM.zy; T1=float3(0.0,0.0,1.0); T2=float3(0.0,1.0,0.0); } else { uv=gir.vM.xy; T1=float3(1.0,0.0,0.0); T2=float3(0.0,1.0,0.0); }
  float3 N=normalize(gir.vN), V=normalize(uGoz-gir.vW), L=uGunY; float met=0.0, bmp=0.0, sar=0.32, kad=0.0, isi=0.0, jol=0.0; float4 g=float4(0.5,0.5,0.5,0.5), h=g; float4 d1=SAMPLE_TEXTURE2D(tGur, sampler_tGur, gir.vM.xz*1.1+gir.vM.y*0.7), d2=SAMPLE_TEXTURE2D(tGur, sampler_tGur, gir.vM.xz*4.5+gir.vM.y*3.0);
  if(m==2||m==3||m==13){ float2 q=m==2?float2(gir.vM.x,gir.vM.y+gir.vM.z):m==3?float2(gir.vM.y,gir.vM.x+gir.vM.z):float2(gir.vM.z,gir.vM.x+gir.vM.y); g=SAMPLE_TEXTURE2D(tGur, sampler_tGur, q*float2(0.08,1.0)); h=SAMPLE_TEXTURE2D(tGur, sampler_tGur, q*float2(0.2,3.2)+0.3); alb*=0.80+0.28*g.r+0.14*h.g; bmp=0.10; }
  else if(m==4){ g=SAMPLE_TEXTURE2D(tGur, sampler_tGur, uv*2.6); alb*=0.90+0.12*g.r+0.08*d1.g; kad=0.45; sar=0.48; bmp=0.10; }
  else if(m==6){ met=1.0; alb*=0.90+0.18*d1.r; bmp=0.05; g=d1; sar=0.0; }
  else if(m==27){ met=1.0; sar=0.0; float4 k=SAMPLE_TEXTURE2D(tDov, sampler_tDov, uv*0.42); N=normalize(N+(T1*(k.r-0.5)+T2*(k.g-0.5))*1.15); alb*=0.84+0.30*k.b; }
  else if(m==8){ sar=0.60; alb*=0.92+0.16*d1.g; kad=0.15; }
  else if(m==9){ sar=0.50; kad=0.22; }
  else if(m==10){ isi=1.0; alb*=0.7+0.6*d2.r; }
  else if(m==26){ g=d1; alb*=0.90+0.18*d1.r; bmp=0.03; sar=0.20; }
  else if(m==28){ g=SAMPLE_TEXTURE2D(tGur, sampler_tGur, uv*3.0); h=SAMPLE_TEXTURE2D(tGur, sampler_tGur, uv*7.0); alb*=0.93+0.08*g.r; bmp=0.30; sar=0.55; kad=0.15; }
  else if(m==29){ jol=1.0; sar=0.58; }
  else if(m==30){ sar=0.55; kad=0.12; g=d1; alb*=0.95+0.07*d1.r; bmp=0.06; }
  N=normalize(N+(T1*((g.r-0.5)*0.4+(h.r-0.5)*0.6)+T2*((g.g-0.5)*0.4+(h.g-0.5)*0.6))*bmp);
  float nl=dot(N,L), nv=max(dot(N,V),0.0), f=1.0-nv; float gol=golge(gir.vW,normalize(gir.vN)); float d=doy((nl+sar)/(1.0+sar)); float3 is=dot(uGun,float3(0.33,0.33,0.33))*float3(1.05,1.0,0.92);
  float3 ort=lerp(uYer,uGok,N.y*0.5+0.5)*lerp(0.36,1.0,ao); float3 c=alb*(is*d*lerp(lerp(0.0,0.42,jol),1.0,gol)+ort)*(1.0-met*0.80);
  if(jol>0.5){ 
    float3 parl=gpow(alb,float3(0.62,0.62,0.62)); float kar=doy(0.55-nl)*0.75; c+=parl*is*(kar*0.26+f*f*0.30)*lerp(0.72,1.0,gol)*lerp(0.5,1.0,ao); c+=parl*0.05*smoothstep(0.80,0.88,d2.b)*(1.0-sek);
    float ts=smoothstep(0.42,0.85,sek+(d2.r-0.5)*0.75+(d1.g-0.5)*0.35); float3 ps=float3(0.95,0.93,0.93)*(is*doy((nl+0.45)/1.45)*lerp(0.45,1.0,gol)*0.80+ort*0.95); c=lerp(c,ps*(0.92+0.14*d2.g),ts*0.72); par*=1.0-ts*0.8; }
  float3 H=normalize(L+V); float nh=max(dot(N,H),0.0); c+=is*gpow(nh,lerp(10.0,460.0,par*par))*(lerp(0.02,1.35,par*par)*max(nl,0.0)*gol)*lerp(float3(1.0,1.0,1.0),alb*1.5,met);
  float fr=lerp(0.04,1.0,gpow(f,5.0)); float3 o=ortam(reflect(-V,N),lerp(0.75,0.0,par)); if(met>0.5){ float lo=dot(o,float3(0.33,0.33,0.33)); o*=0.22+0.95*smoothstep(0.35,1.35,lo); } c+=o*lerp(float3(fr,fr,fr)*(par*1.10),alb*(1.25+0.6*fr),met)*lerp(0.42,1.0,ao);
  c+=(alb*is*(gpow(nh,10.0)*0.42)+lerp(alb,float3(1.0,1.0,1.0),0.45)*is*(gpow(nh,60.0)*0.9))*(met*lerp(0.35,1.0,gol)*lerp(0.5,1.0,ao));
  c+=alb*(f*f*kad*ao*1.1)*(uGok+is*0.35); c=lerp(c,alb*2.6,isi); c=lerp(c,float3(1.0,0.97,0.86),uTon.a-1.0);
  cikti=float4(c,1.0);
 return float4(bitir(cikti.rgb),1.0); }
            ENDHLSL
        }
        Pass
        {
            Name "Golge" Tags { "LightMode"="ShadowCaster" } ZWrite On ZTest LEqual ColorMask 0 Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            struct G2 { float4 h : SV_POSITION; };
            G2 vert(Giris i) { UNITY_SETUP_INSTANCE_ID(i); G2 o; float3 p=i.p, n=i.n; sekil(p,n,i.c,i.e); o.h=golgeYer(TransformObjectToWorld(p),TransformObjectToWorldNormal(n)); return o; }
            half4 frag(G2 i) : SV_Target { return 0; }
            ENDHLSL
        }
    }
}
