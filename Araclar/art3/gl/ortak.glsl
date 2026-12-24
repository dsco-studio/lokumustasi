uniform vec3 uGunY, uGun, uGok, uYer; uniform float uZaman; uniform vec3 uGoz;
uniform sampler2D tGur, tOrtam, tDov; uniform highp sampler2DShadow tGolge; uniform mat4 uGVP;
float golge(vec3 w, vec3 n){ vec4 p=uGVP*vec4(w+n*0.03,1.0); vec3 q=p.xyz*0.5+0.5; float s=0.0; for(int i=-1;i<=1;i++) for(int j=-1;j<=1;j++) s+=texture(tGolge,vec3(q.xy+vec2(float(i),float(j))*1.1/2048.0,q.z-0.0007)); return s/9.0; }
float doy(float x){ return clamp(x,0.0,1.0); }
vec3 kare(vec3 c){ return c*(c*(c*0.305306011+0.682171111)+0.012522878); }
vec3 kareT(vec3 c){ return kare(c); }
vec3 ortam(vec3 r, float puruz){ vec4 t=textureLod(tOrtam,vec2(atan(r.x,r.z)*0.15915494+0.5,asin(clamp(r.y,-1.0,1.0))*0.31830989+0.5),puruz*6.0); return kareT(t.rgb)*(t.a*t.a*4.0); }
