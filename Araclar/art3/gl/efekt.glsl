uniform sampler2D tParca; in vec2 vU; in vec4 vC; in float vI; out vec4 cikti;
void main(){ vec4 t=texture(tParca,vU); float a=t.a*vC.a; cikti=vec4(kareT(t.rgb)*vC.rgb*a,a*(1.0-vI)); }
