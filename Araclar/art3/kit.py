# Lokum Ustasi 2.0 model kiti (Cay/Ucte Uc kitinden). parcalar (V,F,N,C,G,M,W) -> tek orgu -> Resources/Model/<ad>.bytes (PVM1)
# C: rgb + ton maskesi, G parlaklik 0..1, M malzeme kimligi, W sallanma agirligi. z yukari, y uzak (Unity: x, z, y)
import numpy as np, struct, os
from sdf import *
R=lambda x: np.array([int(x[i:i+2],16)/255 for i in (0,2,4)])
DUZ,TAS,AHX,AHZ,TOPRAK,CINI,METAL,YUN,YAPRAK,SIVA,CAM,KURK,KIL,AHY=range(14)
def rot(ax,deg):
    a=np.radians(deg);c,s=np.cos(a),np.sin(a); return {'x':np.array([[1,0,0],[0,c,-s],[0,s,c]]),'z':np.array([[c,-s,0],[s,c,0],[0,0,1]]),'y':np.array([[c,0,s],[0,1,0],[-s,0,c]])}[ax]
def P(V,F,N,renk='FFFFFF',mal=0,par=0.12,mask=0.0,w=0.0,C=None):
    V=np.asarray(V,float); n=len(V); C=np.tile(np.append(R(renk) if isinstance(renk,str) else renk,mask),(n,1)) if C is None else C
    return (V,np.asarray(F,int),np.asarray(N,float),C,np.full(n,par) if np.isscalar(par) else par,np.full(n,mal),np.full(n,w) if np.isscalar(w) else w)
def birles(L):
    o=0; F=[]
    for p in L: F.append(p[1]+o); o+=len(p[0])
    return tuple([np.concatenate([p[0] for p in L]),np.concatenate(F)]+[np.concatenate([p[i] for p in L]) for i in range(2,7)])
def tasi(p,c=(0,0,0),don=None,o=1.0):
    V,F,N=p[0],p[1],p[2]; o=np.array(o if np.ndim(o) else (o,o,o),float); V=V*o; N=N/o; N/=np.maximum(np.linalg.norm(N,axis=1,keepdims=True),1e-9)
    if don is not None: V=V@don.T; N=N@don.T
    return (V+np.array(c,float),F,N)+tuple(p[3:])
def kutu3(b,r=0.05,seg=1,ust=None):
    h=np.array(b,float)/2; r=min(r,h.min()*0.999); V=[];F=[];N=[];o=0
    def eks(i): a=np.linspace(0,1,seg+1); d=r*np.tan(a*np.pi/4); return np.concatenate([-h[i]+r-d[::-1],h[i]-r+d])
    for ax in range(3):
        u,v=(ax+1)%3,(ax+2)%3; eu,ev=eks(u),eks(v)
        for s in (1,-1):
            g=np.zeros((len(eu),len(ev),3)); g[...,u]=eu[:,None]; g[...,v]=ev[None,:]; g[...,ax]=s*h[ax]; p=g.reshape(-1,3); ic=np.clip(p,-(h-r),h-r); n=p-ic; n/=np.linalg.norm(n,axis=1,keepdims=True); V.append(ic+n*r); N.append(n); nu,nv=len(eu),len(ev)
            for i in range(nu-1):
                for j in range(nv-1): a=o+i*nv+j;b_=a+nv;c_=a+1;d_=b_+1; F+=[(a,b_,d_),(a,d_,c_)] if s>0 else [(a,d_,b_),(a,c_,d_)]
            o+=len(p)
    V=np.concatenate(V)
    if ust is not None: t=(V[:,2]+h[2])/(2*h[2]); V[:,0]*=1+(ust[0]-1)*t; V[:,1]*=1+(ust[1]-1)*t
    return V,F,np.concatenate(N)
def kutu_(c,b,r=0.05,don=None,seg=1,ust=None,**k): return tasi(P(*kutu3(b,r,seg,ust),**k),c,don)
def donel_(prof,c=(0,0,0),n=24,don=None,sert=35,renk='FFFFFF',mal=0,par=0.12,w=0.0,aci=None):
    """prof: [(r,z[,renk[,mal[,par]]])] alttan uste; renk o bandin rengi"""
    Pn=[(p[0],p[1]) for p in prof]; ek=[(p[2] if len(p)>2 and p[2] else renk,p[3] if len(p)>3 and p[3] is not None else mal,p[4] if len(p)>4 else par) for p in prof]; L=[]; an=np.linspace(0,2*np.pi,n,endpoint=False) if aci is None else np.linspace(np.radians(aci[0]),np.radians(aci[1]),n); cs=np.stack([np.cos(an),np.sin(an)],1); seg=[]
    for i in range(len(Pn)-1): d=np.subtract(Pn[i+1],Pn[i]); l=np.hypot(*d); seg.append((d[1]/l,-d[0]/l) if l>1e-9 else (1,0))
    for i in range(len(Pn)-1):
        V=[];N=[]
        for q,k in ((i,i-1),(i+1,i+1)):
            a=np.array(seg[i])
            if 0<=k<len(seg):
                b=np.array(seg[k])
                if np.degrees(np.arccos(np.clip(a@b,-1,1)))<sert: a=a+b; a/=np.linalg.norm(a)
            r,z=Pn[q]; V.append(np.column_stack([cs*r,np.full(n,z)])); N.append(np.column_stack([cs*a[0],np.full(n,a[1])]))
        F=[]; 
        for j in range(n if aci is None else n-1): a=j;b=(j+1)%n; F+=[(a,b,b+n),(a,b+n,a+n)]
        L.append(P(np.concatenate(V),F,np.concatenate(N),ek[i][0],ek[i][1],ek[i][2],w=w))
    return tasi(birles(L),c,don)
def simit_(c,R0,r,n=24,m=10,don=None,yay=(0,360),**k):
    V=[];N=[];F=[]; kap=abs(yay[1]-yay[0])>=359.9; A=np.linspace(np.radians(yay[0]),np.radians(yay[1]),n,endpoint=not kap)
    for i,a in enumerate(A):
        for j in range(m):
            b=2*np.pi*j/m; N.append((np.cos(a)*np.cos(b),np.sin(a)*np.cos(b),np.sin(b))); V.append(((R0+r*np.cos(b))*np.cos(a),(R0+r*np.cos(b))*np.sin(a),r*np.sin(b)))
            if kap or i<n-1: p=i*m+j;q=((i+1)%n)*m+j;p2=i*m+(j+1)%m;q2=((i+1)%n)*m+(j+1)%m; F+=[(p,q,q2),(p,q2,p2)]
    return tasi(P(V,F,N,**k),c,don)
def kure_(c,r,nu=18,nv=11,don=None,**k):
    r=np.array(r if np.ndim(r) else (r,r,r),float); u=np.linspace(0,2*np.pi,nu,endpoint=False); v=np.linspace(0,np.pi,nv); V=np.array([(np.sin(j)*np.cos(i),np.sin(j)*np.sin(i),np.cos(j)) for j in v for i in u]); N=V/r; N/=np.linalg.norm(N,axis=1,keepdims=True); F=[]
    for j in range(nv-1):
        for i in range(nu): a=j*nu+i;b=j*nu+(i+1)%nu;c_=a+nu;d=b+nu; F+=[(a,c_,b),(b,c_,d)]
    return tasi(P(V*r,F,N,**k),c,don)
def egri(K,n=40):
    from scipy.interpolate import CubicSpline
    K=np.array(K,float); t=np.concatenate([[0],np.cumsum(np.linalg.norm(np.diff(K,axis=0),axis=1))]); return CubicSpline(t/t[-1],K)(np.linspace(0,1,n))
def tup_(pts,r,m=9,kap=True,**k):
    X=np.asarray(pts,float); n=len(X); r=np.full(n,r) if np.isscalar(r) else np.asarray(r,float); T=np.gradient(X,axis=0); T/=np.linalg.norm(T,axis=1,keepdims=True); u=np.cross(T[0],(0,0,1) if abs(T[0][2])<.9 else (1,0,0)); u/=np.linalg.norm(u); V=[];N=[];F=[]
    for i in range(n):
        u=u-T[i]*(u@T[i]); u/=np.linalg.norm(u); w=np.cross(T[i],u)
        for j in range(m): b=2*np.pi*j/m; d=np.cos(b)*u+np.sin(b)*w; V.append(X[i]+d*r[i]); N.append(d)
    for i in range(n-1):
        for j in range(m): a=i*m+j;b=i*m+(j+1)%m; F+=[(a,b,b+m),(a,b+m,a+m)]
    if kap:
        for uc,s in ((0,-1),(n-1,1)):
            o=len(V); V.append(X[uc]+T[uc]*r[uc]*0.35*s); N.append(T[uc]*s)
            for j in range(m): a=uc*m+j;b=uc*m+(j+1)%m; F.append((o,b,a) if s<0 else (o,a,b))
    return P(V,F,N,**k)
def lofta(anahat,katlar,renkler,kapak=True,sert=30,**k):
    """anahat(olcek)->(n,2); katlar [(olcek,z)]; renkler bant basina"""
    H=[np.column_stack([anahat(o_),np.full(len(anahat(o_)),z)]) for o_,z in katlar]; n=len(H[0]); L=[]
    def bn(i): A,B=H[i],H[i+1]; t=np.roll(A,-1,0)-np.roll(A,1,0); m=np.cross(t,B-A); return m/np.maximum(np.linalg.norm(m,axis=1,keepdims=True),1e-9)
    BN=[bn(i) for i in range(len(H)-1)]
    for i in range(len(H)-1):
        V=[];N=[]
        for q,kk in ((i,i-1),(i+1,i+1)):
            nn=BN[i]
            if 0<=kk<len(BN): b=BN[kk]; yak=(nn*b).sum(1)>np.cos(np.radians(sert)); m=nn+b; m/=np.maximum(np.linalg.norm(m,axis=1,keepdims=True),1e-9); nn=np.where(yak[:,None],m,nn)
            V.append(H[q]);N.append(nn)
        F=[]
        for j in range(n): a=j;b=(j+1)%n; F+=[(a,b,b+n),(a,b+n,a+n)]
        L.append(P(np.concatenate(V),F,np.concatenate(N),renkler[min(i,len(renkler)-1)],**k))
    if kapak: T=H[-1]; L.append(P(np.vstack([T,T.mean(0)]),[(j,(j+1)%n,n) for j in range(n)],np.tile((0,0,1.),(n+1,1)),renkler[-1],**k))
    return birles(L)
def oval(a,b,n=28,us=2.0): t=np.linspace(0,2*np.pi,n,endpoint=False); return np.column_stack([a*np.sign(np.cos(t))*np.abs(np.cos(t))**(2/us),b*np.sign(np.sin(t))*np.abs(np.sin(t))**(2/us)])
def govde(f,alt,ust,adim,boya=None,hedef=None,mal=0,par=0.1,w=0.0,renk='FFFFFF',e=0.006):
    V,F=orgu(f,alt,ust,adim)
    if hedef: V,F=azalt(V,F,hedef)
    N=egim(f,V,e); C=boya(V,N) if boya else None
    if C is not None and C.shape[1]==3: C=np.column_stack([C,np.zeros(len(C))])
    return P(V,F,N,renk,mal,par,w=w if np.isscalar(w) else w(V),C=C)
def azalt(V,F,hedef):
    if len(F)<=hedef: return V,F
    import bpy
    me=bpy.data.meshes.new('t'); me.from_pydata(V.tolist(),[],F.tolist()); o=bpy.data.objects.new('t',me); bpy.context.scene.collection.objects.link(o); m=o.modifiers.new('d','DECIMATE'); m.ratio=hedef/len(F)
    d=bpy.context.evaluated_depsgraph_get(); e=o.evaluated_get(d).to_mesh(); e.calc_loop_triangles(); V=np.array([v.co[:] for v in e.vertices]); F=np.array([t.vertices[:] for t in e.loop_triangles]); bpy.data.objects.remove(o); return V,F
_r=np.random.RandomState(1); _Y=_r.normal(size=(48,3)); _Y/=np.linalg.norm(_Y,axis=1,keepdims=True)
def ao(V,F,N,zemin,uzak):
    import bpy; from mathutils.bvhtree import BVHTree; from mathutils import Vector
    T=BVHTree.FromPolygons(V.tolist(),F.tolist()); A=np.zeros(len(V)); e=uzak*0.015
    for i,(v,n) in enumerate(zip(V,N)):
        o=Vector(v+n*e); h=0;t=0
        for d in _Y:
            k=d@n; dd=d if k>0 else -d; w=abs(k); t+=w; hit=T.ray_cast(o,Vector(dd),uzak)
            if hit[0] is not None: h+=w*(1-hit[3]/uzak*0.6)
            elif zemin is not None and dd[2]<0 and (o[2]-zemin)/-dd[2]<uzak: h+=w*0.55*(1-((o[2]-zemin)/-dd[2])/uzak)
        A[i]=1-h/max(t,1e-6)
    return np.clip(A,0,1)
KOK=os.path.join(os.path.dirname(os.path.abspath(__file__)),'..','..','LokumUstasi/Assets/LokumUstasi/Resources/'); CIK=KOK+'Model'; TOPLAM={}
def yaz(ad,M,CIK=CIK,zemin=0.0,uzak=0.8,aoyok=False):
    if isinstance(M,list): M=birles(M)
    V,F,N,C,G,m,w=M; a=np.ones(len(V)) if aoyok else ao(V,F,N,zemin,uzak); n=len(V); os.makedirs(CIK,exist_ok=True)
    d=np.zeros(n,dtype=[('p','<f4',3),('n','i1',3),('g','u1'),('c','u1',4),('ao','u1'),('w','u1'),('par','u1'),('mal','u1')])
    d['p']=V[:,[0,2,1]]; d['n']=np.round(N[:,[0,2,1]]*127).clip(-127,127); d['c']=np.round(np.clip(C,0,1)*255); d['ao']=np.round(a*255); d['w']=np.round(np.clip(w,0,1)*255); d['par']=np.round(np.clip(G,0,1)*255); d['mal']=m
    with open(f'{CIK}/{ad}.bytes','wb') as f: f.write(b'PVM1'+struct.pack('<II',n,F.size)); f.write(d.tobytes()); f.write(np.ascontiguousarray(np.asarray(F)[:,::-1]).astype('<u2' if n<65535 else '<u4').tobytes())
    TOPLAM[ad]=len(F); print(f'{ad:14s} uc {n:6d} ucgen {len(F):6d} {os.path.getsize(CIK+"/"+ad+".bytes")//1024} KB'); return M

# ---- 2.0 ekleri: az ucgenli temiz parcalar
def parca(k): return k*16/255.   # w kanalinda parca numarasi (golgelendirici: floor(e.y*15.9375+.5))
def superk(c,r,n=4.2,k=9,sik=.62,renk='FFFFFF',mal=0,par=.1,w=0.,boya=None,kes=None):
    """superelips govde: kup izgarasi (6 x k x k), kose sikligi 'sik'. kes(V)->True kalan uclar"""
    r=np.array(r,float); t=np.linspace(-1,1,k+1); t=np.tan(t*np.pi/4*sik*1.6)/np.tan(np.pi/4*sik*1.6); V=[];F=[];o=0
    for ax in range(3):
        u,v=(ax+1)%3,(ax+2)%3
        for s in (1,-1):
            g=np.zeros((k+1,k+1,3)); g[...,u]=t[:,None]; g[...,v]=t[None,:]; g[...,ax]=s; V.append(g.reshape(-1,3))
            for i in range(k):
                for j in range(k): a=o+i*(k+1)+j;b=a+k+1;c_=a+1;d=b+1; F+=[(a,b,d),(a,d,c_)] if s>0 else [(a,d,b),(a,c_,d)]
            o+=(k+1)**2
    D=np.concatenate(V); m=(np.abs(D)**n).sum(1)**(-1/n); X=D*m[:,None]; N=np.sign(X)*np.abs(X)**(n-1)/r; N/=np.maximum(np.linalg.norm(N,axis=1,keepdims=True),1e-9); X=X*r; F=np.array(F)
    if kes is not None:
        kal=kes(X+np.array(c)); F=F[kal[F].all(1)]; ye=-np.ones(len(X),int); ku=np.unique(F); ye[ku]=np.arange(len(ku)); X,N,F=X[ku],N[ku],ye[F]
    X=X+np.array(c,float); C=None
    if boya is not None: C=boya(X,N)
    return P(X,F,N,renk,mal,par,w=w,C=C)
def ton(ren,k): return ''.join('%02X'%int(max(0,min(255,v*255*k))) for v in R(ren))
def karis(a,b,k): return ''.join('%02X'%int(255*(x*(1-k)+y*k)+.5) for x,y in zip(R(a),R(b)))
