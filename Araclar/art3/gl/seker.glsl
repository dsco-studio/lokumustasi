//KOSE{
// tahtadaki her sey: atlasdaki resim + kabartma (tKb: rg egim, b yukseklik, a yayik saydamlik). Ornek verisi: ek renk+saydamlik, uv goz(x,y)+yukseklik+parlama, ay parlaklik+jole+golge+soldurma, ke kirpma (u0,u1,v0,v1)
//KOSE}
uniform sampler2D tEs, tKb; in vec2 vU; in vec3 vW, vZ, vX, vY, vYu; in vec4 vEk, vUv, vAy, vKe; out vec4 cikti;
vec2 goz_(vec2 u){ return (vUv.xy+0.015625+clamp(u,0.0,1.0)*0.96875)*0.125; }
void main(){
  vec4 t=texture(tEs,goz_(vU)); vec4 k=texture(tKb,goz_(vU)); vec2 n2=(k.rg*2.0-1.0)*min(vUv.z*7.0,1.30); vec3 N=normalize(vX*n2.x+vY*n2.y+vYu*sqrt(max(0.05,1.0-dot(n2,n2)))); vec3 V=normalize(uGoz-vW), L=uGunY; float gol=golge(vZ,vYu), nl=dot(N,L), nv=max(dot(N,V),0.0); vec3 alb=kareT(t.rgb)*vEk.rgb; vec3 is=dot(uGun,vec3(0.33,0.33,0.33))*vec3(1.03,1.0,0.95);
  float d=doy((nl+0.55)/1.55); vec3 c=alb*(is*(d*mix(0.55,1.0,gol)*0.98)+0.34); vec2 y2=normalize(vec2(-L.x,-L.z)+0.0001); float kar=smoothstep(0.0,0.9,dot(N.xz,y2)); c+=pow(alb,vec3(0.75,0.75,0.75))*is*(kar*0.34*vAy.y);
  vec3 H=normalize(L+V); float nh=max(dot(N,H),0.0); c+=is*((pow(nh,190.0)*1.25+pow(nh,34.0)*0.11)*gol*vAy.x); float fr=0.045+0.955*pow(1.0-nv,5.0); c+=ortam(reflect(-V,N),0.12)*(fr*0.55*vAy.x);
  float l=dot(c,vec3(0.30,0.55,0.15)); c=mix(c,vec3(l,l,l)*vec3(0.80,0.76,0.78),vAy.w); c=mix(c,vec3(1.0,0.97,0.88),vUv.w);
  vec2 kay=vec2(dot(L,vX),dot(L,vY))*(0.085/max(dot(L,vYu),0.25)); float s=texture(tKb,goz_(vU+kay)).a*vAy.z*mix(0.55,1.0,gol); float ke=doy((vU.x-vKe.x)*60.0)*doy((vKe.y-vU.x)*60.0)*doy((vU.y-vKe.z)*60.0)*doy((vKe.w-vU.y)*60.0); float a=t.a+(1.0-t.a)*s; vec3 gr=vec3(0.075,0.026,0.018)*((1.0-t.a)*s);
  cikti=vec4(c*t.a+gr,a)*(vEk.a*ke);
}
