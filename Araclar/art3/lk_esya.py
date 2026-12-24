# Lokum Ustasi 2.0: atolye esyalari ve tepsi. z yukari, on yuz -y. Kullanim: python3 lk_esya.py [ad ...]
# Malzeme: 2/3/13 ahsap (x/z/y damar) 4 kumas 5 mine 6 metal 8 yaprak 9 mat 10 isik 26 cikolata 27 dovme bakir 28 pudra seker 29 jole 30 hamur
from kit import *
import math, sys
rs=np.random.RandomState(6); JG=29; BAK,SAR='E2824A','F4C95A'
def jolk(b,r,ren,seg=1,par=.35,k0=.15,k1=.5):   # pudrali lokum kubu
    V,F,N=kutu3(b,r,seg); C=np.tile(np.append(R(ren),0.),(len(V),1)); C[:,3]=np.clip(k0+N[:,2]*k1,0,1); return P(V,F,N,ren,JG,par,C=C)
def ocak():
    L=[donel_([(1.20,0),(1.26,.06),(1.24,.44),(1.30,.50),(1.28,.58),(.95,.58),(.90,.50),(0,.48)],n=34,sert=40,renk='FFF2E0',mal=5,par=.55),donel_([(.92,.49),(0,.485)],n=20,renk='FF7A1E',mal=10,par=.1)]
    for k,a in enumerate(np.linspace(0,2*np.pi,20,endpoint=False)):   # mavi-kirmizi cini baklava dizisi
        if np.sin(a)>.55: continue
        q=.155; L.append(tasi(P([(0,-.004,-q),(q*.92,.006,0),(0,-.004,q),(-q*.92,.006,0)],[(0,1,2),(0,2,3)],[(0,-1.,0)]*4,('2563B8','E4523F')[k%2],5,.7),(1.258*np.cos(a),1.258*np.sin(a),.25),rot('z',np.degrees(a)+90)))
    yaz('ocak',L,uzak=.6)
def kazan():
    yaz('kazan',[donel_([(.55,.02),(.88,.16),(1.05,.46),(1.03,.78),(.96,.98),(1.10,1.03),(1.13,1.10),(1.06,1.14),(.94,1.08),(.92,.90)],n=34,sert=45,renk=BAK,mal=27,par=.72)]+[tup_(egri([(s*1.02,-.20,.74),(s*1.32,-.13,.80),(s*1.32,.13,.80),(s*1.02,.20,.74)],10),.055,7,renk=SAR,mal=6,par=.75) for s in (1,-1)]+[kure_((s*1.02,q,.74),(.07,.07,.07),7,5,renk=SAR,mal=6,par=.7) for s in (1,-1) for q in (-.2,.2)],uzak=.7)
    # surup yuzu: kendi ekseninde doner (halkalar + kabarciklar)
    L=[donel_([(.94,.955),(.50,.985),(0,.99)],n=28,renk='F9639A',mal=JG,par=.95)]; q=np.random.RandomState(3)
    for i in range(13): a=q.uniform(0,6.28); r=.80*np.sqrt(q.uniform()); o=q.uniform(.05,.125); L.append(tasi(donel_([(o,-.01),(o*.86,o*.42),(o*.5,o*.68),(0,o*.76)],n=10,sert=70,renk='FF8DB8' if i%3 else 'FFC2D8',mal=JG,par=.97),(r*np.cos(a),r*np.sin(a),.98)))
    for i in range(3): L.append(simit_((0,0,.988),.30+.2*i,.018,18,4,yay=(20+60*i,250+60*i),renk='FFA9C8',mal=JG,par=.9))
    yaz('surup',L,zemin=None,aoyok=True)
def basamak(): yaz('basamak',[kutu_((0,0,.21),(1.15,.80,.42),.06,renk='FFD9A0',mal=2,par=.4),kutu_((0,-.40,.21),(.95,.03,.26),.012,renk='F6BE78',mal=2,par=.4)],uzak=.4)
def masa_(ad,w,d,h,ren,on_,ser):
    L=[kutu_((0,0,h-.05),(w,d,.14),.05,renk='EDBE7E',mal=2,par=.42),kutu_((0,0,h*.46),(w-.18,d-.18,h*.82),.04,renk=ren,mal=2,par=.42)]
    for x in np.linspace(-(w-.30)/3,(w-.30)/3,3): L+=[kutu_((x,-(d-.18)/2-.012,h*.46),((w-.30)/3-.05,.03,h*.60),.012,renk=on_,mal=2,par=.42),kure_((x,-(d-.18)/2-.05,h*.62),(.045,.045,.045),6,5,renk=SAR,mal=6,par=.7)]
    e=(w-.36)/9; on_z=h+.022
    for i in range(9):   # cizgili ortu: ust + on sarkik
        x0=(i-4.5)*e; c=ser if i%2==0 else 'FFF8EC'; q=(d-.10)/2; y1=-(d/2+.012); V=[(x0,q,on_z),(x0+e,q,on_z),(x0,-d/2+.02,on_z),(x0+e,-d/2+.02,on_z),(x0,y1,on_z-.035),(x0+e,y1,on_z-.035),(x0,y1,h-.20),(x0+e,y1,h-.20)]
        N=[(0,0,1)]*2+[(0,-.35,.94)]*2+[(0,-.94,.35)]*2+[(0,-1,0)]*2; F=[]
        for k in range(3): a=2*k; F+=[(a,a+2,a+3),(a,a+3,a+1)]
        L.append(P(V,F,N,c,4,.1))
    yaz(ad,L,uzak=.6)
def masalar(): masa_('masa',2.55,1.36,.70,'35B7A8','4CCABB','F48BA6'); masa_('masa_k',1.80,1.15,.60,'F2718F','F88AA4','8FD8CE')
REN=['F9A7C0','FFE3CF','C5E58E','FFD98A']
def lokumlar():
    L=[kutu_((0,0,.03),(2.0,.92,.06),.025,renk='E0874A',mal=27,par=.6)]+[kutu_((0,s*.46,.06),(2.06,.05,.12),.02,renk='EFA063',mal=6,par=.6) for s in (1,-1)]+[kutu_((s*1.0,0,.06),(.05,.94,.12),.02,renk='EFA063',mal=6,par=.6) for s in (1,-1)]
    for i in range(6):
        for j in range(3): s=.255; L.append(tasi(jolk((s,s,s*.92),.052,REN[(i+j*2)%4 if (i+j)%5 else 0]),((i-2.5)*.315,(j-1)*.285,.18),rot('z',rs.uniform(-7,7))))
    yaz('lokumlar',L,uzak=.3)
def tasima(): yaz('tasima',[kutu_((0,0,0),(1.45,.85,.07),.03,renk='E0874A',mal=27,par=.6)]+[kutu_((0,s*.42,.05),(1.50,.06,.14),.025,renk='EFA063',mal=6,par=.6) for s in (1,-1)]+[kutu_((s*.73,0,.05),(.06,.87,.14),.025,renk='EFA063',mal=6,par=.6) for s in (1,-1)],zemin=None,uzak=.3)
def hamur():
    f=lambda p: elips(p,(0,0,.05),(.56,.36,.075)); yaz('hamur',[govde(f,(-.65,-.45,-.05),(.65,.45,.2),.045,renk='FFEFD2',mal=30,par=.15,hedef=360)],uzak=.3); yaz('hamur_top',[kure_((0,0,.10),(.17,.15,.13),12,8,renk='FFEFD2',mal=30,par=.15)],uzak=.3)
    yaz('merdane',[tasi(donel_([(.0,-.63),(.05,-.62),(.068,-.57),(.055,-.50),(.045,-.45),(.125,-.44,'E9B36A'),(.135,-.40,'E9B36A'),(.135,.40,'E9B36A'),(.125,.44,'E9B36A'),(.045,.45),(.055,.50),(.068,.57),(.05,.62),(0,.63)],n=14,renk='B5542A',mal=5,par=.5),(0,0,0),rot('y',90))],zemin=None,uzak=.3)
BW=5.5
def bant():
    W=BW; L=[kutu_((0,0,.20),(W,1.20,.16),.07,renk='7A5B4B',mal=4,par=.18)]
    for s in (1,-1): L.append(kutu_((0,s*.68,.22),(W+.12,.17,.32),.07,renk='F2718F',mal=5,par=.6)); L+=[donel_([(.075,.0),(.075,.05),(.045,.065),(0,.07)],(x,s*.68,.38),9,renk='FFF2DC',mal=5,par=.6) for x in np.linspace(-W/2+.35,W/2-.35,9)]
    for s in (1,-1): L.append(tasi(donel_([(0,-.62),(.20,-.62),(.22,-.58),(.22,.58),(.20,.62),(0,.62)],n=16,renk='EFA063',mal=6,par=.6),(s*(W/2),0,.20),rot('x',90)))
    yaz('bant',L,uzak=.5)
    # yuruyen citalar: .36 aralikla; oyunda bir aralik boyunca kayar
    yaz('bant_cita',[kutu_((x,0,.285),(.05,1.14,.02),.008,renk='5E4337',mal=4,par=.1) for x in np.arange(-W/2+.18,W/2-.30,.36)],zemin=None,aoyok=True)
def kutular():
    s,h=.86,.52; KUR=lambda k: dict(renk=k,mal=4,par=.45)
    def govde_(ad,ren):
        L=[kutu_((0,0,h/2),(s,s*.86,h),.045,renk=ren,mal=5,par=.40)]; yaz(ad+'_g',L,uzak=.4)
    def hed(ad,ren,kur):
        L=[kutu_((0,0,h/2),(s,s*.86,h),.045,renk=ren,mal=5,par=.40),kutu_((0,0,h+.03),(s+.08,s*.86+.08,.15),.045,renk=ren,mal=5,par=.45),kutu_((0,0,h*.5+.055),(.17,s*.86+.10,h+.125),.02,**KUR(kur)),kutu_((0,0,h*.5+.055),(s+.10,.17,h+.125),.02,**KUR(kur))]
        for a in (25,155): L.append(tasi(simit_((.20,0,0),.15,.055,12,6,**KUR(kur)),(0,0,h+.20),rot('z',a)@rot('y',-24)@rot('x',62)))
        for a in (-60,-125): L.append(tasi(kutu_((.20,0,0),(.34,.10,.035),.012,**KUR(kur)),(0,0,h+.13),rot('z',a)@rot('y',8)))
        L.append(kure_((0,0,h+.17),(.085,.085,.075),8,6,**KUR(kur))); L+=[tasi(donel_([(.045,0),(.03,.010),(0,.012)],n=7,renk='FFFFFF',mal=5,par=.3),(x,y,h+.105)) for x,y in ((-.26,-.22),(.27,-.2),(-.25,.22),(.26,.23))]; yaz(ad,L,uzak=.4)
    hed('kutu_p','F98BA8','FFFFFF'); hed('kutu_n','7FDACD','E33A5C'); hed('kutu_s','FFD257','E33A5C'); hed('kutu_k','FFF0DC','2F6FC4')
    L=[kutu_((0,0,.03),(s,s*.86,.06),.02,renk='F98BA8',mal=5,par=.4)]+[kutu_((0,q*s*.43,h/2),(s,.05,h),.02,renk='F98BA8',mal=5,par=.4) for q in (1,-1)]+[kutu_((q*s*.5,0,h/2),(.05,s*.86,h),.02,renk='F98BA8',mal=5,par=.4) for q in (1,-1)]+[kutu_((0,0,h*.45),(s-.06,s*.86-.06,.06),.02,renk='FFF6EA',mal=4,par=.1)]
    c=['F9A7C0','C5E58E','FFD98A','FFE3CF','8FE0D6','F7A268']
    for i in range(3):
        for j in range(3): L.append(tasi(jolk((.225,.225,.225),.045,c[(i*2+j)%6],par=.4,k0=.12,k1=.45),((i-1)*.25,(j-1)*.235,h*.45+.14),rot('z',rs.uniform(-8,8))))
    yaz('kutu_acik',L,uzak=.4)
def cuvallar():
    T=[(.44,0),(.54,.10),(.57,.36),(.52,.58),(.58,.64),(.60,.72),(.52,.75),(.47,.68)]
    yaz('cuval_s',[donel_(T+[(.44,.64)],n=20,renk='F1DDB8',mal=4,par=.05),donel_([(.50,.66),(.36,.78),(.16,.88),(0,.90)],n=18,sert=70,renk='FFFFFF',mal=28,par=.05),donel_([(.575,.30),(.585,.36),(.575,.42)],n=20,renk='E4523F',mal=4,par=.1)],uzak=.5)
    L=[donel_(T+[(.44,.64),(0,.66)],n=20,renk='EBD2A4',mal=4,par=.05)]; q=np.random.RandomState(5)
    for i in range(46): a=i*2.39996; r=.45*np.sqrt((i+.5)/46); L.append(tasi(kure_((0,0,0),(.095,.058,.050),6,4,renk=('8FBF3A','B5D65A','C9A56A')[i%3],mal=5,par=.35),(r*np.cos(a),r*np.sin(a),.80-.30*r*r+q.uniform(-.02,.03)),rot('z',q.uniform(0,180))@rot('y',q.uniform(-30,30))))
    yaz('cuval_f',L,uzak=.4)
def kavanozlar():
    def kav(ad,rn):
        L=[donel_([(.36,0),(.42,.05),(.42,.50),(.36,.60),(.37,.66),(.40,.69),(.35,.70),(.33,.62),(0,.55)],n=20,renk='BFE6EE',mal=5,par=.95),simit_((0,0,.665),.375,.030,18,6,renk='FFFFFF',mal=5,par=.9),simit_((0,0,.40),.425,.022,18,5,renk='E33A5C',mal=4,par=.3)]; i=0
        for z,r,m in ((.62,.24,7),(.72,.14,4),(.80,.0,1)):
            for a in np.linspace(0,6.28,m,endpoint=False): L.append(kure_((r*np.cos(a+z*3),r*np.sin(a+z*3),z),(.120,.120,.105),8,6,renk=rn[i%len(rn)],mal=JG,par=.85)); i+=1
        yaz(ad,L,uzak=.3)
    kav('kav_1',['F2487F','FFFFFF']); kav('kav_2',['FFC81F','F47A22']); kav('kav_3',['27C2B4','FFFFFF','7CCB2F'])
def raf(): yaz('raf',[kutu_((0,0,.60),(4.2,.92,.12),.045,renk='E3B06C',mal=2,par=.4),kutu_((0,.02,.28),(4.0,.80,.56),.04,renk='F2718F',mal=2,par=.42)]+[kutu_((x,-.40,.29),(.88,.04,.40),.015,renk='F88AA4',mal=2,par=.42) for x in (-1.5,-.5,.5,1.5)]+[kure_((x,-.445,.34),(.045,.045,.045),6,5,renk=SAR,mal=6,par=.7) for x in (-1.5,-.5,.5,1.5)],uzak=.5)
def serpme():
    for a,r_ in (('yaprak_g','F2487F'),('yaprak_p','FFB3C8')): yaz(a,[tasi(donel_([(.0,-.012),(.13,.004),(.10,.022),(0,.018)],n=9,renk=r_,mal=8,par=.2),(0,0,.03),rot('x',10)@rot('y',-12),(1,.78,1))],uzak=.2)
    yaz('fistik',[tasi(kure_((0,0,0),(.10,.062,.055),8,5,renk='D9B684',mal=9,par=.3),(0,0,.05)),tasi(kure_((0,0,0),(.095,.040,.040),7,5,renk='8FBF3A',mal=5,par=.35),(.01,-.022,.07))],uzak=.2)
def tepsi():
    ge=1/math.sin(math.radians(60))
    # hucre: cikolata kalip karesi; oyunda birlestirilip tek orgu olur (LUTepsi)
    yaz('hucre',[tasi(P(*kutu3((.955,.955,.16),.075,1),renk='FFFFFF',mal=26,par=.62),(0,0,0),None,(1,1,1))],zemin=None,uzak=.25,aoyok=True)
    for n in (8,9):
        W=D=n+.10; k=.30; G=lambda c,b,r=.05,**q: tasi(kutu_((0,0,0),b,r,**q),(c[0],c[1],c[2])); L=[kutu_((0,0,-.06),(n+.2,n+.2,.12),.03,renk='3A1B0F',mal=26,par=.4),kutu_((0,0,-.13),(W+2*k,D+2*k,.10),.05,renk='D07C42',mal=6,par=.5)]
        for s in (1,-1):
            for ax in (0,1):   # kenar cubuklari: uzunlugu boyunca bolunmus, ustu yuvarlak
                bw=W+2*k-.10; m=rot('z',90*ax); t=np.linspace(np.pi*1.08,-np.pi*.08,9); yr=np.array([(k*.5*np.sign(np.cos(a))*abs(np.cos(a))**.62,.03+.17*np.sign(np.sin(a))*abs(np.sin(a))**.62) for a in t]); nr=np.gradient(yr,axis=0); nr=np.column_stack([-nr[:,1],nr[:,0]]); nr*=np.where((nr*(yr-(0,.03))).sum(1,keepdims=True)<0,-1,1); nr/=np.linalg.norm(nr,axis=1,keepdims=True); V=[];N=[]
                for x in (-bw/2,bw/2): V+=[(x,a,b) for a,b in yr]; N+=[(0,a,b) for a,b in nr]
                q=len(yr); F=[]
                for i in range(q-1): F+=[(i,i+q,i+q+1),(i,i+q+1,i+1)]
                V=np.array(V);N=np.array(N);F=np.array(F); u=np.cross(V[F[:,1]]-V[F[:,0]],V[F[:,2]]-V[F[:,0]]); z=(u*N[F].mean(1)).sum(1)<0; F[z]=F[z][:,::-1]; yer=np.array([0,s*(D/2+k/2),0])
                L.append(tasi(P(V,F,N,BAK,27,.74),tuple(m@yer),m)); L.append(tasi(kutu_((0,0,0),(W+.06,.06,.22),.025,renk='F3BC48',mal=6,par=.75),tuple(m@np.array([0,s*(D/2+.015),.10])),m))
        for sx in (1,-1):
            for sy in (1,-1): L.append(donel_([(.27,0),(.29,.03),(.25,.09),(.14,.11),(.12,.15),(.05,.18),(0,.185)],(sx*(W/2+k/2),sy*(D/2+k/2),.16),20,renk='F0B43A',mal=6,par=.75))
        yaz('tepsi%d'%n,L,zemin=-.18,uzak=.5)
def izgara():   # kabartma izgarasi 16x16 (birim kare, y=0): tahtadaki resimler bununla kabarir
    n=16; g=np.arange(n+1)/n-.5; X,Y=np.meshgrid(g,g,indexing='ij'); V=np.stack([X,Y,np.zeros_like(X)],-1).reshape(-1,3); F=[]
    for i in range(n):
        for j in range(n): p=i*(n+1)+j; F+=[(p,p+n+1,p+n+2),(p,p+n+2,p+1)] if (i+j)%2 else [(p,p+n+1,p+1),(p+1,p+n+1,p+n+2)]
    yaz('izgara',P(V,F,np.tile((0,0,1.),(len(V),1))),zemin=None,aoyok=True)
def yer(): yaz('yer',P([(-.5,-.5,0),(.5,-.5,0),(.5,.5,0),(-.5,.5,0)],[(0,1,2),(0,2,3)],[(0,0,1.)]*4),zemin=None,aoyok=True)
HEPSI=[ocak,kazan,basamak,masalar,lokumlar,tasima,hamur,bant,kutular,cuvallar,kavanozlar,raf,serpme,tepsi,izgara,yer]
if __name__=='__main__':
    q=sys.argv[1:]
    for f in HEPSI:
        if not q or f.__name__ in q: f()
    print('toplam',sum(TOPLAM.values()))
