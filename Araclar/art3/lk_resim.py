# Lokum Ustasi 2.0: arayuzde kullanilan resimler 3B modellerden cizilir (saydam zemin): usta pozlari (Art/Cirak, Art/Harita/cirak_*), harita duraklari,
# kazanma/kaybetme manzaralari, sayfa zemini, ust tente, sahne cercevesi. Kullanim: python3 lk_resim.py [cirak|durak|manzara|zemin|tente|cerceve|kart ...]
import os,sys,subprocess,shutil,math
import numpy as np
from PIL import Image,ImageFilter
K=os.path.dirname(os.path.abspath(__file__)); RES=os.path.abspath(K+'/../../LokumUstasi/Assets/LokumUstasi/Resources'); ART=RES+'/Art/'; T='/tmp/lk_resim'
def kos(isler,sec=()):   # surucuyu calistirir, 'kare X' ile dokulenleri png olarak dondurur
    shutil.rmtree(T,ignore_errors=True); os.makedirs(T); subprocess.run(['dotnet','/home/claude/lk3d/mini_out/lu.dll',T,*sec,isler],check=True,stdout=subprocess.DEVNULL); A=[]; ad=[]
    for d in sorted(os.listdir(T)):
        if os.path.exists(f'{T}/{d}/sahne.json'): A+=[f'{T}/{d}',f'{T}/{d}.png']; ad.append(d)
    subprocess.run(['node',K+'/mini/ciz.js',*A],check=True,stdout=subprocess.DEVNULL); R={a:np.asarray(Image.open(f'{T}/{a}.png').convert('RGB')).astype(np.float32)/255 for a in ad}; shutil.rmtree(T); return R
def saydam(pozlar,boy=1500):   # her pozu siyah ve beyaz zeminde cizer, saydamligi hesaplar
    j=['menu','bekle .1']
    for ad,p in pozlar.items(): j+=['poz '+p,'zemin 000000','bekle .02','kare %s_s'%ad,'zemin FFFFFF','bekle .02','kare %s_b'%ad]
    R=kos('; '.join(j),('w=%d'%boy,'h=%d'%boy)); C={}
    for ad in pozlar:
        s,b=R[ad+'_s'],R[ad+'_b']; a=np.clip(1-(b-s).mean(-1),0,1); a=np.where(a>.995,1,np.where(a<.01,0,a)); rgb=np.where(a[...,None]>0,s/np.maximum(a[...,None],.02),0); im=Image.fromarray((np.clip(np.dstack([rgb,a]),0,1)*255+.5).astype(np.uint8),'RGBA'); C[ad]=im
    return C
def oturt(im,W,H,kutu,hiza='alt'):   # govdeyi verilen kutuya (sol,ust,sag,alt) orani bozmadan oturtur
    b=im.getchannel('A').point(lambda v:255 if v>40 else 0).getbbox(); im=im.crop(b); k=min((kutu[2]-kutu[0])/im.width,(kutu[3]-kutu[1])/im.height); im=im.resize((round(im.width*k),round(im.height*k)),Image.LANCZOS); S=Image.new('RGBA',(W,H),(0,0,0,0)); S.paste(im,(round((kutu[0]+kutu[2])/2-im.width/2),round(kutu[3]-im.height if hiza=='alt' else (kutu[1]+kutu[3])/2-im.height/2))); return S
def yaz(im,yol):
    a=np.asarray(im).copy(); al=a[...,3]
    if (al<255).any():
        from scipy.ndimage import distance_transform_edt as edt
        _,ix=edt(al<8,return_indices=True) if False else edt(~(al>=8),return_indices=True); a[...,:3]=a[...,:3][ix[0],ix[1]]
    Image.fromarray(a,'RGBA').save(ART+yol+'.png',optimize=True); print(yol,im.size,os.path.getsize(ART+yol+'.png')//1024,'KB')

# ---------------- usta pozlari ----------------
def cirak():
    sys.path.insert(0,K); import lk_cirak as c; c.SIK=3; from kit import donel_,tasi,rot,P,egri,tup_,kutu_
    G=c.RENK['gul']; kol=lambda *n: list(n); FB=lambda: c.fes(); alt=(-.55,-.05,.86); OK_='B0203A'
    def yil(cx,cz,r,y=-.28):   # altin yildiz (kabartma)
        V=[(cx,y-.16*r,cz),(cx,y+.16*r,cz)]; n=10
        for i in range(n): a=math.pi/2+i*math.pi/5; q=r if i%2==0 else r*.50; V.append((cx+q*math.cos(a),y,cz+q*math.sin(a)))
        L=[]
        for i in range(n):
            a,b=2+i,2+(i+1)%n
            for t in ((0,a,b),(1,b,a)): p=np.array([V[k] for k in t]); m=np.cross(p[1]-p[0],p[2]-p[0]); m/=np.linalg.norm(m); m=m if (m[1]<0)==(t[0]==0) else -m; f=(0,1,2) if np.dot(np.cross(p[1]-p[0],p[2]-p[0]),m)>0 else (0,2,1); L.append(P(p,[f],[m]*3,'FFC933',5,.80,w=c.parca(1)))
        return L
    sol=lambda *n: [(-.55,-.05,.86)]+list(n); sag=lambda *n: [(.55,-.05,.86)]+list(n); M={}
    def yap(ad,s,g,**k): M[ad]=c.cocuk('p_'+ad,G,sol(*s),sag(*g),FB(),ons=OK_,**k)
    yap('azim',[(-.88,-.16,.98),(-.80,-.34,1.38)],[(.90,-.04,.80),(.64,-.40,.60)])
    yap('sunum',[(-.90,-.04,.80),(-.64,-.40,.60)],[(.90,-.16,.90),(1.12,-.42,1.14)])
    yap('uzgun',[(-.80,-.14,.62),(-.74,-.42,.38)],[(.80,-.14,.62),(.74,-.42,.38)],agiz='uzgun')
    yap('yildiz',[(-.86,-.12,1.34),(-.44,-.24,1.98)],[(.86,-.12,1.34),(.44,-.24,1.98)],alet=yil(0,2.56,.62))
    yap('dur',[(-.80,-.12,.64),(-.74,-.26,.42)],[(.80,-.12,.64),(.74,-.26,.42)])
    yap('in',[(-.88,-.12,.92),(-1.08,-.24,1.08)],[(.88,-.12,.92),(1.08,-.24,1.08)])
    yap('sevin',[(-.86,-.12,1.10),(-.86,-.24,1.54)],[(.86,-.12,1.10),(.86,-.24,1.54)])
    # poz: model yaw egim olcek x y | gov yuz bak kol alet ayak sap
    N='0 0 0 0'; B='1 1 0 0'
    Q=dict(azim=f'p_azim 10 7 1 0 1.15 1.02 .99 .02 -.02 0 .0 0 .9 .005 .004 .5 0 {N} {N} 0 0 0 0 0 .06 .1 0',sunum=f'p_sunum -8 7 1 .1 1.1 1.01 1 .02 0 0 0 0 .9 .012 .004 .6 0 {N} {N} 0 0 0 0 0 -.04 -.1 0',
     uzgun=f'p_uzgun 8 7 1 0 1.05 .95 1.03 -.02 .05 .28 0 0 .3 -.004 -.018 0 0 {N} {N} 0 0 0 0 .05 .05 .15 0',yildiz=f'p_yildiz 6 7 1 0 1.5 1.03 .985 0 0 0 0 0 1 0 .012 .8 0 {N} {N} 0 0 0 0 0 0 .05 0',
     dur=f'p_dur 14 9 1 0 1.0 1 1 0 0 0 0 0 .5 .006 0 0 0 {N} {N} 0 0 0 0 0 .03 0 0',**{'in':f'p_in 14 9 1 0 1.0 .90 1.05 0 .03 0 0 1 .5 0 -.004 .9 0 {N} {N} 0 .10 0 -.10 0 .05 -.25 .05'},
     sevin=f'p_sevin 12 9 1 0 1.1 1.02 .99 .02 0 0 1 0 1 0 0 1 .03 {N} {N} 0 0 0 0 0 .06 .2 0',zipla=f'p_sevin -14 9 1 0 1.1 1.09 .965 -.05 0 0 .0 0 1 .008 .01 1 .05 {N} {N} .16 .14 .10 -.10 0 -.10 -.3 0')
    try: R=saydam(Q)
    finally:
        for f in os.listdir(RES+'/Model'):
            if f.startswith('p_'): os.remove(RES+'/Model/'+f)
    yaz(oturt(R['azim'],534,590,(6,6,528,584)),'Cirak/azim'); yaz(oturt(R['sunum'],614,602,(7,6,608,595)),'Cirak/sunum'); yaz(oturt(R['uzgun'],569,542,(6,6,563,535)),'Cirak/uzgun'); yaz(oturt(R['yildiz'],423,666,(6,6,416,660)),'Cirak/yildiz')
    b=R['dur'].getchannel('A').point(lambda v:255 if v>40 else 0).getbbox(); k=399/(b[3]-b[1])   # haritadaki dort poz ayni olcekte, ayaklar ayni cizgide
    for a in ('dur','in','sevin','zipla'):
        im=R[a]; q=im.getchannel('A').point(lambda v:255 if v>40 else 0).getbbox(); im=im.crop(q); kk=min(k,430/im.height,440/im.width); im=im.resize((round(im.width*kk),round(im.height*kk)),Image.LANCZOS); S=Image.new('RGBA',(480,450),(0,0,0,0)); S.paste(im,(240-im.width//2,(432 if a!='zipla' else 424)-im.height if im.height<424 else 450-im.height-4)); yaz(S,'Harita/cirak_'+a)
# ---------------- harita duraklari: jole tabanli yuvarlak lokum tabaklari ----------------
def durak():
    sys.path.insert(0,K); from kit import donel_,simit_,tasi,rot,kure_,yaz as myaz,R as RR,tup_,egri; from lk_cirak import parca
    def tabak(ad,jole,ust,cizgi,kenar='E2824A',alev=False,yil=False):
        N=64; L=[donel_([(1.36,0),(1.46,.05),(1.48,.16),(1.46,.42),(1.40,.52),(1.28,.56)],n=N,sert=60,renk=jole,mal=29,par=.85),donel_([(1.30,.54),(1.27,.585),(1.16,.60),(1.06,.565),(1.04,.54)],n=N,sert=60,renk=kenar,mal=6,par=.72),donel_([(1.05,.55),(0,.56)],n=N,renk=ust,mal=5,par=.35),simit_((0,0,.556),.93,.018,N,6,renk=cizgi,mal=5,par=.5)]
        for i in range(18): a=i*2*np.pi/18; L.append(kure_((1.472*np.cos(a),1.472*np.sin(a),.235),(.060,.060,.060),12,9,renk='FFFFFF' if i%2 else cizgi,mal=5,par=.6))
        if alev:   # zor bolum: arka kenarda kucuk alevler
            for i,(a,b) in enumerate(((22,.62),(48,.86),(76,.70),(104,.92),(132,.68),(158,.84),(180,.5),(0,.5))):
                x,y=1.40*np.cos(np.radians(a)),1.40*np.sin(np.radians(a))
                for k,(r,h,c) in enumerate(((.21,1.0,'F4502A'),(.15,.76,'FF8A1E'),(.09,.50,'FFD84A'))): p=[(0,0),(r,.10*h*b),(r*1.05,.26*h*b),(r*.72,.52*h*b),(r*.30,.82*h*b),(0,h*b)]; L.append(tasi(donel_(p,(0,0,0),18,None,80,c,11,.1),(x,y-.075*k,.36+.02*k),None,(1,.30,1)))
        myaz('p_'+ad,L,zemin=0,uzak=.5)
    tabak('gecti','2CC7B4','FFF6E9','F2718F'); tabak('kilitli','D8CBBD','EFE5D9','B5A493','C3B3A2'); tabak('simdi','F2487F','FFF6E9','F2718F','F5BE46'); tabak('zor','F2542D','FFF6E9','F2718F',alev=True)
    try: R=saydam({a:f'p_{a} 0 37 1 0 {y}' for a,y in (('gecti',.3),('kilitli',.3),('simdi',.3),('zor',.45))})
    finally:
        for f in os.listdir(RES+'/Model'):
            if f.startswith('p_'): os.remove(RES+'/Model/'+f)
    for a,(W,H,ku) in dict(gecti=(300,212,(3,3,297,209)),kilitli=(300,210,(3,3,296,207)),simdi=(400,357,(23,30,391,330)),zor=(300,236,(3,3,297,233))).items(): yaz(oturt(R[a],W,H,ku),'Harita/durak_'+a)
# ---------------- kazanma / kaybetme manzarasi: ana sayfadaki odanin duvari + tezgah ----------------
def yuvarla(im,r,kal=9):   # koseleri yuvarla, ince bakir kenar
    import lk_arayuz as u; T=u.Tuval(im.width,im.height); m=u.maske(im.width,im.height,lambda c: u.yk(c,3,3,im.width-6,im.height-6,r)); T.ust((1,1,1),m); a=np.asarray(im.resize((im.width*u.K,im.height*u.K),Image.LANCZOS).convert('RGB')).astype(np.float32)/255; T.c=np.where(T.a[...,None]>0,a,T.c); d=u.edt(m>.5)/u.K; u.metal(T,u.halka(m,0,kal)*m,'bakir',kal*.55); T.ust(u.hx('8A4418'),u.halka(m,kal-1,kal+1)*m*.5); return T
def manzara():
    I=kos('menu; bekle .6; arayuz 0; gizle c_; gizle merdane; gizle hamur; gizle surup; gizle Esya; kamera 3.5 3.55 6.2 0.20; bekle .05; kare gun',('w=2520','h=1296','sakin=1'))['gun']; im=Image.fromarray((I*255+.5).astype(np.uint8)).resize((1260,648),Image.LANCZOS); a=np.asarray(im).astype(np.float32)/255; yy,xx=np.mgrid[0:648,0:1260].astype(np.float32); t=np.clip((yy-468)/6,0,1)[...,None]   # altta krem mermer tezgah
    def tez(a,ust,on,g): z=np.clip((yy-468)/70,0,1)[...,None]; c=np.where(yy[...,None]<538,ust*(1.02-.06*z),on*(1-.10*np.clip((yy-538)/110,0,1))[...,None]); c=c*np.where(np.abs(yy-541)<4,.80,1)[...,None]; q=np.exp(-((yy-470)/3.0)**2)[...,None]*.5; c=c+(1-c)*q; return a*(1-t)+c*t
    H=lambda h: np.array([int(h[i:i+2],16)/255 for i in (0,2,4)],np.float32); g=tez(a,H('FFF3E4'),H('F9B7C3'),0); yuvarla(Image.fromarray((np.clip(g,0,1)*255).astype(np.uint8)),46).yaz('sabah',ART+'Sonuc/')
    l=(a*np.array([.30,.55,.15],np.float32)).sum(-1,keepdims=True); n=(a*.55+l*.45)*H('5A6FB4')*.92; s=np.exp(-(((xx-630)/330)**2+((yy-250)/210)**2))[...,None]; n=n+a*H('9FB6FF')*s*.30; f=np.exp(-(((xx-190)/230)**2+((yy-420)/200)**2))[...,None]+np.exp(-(((xx-1070)/230)**2+((yy-420)/200)**2))[...,None]; n=n+a*H('FFB46A')*f*.38; n=tez(n,H('8C93C2'),H('5C5488'),0); yuvarla(Image.fromarray((np.clip(n,0,1)*255).astype(np.uint8)),46).yaz('aksam',ART+'Sonuc/')
    for x in ('sabah','aksam'):
        for e in ('.jpg','.jpg.meta'):
            if os.path.exists(ART+'Sonuc/'+x+e): os.remove(ART+'Sonuc/'+x+e)
    print('Sonuc/sabah, aksam')
ISLER={'cirak':cirak,'durak':durak,'manzara':manzara}
if __name__=='__main__':
    for a in (sys.argv[1:] or ISLER): ISLER[a]()
