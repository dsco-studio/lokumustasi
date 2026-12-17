# Iznik Sarayi arayuz seti: ElevenLabs sayfalarini (ArtAI/ham/ui) keser, oyunun bekledigi adlarla yazar.
# Calistirma: proje kokunden  python3 ArtAI/isle_ui.py
import numpy as np, cv2, os, json
from PIL import Image
H='ArtAI/ham/ui/'; R='LokumUstasi/Assets/LokumUstasi/Resources/Art/'
def yukle(n): return cv2.imread(H+n+'.png',cv2.IMREAD_UNCHANGED)
def yaz(p,im): os.makedirs(os.path.dirname(R+p),exist_ok=True); cv2.imwrite(R+p+'.png',im); print(p,im.shape[1],im.shape[0])
def kucult(im,w=None,h=None):
    s=(w/im.shape[1]) if w else h/im.shape[0]
    f=im.astype(np.float32); f[...,:3]*=f[...,3:]/255
    f=cv2.resize(f,(round(im.shape[1]*s),round(im.shape[0]*s)),interpolation=cv2.INTER_AREA)
    f[...,:3]=np.where(f[...,3:]>0,f[...,:3]*255/np.maximum(f[...,3:],1e-3),0); return np.clip(f+.5,0,255).astype(np.uint8)
def kutular(im,enaz=3000):
    a=cv2.dilate((im[...,3]>40).astype(np.uint8),np.ones((9,9),np.uint8)); k,l,s,_=cv2.connectedComponentsWithStats(a)
    return [(i,s[i][:4]) for i in range(1,k) if s[i][4]>enaz],l
def parcala(n,satir):
    im=yukle(n); b,l=kutular(im); b.sort(key=lambda q:q[1][1]+q[1][3]/2); out=[]
    for i in range(0,len(b),satir):
        for j,(x,y,w,h) in sorted(b[i:i+satir],key=lambda q:q[1][0]):
            c=im[y:y+h,x:x+w].copy(); c[l[y:y+h,x:x+w]!=j]=0; out.append(c)
    return out
def kare(c,n,pay=.04):
    h,w=c.shape[:2]; s=int(max(h,w)*(1+2*pay)); o=np.zeros((s,s,4),np.uint8); o[(s-h)//2:(s-h)//2+h,(s-w)//2:(s-w)//2+w]=c; return kucult(o,w=n)
# dugmeler
for c,n in zip(parcala('dugmeler',2),['btn_turkuaz','btn_yesil','btn_pembe','btn_altin','btn_mavi','btn_bakir','btn_fildisi','btn_gri']): yaz('UI/'+n,cv2.resize(kucult(c,w=708),(708,208),interpolation=cv2.INTER_AREA))
for c,n in zip(parcala('plakalar',3),['yuvar_mavi','yuvar_pembe','yuvar_yesil','plaka_mavi','plaka_turkuaz','plaka_altin','plaka_bakir','plaka_fildisi','yuvar_gri']): yaz('UI/'+n,kare(c,300,0))
for c,(n,hh) in zip(parcala('cubuklar',1),[('kapsul',120),('gorev_serit',200),('bar_yol',72),('bar_mercan',60),('bar_altin',60),('bar_turkuaz',60),('etiket',120)]): yaz('UI/'+n,kucult(c,h=hh))
# alt menu: duz orta satirlar uzatilir
b=parcala('altmenu',1); m=b[0]; orta=cv2.resize(m[190:330],(m.shape[1],380),interpolation=cv2.INTER_LINEAR)
yaz('UI/altmenu',kucult(np.vstack([m[:190],orta,m[330:]]),w=1620)); pass
for c,n in zip(parcala('ikon_menu',3),['menu_carsi','menu_dukkan','menu_ana','menu_hediye','menu_takvim','menu_kupa']): yaz('Icons/'+n,kare(c,256))
for c,n in zip(parcala('ikon_islev',4),['ikon_geri','ikon_kapat','ikon_tik','ikon_disli','ikon_kilit','ikon_arti','ikon_oyna','ikon_geri_al','ikon_cevir_sol','ikon_cevir_sag','ikon_karistir','ikon_cekic','ikon_coin','ikon_yildiz','ikon_merdane','ikon_kepce']): yaz('Icons/'+n,kare(c,192))
# logo: zincirler yukari dogru uzatilir (ekranin tepesine kadar)
for ad in ('logo_tr','logo_en'):
    l=yukle(ad); ch=l[0:330,520:580,:].astype(np.float32); g=(ch[...,:3].mean(-1)*ch[...,3]/255); g-=g.mean()
    best=min(range(40,200),key=lambda p:np.abs(g[p:]-g[:-p]).mean())
    ust=np.zeros((1500,l.shape[1],4),np.uint8)
    for x0,x1 in ((505,600),(2145,2245)):
        for y in range(1500): ust[1499-y,x0:x1]=l[(best-1-y)%best,x0:x1]
    yaz('UI/'+ad,kucult(np.vstack([ust,l[:1285]]),w=1400))
# ana sayfa arka plani: kemer kisaltilir, alta bir cini sirasi eklenir, macenta aciklik saydam olur
a=cv2.imread(H+'arka_ana.png'); a=np.vstack([a[:1512],a[1752:]]); a0,a1=2072-240,2367-240
ek=a[a0:a1].copy()
for sx,dx,w in ((305,0,140),(150,1390,146)):
    p=a[a0:a1,sx:sx+w].astype(np.float32); d=a[a0:a0+200,dx:dx+w].astype(np.float32); ek[:,dx:dx+w]=np.clip(p*(d.mean((0,1))/p[:200].mean((0,1))),0,255)
a=np.vstack([a[:a0],ek,a[a0:]])
f=a.astype(np.float32); B,G,Rr=f[...,0],f[...,1],f[...,2]
mg=np.clip((np.minimum(Rr,B)-G-25)/110,0,1); bol=np.zeros(a.shape[:2],np.float32); bol[840:1700,280:1240]=1; mg*=bol
cek=(mg>.85).astype(np.uint8); k,lb,st,_=cv2.connectedComponentsWithStats(cek); ana=(lb==1+np.argmax(st[1:,4])).astype(np.uint8); ana=cv2.morphologyEx(ana,cv2.MORPH_CLOSE,np.ones((9,9),np.uint8))
# kenar bandinda macentayi en yakin cerceve rengiyle degistir
bant=cv2.dilate(ana,np.ones((9,9),np.uint8)); dolgu=cv2.inpaint(a,bant,5,cv2.INPAINT_TELEA)
# cerceve ic yuzundeki macenta yansimasini azalt
yak=cv2.GaussianBlur(cv2.dilate(ana,np.ones((151,151),np.uint8)).astype(np.float32),(0,0),14)
d=dolgu.astype(np.float32); sp=np.clip(np.minimum(d[...,2],d[...,0])-d[...,1],0,None)*yak; d[...,2]-=sp*.75; d[...,0]-=sp
al=255-cv2.GaussianBlur(cv2.dilate(ana,np.ones((3,3),np.uint8))*255,(0,0),1.1)
o=np.dstack([np.clip(d,0,255).astype(np.uint8),al]); ys,xs=np.where(ana>0); hh,ww=al.shape
print('aciklik orani',[round(v,4) for v in (xs.min()/ww,xs.max()/ww,ys.min()/hh,ys.max()/hh)],ww,hh)
cv2.imwrite(R+'Backgrounds/arka_ev.png',cv2.resize(o,(1133,2048),interpolation=cv2.INTER_AREA))

# ---------------- 2. grup ----------------
def seri(M,uz,eksen):
    """kenar parcasini aynali tekrarla uzatir (desen esnemez, ek yeri gorunmez); sonu kosedeki desene yumusak gecer"""
    M=M if eksen==1 else M.transpose(1,0,2)
    n=M.shape[1]; k=max(1,round(uz/n)); k=k if (k%2 or k==2) else k+1
    T=np.concatenate([M if i%2==0 else M[:,::-1] for i in range(k)],axis=1)
    T=cv2.resize(T,(uz,M.shape[0]),interpolation=cv2.INTER_AREA if k*n>uz else cv2.INTER_LINEAR)
    if k%2==0:
        z=90; t=np.linspace(0,1,z)[None,:,None]; T[:,-z:]=(T[:,-z:]*(1-t)+M[:,-z:]*t).astype(np.uint8)
    return T if eksen==1 else T.transpose(1,0,2)
def uzat(im,C,W,Hh,B=0):
    h,w=im.shape[:2]; mw,mh=W-2*C,Hh-2*C; o=np.zeros((Hh,W,4),np.uint8)
    if B: o[B:-B,B:-B]=cv2.resize(im[B:-B,B:-B],(W-2*B,Hh-2*B),interpolation=cv2.INTER_LINEAR)
    Q=B or C
    o[:Q,C:-C]=seri(im[:Q,C:-C],mw,1); o[-Q:,C:-C]=seri(im[-Q:,C:-C],mw,1)
    o[C:-C,:Q]=seri(im[C:-C,:Q],mh,0); o[C:-C,-Q:]=seri(im[C:-C,-Q:],mh,0)
    for sy in (slice(0,C),slice(-C,None)):
        for sx in (slice(0,C),slice(-C,None)):
            K=im[sy,sx]
            if B:
                m=np.zeros(K.shape[:2],bool); m[:B if sy.start==0 else None]|=(sy.start==0); m[-B if sy.start!=0 else len(m):]=True
                if sx.start==0: m[:,:B]=True
                else: m[:,-B:]=True
                D=o[sy,sx]; D[m]=K[m]
            else: o[sy,sx]=K
    return o
def jpg(n,hedef,parlak=1.0,bul=0,ust=0):
    a=cv2.imread(H+n+'.png'); 
    if bul: b=cv2.GaussianBlur(a,(0,0),bul); a[ust:]=b[ust:]
    if parlak!=1: a[ust:]=cv2.convertScaleAbs(a[ust:],alpha=parlak)
    cv2.imwrite(R+'Backgrounds/'+hedef+'.jpg',cv2.resize(a,(1157,2048),interpolation=cv2.INTER_AREA),[cv2.IMWRITE_JPEG_QUALITY,93])
jpg('arka_oyun','arka_oyun'); jpg('arka_liste','arka_ana',.62,3,330)
# pencere: kare, uzun, yatay
w0=parcala('pencere',1)[0]; C=360; n=w0.shape[0]; w0=cv2.resize(w0,(n,n))
for ad,(W,Hh) in {'pencere':(n,n),'pencere_uzun':(n,int(n*1.31)),'pencere_yatay':(int(n*1.6),int(n*.8))}.items(): yaz('UI/'+ad,kucult(uzat(w0,C,W,Hh,158),w=round(W*.43)))
q=parcala('satirlar',1)
for c,ad in zip(q[:3],['satir','satir_tamam','satir_kilit']): yaz('UI/'+ad,cv2.resize(kucult(c,w=1308),(1308,220),interpolation=cv2.INTER_AREA))
k=sorted(q[3:],key=lambda c:c.shape[1]); yaz('UI/tepsi_mavi',kucult(k[0],w=260)); yaz('UI/kutu',kucult(k[1],w=560))
im=yukle('sancak'); b,l=kutular(im); b.sort(key=lambda t:t[1][1]+t[1][3]/2)
def al1(j,x,y,w,h): c=im[y:y+h,x:x+w].copy(); c[l[y:y+h,x:x+w]!=j]=0; return c
for (j,(x,y,w,h)),ad in zip(b[:3],['sancak_pembe','sancak_mavi','mesaj']): yaz('UI/'+ad,kucult(al1(j,x,y,w,h),w=1000))
for (j,(x,y,w,h)),ad in zip(sorted(b[3:7],key=lambda t:t[1][0]),['onay','topuz','rozet_pembe','rozet_mavi']): yaz('UI/'+ad,kare(al1(j,x,y,w,h),160,0))
u=parcala('ustpanel',1); u2=sorted(u[1:],key=lambda c:c.shape[1])
yaz('UI/ustpanel',kucult(u[0],w=1250)); yaz('UI/hamle',kucult(u2[0],w=330)); yaz('UI/hedef',kucult(u2[1],w=860))
for c,ad in zip(parcala('ikon_magaza',3),['magaza_kese','magaza_sandik','magaza_hazine','magaza_reklamsiz','magaza_paket','ikon_film']): yaz('Icons/'+ad,kare(c,256))
e=yukle('kazandi'); ys,xs=np.where(e[...,3]>30); yaz('UI/kazandi',kare(e[ys.min():ys.max()+1,xs.min():xs.max()+1],640,0))
# tahta cercevesi: dis altinin bir kismi + cini bandi + ic altin; ince kenar icin desen tekrarlanir
f=yukle('cerceve'); ys,xs=np.where(f[...,3]>60); f=f[ys.min():ys.max()+1,xs.min():xs.max()+1]; f=cv2.resize(f,(1880,1880))
d0=34; f=f[d0:-d0,d0:-d0]; m=f.shape[0]; KAL=170; CC=430; W=3700
g=uzat(f,CC,W,W)
mask=np.zeros((W,W),np.uint8); cv2.rectangle(mask,(0,0),(W,W),255,-1); cv2.rectangle(mask,(KAL+60,KAL),(W-KAL-60,W-KAL),0,-1); cv2.rectangle(mask,(KAL,KAL+60),(W-KAL,W-KAL-60),0,-1)
for cx in (KAL+60,W-KAL-60):
    for cy in (KAL+60,W-KAL-60): cv2.circle(mask,(cx,cy),60,0,-1)
dis=np.zeros((W,W),np.uint8); r=70; cv2.rectangle(dis,(r,0),(W-r,W),255,-1); cv2.rectangle(dis,(0,r),(W,W-r),255,-1)
for cx in (r,W-r):
    for cy in (r,W-r): cv2.circle(dis,(cx,cy),r,255,-1)
g[...,3]=np.minimum(np.where(g[...,3]>0,255,0),np.minimum(mask,dis)).astype(np.uint8); yaz('Board/tepsi',kucult(g,w=2048)); print('cerceve kalinlik orani',KAL/W)
# karolar: ayni cizim, lacivert cini tonunda
for ad,k in (('karo_a',1.0),('karo_b',.84)):
    src=H+ad+'_mor.png'
    if not os.path.exists(src): cv2.imwrite(src,cv2.imread(R+'Board/'+ad+'.png',cv2.IMREAD_UNCHANGED))
    t=cv2.imread(src,cv2.IMREAD_UNCHANGED); L=cv2.cvtColor(t[...,:3],cv2.COLOR_BGR2GRAY).astype(np.float32); L=L/ max(1,np.median(L[60:200,60:200]))
    o=np.stack([78*L,42*L,24*L],-1)*k; t[...,:3]=np.clip(o,0,255).astype(np.uint8); cv2.imwrite(R+'Board/'+ad+'.png',t)
def inceltkenar(c,s,d,n=256):
    c=cv2.resize(c,(n,n),interpolation=cv2.INTER_AREA); x=(np.arange(n)+.5)/n
    u=np.interp(x,[0,d,1-d,1],[0,s,1-s,1])*n-.5; X,Y=np.meshgrid(u.astype(np.float32),u.astype(np.float32)); return cv2.remap(c,X,Y,cv2.INTER_LINEAR)
def gri(c): L=cv2.cvtColor(c[...,:3],cv2.COLOR_BGR2GRAY).astype(np.float32); hi=np.percentile(L[c[...,3]>200],60); L=np.clip(L/hi*255,0,255).astype(np.uint8); o=c.copy(); o[...,:3]=L[...,None]; return o
im=yukle('isaretler'); hu=im.shape[0]/900; hucre=[]
for r_ in (178,450,722):
    for c_ in (178,450,720):
        y,x=int(r_*hu),int(c_*hu); z=int(130*hu); hucre.append(im[y-z:y+z,x-z:x+z])
def kirp(c): ys,xs=np.where(c[...,3]>60); return c[ys.min():ys.max()+1,xs.min():xs.max()+1]
for c,ad in zip(hucre[:3],['ozel_cizgi','ozel_bomba','ozel_kasik']): yaz('Pieces/'+ad,kare(kirp(c),256,.02))
yaz('Board/secim',inceltkenar(kirp(hucre[3]),.2,.12)); yaz('Board/serbet_ust',inceltkenar(kirp(hucre[4]),.2,.11)); yaz('Board/ocak_ust',inceltkenar(kirp(hucre[5]),.25,.16))
yaz('Pieces/isilti',gri(kare(kirp(hucre[6]),128,.02))); yaz('Pieces/halka',gri(kare(kirp(hucre[7]),256,.02))); yaz('Pieces/seker',kare(kirp(hucre[8]),128,.02))
# dukkan sahnesinin cercevesi: tahta cercevesinin ayni malzemesi, 16:9, icin kose yuvarlagi
W,Hc=3700,int(3700*597/1024); g=uzat(f,CC,W,Hc); KA=KAL
mask=np.zeros((Hc,W),np.uint8); mask[:]=255; r=110
cv2.rectangle(mask,(KA+r,KA),(W-KA-r,Hc-KA),0,-1); cv2.rectangle(mask,(KA,KA+r),(W-KA,Hc-KA-r),0,-1)
for cx in (KA+r,W-KA-r):
    for cy in (KA+r,Hc-KA-r): cv2.circle(mask,(cx,cy),r,0,-1)
d2=np.zeros((Hc,W),np.uint8); r=90; cv2.rectangle(d2,(r,0),(W-r,Hc),255,-1); cv2.rectangle(d2,(0,r),(W,Hc-r),255,-1)
for cx in (r,W-r):
    for cy in (r,Hc-r): cv2.circle(d2,(cx,cy),r,255,-1)
g[...,3]=np.minimum(np.where(g[...,3]>0,255,0),np.minimum(mask,d2)).astype(np.uint8); yaz('UI/cerceve_sahne',kucult(g,w=2048))
# ---------------- guclendirici seti (her yerde ayni resim) ----------------

im=yukle('guclendirici'); hu=im.shape[0]/3; R9=[]
a=(im[...,3]>40).astype(np.uint8); k,l,st,ce=cv2.connectedComponentsWithStats(cv2.dilate(a,np.ones((9,9),np.uint8)))
for r_ in range(3):
    for c_ in range(3):   # merkezi bu goze dusen butun parcalar (oklar, kivilcim dahil)
        m=np.zeros(a.shape,bool)
        for i in range(1,k):
            if int(ce[i][1]//hu)==r_ and int(ce[i][0]//hu)==c_: m|=l==i
        o=im.copy(); o[~m]=0; ys,xs=np.where(m); R9.append(o[ys.min():ys.max()+1,xs.min():xs.max()+1])
for c,n in zip(R9,['guc_oklava','guc_bomba','guc_surahi','guc_tokmak','guc_kepce','guc_karistir','guc_kasik','el','ikon_altinlar']): yaz('Icons/'+n,kare(c,256,.02))
yaz('Pieces/ozel_cizgi',kare(R9[0],256,.02)); yaz('Pieces/surahi',kare(R9[2],256,.02)); yaz('Pieces/ozel_kasik',kare(R9[6],256,.08))
b=kare(R9[1],210,0); o=np.zeros((256,256,4),np.uint8); o[23:233,23:233]=b; yaz('Pieces/ozel_bomba',o)
# cevirme oklari: ok ucu tasmasi yuzunden degil, halkanin merkezine gore ortala
for n in ('ikon_cevir_sag','ikon_cevir_sol'):
    c=cv2.imread(R+'Icons/'+n+'.png',cv2.IMREAD_UNCHANGED); al=c[...,3]>128; h=al.shape[0]; ys,xs=np.where(al); alt=ys>h*.62
    cx=(xs[alt].min()+xs[alt].max())/2; 
    en=(xs.max()-xs.min()); cy=ys.max()-en/2
    M=np.float32([[.92,0,h/2-.92*cx],[0,.92,h/2-.92*cy]]); cv2.imwrite(R+'Icons/'+n+'.png',cv2.warpAffine(c,M,(h,h),flags=cv2.INTER_AREA)); print(n,'merkez',round(cx),round(cy),h)
