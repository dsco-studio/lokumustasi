# Lokum Ustasi 2.0: alti cirak. Tek orgu + parca numaralari (w kanali); hareketi LKCirak golgelendiricisi verir (gl/cirak.glsl basindaki listeyle ayni).
# Parcalar: 1 govde 2 sol kol 3 sag kol 4 goz aki 5 goz bebegi 6 mutlu goz 7 kas 8 agiz 9 telas agzi 10 sapka 11 sol ayak 12 sag ayak 13 puskul 14 alet
# Kit ekseni: z yukari, on yuz -y (Unity: y yukari, on yuz -z). Kullanim: python3 lk_cirak.py [ad ...]
from kit import *
from scipy.ndimage import gaussian_filter as gf, map_coordinates as mc
import math, sys
rs=np.random.RandomState(6); JG=29
RENK=dict(gul='F2487F',fistik='7CCB2F',limon='FFC81F',cezerye='F47A22',nane='27C2B4',sade='FFE9D6')
B=np.array([.60,.50,.55]); ZB=.92; US=4.2; T_=ZB+B[2]   # govde yari boylari, merkez yuksekligi, ustu
_g=gf(rs.normal(size=(36,36,36)),2.2); _g=(_g-_g.mean())/_g.std()
def gur(V): return mc(_g,((V-(-.75,-.65,.25))/1.5*35).T,order=1,mode='nearest')
def on(x,z): q=1-(np.abs(x)/B[0])**US-(np.abs(z-ZB)/B[2])**US; return -B[1]*np.maximum(q,1e-3)**(1/US)
def disk(pts,e,ren,par=.4,mal=5,halka=2,bombe=0.0,w=0.,egr=on,c=None):
    """on yuzde boya: (x,z) cokgeni govde egriligine oturur, e kadar one; bombe ortasi kabarik"""
    pts=np.array(pts,float); c=pts.mean(0) if c is None else np.array(c,float); n=len(pts); V=[];N=[]
    def yer(p,t): y=(egr(p[:,0],p[:,1]) if callable(egr) else np.full(len(p),egr))-e-bombe*np.sqrt(max(0,1-t*t)); return np.column_stack([p[:,0],y,p[:,1]])
    def nor(p): q=np.column_stack([(p[:,0]-c[0])*bombe*9,np.full(len(p),-1.),(p[:,1]-c[1])*bombe*9]); return q/np.linalg.norm(q,axis=1,keepdims=True)
    V.append(yer(c[None],0)); N.append(nor(c[None]))
    for k in range(1,halka+1): t=k/halka; p=c+(pts-c)*t; V.append(yer(p,t)); N.append(nor(p))
    F=[(0,1+j,1+(j+1)%n) for j in range(n)]
    for k in range(halka-1):
        for j in range(n): a=1+k*n+j;b=1+k*n+(j+1)%n; F+=[(a,a+n,b+n),(a,b+n,b)]
    V=np.concatenate(V);N=np.concatenate(N);F=np.array(F); t=np.cross(V[F[:,1]]-V[F[:,0]],V[F[:,2]]-V[F[:,0]]); u=(t*N[F].mean(1)).sum(1)<0; F[u]=F[u][:,::-1]; return P(V,F,N,ren,mal,par,w=w)
SIK=1   # resim cizerken (lk_resim.py) 3: oyundaki az ucgenli govdenin puruzsuz hali
def el(cx,cz,rx,rz,n=16): t=np.linspace(0,2*np.pi,n*SIK,endpoint=False); return np.column_stack([cx+rx*np.cos(t),cz+rz*np.sin(t)])
def yay(pts,e,r,ren,w,m=5,mal=5,par=.3): p=np.array([(x,on(x,z)-e,z) for x,z in pts]); q=egri(p,max(5,len(p)*2)*SIK); k=len(q); return tup_(q,r*np.sqrt(np.clip(1.12-((np.linspace(-1,1,k))**2),.12,1)),m*SIK,renk=ren,mal=mal,par=par,w=w)

def cocuk(ad,ren,kol_sol,kol_sag,sapka,onluk='FFF6E8',ons='F2487F',agiz='gulus',alet=(),kasr=None,yanak=None):
    w1=parca(1)
    def seker(V,N): C=np.tile(np.append(R(ren),0.),(len(V),1)); C[:,3]=np.clip((N[:,2]-.60)*1.6+gur(V)*.33,0,1); return C
    L=[superk((0,0,ZB),B,US,9*SIK,renk=ren,mal=JG,par=.72,w=w1,boya=seker)]; e=.006
    for s in (1,-1):
        x=s*.235; z=1.105
        L+=[disk(el(x,z,.137,.172,18),e,'FFFFFF',.75,bombe=.030,w=parca(4)),disk(el(x,z-.008,.100,.133,16),e+.034,'4B2410',.85,halka=1,w=parca(5)),disk(el(x,z-.010,.064,.092,14),e+.040,'1B0C06',.85,halka=1,w=parca(5)),disk(el(x-.034,z+.052,.036,.045,9),e+.046,'FFFFFF',.8,halka=1,w=parca(5)),disk(el(x+.042,z-.058,.018,.021,7),e+.046,'FFFFFF',.8,halka=1,w=parca(5))]
        L.append(yay([(x-.098,1.075),(x-.055,1.145),(x,1.170),(x+.055,1.145),(x+.098,1.075)],.022,.024,'4B2410',parca(6)))          # sevinc gozu ^
        L.append(disk(el(s*.415,.905,.088,.058,12),e,yanak or ('FF9DA8' if ren!=RENK['gul'] else 'FFA9C2'),.2,mal=9,halka=1,w=w1))
        L.append(yay([(x-.085,1.325-.012*(s>0)-.004),(x,1.347),(x+.085,1.325-.012*(s<0)-.004)],.022,.021,kasr or ton(ren,.42),parca(7)))
    t=np.linspace(np.pi,2*np.pi,12)
    if agiz=='gulus': L+=[disk(np.vstack([np.column_stack([.118*np.cos(t),.945+.128*np.sin(t)]),[(.06,.944),(-.06,.944)]]),e,'7A1420',.5,halka=1,w=parca(8),c=(0,.90)),disk(el(0,.862,.060,.034,10),e+.008,'FF8A8A',.4,halka=1,w=parca(8))]
    elif agiz=='uzgun': L+=[yay([(x,.862+.060*(1-(x/.11)**2)) for x in np.linspace(-.11,.11,5)],.014,.020,'7A1420',parca(8)),disk(np.array([(0,.085),(.030,.02),(.034,-.012),(.018,-.036),(0,-.042),(-.018,-.036),(-.034,-.012),(-.030,.02)])*1.25+(-.300,.900),e+.012,'8FD8F6',.9,halka=1,bombe=.02,w=w1,c=(-.300,.895))]
    else: L.append(yay([(x,.925-.052*(1-(x/.12)**2)) for x in np.linspace(-.12,.12,5)],.014,.018,'7A1420',parca(8)))
    L+=[disk(el(0,.895,.062,.078,12),e+.004,'7A1420',.5,halka=1,w=parca(9)),disk(el(0,.860,.036,.024,8),e+.010,'FF8A8A',.4,halka=1,w=parca(9))]   # telas agzi: o
    # onluk: govdenin altini saran bez, serit, lale nakisi
    L.append(superk((0,-.005,.555),(B[0]+.036,B[1]+.036,.235),4.4,6*SIK,renk=onluk,mal=4,par=.12,w=w1,kes=lambda V:(V[:,1]<.16)&(V[:,2]<.80))); y0=-(B[1]+.042)
    lale=np.array([(0,-.10),(-.075,-.06),(-.085,.04),(-.07,.12),(-.035,.055),(0,.14),(.035,.055),(.07,.12),(.085,.04),(.075,-.06)])*.82; duz=lambda x,z:np.full(len(np.atleast_1d(x)),y0)
    L.append(disk(lale+(0,.60),0,ons,.4,halka=1,w=w1,egr=duz,c=(0,.60))); L.append(tup_([(0,y0-.004,.53),(0,y0-.004,.46)],.013,5,renk='3F8A3A',mal=5,w=w1))
    for s in (1,-1): L.append(disk(np.array([(0,0),(s*.03,.045),(s*.085,.06),(s*.06,.01)])+(0,.46),0,'3F8A3A',.3,halka=1,w=w1,egr=duz))
    L.append(tup_(egri([(-.640,-.02,.735),(-.60,-.36,.765),(-.42,y0+.002,.785),(0,y0-.010,.788),(.42,y0+.002,.785),(.60,-.36,.765),(.640,-.02,.735)],14*SIK),.024,6*SIK,renk=ons,mal=4,w=w1))
    for K,k in ((kol_sol,2),(kol_sag,3)):
        q=egri(K,8*SIK); L+=[tup_(q,np.linspace(.115,.095,8*SIK),8*SIK,renk=ren,mal=JG,par=.72,w=parca(k)),kure_(tuple(q[-1]),(.130,.120,.130),10*SIK,7*SIK,renk=ren,mal=JG,par=.72,w=parca(k))]
    for s,k in ((-1,11),(1,12)):
        L.append(tup_([(s*.25,0,.48),(s*.255,0,.30),(s*.26,-.02,.12)],.105,8*SIK,renk=ren,mal=JG,par=.72,w=parca(k)))
        g_=lambda p,s=s: bir(elips(p,(s*.27,-.08,.09),(.135,.215,.095)),koni(p,(s*.27,-.24,.09),(s*.27,-.36,.21),.048,.022),.05); L.append(govde(g_,(s*.27-.22,-.48,-.04),(s*.27+.22,.22,.36),(.032 if SIK==1 else .020),renk='8A4A24',mal=5,par=.4,hedef=230 if SIK==1 else 4000,w=parca(k)))
    return yaz(ad,L+list(sapka)+list(alet),zemin=0,uzak=.6)

HW,PW=parca(10),parca(13)
def noktalar(yerler,z,ren,r=.045,w=HW): return [tasi(donel_([(r,0),(r*.7,.010),(0,.013)],n=7,renk=ren,mal=5,par=.3,w=w),(x,y,z)) for x,y in yerler]
def fes(ren='B0203A',c=(0,.02),puskul='F2C04A',e=-6):
    d=rot('y',e); return [tasi(donel_([(.335,0,ton(ren,.66)),(.350,.03,ton(ren,.66)),(.338,.105),(.300,.43),(.28,.465),(0,.47)],n=20*SIK,renk=ren,mal=4,par=.18,w=HW),(c[0],c[1],T_-.05),d),tasi(kure_((0,0,.475),(.040,.040,.026),7*SIK,5*SIK,renk=ton(ren,.62),mal=4,par=.2,w=HW),(c[0],c[1],T_-.05),d),tup_(egri([(c[0],c[1],T_+.43),(c[0]-.16,c[1]-.06,T_+.45),(c[0]-.36,c[1]-.12,T_+.30),(c[0]-.41,c[1]-.14,T_+.10)],9*SIK),.017,5*SIK,renk=puskul,mal=4,par=.3,w=HW),tasi(donel_([(.058,-.20),(.040,-.04),(.030,.0),(0,.0)],n=8*SIK,renk=puskul,mal=4,par=.3,w=PW),(c[0]-.41,c[1]-.14,T_+.12))]
def asci():
    def f(p):
        d=silindir(p,(0,.02,T_+.05),.355,.12,.04)
        for a in np.linspace(0,2*np.pi,7,endpoint=False): d=bir(d,elips(p,(.235*np.cos(a),.02+.235*np.sin(a),T_+.28),(.215,.215,.185)),.035)
        return bir(d,elips(p,(0,.02,T_+.37),(.27,.27,.18)),.05)
    return [govde(f,(-.52,-.50,T_-.10),(.52,.54,T_+.62),.040,renk='FFFFFF',mal=4,par=.15,hedef=620,w=HW),simit_((0,.02,T_+.055),.352,.026,20,6,renk='F2F6F6',mal=4,par=.2,w=HW)]
def yazma(ren='3B8FD8',nok='FFF3DC'):   # basortusu: ustten saran kabuk + dugum
    o=.045; L=[superk((0,.02,ZB),(B[0]+o,B[1]+o,B[2]+o),4.0,8,renk=ren,mal=4,par=.2,w=HW,kes=lambda V:V[:,2]>1.13+.62*np.clip(-(V[:,1]+.02),-1,.42)-.02)]
    L.append(tup_(egri([(-.646,.10,1.115),(-.640,-.25,1.27),(-.50,-.515,1.372),(0,-.560,1.385),(.50,-.515,1.372),(.640,-.25,1.27),(.646,.10,1.115)],14),.026,6,renk=ton(ren,.86),mal=4,par=.2,w=HW))
    L+=noktalar(((-.36,-.18),(-.12,-.30),(.14,-.12),(.38,-.26),(-.22,.10),(.36,.10),(-.42,.28)),T_+.038,nok,.052)
    for s in (1,-1): L.append(tasi(kure_((0,0,0),(.17,.055,.10),8,6,renk=ren,mal=4,par=.2,w=HW),(s*.17,.02,T_+.13),rot('y',-s*26)))
    L.append(kure_((0,.02,T_+.10),(.075,.075,.075),8,6,renk=ton(ren,.85),mal=4,par=.2,w=HW)); return L
def kagit(ren='FFFFFF',cz='F2487F'):
    f=lambda p: np.maximum(super_(p,(0,.02,T_+.10),(.44,.30,.27),2.6),-(p[...,2]-(T_-.06))); c=tasi(simit_((0,0,0),.40,.045,22,6,renk=cz,mal=4,par=.2,w=HW),(0,0,0),None,(1.08,.76,1)); return [govde(f,(-.55,-.45,T_-.15),(.55,.45,T_+.5),.045,renk=ren,mal=4,par=.2,hedef=380,w=HW),tasi(c,(0,.02,T_-.02))]
def tac_cicek():
    L=[tasi(simit_((0,0,0),.47,.040,22,6,renk='6BB53A',mal=8,par=.1,w=HW),(0,.0,T_-.10),None,(1.15,.98,1))]
    for i in range(9):
        a=np.radians(i*40-90); c=(.53*np.cos(a),.455*np.sin(a),T_-.03); ren=('F2487F','FFFFFF','FFC81F')[i%3]
        for k in range(5): b=k*2*np.pi/5; L.append(tasi(donel_([(.055,-.012),(.046,.016),(0,.030)],n=6,renk=ren,mal=8,par=.15,w=HW),(c[0]+.066*np.cos(b),c[1]+.066*np.sin(b),c[2]+.02)))
        L.append(tasi(donel_([(.040,-.01),(.030,.022),(0,.030)],n=6,renk='FFD34A' if ren!='FFC81F' else 'F28A2A',mal=5,par=.3,w=HW),(c[0],c[1],c[2]+.045)))
    return L
def bandana(ren='E33A5C'):
    L=[superk((0,.02,ZB),(B[0]+.036,B[1]+.036,B[2]+.042),4.0,8,renk=ren,mal=4,par=.2,w=HW,kes=lambda V:V[:,2]>1.245)]
    L.append(tup_(egri([(-.640,.30,1.255),(-.635,-.28,1.255),(-.46,-.508,1.258),(0,-.548,1.260),(.46,-.508,1.258),(.635,-.28,1.255),(.640,.30,1.255)],14),.022,6,renk=ton(ren,.86),mal=4,par=.2,w=HW))
    return L+noktalar(((-.34,-.2),(-.05,-.3),(.28,-.16),(-.2,.12),(.12,.1),(.4,.2),(-.42,.3),(0,.36)),T_+.034,'FFFFFF',.043)+[tasi(kure_((0,0,0),(.15,.05,.07),8,5,renk=ren,mal=4,par=.2,w=HW),(.64,.12,1.30),rot('y',30))]
AW=parca(14)
def ikram():   # ustanin elindeki kucuk bakir tepsi: rengarenk lokumlar
    from lk_esya import jolk
    z=.44; L=[kutu_((0,-1.02,z),(1.16,.74,.06),.028,renk='E0874A',mal=27,par=.6,w=AW)]+[kutu_((0,-1.02+s*.36,z+.05),(1.22,.055,.13),.025,renk='EFA063',mal=6,par=.6,w=AW) for s in (1,-1)]+[kutu_((s*.59,-1.02,z+.05),(.055,.76,.13),.025,renk='EFA063',mal=6,par=.6,w=AW) for s in (1,-1)]
    ren=['FFC81F','F98BB0','8FD65A','7FDCD0','F98A3A','FFE3CF','F2487F','FFD98A']; q=np.random.RandomState(9)
    for i in range(8): k=tasi(jolk((.235,.235,.215),.050,ren[i]),((i%4-1.5)*.268,-1.02+(i//4-.5)*.29,z+.145),rot('z',q.uniform(-10,10))); L.append(k[:6]+(np.full(len(k[0]),AW),))
    return L
HEPSI=dict(
 # kazani karistiran: kurek iki elin arasinda
 c_kazan=lambda ad:cocuk(ad,RENK['gul'],[(-.55,-.05,.86),(-.80,-.30,.80),(-.40,-.72,1.02)],[(.55,-.05,.92),(.74,-.36,.92),(.40,-.76,1.16)],fes(),ons='B0203A',alet=[tup_([(.24,-.62,1.60),(.02,-1.42,-.30)],np.array([.052,.052]),8,renk='B97A3E',mal=3,par=.35,w=AW),kure_((.25,-.60,1.64),(.078,.078,.078),8,6,renk='A5652E',mal=3,par=.4,w=AW)]),
 # ana sayfa: usta (elinde ikram tepsisi) ve kazani karistiran sari cirak
 c_usta=lambda ad:cocuk(ad,RENK['gul'],[(-.55,-.05,.84),(-.76,-.46,.58),(-.58,-.98,.45)],[(.55,-.05,.84),(.76,-.46,.58),(.58,-.98,.45)],fes(),ons='B0203A',alet=ikram()),
 c_kazan2=lambda ad:cocuk(ad,RENK['limon'],[(-.55,-.05,.86),(-.80,-.34,.66),(-.26,-.82,.62)],[(.55,-.05,.86),(.80,-.36,.70),(.36,-.84,.80)],kagit(),ons='F47A22',kasr='8A5A10',alet=[tup_([(.42,-.74,1.40),(.02,-1.42,-.30)],np.array([.052,.052]),8,renk='B97A3E',mal=3,par=.35,w=AW),kure_((.43,-.72,1.44),(.078,.078,.078),8,6,renk='A5652E',mal=3,par=.4,w=AW)]),
 # elek sallayan
 c_elek=lambda ad:cocuk(ad,RENK['nane'],[(-.55,-.05,.88),(-.68,-.50,.74),(-.44,-.94,.70)],[(.55,-.05,.88),(.68,-.50,.74),(.44,-.94,.70)],asci(),ons='27A89C',agiz='tebessum',alet=[donel_([(.40,-.02),(.44,0),(.44,.20),(.40,.21),(.39,.02)],(0,-.98,.60),24,renk='D79A56',mal=2,par=.3,w=AW),donel_([(.40,.02),(0,.02)],(0,-.98,.58),20,renk='FFFFFF',mal=28,par=.05,w=AW),simit_((0,-.98,.79),.42,.022,24,5,renk='B9763C',mal=2,par=.3,w=AW)]),
 # tepsi tasiyan iki cirak
 c_tasi1=lambda ad:cocuk(ad,RENK['limon'],[(-.55,-.05,.86),(-.40,-.62,.66),(.34,-.76,.56)],[(.55,-.05,.86),(.82,-.24,.70),(.92,-.44,.60)],kagit(),ons='F47A22',kasr='8A5A10'),
 c_tasi2=lambda ad:cocuk(ad,RENK['fistik'],[(-.55,-.05,.86),(-.82,-.24,.70),(-.92,-.44,.60)],[(.55,-.05,.86),(.40,-.62,.66),(-.34,-.76,.56)],bandana(),ons='E33A5C'),
 # hamur acan
 c_hamur=lambda ad:cocuk(ad,RENK['cezerye'],[(-.55,-.05,.86),(-.70,-.50,.66),(-.52,-.98,.52)],[(.55,-.05,.86),(.70,-.50,.66),(.52,-.98,.52)],yazma(),ons='3B8FD8',kasr='7A3A10'),
 # paketleyen
 c_paket=lambda ad:cocuk(ad,RENK['sade'],[(-.55,-.05,.86),(-.84,-.36,.80),(-.86,-.80,.74)],[(.55,-.05,.86),(.62,-.52,.68),(-.20,-.94,.70)],tac_cicek(),onluk='FFD9E2',ons='F2487F',kasr='A07858'),
)
if __name__=='__main__':
    for a in (sys.argv[1:] or HEPSI): HEPSI[a](a)
