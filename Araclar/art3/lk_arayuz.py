# Lokum Ustasi 2.0: arayuz cizimleri (Resources/Art/UI). Hepsi koddan: lokum jolesi + pudra sekeri + bakir kenar + krem zemin, kosede kucuk Iznik cicegi.
# Boylar ve 9 dilim paylari eskisiyle aynidir (LUSkin'deki sayilar degismez). Kullanim: python3 lk_arayuz.py [ad ...]
import math, os, sys
import cairocffi as cairo, numpy as np
from PIL import Image
from scipy.ndimage import distance_transform_edt as edt, gaussian_filter as bul
KOK=os.path.dirname(os.path.abspath(__file__)); CIK=KOK+'/../../LokumUstasi/Assets/LokumUstasi/Resources/Art/UI/'; K=2
hx=lambda h: np.array([int(h[i:i+2],16)/255 for i in (0,2,4)],np.float32)
# ust (isikli), orta, alt, dudak
R={'gul':('FF9CBD','F2487F','D8275F','A3194A'),'nane':('93F3E2','2CC7B4','15A595','0B7A70'),'fistik':('CBEF7C','7CCB2F','5AA91D','3C7D12'),'limon':('FFF0A0','FFC81F','F3A50E','BC7806'),'cezerye':('FFC592','F67C26','DD5D11','A33E08'),
   'iznik':('9ACBFF','2F80DC','1D61BA','123F86'),'vanilya':('FFFFFF','FFF4E2','F8DFBC','D3A071'),'gri':('F6EFE7','DDD0C3','C5B5A5','9A8878'),'cikolata':('8A5036','5E2F1C','48210F','2B1207'),'bakir':('FFD2A8','E08748','B9602C','7C3A15'),'altin':('FFF0B0','F5BE46','D8932A','94600F'),'krem':('FFFDF7','FFF3E0','FCE0BF','D9A877')}
yum=lambda a,b,x: (lambda t: t*t*(3-2*t))(np.clip((x-a)/(b-a),0,1))
def maske(W,H,ciz):
    s=cairo.ImageSurface(cairo.FORMAT_A8,W*K,H*K); c=cairo.Context(s); c.scale(K,K); c.set_source_rgba(0,0,0,1); ciz(c); c.fill(); a=np.frombuffer(s.get_data(),np.uint8).reshape(H*K,s.get_stride())[:,:W*K].astype(np.float32)/255; return a.copy()
def yk(c,x,y,w,h,r):
    r=min(r,w/2,h/2); c.new_sub_path(); c.arc(x+r,y+r,r,math.pi,1.5*math.pi); c.arc(x+w-r,y+r,r,1.5*math.pi,0); c.arc(x+w-r,y+h-r,r,0,.5*math.pi); c.arc(x+r,y+h-r,r,.5*math.pi,math.pi); c.close_path()
def lokum(c,x,y,w,h,r,g=5):   # hafif sisman kenarli yumusak kutu (lokum kesimi)
    r=min(r,w/2,h/2); k=.45*r; c.new_sub_path(); c.move_to(x+r,y); c.curve_to(x+w*.35,y-g*.6,x+w*.65,y-g*.6,x+w-r,y); c.curve_to(x+w-k,y,x+w,y+k,x+w,y+r); c.curve_to(x+w+g*.6,y+h*.35,x+w+g*.6,y+h*.65,x+w,y+h-r); c.curve_to(x+w,y+h-k,x+w-k,y+h,x+w-r,y+h); c.curve_to(x+w*.65,y+h+g*.6,x+w*.35,y+h+g*.6,x+r,y+h); c.curve_to(x+k,y+h,x,y+h-k,x,y+h-r); c.curve_to(x-g*.6,y+h*.65,x-g*.6,y+h*.35,x,y+r); c.curve_to(x,y+k,x+k,y,x+r,y); c.close_path()
def dilim(c,x,y,r,n,g):   # dilimli (kurabiye) daire
    c.new_sub_path()
    for i in range(n*12+1): a=i/(n*12)*2*math.pi; q=r-g+g*math.cos(a*n); c.line_to(x+q*math.cos(a),y+q*math.sin(a))
    c.close_path()
def yildiz(c,x,y,r,n=5,ic=.5,yuv=0):
    c.new_sub_path()
    for i in range(2*n): a=-math.pi/2+i*math.pi/n; q=r if i%2==0 else r*ic; c.line_to(x+q*math.cos(a),y+q*math.sin(a))
    c.close_path()
_g=np.random.default_rng(7)
def gurultu(h,w,boy):
    a=_g.random((h//boy+3,w//boy+3)).astype(np.float32); y=np.arange(h)/boy; x=np.arange(w)/boy; j=y.astype(int); i=x.astype(int); fy=yum(0,1,y-j)[:,None]; fx=yum(0,1,x-i)[None]; return (a[j][:,i]*(1-fx)+a[j][:,i+1]*fx)*(1-fy)+(a[j+1][:,i]*(1-fx)+a[j+1][:,i+1]*fx)*fy
class Tuval:
    def __init__(s,W,H): s.W,s.H=W,H; s.c=np.zeros((H*K,W*K,3),np.float32); s.a=np.zeros((H*K,W*K),np.float32)
    def ust(s,renk,al):   # renk ustune: al 0..1
        al=np.clip(al,0,1); o=al+s.a*(1-al); s.c=(np.asarray(renk,np.float32)*al[...,None]+s.c*(s.a*(1-al))[...,None])/np.maximum(o,1e-5)[...,None]; s.a=o
    def golge(s,m,dy=7,bl=7,al=.34,renk='46180A'):
        d=int(dy*K); q=np.zeros_like(m); q[d:]=m[:m.shape[0]-d] if d else m; h,w=m.shape; y=np.arange(h); x=np.arange(w); pn=yum(0,9*K,np.minimum(y,h-1-y).astype(np.float32))[:,None]*yum(0,9*K,np.minimum(x,w-1-x).astype(np.float32))[None]; s.ust(hx(renk),bul(q,bl*.8*K)*al*pn)   # resmin kenarinda keskin kesilmesin
    def resim(s,im,x,y,boy=None):
        if boy: k=boy*K/max(im.size); im=im.resize((max(1,round(im.width*k)),max(1,round(im.height*k))),Image.LANCZOS)
        a=np.asarray(im.convert('RGBA')).astype(np.float32)/255; h,w=a.shape[:2]; X=round(x*K-w/2); Y=round(y*K-h/2); m=np.zeros_like(s.a); c=np.zeros_like(s.c); x0,y0=max(0,X),max(0,Y); x1,y1=min(s.a.shape[1],X+w),min(s.a.shape[0],Y+h); m[y0:y1,x0:x1]=a[y0-Y:y1-Y,x0-X:x1-X,3]; c[y0:y1,x0:x1]=a[y0-Y:y1-Y,x0-X:x1-X,:3]; s.ust(c,m)
    def cizim(s,f):   # cairo ile renkli cizim
        q=cairo.ImageSurface(cairo.FORMAT_ARGB32,s.W*K,s.H*K); c=cairo.Context(q); c.scale(K,K); f(c); a=np.frombuffer(q.get_data(),np.uint8).reshape(s.H*K,s.W*K,4).astype(np.float32)/255; al=a[...,3]; s.ust(a[...,2::-1]/np.maximum(al,1e-4)[...,None],al)
    def yaz(s,ad,yol=None):
        a=np.dstack([s.c*s.a[...,None],s.a[...,None]]); h,w=s.H,s.W; a=a.reshape(h,K,w,K,4).mean((1,3)); al=a[...,3:]; rgb=a[...,:3]/np.maximum(al,1e-4)
        # tam saydam yerlere komsu renk (kenarda koyu cizgi kalmasin)
        m=al[...,0]>.004;
        if not m.all(): _,ix=edt(~m,return_indices=True); rgb=rgb[ix[0],ix[1]]
        im=Image.fromarray((np.clip(np.dstack([rgb,al]),0,1)*255+.5).astype(np.uint8),'RGBA'); y=(yol or CIK)+ad+'.png'; im.save(y,optimize=True); return im
def isik(m,pah,yuk=1.0):
    g=np.pad(m,4*K); d=np.maximum(edt(g>.5)-.5+(g-.5)*(g<1),0)/K; t=np.clip(d/pah,0,1); h=np.sqrt(np.clip(1-(1-t)**2,0,1))*pah*yuk; h=bul(h,1.7*K); gy,gx=np.gradient(h); gx=bul(gx,1.2*K)*K; gy=bul(gy,1.2*K)*K; k=slice(4*K,-4*K); d,gx,gy=d[k,k],gx[k,k],gy[k,k]; n=np.sqrt(gx*gx+gy*gy+1); return d,-gx/n,-gy/n,1/n
def jole(T,ciz,renk,pah=34,dudak=9,golge=(7,7,.34),parlak=1.,pudra=.6,kenar=None,yuk=.62,ic=1.):
    """lokum: yumusak pahli jole, altta koyu dudak, ustte pudra sekeri ve parlama"""
    ust,orta,alt,du=[hx(q) for q in R[renk]]; m=maske(T.W,T.H,ciz); d0=int(dudak*K); tum=m.copy()
    for i in range(1,d0+1): tum[i:]=np.maximum(tum[i:],m[:-i])
    if kenar: q=np.clip(kenar[0]*K+.5-edt(tum<.5),0,1); T.golge(q,*golge[:2],golge[2]) if golge else None; T.ust(hx(kenar[1]),q)
    elif golge: T.golge(tum,*golge[:2],golge[2])
    H=T.H*K; yy=np.arange(H,dtype=np.float32)[:,None]/K; ys=np.where(m.max(1)>.5)[0]; y0,y1=ys[0]/K,(ys[-1]+1)/K; v=np.clip((yy-y0)/(y1-y0),0,1)
    T.ust(du*(1.10-.25*yum(0,1,v))[...,None],tum); d,nx,ny,nz=isik(m,pah,yuk); L=np.array([-.40,-.72,.60]); L/=np.linalg.norm(L); s=nx*L[0]+ny*L[1]+nz*L[2]-L[2]
    c=orta[None,None]*(1-.0*v[...,None])+0; c=c+(ust-orta)*(yum(.62,0,v)*.34)[...,None]+(alt-orta)*(yum(.35,1,v)*.55)[...,None]
    c=c+(ust-c)*np.clip(s*1.5,0,1)[...,None]; c=c+(alt*.92-c)*np.clip(-s*1.25,0,.85)[...,None]
    if ic: e=np.exp(-((d-7)/6.5)**2)*yum(.5,.95,v)*np.clip(ny+.25,0,1); c=c+(ust-c)*np.clip(e*.85*ic,0,.8)[...,None]     # isik alttan disari cikar
    if parlak:
        xs=np.where(m.max(0)>.5)[0]; x0,x1=xs[0]/K,(xs[-1]+1)/K; xx=np.arange(T.W*K,dtype=np.float32)[None]/K; h=y1-y0; w=x1-x0; u=(xx-x0)/w
        band=yum(4,12,d)*yum(.50,.40,v+.10*(2*u-1)**2)*(.34-.42*v)*parlak; c=c+(1-c)*np.clip(band,0,.4)[...,None]
        r=min(h,w)*.050; uz=min(h*.13,w*.11); px=x0+min(h*.30,w*.24)+uz; py=y0+h*.165; q=np.maximum(np.abs(xx-px)-uz,0); e=np.sqrt(q*q+(yy-py)**2); c=c+(1-c)*(yum(r*1.35,r*.55,e)*.88*parlak)[...,None]; e=np.hypot(xx-(px+uz+r*3.4),yy-py); c=c+(1-c)*(yum(r*1.2,r*.45,e)*.75*parlak)[...,None]
    if pudra:   # ustte ince pudra sekeri ortusu: dalgali alt sinir + serpinti
        W2=T.W*K; h=y1-y0; de=np.where(m>.5,np.cumsum(m>.5,0)/K,0); gx=gurultu(8,W2,int(26*K))[3]*.6+gurultu(8,W2,int(9*K))[3]*.4; ka=h*(.055+.10*gx)[None]; ince=gurultu(H,W2,max(2,int(1.6*K))); ort=gurultu(H,W2,int(5*K)); p=yum(ka+h*.05,ka*.45,de+(ort-.5)*h*.07)*(.70+.30*ince); ser=yum(.83,.93,ince*.75+ort*.25)*yum(h*.42,h*.10,de); c=c+(np.array([1.,.985,.97])-c)*(np.clip(p*.92+ser*.60,0,.95)*pudra*yum(.6,2.6,d))[...,None]
    T.ust(np.clip(c,0,1),m); return m
def metal(T,m,renk='bakir',pah=7,yuk=.9,al=1.):   # yuvarlak metal kenar (maske)
    ust,orta,alt,du=[hx(q) for q in R[renk]]; d,nx,ny,nz=isik(m,pah,yuk); s=-ny*.75-nx*.35; c=orta+(ust-orta)*np.clip(s*1.35,0,1)[...,None]; c=c+(du-c)*np.clip(-s*1.05,0,.80)[...,None]; c=c+(1-c)*(yum(.62,.80,s)*yum(.98,.86,s)*.65)[...,None]; T.ust(np.clip(c,0,1),m*al)
def halka(m,k0,k1):   # maskenin icinden k0..k1 px arasi
    d=edt(m>.5)/K; return np.clip((d-k0)*K+.5,0,1)*np.clip((k1-d)*K+.5,0,1)
def ic_(m,k): return np.clip((edt(m>.5)/K-k)*K+.5,0,1)
def cicek(T,x,y,b,aci=0,koyu=1.):   # kucuk Iznik demeti: mavi karanfil + kirmizi lale + yaprak
    def f(c):
        c.translate(x,y); c.rotate(math.radians(aci)); c.scale(b/100,b/100)
        def dal(p,k=4.5,r='3E9A6B'): c.set_source_rgba(*hx(r)); c.set_line_width(k); c.set_line_cap(1); c.move_to(*p[0]); c.curve_to(*p[1],*p[2],*p[3]); c.stroke()
        def yap(x0,y0,x1,y1,g,r='3E9A6B'): dx,dy=x1-x0,y1-y0; nx,ny=-dy*g,dx*g; c.move_to(x0,y0); c.curve_to(x0+dx*.3+nx,y0+dy*.3+ny,x0+dx*.7+nx,y0+dy*.7+ny,x1,y1); c.curve_to(x0+dx*.6-nx*.35,y0+dy*.6-ny*.35,x0+dx*.3-nx*.35,y0+dy*.3-ny*.35,x0,y0); c.set_source_rgba(*hx(r)); c.fill()
        dal([(4,4),(20,30),(46,38),(84,30)]); dal([(4,4),(30,20),(38,46),(30,84)]); yap(24,20,66,6,.34); yap(20,24,6,66,-.34); yap(44,34,72,58,-.30,'57B583')
        for px,py,a in ((90,28,100),(28,90,170)):   # laleler
            c.save(); c.translate(px,py); c.rotate(math.radians(a)); c.scale(1.0,1.0)
            c.move_to(0,13); c.curve_to(-15,12,-17,-6,-13,-20); c.curve_to(-8,-13,-5,-9,-4,-5); c.curve_to(-3,-14,-1,-20,0,-24); c.curve_to(1,-20,3,-14,4,-5); c.curve_to(5,-9,8,-13,13,-20); c.curve_to(17,-6,15,12,0,13); c.set_source_rgba(*hx('E0453A')); c.fill()
            c.move_to(0,9); c.curve_to(-6,6,-6,-4,0,-14); c.curve_to(6,-4,6,6,0,9); c.set_source_rgba(*hx('FFB2A0')); c.fill(); c.restore()
        c.save(); c.translate(22,22)   # ortadaki mavi cicek
        for i in range(8): a=i*math.pi/4; c.save(); c.rotate(a); c.scale(1,.62); c.arc(13,0,10,0,7); c.restore(); c.set_source_rgba(*hx('2F74CF' if i%2 else '3F8BE6')); c.fill()
        c.arc(0,0,8.5,0,7); c.set_source_rgba(*hx('FFFFFF')); c.fill(); c.arc(0,0,5,0,7); c.set_source_rgba(*hx('F5B83D')); c.fill(); c.restore()
    T.cizim(f)
def krem_ic(T,m,k,cizgi=None,ust='FFFDF8',alt='FDE6C8',renk='F2718F',kal=3):   # panelin krem ici: ustu aydinlik, kenarda ic golge
    q=ic_(m,k); ys=np.where(q.max(1)>.5)[0]; yy=np.arange(T.H*K)[:,None]; v=np.clip((yy-ys[0])/max(1,ys[-1]-ys[0]),0,1); c=hx(ust)+(hx(alt)-hx(ust))*yum(.15,1,v)[...,None]; d=edt(q>.5)/K; g=np.exp(-d/5.0)*(.35-.20*v); c=c*(1-g[...,None]*(1-hx('C98A5E'))); T.ust(c,q)
    if cizgi: T.ust(hx(renk),halka(m,cizgi,cizgi+kal)*.85)
def levha(T,ciz,kal=11,cizgi=20,golge=(6,7,.32),ust='FFFDF8',alt='FDE6C8',renk='F2718F',kc=3,met='bakir'):
    m=maske(T.W,T.H,ciz)
    if golge: T.golge(m,*golge)
    metal(T,m,met,kal*.9); T.ust(hx('8A4418'),halka(m,kal-1.2,kal+1.2)*.55); krem_ic(T,m,kal,cizgi,ust,alt,renk,kc); return m
def koyu(T,ciz,kal=7,golge=(4,5,.30),ust='4A2414',alt='6A3823',met='bakir'):   # cikolata zemin, bakir kenar (krem yazi icin)
    m=maske(T.W,T.H,ciz)
    if golge: T.golge(m,*golge)
    metal(T,m,met,kal*.9); q=ic_(m,kal); ys=np.where(q.max(1)>.5)[0]; yy=np.arange(T.H*K)[:,None]; v=np.clip((yy-ys[0])/max(1,ys[-1]-ys[0]),0,1); c=hx(ust)+(hx(alt)-hx(ust))*v[...,None]; d=edt(q>.5)/K; c=c*(1-np.exp(-d/4.5)*(.55-.35*v))[...,None]; T.ust(c,q); return m
S={}
def par(*ad):
    def g(f):
        for a in ad: S[a]=f
        return f
    return g
# ---------------- dugmeler ----------------
BTN={'btn_altin':'limon','btn_bakir':'cezerye','btn_fildisi':'vanilya','btn_gri':'gri','btn_mavi':'iznik','btn_pembe':'gul','btn_turkuaz':'nane','btn_yesil':'fistik'}
@par(*BTN)
def dugme(ad):
    T=Tuval(708,208); r=BTN[ad]; jole(T,lambda c: lokum(c,12,11,684,176,66,3),r,38,11,(5,5,.30),pudra=.0 if r in ('gri',) else .55,yuk=.60)
    return T
KARE={'plaka_altin':'limon','plaka_bakir':'cezerye','plaka_fildisi':'vanilya','plaka_turkuaz':'nane'}
@par(*KARE)
def kare(ad): T=Tuval(300,300); jole(T,lambda c: lokum(c,15,13,270,258,76,5),KARE[ad],50,14,(6,6,.32),pudra=.6); return T
@par('plaka_mavi')
def disli_pul(ad):   # geri / disli / kapat: bakir cerceveli gul pul
    T=Tuval(300,300); m=maske(300,300,lambda c: c.arc(150,145,134,0,7)); T.golge(m,8,7,.34); metal(T,m,'bakir',22,.8); jole(T,lambda c: c.arc(150,141,108,0,7),'gul',46,0,None,pudra=.35,yuk=.40); T.ust(hx('FFFFFF'),halka(maske(300,300,lambda c: c.arc(150,141,108,0,7)),9,14)*.55); return T
YUV={'yuvar_gri':'gri','yuvar_pembe':'gul','yuvar_yesil':'fistik'}
@par(*YUV)
def yuvar(ad): T=Tuval(300,300); jole(T,lambda c: lokum(c,15,13,270,258,76,5),YUV[ad],50,14,(6,6,.32),pudra=0 if ad=='yuvar_gri' else .6); return T
@par('yuvar_mavi')
def tabak(ad):   # ana sayfa yan dugmeleri: krem tabak, bakir kenar, pembe cizgi, mavi benekler
    T=Tuval(300,300); m=maske(300,300,lambda c: c.arc(150,146,135,0,7)); T.golge(m,8,7,.34); metal(T,m,'bakir',11); krem_ic(T,m,13,22,'FFFEFA','FFE9CF')
    def f(c):
        for i in range(24): a=i*math.pi/12; c.arc(150+102*math.cos(a),146+102*math.sin(a),4.2 if i%2 else 6,0,7); c.set_source_rgba(*hx('3F8BE6' if i%2==0 else 'F2718F')); c.fill()
    T.cizim(f); return T
@par('rozet_pembe','rozet_mavi')
def rozet(ad): T=Tuval(160,160); m=maske(160,160,lambda c: c.arc(80,77,73,0,7)); T.golge(m,5,4,.36); T.ust(hx('FFFFFF'),m); jole(T,lambda c: c.arc(80,77,61,0,7),'gul' if ad=='rozet_pembe' else 'iznik',30,0,None,pudra=0,yuk=.45); return T
@par('onay')
def onay(ad):
    T=Tuval(160,160); m=maske(160,160,lambda c: c.arc(80,77,73,0,7)); T.golge(m,5,4,.36); T.ust(hx('FFFFFF'),m); jole(T,lambda c: c.arc(80,77,61,0,7),'fistik',30,0,None,pudra=0,yuk=.45)
    def f(c):
        for k,r in ((25,(.16,.36,.04,.45)),(18,(1,1,1,1))): c.set_line_width(k); c.set_line_cap(1); c.set_line_join(1); c.move_to(51,80); c.line_to(72,101); c.line_to(111,56); c.set_source_rgba(*r); c.stroke()
    T.cizim(f); return T
@par('topuz')
def topuz(ad):
    T=Tuval(160,160); m=maske(160,160,lambda c: c.arc(80,77,73,0,7)); T.golge(m,5,4,.36); metal(T,m,'bakir',13); krem_ic(T,m,14)
    def f(c):
        c.translate(80,77)
        for i in range(8): a=i*math.pi/4; c.save(); c.rotate(a); c.scale(1,.60); c.arc(23,0,17,0,7); c.restore(); c.set_source_rgba(*hx('F2487F' if i%2 else 'F76C98')); c.fill()
        c.arc(0,0,12,0,7); c.set_source_rgba(1,1,1,1); c.fill(); c.arc(0,0,7.5,0,7); c.set_source_rgba(*hx('F5B83D')); c.fill()
    T.cizim(f); return T
# ---------------- pencereler ----------------
def pencere_(W,H,r=54,cic=104):
    T=Tuval(W,H); m=levha(T,lambda c: yk(c,7,5,W-14,H-18,r),14,26,(6,6,.34),kc=3.5); T.ust(hx('7DC9F2'),halka(m,34,35.6)*.0)
    for x,y,a in ((44,42,0),(W-44,42,90),(W-44,H-55,180),(44,H-55,270)): cicek(T,x,y,cic,a)
    return T
@par('pencere')
def p1(ad): return pencere_(811,811)
@par('pencere_uzun')
def p2(ad): return pencere_(811,1062)
@par('pencere_yatay')
def p3(ad): return pencere_(1298,649)
@par('satir','satir_kilit','satir_tamam')
def satir(ad):
    T=Tuval(1308,220); u={'satir':('FFFDF8','FDE6C8','F2718F','bakir'),'satir_kilit':('E9DED2','D3C3B2','A8937F','gri'),'satir_tamam':('F3FFF8','C9F2E2','2CC7B4','bakir')}[ad]; m=levha(T,lambda c: yk(c,7,6,1294,200,60),12,22,(5,5,.30),u[0],u[1],u[2],3,u[3])
    if ad!='satir_kilit':
        for x,y,a in ((36,33,0),(1272,184,180)): cicek(T,x,y,58,a)
    return T
@par('kutu')
def kutu(ad): T=Tuval(560,271); m=maske(560,271,lambda c: yk(c,6,6,548,256,44)); metal(T,m,'bakir',9); q=ic_(m,10); d=edt(q>.5)/K; c=hx('FBE0C0')*(1-np.exp(-d/9)*.30)[...,None]; T.ust(c,q); T.ust(hx('F7A9B8'),halka(m,18,20.5)*.8); return T
@par('kapsul')
def kapsul(ad):
    T=Tuval(902,120); koyu(T,lambda c: yk(c,6,5,890,104,52),8)
    def f(c):
        for s in (0,1):
            c.save(); c.translate(54 if s==0 else 848,57)
            for i in range(8): a=i*math.pi/4; c.save(); c.rotate(a); c.scale(1,.55); c.arc(15,0,10,0,7); c.restore(); c.set_source_rgba(*hx('3F8BE6' if i%2 else '7DB6F5')); c.fill()
            c.arc(0,0,7,0,7); c.set_source_rgba(*hx('FFF3E0')); c.fill(); c.restore()
    T.cizim(f); return T
@par('kapsul_sade')
def kapsul2(ad): T=Tuval(902,120); koyu(T,lambda c: yk(c,6,5,890,104,52),8); return T
@par('mesaj')
def mesaj(ad): T=Tuval(1000,168); m=koyu(T,lambda c: yk(c,7,6,986,148,66),9); T.ust(hx('F2718F'),halka(m,16,18.6)*.75); return T
@par('tepsi_mavi')
def tepsi(ad): T=Tuval(260,246); koyu(T,lambda c: yk(c,5,4,250,234,42),8,(3,3,.28),'522917','74402A'); return T
@par('bar_yol')
def yol(ad): T=Tuval(839,72); koyu(T,lambda c: yk(c,4,4,831,62,31),5,(2,2,.22),'351708','54291A'); return T
@par('bar_altin','bar_mercan','bar_turkuaz')
def bar(ad): T=Tuval({'bar_altin':869}.get(ad,878),{'bar_altin':60}.get(ad,60) if ad=='bar_altin' else Image.open(CIK+ad+'.png').height); jole(T,lambda c: yk(c,4,4,T.W-8,T.H-9,28),{'bar_altin':'limon','bar_mercan':'gul','bar_turkuaz':'nane'}[ad],20,0,None,.9,0,yuk=.6); return T
@par('etiket')
def etiket(ad): T=Tuval(641,120); m=levha(T,lambda c: yk(c,5,5,631,104,52),8,15,(4,4,.30),kc=2.6); return T
@par('gorev_serit')
def gorev(ad):   # ana sayfa gorev seridi: seker kagidi gibi iki ucu burgulu krem levha
    T=Tuval(1180,200); m=levha(T,lambda c: yk(c,8,6,1164,180,60),12,22,(6,6,.34))
    for x,y,a in ((38,33,0),(1142,163,180)): cicek(T,x,y,58,a)
    return T
@par('altmenu')
def altmenu(ad):   # alt gezinme cubugu: ustu dalgali krem ortu, altina ekran disina kadar iner
    T=Tuval(1620,404)
    def ciz(c):
        c.move_to(0,404); c.line_to(0,46); n=18; w=1620/n
        for i in range(n): c.curve_to(i*w+w*.2,46-34,(i+1)*w-w*.2,46-34,(i+1)*w,46)
        c.line_to(1620,404); c.close_path()
    m=maske(1620,404,ciz); g=np.zeros_like(m); g[:-8]=m[8:]; T.ust(hx('46180A'),bul(np.pad(m,((0,40),(0,0)),mode='edge')[:m.shape[0]],8)*.40); d=edt(np.pad(m,((0,200),(60,60)),mode='edge')>.5)[:m.shape[0],60:-60]/K; yy=np.arange(404*K)[:,None]/K; v=np.clip(yy/404,0,1)
    met=np.clip((10-d)*K+.5,0,1); c=hx('FFFBF2')+(hx('FBDDBB')-hx('FFFBF2'))*yum(.1,1,v)[...,None]; T.ust(c,m); bk=hx('F9BE8C')+(hx('B25A28')-hx('F9BE8C'))*np.clip(d/10,0,1)[...,None]; T.ust(bk,m*met); T.ust(hx('F2718F'),m*np.clip((d-17)*K+.5,0,1)*np.clip((20.5-d)*K+.5,0,1)*.85); return T
@par('sancak_pembe','sancak_mavi')
def sancak(ad):   # baslik kurdelesi: yazi kutusu y 14-161 arasinda
    W,H=1000,235 if ad=='sancak_pembe' else 233; T=Tuval(W,H); r='gul' if ad=='sancak_pembe' else 'iznik'; ust,orta,alt,du=R[r]
    def kuy(c):
        for s in (0,1):
            c.save()
            if s: c.translate(W,0); c.scale(-1,1)
            c.move_to(6,78); c.curve_to(60,66,120,64,214,66); c.line_to(214,210); c.curve_to(120,206,60,210,6,222); c.line_to(48,148); c.close_path(); c.restore()
    m=maske(W,H,kuy); T.golge(m,6,6,.30); d,nx,ny,nz=isik(m,10,.5); c=hx(alt)*(1-.22*np.clip(ny,0,1)+.18*np.clip(-ny,0,1))[...,None]; T.ust(np.clip(c,0,1),m); T.ust((1,1,1),halka(m,9,12)*.40)
    def kat(c):
        for s in (0,1):
            c.save()
            if s: c.translate(W,0); c.scale(-1,1)
            c.move_to(142,166); c.line_to(214,166); c.line_to(214,208); c.close_path(); c.restore()
    T.ust(hx(du)*.8,maske(W,H,kat)); g=lambda c: (c.move_to(142,26),c.curve_to(320,8,680,8,858,26),c.curve_to(866,27,870,32,870,40),c.line_to(870,158),c.curve_to(870,168,864,172,856,171),c.curve_to(680,156,320,156,144,171),c.curve_to(136,172,130,168,130,158),c.line_to(130,40),c.curve_to(130,32,134,27,142,26),c.close_path())
    m=jole(T,g,r,16,6,(6,7,.36),pudra=.0,yuk=.40,parlak=.45); T.ust((1,1,1),halka(m,11,14.5)*.62)
    for x in (152,848):
        def f(c,x=x):
            c.translate(x,92); c.scale(.72,.72)
            for i in range(8): a=i*math.pi/4; c.save(); c.rotate(a); c.scale(1,.55); c.arc(13,0,9,0,7); c.restore(); c.set_source_rgba(1,1,1,.88); c.fill()
            c.arc(0,0,6,0,7); c.set_source_rgba(*hx('F5B83D')); c.fill()
        T.cizim(f)
    return T
# ---------------- bolum ekrani ----------------
@par('hud_panel')
def hud(ad): T=Tuval(1040,216); m=levha(T,lambda c: yk(c,14,10,1012,190,48),11,21,(7,8,.36)); T.ust((1,1,1),ic_(m,14)*yum(62,26,np.arange(216*K)[:,None]/K)*.5); return T
@par('hud_hamle')
def hamle(ad):
    T=Tuval(240,240); m=maske(240,240,lambda c: dilim(c,120,116,110,16,5.5)); T.golge(m,7,7,.38); T.ust((1,1,1),m); T.ust(hx('E23A66'),maske(240,240,lambda c: dilim(c,120,116,102,16,5))); jole(T,lambda c: c.arc(120,116,88,0,7),'gul',46,0,None,pudra=.45,yuk=.36); T.ust((1,1,1),halka(maske(240,240,lambda c: c.arc(120,116,88,0,7)),7,10)*.62); return T
@par('hud_serit')
def hudser(ad):
    T=Tuval(400,96); W=400
    def kuy(c):
        for s in (0,1):
            c.save()
            if s: c.translate(W,0); c.scale(-1,1)
            c.move_to(6,30); c.line_to(90,30); c.line_to(90,84); c.line_to(6,84); c.line_to(28,57); c.close_path(); c.restore()
    m=maske(W,96,kuy); T.golge(m,4,4,.30); T.ust(hx('B51F48'),m)
    def kat(c):
        for s in (0,1):
            c.save()
            if s: c.translate(W,0); c.scale(-1,1)
            c.move_to(50,68); c.line_to(90,68); c.line_to(90,84); c.close_path(); c.restore()
    T.ust(hx('7E1230'),maske(W,96,kat)); m=jole(T,lambda c: yk(c,48,8,W-96,60,16),'gul',12,0,(5,5,.34),pudra=0,yuk=.35,parlak=.5); T.ust((1,1,1),halka(m,6,8.4)*.6); return T
HB={'hb_gul':'gul','hb_fistik':'fistik','hb_limon':'limon','hb_nane':'nane','hb_cezerye':'cezerye','hb_kapali':'gri'}
@par(*HB)
def hb(ad): T=Tuval(360,412); r=HB[ad]; jole(T,lambda c: lokum(c,20,18,320,344,82,7),r,64,24,(10,10,.38),pudra=0 if r=='gri' else .62,yuk=.62,kenar=None); return T
@par('hud_yol')
def hudyol(ad): T=Tuval(320,56); m=maske(320,56,lambda c: yk(c,3,3,314,46,23)); T.golge(m,3,2,.28); T.ust((1,1,1),m); q=ic_(m,5); d=edt(q>.5)/K; T.ust(hx('7A3B22')*(1-np.exp(-d/4)*.35)[...,None],q); return T
@par('hud_dolgu')
def huddol(ad): T=Tuval(300,40); jole(T,lambda c: yk(c,1,1,298,38,19),'limon',14,0,None,.9,0,yuk=.6); return T
@par('hud_etiket')
def hudet(ad): T=Tuval(300,96); m=maske(300,96,lambda c: yk(c,5,4,290,82,41)); T.golge(m,4,4,.36); T.ust((1,1,1),m); jole(T,lambda c: yk(c,12,11,276,68,34),'gul',22,0,None,pudra=0,yuk=.45); return T
@par('kazandi')
def kazandi(ad):   # kazandin amblemi: dilimli gul kurabiye, krem halka, limon jolesi yildiz, cevresinde fistik yapraklari
    T=Tuval(640,640)
    def yap(c):
        for s in (-1,1):
            for i in range(7): a=math.radians(90+s*(24+i*17)); x=320+278*math.cos(a); y=322+262*math.sin(a); c.save(); c.translate(x,y); c.rotate(a+s*math.pi/2+s*.55); c.scale(1,.42); c.arc(0,0,44,0,7); c.restore()
    jole(T,yap,'fistik',18,5,(7,7,.32),pudra=.25); m=maske(640,640,lambda c: dilim(c,320,312,246,20,11)); T.golge(m,10,11,.36); T.ust((1,1,1),m); jole(T,lambda c: dilim(c,320,312,232,20,10),'gul',44,0,None,pudra=.5,yuk=.40,parlak=0); q=maske(640,640,lambda c: c.arc(320,312,178,0,7)); metal(T,q,'bakir',9); krem_ic(T,q,11,20,'FFFEFA','FFE4C4')
    def f(c):
        for i in range(24): a=i*math.pi/12; c.arc(320+205*math.cos(a),312+205*math.sin(a),7 if i%2 else 10,0,7); c.set_source_rgba(1,1,1,.9); c.fill()
    T.cizim(f)
    def y(c): c.set_line_join(1); yildiz(c,320,320,172,5,.52)
    jole(T,y,'limon',58,16,(10,11,.40),pudra=.35,yuk=.75); return T
# ---------------- sayfalar ----------------
@par('../Harita/kornis')
def tente(ad):   # ust serit: pembe-krem cizgili dukkan tentesi, alti dilimli. 9 dilim payi: sol 0, alt 110, sag 0, ust 44
    W,H=1080,300; T=Tuval(W,H); n=12; e=W/n; y1=196
    def g(c):
        c.move_to(-4,-4); c.line_to(W+4,-4); c.line_to(W+4,y1)
        for i in range(n): x=W-i*e; c.curve_to(x,y1+46,x-e,y1+46,x-e,y1)
        c.line_to(-4,y1); c.close_path()
    m=maske(W,H,g); q=np.pad(m,((0,0),(40,40)),mode='edge'); sh=np.zeros_like(q); sh[20:]=q[:-20]; sh=bul(sh,9)[:,40:-40]; T.ust(hx('46180A'),sh*.42); xx=(np.arange(W*K)+.5)/K; i=np.floor(xx/e).astype(int); u=xx/e-i; yy=(np.arange(H*K)+.5)[:,None]/K
    pem,krm=hx('F4668C'),hx('FFF6EA'); c=np.where((i%2==0)[None,:,None],pem,krm)*np.ones((H*K,1,1),np.float32); kat=(1-.16*(np.abs(u-.5)*2)**2.2)[None,:,None]; c=c*kat; v=yum(0,70,yy)[...,None]; c=c*(.80+.20*v); alt=yum(y1-10,y1+34,yy)[...,None]; c=c*(1-.13*alt); d=edt(np.pad(m,((0,0),(20,20)),mode='edge')>.5)[:,20:-20]/K; ke=np.clip((5.5-d)*K+.5,0,1)*(yy>60); c=c+(hx('FFFFFF')-c)*(ke*.75)[...,None]; T.ust(np.clip(c,0,1).astype(np.float32),m)
    r=maske(W,H,lambda c: c.rectangle(-4,0,W+8,24)); z=np.clip(yy/24,0,1); b=hx('FFD2A8')+(hx('E08748')-hx('FFD2A8'))*yum(.1,.5,z)[...,None]; b=b+(hx('8A4418')-b)*yum(.55,1,z)[...,None]; T.ust(np.broadcast_to(b,(H*K,W*K,3)),r); s2=np.clip(1-(yy-24)/14,0,1)*(yy>=24); T.ust(hx('46180A'),np.broadcast_to(s2*.30,(H*K,W*K))*m); return T
@par('cerceve_sahne')
def cerceve(ad):   # dukkan sahnesinin cercevesi: bakir, krem, pembe cizgi, koselerde Iznik demeti; ortasi bos
    W,H=2048,1194; T=Tuval(W,H); m=maske(W,H,lambda c: yk(c,10,8,W-20,H-24,96)); ic=maske(W,H,lambda c: yk(c,82,80,W-164,H-168,52)); T.golge(m*(1-ic),8,7,.34); metal(T,m,'bakir',18,.8); krem_ic(T,m,20,34,'FFFDF8','FDE6C8',kal=5); d=edt(ic<.5)/K; T.ust(hx('8A4418'),np.clip((9-d)*K+.5,0,1)*(1-ic)*.0); kn=np.clip((12-d)*K+.5,0,1)*(1-ic); metal(T,np.clip(kn+ic,0,1),'altin',7,.8)
    T.a=T.a*(1-ic); g=np.exp(-(edt(ic>.5)/K)/14)*ic*.45; T.ust(hx('46180A'),g)
    for x,y,a in ((62,60,0),(W-62,60,90),(W-62,H-70,180),(62,H-70,270)): cicek(T,x,y,150,a)
    return T
@par('../Sonuc/kart_altin','../Sonuc/kart_bakir')
def kart(ad):   # +5 hamle kartlari
    T=Tuval(467,760); r='fistik' if ad.endswith('altin') else 'cezerye'; m=maske(467,760,lambda c: yk(c,10,8,447,732,84)); T.golge(m,10,8,.36); metal(T,m,'bakir',14); T.ust(hx('FFF6EA'),ic_(m,15)); jole(T,lambda c: yk(c,38,36,391,672,62),r,40,0,None,pudra=.6,yuk=.42,parlak=.8); T.ust((1,1,1),halka(maske(467,760,lambda c: yk(c,38,36,391,672,62)),13,17)*.45); return T
def zemin_yaz():   # sayfa zemini: karosiman yerin acik ve sakin hali
    Z=Image.open(CIK+'../../Doku/zemin.png').convert('RGB'); W,H=1157,2048; b=386; z=Z.resize((b,b),Image.LANCZOS); I=Image.new('RGB',(W,H))
    for j in range(H//b+1):
        for i in range(W//b+1): I.paste(z,(i*b-1,j*b-120))
    a=np.asarray(I).astype(np.float32)/255; o=hx('FFEFDD'); a=o+(a-o)*.50; yy,xx=np.mgrid[0:H,0:W].astype(np.float32); v=np.hypot((xx-W/2)/(W*.80),(yy-H*.45)/(H*.72)); a=a*(1-.16*yum(.45,1.1,v)[...,None]*(1-hx('E88A9A'))*2.2); a=a*(1.02-.06*(yy/H)[...,None]); y=CIK+'../Backgrounds/arka_ana.jpg'; Image.fromarray((np.clip(a,0,1)*255+.5).astype(np.uint8)).save(y,quality=90); print('arka_ana',os.path.getsize(y)//1024,'KB')
if __name__=='__main__':
    if 'zemin' in sys.argv: zemin_yaz(); sys.argv.remove('zemin'); sys.argv+=['--'] if len(sys.argv)==1 else []
    if '--' in sys.argv: sys.exit()
    ist=sys.argv[1:] or list(S)
    for a in ist: S[a](a).yaz(a); print(a,flush=True)
