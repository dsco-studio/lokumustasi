# Lokum Ustasi 2.0: ana sayfa atolyesinin odasi (nane duvar, kemerli pencere, cini etek, raflar, bakir tavalar, asili cevizli sucuklar) + pencereden gorunen sehir.
# Kit ekseni: z yukari, on yuz -y; duvar y=5'te. Kullanim: python3 lk_ev.py [ad ...]
from kit import *
import math, sys
BAK,SAR,KREM='E2824A','F4C95A','FFF4E2'; Y0=5.0; W=9.2; UST=11.5
def kemer(x,w=1.72,esik=2.15,yay=3.50,H=1.62): t=np.clip(np.abs(np.asarray(x,float))/w,0,1); return yay+H*(np.sqrt(np.maximum(0,1-t**2.1))*.84+.16*(1-t))
def dort(a,b,c,d,ren,mal=9,par=.15,n=None):   # a,b,c,d: sol alt, sag alt, sag ust, sol ust (disaridan bakinca)
    V=np.array([a,b,c,d],float); m=np.cross(V[1]-V[0],V[3]-V[0]); m/=max(1e-9,np.linalg.norm(m)); return P(V,[(0,1,2),(0,2,3)],[m]*4,ren,mal,par)
def bak_(p,yon=(0,-1,0)):   # ucgen yonunu normale gore duzelt
    V,F,N=p[0],p[1].copy(),p[2]; t=np.cross(V[F[:,1]]-V[F[:,0]],V[F[:,2]]-V[F[:,0]]); u=(t*N[F].mean(1)).sum(1)<0; F[u]=F[u][:,::-1]; return (V,F,N)+tuple(p[3:])
def cicek(cx,cz,r,y,ren='2F6FC4',or_='FFFFFF',ic='F5B83D',n=8):   # duvar yuzunde sekiz yaprakli Iznik cicegi
    L=[]
    for k in range(n):
        a=k*2*np.pi/n; d=np.array([math.cos(a),0,math.sin(a)]); q=np.array([-math.sin(a),0,math.cos(a)]); c=np.array([cx,y,cz]); V=[c+d*r*.18,c+d*r*.55+q*r*.20,c+d*r,c+d*r*.55-q*r*.20]; L.append(bak_(P(V,[(0,1,2),(0,2,3)],[(0,-1.,0)]*4,ren if k%2==0 else karis(ren,'FFFFFF',.28),5,.55)))
    t=np.linspace(0,2*np.pi,9)[:-1]
    for k,(rr,cc) in enumerate(((.24,or_),(.13,ic))): V=[(cx,y-.004*(k+1),cz)]+[(cx+rr*r*math.cos(a),y-.004*(k+1),cz+rr*r*math.sin(a)) for a in t]; L.append(bak_(P(V,[(0,1+i,1+(i+1)%8) for i in range(8)],[(0,-1.,0)]*9,cc,5,.55)))
    return L
def lale(cx,cz,b,y,ren='E0453A'):
    K=np.array([(0,-.5),(-.34,-.30),(-.40,.18),(-.30,.52),(-.15,.20),(0,.62),(.15,.20),(.30,.52),(.40,.18),(.34,-.30)])*b; V=[(cx,y,cz)]+[(cx+p[0],y,cz+p[1]) for p in K]; n=len(K); return [bak_(P(V,[(0,1+i,1+(i+1)%n) for i in range(n)],[(0,-1.,0)]*(n+1),ren,5,.55))]+[bak_(P([(cx+s*b*.10,y,cz-b*.50),(cx+s*b*.62,y,cz-b*.30),(cx+s*b*.50,y,cz-b*.62)],[(0,1,2)],[(0,-1.,0)]*3,'3E9A6B',5,.4)) for s in (1,-1)]
def duvar():
    L=[]; DU='BFEADF'; w=1.72; y=Y0
    def dv(x0,z0,x1,z1,ren=DU,k=2.4,mal=9,par=.12,yy=None):   # boyali duvar parcasi (golge payi icin bolunmus)
        yy=y if yy is None else yy; nx=max(1,int((x1-x0)/1.6*k)); nz=max(1,int((z1-z0)/1.6*k)); X=np.linspace(x0,x1,nx+1); Z=np.linspace(z0,z1,nz+1); V=[(a,yy,b) for b in Z for a in X]; F=[]
        for j in range(nz):
            for i in range(nx): p=j*(nx+1)+i; F+=[(p,p+1,p+nx+2),(p,p+nx+2,p+nx+1)]
        L.append(bak_(P(V,F,[(0,-1.,0)]*len(V),ren,mal,par)))
    dv(-W,2.0,-w,UST); dv(w,2.0,W,UST); dv(-w,2.0,w,2.15); X=np.linspace(-w,w,29); K=kemer(X); K[0]=K[-1]=3.50
    n=len(X); kat=[0,.18,.45,.9,1.6,2.6]; V=[(a,y,min(b+q,UST)) for q in kat for a,b in zip(X,K)]+[(a,y,UST) for a in X]; F=[]
    for j in range(len(kat)):
        for i in range(n-1): p=j*n+i; F+=[(p,p+1,p+n+1),(p,p+n+1,p+n)]
    L.append(bak_(P(V,F,[(0,-1.,0)]*len(V),DU,9,.12)))
    # pencere girintisi, pervaz, cerceve
    Pt=np.array([(-w,2.15)]+[(a,b) for a,b in zip(X,K)]+[(w,2.15)]); D=.55
    V=[];N=[];F=[]; T=np.gradient(Pt,axis=0); T/=np.linalg.norm(T,axis=1,keepdims=True)
    for i,(p,t) in enumerate(zip(Pt,T)): m=(t[1],0,-t[0]); V+=[(p[0],y,p[1]),(p[0],y+D,p[1])]; N+=[m,m]
    for i in range(len(Pt)-1): a=2*i; F+=[(a,a+1,a+3),(a,a+3,a+2)]
    L.append(bak_(P(V,F,N,'F9D3C2',9,.15))); L.append(kutu_((0,y-.10,2.10),(2*w+.62,.52,.16),.05,renk=KREM,mal=5,par=.45)); L.append(kutu_((0,y-.02,1.98),(2*w+.40,.22,.12),.03,renk=BAK,mal=6,par=.55))
    ku=[(p[0]*1.035,y-.06,p[1]+(.03 if 0<i<len(Pt)-1 else 0)) for i,p in enumerate(Pt)]; L.append(tup_(ku,.135,8,kap=False,renk=KREM,mal=5,par=.45)); L.append(tup_([(q[0]*1.075,y-.05,q[2]+(.10 if 0<i<len(ku)-1 else 0)) for i,q in enumerate(ku)],.055,6,kap=False,renk=BAK,mal=6,par=.6))
    for x in (-.60,.60): L.append(kutu_((x,y+.36,(2.15+float(kemer(x)))/2),(.085,.085,float(kemer(x))-2.15),.03,renk=KREM,mal=5,par=.4))
    L.append(kutu_((0,y+.36,3.42),(2*w,.085,.085),.03,renk=KREM,mal=5,par=.4))
    # perdeler (iki yanda toplanmis)
    for s in (1,-1):
        nu,nv=13,11; V=[];
        for j in range(nv):
            v=j/(nv-1); z=5.05-v*2.75; topl=.50+.50*abs(np.clip((v-.72)/.72,-1,1))**1.2 if v<.72 else .50+.30*((v-.72)/.28)
            for i in range(nu): u=i/(nu-1); en=.98*topl; V.append((s*(w+.22-u*en),y-.42-.075*math.sin(u*17+v*1.5)*(.5+.5*topl),z))
        V=np.array(V); G=V.reshape(nv,nu,3); du=np.gradient(G,axis=1); dz=np.gradient(G,axis=0); N=np.cross(du,dz); N/=np.linalg.norm(N,axis=2,keepdims=True); N[N[...,1]>0]*=-1; F=[]
        for j in range(nv-1):
            for i in range(nu-1): p=j*nu+i; F+=[(p,p+1,p+nu+1),(p,p+nu+1,p+nu)]
        C=np.array([np.append(R('F2718F' if (i//2)%2==0 else 'FFF1E4'),0) for j in range(nv) for i in range(nu)]); L.append(bak_(P(V,F,N.reshape(-1,3),'FFFFFF',4,.12,C=C))); L.append(tasi(simit_((0,0,0),.26,.05,14,6,renk=SAR,mal=6,par=.6),(s*(w-.02),y-.43,3.07),None,(1,.62,1)))
    L.append(tup_([(-w-.62,y-.44,5.12),(w+.62,y-.44,5.12)],.045,7,renk=BAK,mal=6,par=.6)); L+=[kure_((s*(w+.66),y-.44,5.12),(.10,.10,.10),9,7,renk=SAR,mal=6,par=.7) for s in (1,-1)]
    # cini etek: krem kareler, birer atlayarak mavi cicek / kirmizi lale
    b=.655; nx=int(2*W/b); x0=-nx*b/2
    dv(-W,0,W,1.98,'D8C3B4',.6,9,.1,y-.005)
    for i in range(nx):
        for j in range(3):
            cx=x0+(i+.5)*b; cz=(j+.5)*b; h=b/2-.012; e=.03; yy=y-.05; V=[(cx-h,yy+.045,cz-h),(cx+h,yy+.045,cz-h),(cx+h,yy+.045,cz+h),(cx-h,yy+.045,cz+h),(cx-h+e,yy,cz-h+e),(cx+h-e,yy,cz-h+e),(cx+h-e,yy,cz+h-e),(cx-h+e,yy,cz+h-e)]; r=1/math.sqrt(3); N=[(-r,-r,-r),(r,-r,-r),(r,-r,r),(-r,-r,r)]+[(0,-1.,0)]*4
            F=[(4,5,6),(4,6,7)]+[t for a in range(4) for t in ((a,(a+1)%4,4+(a+1)%4),(a,4+(a+1)%4,4+a))]; L.append(bak_(P(V,F,N,'FFF6E9' if (i+j)%2 else 'FFEBDD',5,.62)))
            if abs(cx)<7.6 and (i+j)%2==0: L+=cicek(cx,cz,.25,yy-.004) if j%2==0 else cicek(cx,cz,.22,yy-.004,'E0608A','FFFFFF')
    L.append(tup_([(-W,y-.09,2.0),(W,y-.09,2.0)],.075,7,renk=BAK,mal=6,par=.6))
    # firiz: mavi seritler arasinda cicek ve laleler
    dv(-W,5.92,W,6.78,'FFF6EA',.8,5,.5,y-.02)
    for z in (5.90,6.80): L.append(kutu_((0,y-.03,z),(2*W,.08,.09),.02,renk='2F6FC4',mal=5,par=.5))
    for i in range(-11,12): L+=cicek(i*.80,6.35,.30,y-.03) if i%2==0 else lale(i*.80,6.36,.42,y-.03)
    # raflar: pencerenin iki yaninda ikiser, tablet icin disarida ikiser
    for x,g in ((3.42,2.05),(-3.42,2.05),(6.75,2.3),(-6.75,2.3)):
        for z in (2.78,4.12):
            L.append(kutu_((x,y-.36,z),(g,.72,.11),.04,renk='EDBE7E',mal=2,par=.42)); L.append(kutu_((x,y-.70,z-.02),(g,.04,.14),.015,renk='F2718F',mal=5,par=.5))
            for q in (-1,1): L.append(kutu_((x+q*(g/2-.22),y-.16,z-.20),(.09,.30,.30),.03,renk='E2A766',mal=2,par=.35))
    yaz('ev_duvar',L,zemin=0,uzak=.9)
def duvar_yan():   # cok genis pencere (yatay tablet, bilgisayar): duvarin iki yandaki devami. Desen araliklari duvar() ile ayni
    L=[]; DU='BFEADF'; y=Y0; E=21.6; b=.655; nx=int(2*W/b); x0=-nx*b/2
    def dv(x0_,z0,x1,z1,ren=DU,bol=1.6,mal=9,par=.12,yy=y):
        n=max(1,int((x1-x0_)/bol)); m=max(1,int((z1-z0)/bol)); X=np.linspace(x0_,x1,n+1); Z=np.linspace(z0,z1,m+1); V=[(a,yy,c) for c in Z for a in X]; F=[]
        for j in range(m):
            for i in range(n): p=j*(n+1)+i; F+=[(p,p+1,p+n+2),(p,p+n+2,p+n+1)]
        L.append(bak_(P(V,F,[(0,-1.,0)]*len(V),ren,mal,par)))
    for s_ in (1,-1):
        A,B=(W,E) if s_>0 else (-E,-W); dv(A,2.0,B,UST); dv(A,0,B,1.98,'D8C3B4',3,9,.1,y-.005); dv(A,5.92,B,6.78,'FFF6EA',3,5,.5,y-.02)
        L.append(tup_([(A,y-.09,2.0),(B,y-.09,2.0)],.075,7,renk=BAK,mal=6,par=.6)); L.append(tup_([(A,y-.55,8.05),(B,y-.55,8.05)],.075,7,renk='C98B4E',mal=2,par=.4))
        for z in (5.90,6.80): L.append(kutu_(((A+B)/2,y-.03,z),(B-A,.08,.09),.02,renk='2F6FC4',mal=5,par=.5))
        for i in range(12,27): L+=cicek(s_*i*.80,6.35,.30,y-.03) if i%2==0 else lale(s_*i*.80,6.36,.42,y-.03)
        for i in range(nx,nx+int((E-W)/b)):
            for j in range(3):
                k=i if s_>0 else nx-1-i; cx=x0+(k+.5)*b; cz=(j+.5)*b; h=b/2-.012; e=.03; yy=y-.05; V=[(cx-h,yy+.045,cz-h),(cx+h,yy+.045,cz-h),(cx+h,yy+.045,cz+h),(cx-h,yy+.045,cz+h),(cx-h+e,yy,cz-h+e),(cx+h-e,yy,cz-h+e),(cx+h-e,yy,cz+h-e),(cx-h+e,yy,cz+h-e)]; r=1/math.sqrt(3); N=[(-r,-r,-r),(r,-r,-r),(r,-r,r),(-r,-r,r)]+[(0,-1.,0)]*4
                F=[(4,5,6),(4,6,7)]+[t for a in range(4) for t in ((a,(a+1)%4,4+(a+1)%4),(a,4+(a+1)%4,4+a))]; L.append(bak_(P(V,F,N,'FFF6E9' if (k+j)%2 else 'FFEBDD',5,.62)))
                if (k+j)%2==0: L.extend(cicek(cx,cz,.25,yy-.004) if j%2==0 else cicek(cx,cz,.22,yy-.004,'E0608A','FFFFFF'))
        for x in (10.35,13.75,17.15):
            for z in (2.78,4.12):
                L.append(kutu_((s_*x,y-.36,z),(2.3,.72,.11),.04,renk='EDBE7E',mal=2,par=.42)); L.append(kutu_((s_*x,y-.70,z-.02),(2.3,.04,.14),.015,renk='F2718F',mal=5,par=.5))
                for q in (-1,1): L.append(kutu_((s_*x+q*(1.15-.22),y-.16,z-.20),(.09,.30,.30),.03,renk='E2A766',mal=2,par=.35))
    yaz('ev_duvar_yan',L,zemin=0,uzak=.9)
def asili():   # tavandan sarkan cevizli sucuklar + bakir tavalar (duvar onu)
    L=[tup_([(-W,Y0-.55,8.05),(W,Y0-.55,8.05)],.075,7,renk='C98B4E',mal=2,par=.4)]; q=np.random.RandomState(4)
    for i in range(-9,10):
        if abs(i)<2: continue
        x=i*.62+q.uniform(-.06,.06); u=q.uniform(1.25,1.75); n=8; pr=[]; ren=('8E3A1C','A84A1E','7A2E22','B5622A')[i%4]
        for k in range(n*3+1): t=k/(n*3); pr.append((.050+.042*abs(math.sin(math.pi*k/3)),-u*t))
        pr=[(0,-u-.05)]+pr[::-1]+[(.012,.02),(.012,.34)]; L.append(tasi(donel_(pr,n=7,sert=89,renk=ren,mal=29,par=.6),(x,Y0-.55,7.62)))
    yaz('ev_asili',L,zemin=None,uzak=.4)
    L=[]
    for x,z,r in ((5.05,3.55,.50),(5.08,2.72,.30),(8.35,3.4,.52)):
        for s in (1,-1): L.append(tasi(donel_([(0,.0),(r*.94,0),(r,.05),(r*1.02,.16),(r*.97,.16),(r*.92,.05),(0,.04)],n=22,renk=BAK,mal=27,par=.72),(s*x,Y0-.06,z),rot('x',90))); L.append(tup_([(s*x,Y0-.12,z+r*.9),(s*x,Y0-.10,z+r+.52)],.045,6,renk=SAR,mal=6,par=.6)); L.append(kure_((s*x,Y0-.08,z+r+.56),(.07,.07,.07),7,5,renk=SAR,mal=6,par=.6))
    yaz('ev_tava',L,zemin=None,uzak=.4)
def sehir():   # pencereden gorunen aksamustu Istanbul: gok, bulut, kubbe ve minareler, deniz. mal 11: isiksiz boya
    y=Y0+3.2; L=[]; BM=11
    Z=[(-1.0,'7FD0E8'),(1.9,'8AD6EA'),(2.55,'FFE9C8'),(3.4,'FFDCC0'),(4.6,'C9E6F4'),(7.6,'8CC8F0')]
    for (z0,a),(z1,b) in zip(Z[:-1],Z[1:]): V=[(-5,y,z0),(5,y,z0),(5,y,z1),(-5,y,z1)]; C=np.array([np.append(R(c),0) for c in (a,a,b,b)]); L.append(bak_(P(V,[(0,1,2),(0,2,3)],[(0,-1.,0)]*4,'FFFFFF',BM,.1,C=C)))
    def sek(pts,ren,yy,c=None): V=[(p[0],yy,p[1]) for p in pts]; c=np.mean(V,0) if c is None else (c[0],yy,c[1]); n=len(V); L.append(bak_(P([c]+V,[(0,1+i,1+(i+1)%n) for i in range(n)],[(0,-1.,0)]*(n+1),ren,BM,.1)))
    def dai(cx,cz,r,ren,yy,a0=0,a1=360,n=16,ba=1.): t=np.radians(np.linspace(a0,a1,n)); sek([(cx+r*math.cos(a),cz+r*ba*math.sin(a)) for a in t],ren,yy)
    dai(-1.15,3.05,.42,'FFF6DC',y-.02,n=20)
    for cx,cz,o in ((1.7,4.7,1.0),(-1.9,4.9,1.2),(.2,5.4,.8)):
        for dx,dz,r in ((-.5,0,.26),(-.18,.12,.34),(.2,.08,.36),(.55,0,.25)): dai(cx+dx*o,cz+dz*o,r*o,'FFFFFF',y-.05,n=12,ba=.72)
    def cami(cx,z,o,ren,ren2,yy,mn=(1.05,)):
        dai(cx,z,.62*o,ren,yy,0,180,16); sek([(cx-.86*o,z-.5*o),(cx+.86*o,z-.5*o),(cx+.86*o,z),(cx-.86*o,z)],ren,yy)
        for s in (1,-1): dai(cx+s*.62*o,z-.08*o,.30*o,ren,yy-.01,0,180,10)
        sek([(cx-.012*o,z+.6*o),(cx+.012*o,z+.6*o),(cx+.012*o,z+.80*o),(cx-.012*o,z+.80*o)],ren2,yy)
        for m in mn:
            for s in (1,-1): x=cx+s*m*o; sek([(x-.045*o,z-.5*o),(x+.045*o,z-.5*o),(x+.040*o,z+.95*o),(x-.040*o,z+.95*o)],ren,yy); sek([(x-.075*o,z+.56*o),(x+.075*o,z+.56*o),(x+.075*o,z+.63*o),(x-.075*o,z+.63*o)],ren2,yy-.01); sek([(x-.052*o,z+.95*o),(x+.052*o,z+.95*o),(x,z+1.28*o)],ren2,yy)
    sek([(-5,1.7),(5,1.7),(5,2.42),(3.6,2.60),(2.2,2.46),(.8,2.66),(-.6,2.50),(-2.2,2.70),(-3.6,2.52),(-5,2.62)],'C7B6DC',y-.08); cami(-1.55,2.74,.52,'B9A3D6','A58CC8',y-.10); cami(.42,2.66,.86,'A98FCB','9377BB',y-.14,(1.05,1.32))
    sek([(-5,1.2),(5,1.2),(5,2.10),(3.0,2.22),(1.0,2.08),(-1.2,2.20),(-3.0,2.06),(-5,2.18)],'8E79B4',y-.18)
    yaz('ev_sehir',L,zemin=None,aoyok=True)
HEPSI=[duvar,duvar_yan,asili,sehir]
if __name__=='__main__':
    for f in HEPSI:
        if len(sys.argv)<2 or f.__name__ in sys.argv[1:]: f()
