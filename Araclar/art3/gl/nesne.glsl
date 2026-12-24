//KOSE{
void sekil(inout vec3 p, inout vec3 n, vec4 c, vec4 e){}
//KOSE}
// malzeme (e.w): 2/3/13 ahsap (x/z/y damar) 4 kumas 5 mine 6 metal 8 yaprak 9 mat 10 isik 11 isiksiz boya 26 cikolata 27 dovme bakir 28 pudra seker 29 jole 30 hamur
uniform vec4 uTon; in vec3 vW, vN, vM, vNo; in vec4 vC, vE; out vec4 cikti;
void main(){
  int m=int(vE.w*255.0+0.5); vec3 alb=kare(vC.rgb)*uTon.rgb; float sek=vC.a, ao=vE.x, par=vE.z; vec3 an=abs(vNo); vec2 uv; vec3 T1,T2;
  if(an.y>max(an.x,an.z)){ uv=vM.xz; T1=vec3(1.0,0.0,0.0); T2=vec3(0.0,0.0,1.0); } else if(an.x>an.z){ uv=vM.zy; T1=vec3(0.0,0.0,1.0); T2=vec3(0.0,1.0,0.0); } else { uv=vM.xy; T1=vec3(1.0,0.0,0.0); T2=vec3(0.0,1.0,0.0); }
  vec3 N=normalize(vN), V=normalize(uGoz-vW), L=uGunY; float met=0.0, bmp=0.0, sar=0.32, kad=0.0, isi=0.0, jol=0.0; vec4 g=vec4(0.5,0.5,0.5,0.5), h=g; vec4 d1=texture(tGur,vM.xz*1.1+vM.y*0.7), d2=texture(tGur,vM.xz*4.5+vM.y*3.0);
  if(m==2||m==3||m==13){ vec2 q=m==2?vec2(vM.x,vM.y+vM.z):m==3?vec2(vM.y,vM.x+vM.z):vec2(vM.z,vM.x+vM.y); g=texture(tGur,q*vec2(0.08,1.0)); h=texture(tGur,q*vec2(0.2,3.2)+0.3); alb*=0.80+0.28*g.r+0.14*h.g; bmp=0.10; }
  else if(m==4){ g=texture(tGur,uv*2.6); alb*=0.90+0.12*g.r+0.08*d1.g; kad=0.45; sar=0.48; bmp=0.10; }
  else if(m==6){ met=1.0; alb*=0.90+0.18*d1.r; bmp=0.05; g=d1; sar=0.0; }
  else if(m==27){ met=1.0; sar=0.0; vec4 k=texture(tDov,uv*0.34); N=normalize(N+(T1*(k.r-0.5)+T2*(k.g-0.5))*0.58); alb*=0.90+0.16*k.b; }
  else if(m==8){ sar=0.60; alb*=0.92+0.16*d1.g; kad=0.15; }
  else if(m==9){ sar=0.50; kad=0.22; }
  else if(m==10){ isi=1.0; alb*=0.7+0.6*d2.r; }
  else if(m==11){ isi=1.0; alb*=0.385; }
  else if(m==26){ g=d1; alb*=0.90+0.18*d1.r; bmp=0.03; sar=0.20; }
  else if(m==28){ g=texture(tGur,uv*3.0); h=texture(tGur,uv*7.0); alb*=0.93+0.08*g.r; bmp=0.30; sar=0.55; kad=0.15; }
  else if(m==29){ jol=1.0; sar=0.58; }
  else if(m==30){ sar=0.55; kad=0.12; g=d1; alb*=0.95+0.07*d1.r; bmp=0.06; }
  N=normalize(N+(T1*((g.r-0.5)*0.4+(h.r-0.5)*0.6)+T2*((g.g-0.5)*0.4+(h.g-0.5)*0.6))*bmp);
  float nl=dot(N,L), nv=max(dot(N,V),0.0), f=1.0-nv; float gol=golge(vW,normalize(vN)); float d=doy((nl+sar)/(1.0+sar)); vec3 is=dot(uGun,vec3(0.33,0.33,0.33))*vec3(1.05,1.0,0.92);
  vec3 ort=mix(uYer,uGok,N.y*0.5+0.5)*mix(0.36,1.0,ao); vec3 c=alb*(is*d*mix(mix(0.0,0.42,jol),1.0,gol)+ort)*(1.0-met*0.80);
  if(jol>0.5){ // jole: isigin karsi yani icerden parlar, kenarda acilir; ustu pudrali
    vec3 parl=pow(alb,vec3(0.62,0.62,0.62)); float kar=doy(0.55-nl)*0.75; c+=parl*is*(kar*0.26+f*f*0.30)*mix(0.72,1.0,gol)*mix(0.5,1.0,ao); c+=parl*0.05*smoothstep(0.80,0.88,d2.b)*(1.0-sek);
    float ts=smoothstep(0.42,0.85,sek+(d2.r-0.5)*0.75+(d1.g-0.5)*0.35); vec3 ps=vec3(0.95,0.93,0.93)*(is*doy((nl+0.45)/1.45)*mix(0.45,1.0,gol)*0.80+ort*0.95); c=mix(c,ps*(0.92+0.14*d2.g),ts*0.72); par*=1.0-ts*0.8; }
  vec3 H=normalize(L+V); float nh=max(dot(N,H),0.0); c+=is*pow(nh,mix(10.0,460.0,par*par))*(mix(0.02,1.35,par*par)*max(nl,0.0)*gol)*mix(vec3(1.0,1.0,1.0),alb*1.5,met);
  float fr=mix(0.04,1.0,pow(f,5.0)); vec3 o=ortam(reflect(-V,N),mix(0.75,0.0,par)); if(met>0.5){ float lo=dot(o,vec3(0.33,0.33,0.33)); o*=0.22+0.95*smoothstep(0.35,1.35,lo); } c+=o*mix(vec3(fr,fr,fr)*(par*1.10),alb*(1.25+0.6*fr),met)*mix(0.42,1.0,ao);
  c+=(alb*is*(pow(nh,10.0)*0.42)+mix(alb,vec3(1.0,1.0,1.0),0.45)*is*(pow(nh,60.0)*0.9))*(met*mix(0.35,1.0,gol)*mix(0.5,1.0,ao));
  c+=alb*(f*f*kad*ao*1.1)*(uGok+is*0.35); c=mix(c,alb*2.6,isi); c=mix(c,vec3(1.0,0.97,0.86),uTon.a-1.0);
  cikti=vec4(c,1.0);
}
