# Lokum Ustasi 2.0 dokulari -> Resources/Doku (gurultu, ortam, zemin, dovme, parca, atlas, kabart) ve Scripts/Gor/LUAtlas.cs (uretilir)
# Kullanim: python3 lk_doku.py [ad ...]
import numpy as np, cv2, math, os, sys, cairocffi as cairo
from scipy.ndimage import gaussian_filter as gf, distance_transform_edt as edt
from PIL import Image, ImageDraw, ImageFont
K=os.path.dirname(os.path.abspath(__file__)); RES=os.path.join(K,'..','..','LokumUstasi/Assets/LokumUstasi/Resources/'); C=RES+'Doku/'; os.makedirs(C,exist_ok=True); r=np.random.RandomState(6)
hx=lambda h,a=1.:(int(h[0:2],16)/255,int(h[2:4],16)/255,int(h[4:6],16)/255,a)
def kay(ad,im): cv2.imwrite(C+ad+'.png',im,[cv2.IMWRITE_PNG_COMPRESSION,9]); print(ad,im.shape,os.path.getsize(C+ad+'.png')//1024,'KB')
def yuzey(w,h): s=cairo.ImageSurface(cairo.FORMAT_ARGB32,w,h); return s,cairo.Context(s)
def al(s,w,h): return np.frombuffer(s.get_data(),np.uint8).reshape(h,w,4).copy()

def gurultu(N=512):
    def g(s,sx=None): x=gf(r.normal(size=(N,N)),(s,sx or s),mode='wrap'); x=(x-x.mean())/x.std(); return np.clip(.5+x*.20,0,1)
    a=.55*g(14)+.30*g(5)+.15*g(2); b=.5*g(6)+.35*g(2.2)+.15*g(1); c=.6*g(24)+.4*g(9); d=.6*g(1.2,18)+.4*g(.8,40); im=np.dstack([c,b,a,d]); im=(im-im.min((0,1)))/(im.max((0,1))-im.min((0,1))); kay('gurultu',(im*255).astype(np.uint8))
# seker atolyesi: solda buyuk pencere, sagda ilik lamba, pembe-krem duvarlar (enlem-boylam 256x128, alfa = sqrt(parlaklik/4))
def ortam(W=256,H=128):
    u=(np.arange(W)+.5)/W; v=(np.arange(H)+.5)/H; uu,vv=np.meshgrid(u,v); y=np.sin((.5-vv)*np.pi); az=(uu-.5)*2*np.pi
    kutu=lambda a0,a1,y0,y1,q,yu=.05:(np.clip(((a1-a0)/2-np.abs(np.angle(np.exp(1j*(az-(a0+a1)/2)))))/yu+.5,0,1)*np.clip((y-y0)/yu+.5,0,1)*np.clip((y1-y)/yu+.5,0,1))[...,None]*np.array(q)
    k=np.clip(y,0,1)[...,None]**.7; k2=np.clip(-y,0,1)[...,None]**.7; c=np.array([.62,.48,.42])*(1-k)*(1-k2)+np.array([.72,.67,.67])*k+np.array([.54,.46,.43])*k2
    c=c+kutu(-2.4,-1.35,.05,.92,[3.4,3.4,3.5],.06)
    for x in (-2.05,-1.7): c*=1-.55*kutu(x-.02,x+.02,.05,.92,[1,1,1],.03)
    d=np.angle(np.exp(1j*(az+.4)))*np.sqrt(np.maximum(1-.8*.8,.1)); c=c+kutu(1.2,1.9,.25,.8,[2.0,1.5,.9],.12)+np.exp(-((d/.18)**2+((y-.80)/.18)**2))[...,None]*np.array([2.6,2.5,2.3])
    m=np.maximum(c.max(-1,keepdims=True),1e-4); a_=np.clip(m/4,1/255,1); q=np.clip(c/(a_*4),0,1); s=np.where(q<=.0031308,q*12.92,1.055*q**(1/2.4)-.055); kay('ortam',(np.concatenate([s[...,::-1],np.sqrt(a_)],-1)*255+.5).astype(np.uint8))
# karosiman zemin (2x2 karo): sekizgen krem + gul kurusu cerceve + mavi kucuk cini cicegi
def zemin(S=1024):
    s,c=yuzey(S,S); KRE,GUL,PEM,MAV='FFEBD6','F0B09F','F9CDBC','5F93CC'; c.set_source_rgba(*hx(PEM)); c.paint()
    def cic(x,y,o,ren,ort,n=8):
        c.save(); c.translate(x,y); c.scale(o,o)
        for i in range(n): c.save(); c.rotate(i*2*math.pi/n); c.set_source_rgba(*hx(ren)); c.move_to(0,-8); c.curve_to(-15,-20,-11,-44,0,-52); c.curve_to(11,-44,15,-20,0,-8); c.fill(); c.restore()
        c.set_source_rgba(*hx(ort)); c.arc(0,0,11,0,7); c.fill(); c.restore()
    Q=S//2
    for ix in range(2):
        for iy in range(2):
            x0,y0=ix*Q,iy*Q; cx,cy=x0+Q/2,y0+Q/2
            def sek(r_,k): P=[(-r_,-k),(-k,-r_),(k,-r_),(r_,-k),(r_,k),(k,r_),(-k,r_),(-r_,k)]; c.new_path(); [c.line_to(cx+a,cy+b) for a,b in P]; c.close_path()
            sek(Q/2-10,Q*.27); c.set_source_rgba(*hx(GUL)); c.fill(); sek(Q/2-28,Q*.25); c.set_source_rgba(*hx(KRE)); c.fill(); sek(Q/2-54,Q*.225); c.set_line_width(6); c.set_source_rgba(*hx(GUL)); c.stroke(); cic(cx,cy,2.0,'F9D2C0','F5C2AE')
            for a in range(4): t=a*math.pi/2+math.pi/4; cic(cx+Q*.235*math.cos(t),cy+Q*.235*math.sin(t),.62,'F9D2C0','F5C2AE',6)
    for x in (0,Q,S):
        for y in (0,Q,S):
            c.save(); c.translate(x,y); c.rotate(math.pi/4); c.set_source_rgba(*hx('FFF6EA')); c.rectangle(-88,-88,176,176); c.fill(); c.set_source_rgba(*hx(MAV)); c.rectangle(-76,-76,152,152); c.fill(); c.set_source_rgba(*hx('FFF6EA')); c.rectangle(-64,-64,128,128); c.set_line_width(5); c.stroke(); c.restore(); cic(x,y,1.05,'FFF6EA','F2B84A',8)
    im=al(s,S,S)[...,:3].astype(np.float32); a=np.full((S,S),255,np.float32)
    for k in (0,Q):
        for q in range(-4,5): w=.62 if abs(q)<3 else .85; im[(k+q)%S]*=w; im[:,(k+q)%S]*=w; a[(k+q)%S]=40; a[:,(k+q)%S]=40
    kay('zemin',np.dstack([np.clip(im,0,255),a]).astype(np.uint8))
# dovme bakir: doseli cekic izleri. RG egim, B cukur (0) - sirt (1)
def dovme(N=512,n=12):
    P=[]; q=np.random.RandomState(4)
    for i in range(n):
        for j in range(n): P.append(((i+.5+q.uniform(-.30,.30))/n*N,(j+.5+q.uniform(-.30,.30))/n*N))
    Y,X=np.mgrid[0:N,0:N].astype(np.float32); d1=np.full((N,N),1e9,np.float32); d2=d1.copy()
    for a,b in P: dx=(X-a+N/2)%N-N/2; dy=(Y-b+N/2)%N-N/2; d=dx*dx+dy*dy; k=d<d1; d2=np.where(k,d1,np.minimum(d2,d)); d1=np.where(k,d,d1)
    h=np.sqrt(d1)/(N/n); h=np.clip(h/.62,0,1)**2; h=gf(h,2.0,mode='wrap'); gy=(np.roll(h,-1,0)-np.roll(h,1,0))/2; gx=(np.roll(h,-1,1)-np.roll(h,1,1))/2; nx=np.clip(-gx*16,-1,1); ny=np.clip(gy*16,-1,1); im=np.dstack([h,ny*.5+.5,nx*.5+.5]); kay('dovme',(np.clip(im,0,1)*255+.5).astype(np.uint8))
# parcacik atlasi 4x4
PAR=('Nokta','Halka','Toz','Pirilti','Kagit','Yildiz','Altin','Damla','Kalp','Kup','Yaprak','Cizgi','Isik','Buhar','Kirik','Fistik')
def parca(G=128):
    N=G*4; o=np.zeros((N,N,4),np.float32); Y,X=np.mgrid[0:G,0:G]/(G-1)*2-1.; R=np.hypot(X,Y); BE=(1,1,1)
    def koy(i,rgb,a): y,x=(i//4)*G,(i%4)*G; o[y:y+G,x:x+G,:3]=np.broadcast_to(np.asarray(rgb,np.float32),(G,G,3)); o[y:y+G,x:x+G,3]=np.clip(a,0,1)
    def ciz(i,f):
        s,c=yuzey(G,G); c.translate(G/2,G/2); f(c); q=al(s,G,G).astype(np.float32)/255; y,x=(i//4)*G,(i%4)*G; a=q[...,3:]; o[y:y+G,x:x+G,:3]=np.where(a>1e-3,q[...,2::-1]/np.maximum(a,1e-3),1); o[y:y+G,x:x+G,3]=a[...,0]
    koy(0,BE,np.clip((.86-R)/.10,0,1)); koy(1,BE,np.exp(-((R-.74)/.10)**2)); q=gf(r.normal(size=(G,G)),6); q=(q-q.min())/(q.max()-q.min()); koy(2,BE,np.clip(1-R,0,1)**1.0*(.42+.9*q)); koy(3,BE,np.clip(np.exp(-np.abs(X*Y)*90)*np.clip(1-R,0,1)**.8*1.3,0,1)); koy(4,BE,np.clip((1-np.maximum(np.abs(X)/.62,np.abs(Y)/.40))*20,0,1))
    def yil(c):
        c.new_path()
        for i in range(10): a=i*math.pi/5-math.pi/2; q_=52 if i%2==0 else 24; c.line_to(q_*math.cos(a),q_*math.sin(a))
        c.close_path(); c.set_line_join(cairo.LINE_JOIN_ROUND); c.set_line_width(12); c.set_source_rgba(*hx('F2A51E')); c.stroke_preserve(); c.set_source_rgba(*hx('FFD75A')); c.fill()
    ciz(5,yil)
    def lale(c,o_,ren): c.save(); c.scale(o_,o_); c.set_source_rgba(*ren); c.move_to(0,14); c.curve_to(-12,10,-11,-6,-12,-16); c.curve_to(-8,-12,-5,-10,-3,-7); c.line_to(0,-20); c.line_to(3,-7); c.curve_to(5,-10,8,-12,12,-16); c.curve_to(11,-6,12,10,0,14); c.fill(); c.restore()
    def alt(c): c.arc(0,0,54,0,7); c.set_source_rgba(*hx('C98A1E')); c.fill(); c.arc(0,-3,50,0,7); c.set_source_rgba(*hx('FFCF4A')); c.fill(); c.arc(0,-3,38,0,7); c.set_line_width(5); c.set_source_rgba(*hx('E0A02A')); c.stroke(); lale(c,1.5,hx('E0A02A'))
    ciz(6,alt)
    def damla(c):
        c.move_to(0,-52); c.curve_to(14,-22,36,-4,36,18); c.arc(0,18,36,0,math.pi); c.curve_to(-36,-4,-14,-22,0,-52); g=cairo.RadialGradient(-10,10,4,0,18,44); g.add_color_stop_rgba(0,*hx('FFFFFF')); g.add_color_stop_rgba(.5,*hx('DDF3FF')); g.add_color_stop_rgba(1,*hx('9AD4F5')); c.set_source(g); c.fill()
    ciz(7,damla)
    def kalp(c): c.move_to(0,46); c.curve_to(-70,-2,-46,-58,0,-24); c.curve_to(46,-58,70,-2,0,46); c.set_source_rgba(1,1,1,1); c.fill()
    ciz(8,kalp)
    def kup(c):   # kup seker: uc yuz
        for P,ren in (([(0,-46),(42,-24),(0,-2),(-42,-24)],'FFFFFF'),([(-42,-24),(0,-2),(0,48),(-42,24)],'E9DDE0'),([(42,-24),(0,-2),(0,48),(42,24)],'D5C5CC')): c.new_path(); [c.line_to(*p) for p in P]; c.close_path(); c.set_source_rgba(*hx(ren)); c.fill_preserve(); c.set_line_width(5); c.set_line_join(cairo.LINE_JOIN_ROUND); c.stroke()
    ciz(9,kup)
    def yap(c): c.move_to(0,50); c.curve_to(-44,16,-30,-40,0,-50); c.curve_to(30,-40,44,16,0,50); c.set_source_rgba(1,1,1,1); c.fill(); c.set_line_width(3); c.set_source_rgba(.86,.80,.84,1); c.move_to(0,42); c.line_to(0,-26); c.stroke()
    ciz(10,yap); koy(11,BE,np.clip(1-np.abs(X)/.10,0,1)*np.clip(1-np.abs(Y),0,1)); koy(12,BE,np.clip(1-R,0,1)**2.2)
    b=gf(r.normal(size=(G,G)),9); b=(b-b.min())/(b.max()-b.min()); koy(13,BE,np.clip(1-R*1.02,0,1)**.8*(.30+.70*b))
    def kirik(c): c.new_path(); [c.line_to(*p) for p in ((-30,-44),(26,-34),(44,14),(4,46),(-40,16))]; c.close_path(); g=cairo.LinearGradient(-30,-44,30,46); g.add_color_stop_rgba(0,1,1,1,1); g.add_color_stop_rgba(1,.74,.74,.78,1); c.set_source(g); c.fill()
    ciz(14,kirik)
    def fis(c): c.save(); c.scale(1.5,1); c.arc(0,0,30,0,7); c.restore(); c.set_source_rgba(*hx('8FBF3A')); c.fill(); c.save(); c.scale(1.5,1); c.arc(-3,-8,17,0,7); c.restore(); c.set_source_rgba(*hx('C3E06C')); c.fill()
    ciz(15,fis); kay('parca',(np.clip(o[...,[2,1,0,3]],0,1)*255).astype(np.uint8))

# ---- tahta atlasi: 8x8 goz, 256 piksel; resim gozun ortasinda 216 piksel (kenar payi golge icin)
# ad: klasor/dosya  yukseklik parlaklik jole golge  [Rr det]
LISTE='''Pieces/lokum_gul .177 .85 1 .75
Pieces/lokum_fistik .177 .85 1 .75
Pieces/akide_limon .163 1.1 1 .75 40
Pieces/akide_nane .163 1.1 .6 .75
Pieces/cezerye .163 .85 .9 .75
Pieces/pismaniye .163 .15 .6 .75
Pieces/surahi .177 1.1 .7 .75
Pieces/paket .19 .40 .1 .8
Pieces/ozel_cizgi .116 .75 0 .85 26
Pieces/ozel_bomba .19 1.1 .1 .85
Pieces/ozel_kasik .116 1.1 0 .85 26
Pieces/halka 0 0 0 0
Pieces/isilti 0 0 0 0
Pieces/seker .109 .6 .5 .6
Board/hamur .15 .15 .4 .75
Board/yufka .13 .25 .4 .75
Board/baklava .13 .8 .6 .8
Board/bal .11 1.1 .9 .7
Board/kutu1 .15 .25 0 .85 34
Board/kutu2 .15 .45 0 .85 34
Board/kutu3 .15 .55 0 .85 34
Board/sandik1 .09 .40 0 .85
Board/sandik2 .09 .40 0 .85
Board/kumas0 .14 .25 .2 .8
Board/kumas1 .14 .25 .2 .8
Board/kumas2 .14 .25 .2 .8
Board/kumas3 .14 .25 .2 .8
Board/kumas4 .14 .25 .2 .8
Board/semaver .13 1.0 .1 .8
Board/semaver_kizgin .13 1.0 .3 .8
Board/degirmen .13 .8 .1 .8
Board/degirmen_catlak .13 .8 .1 .8
Board/cekirdek .12 .8 .1 .8
Board/kavanoz .10 1.2 .2 .5
Board/buhar .16 .1 .5 .45
Board/serbet .07 1.2 .9 .45
Board/serbet_ust .12 1.2 .9 .45 18
Board/ocak .06 .6 0 .35 14
Board/ocak_ust .12 .9 .1 .5 18
Board/bant .06 .45 0 .5 14
Board/bant_ok .05 .8 0 .6 14
Board/guvercin .12 .25 .1 .8
Board/guvercin_ucan .10 .25 .1 .6
Board/kapi_mavi .11 .6 .3 .7 26
Board/kapi_turuncu .11 .6 .3 .7 26
Board/secim .05 .6 .4 .0 14
Board/dolgu_mermer1 .20 .7 0 .9 24
Board/dolgu_mermer2 .20 .7 0 .9 24
Icons/el .14 .3 .1 .8 40'''.split('\n')
G=256; IC=216; PAY=(G-IC)//2
def kabart_(im,yuk,Rr=52.,det=.45,yum=2.4):
    a=im[...,3]/255.; f=im[...,:3].astype(np.float32); g=f.mean(-1)/255.; g=np.where(a>.02,g,g[a>.5].mean() if (a>.5).any() else .5); m=a>.5
    if not m.any(): m=a>.08
    d=np.minimum(edt(m),Rr)/Rr; h=np.sqrt(np.maximum(0,1-(1-d)**2)); h=gf(h,yum)*gf(m.astype(float),1.5); hp=gf(g,2.0)-gf(g,16); h=gf(h*(1+det*hp),1.0)
    gy,gx=np.gradient(gf(h*.22,1.6)); nx=-gx*IC*1.15; ny=gy*IC*1.15; s=np.sqrt(nx*nx+ny*ny+1); nx/=s; ny/=s; A=np.pad(a,60); A2=gf(A,9.)[60:-60,60:-60]; k=np.minimum(np.arange(G),G-1-np.arange(G)).astype(float); k=np.clip((k-4)/14,0,1); A2=A2*k[:,None]*k[None,:]
    return np.dstack([np.clip(h/1.3,0,1),ny*.5+.5,nx*.5+.5,np.clip(A2*1.05,0,1)])
def oku(yol):
    im=cv2.imread(RES+'Art/'+yol+'.png',-1); h0,w0=im.shape[:2]; q=max(h0,w0); Z=np.zeros((q,q,4),np.float32); Z[(q-h0)//2:(q-h0)//2+h0,(q-w0)//2:(q-w0)//2+w0]=im; Z[...,:3]*=Z[...,3:]/255; Z=cv2.resize(Z,(IC,IC),interpolation=cv2.INTER_AREA); return Z   # on carpilmis
def bulut():   # buhar obegi: ic ice yumusak kureler (kareler birbirine karisinca tek pamuk bulut olur)
    r=np.random.default_rng(11); y,x=np.mgrid[0:IC,0:IC].astype(np.float32)+.5; H=np.zeros((IC,IC),np.float32); m=IC/2
    for k in range(13):
        a=k*2.4; q=0 if k==0 else (34 if k<6 else 58); R=62 if k==0 else (r.uniform(44,54) if k<6 else r.uniform(30,40)); cx=m+q*np.cos(a); cy=m+q*np.sin(a); q2=np.sqrt(np.maximum(0,R*R-(x-cx)**2-(y-cy)**2)); H=np.maximum(H,q2*(1.12 if k==0 else 1.06 if k<6 else 1))
    a=gf(np.clip(H/16,0,1),2.2); h=gf(H,2.6); gy,gx=np.gradient(h); n=np.sqrt(gx*gx+gy*gy+1); d=np.clip((gx*.45+gy*.62+.65)/n,0,1); d=np.clip(.30+.78*d,0,1); ust=np.array([252,250,255.]); alt=np.array([214,196,226.])   # BGR: beyaz -> soluk lila
    c=alt+(ust-alt)*gf(d,1.2)[...,None]; return np.dstack([c*a[...,None],a*255]).astype(np.float32)
def tasir(o):   # saydam yerlerin rengini komsudan doldur (mipmap kenari kararmasin)
    a=o[...,3:]/255; rgb=o[...,:3]/np.maximum(a,1e-3); m=(o[...,3]>12)
    if not m.any(): return np.dstack([np.full((G,G,3),255.),o[...,3]])
    _,(iy,ix)=edt(~m,return_indices=True); return np.dstack([rgb[iy,ix],o[...,3]])
def atlas():
    A=np.zeros((2048,2048,4),np.float32); B=np.zeros((1024,1024,4),np.float32); B[...,:]=(0,.5,.5,0); ad=[]; veri=[]
    def yerles(i,Z,yuk,Rr,det):
        o=np.zeros((G,G,4),np.float32); o[PAY:PAY+IC,PAY:PAY+IC]=Z; y,x=(i//8)*G,(i%8)*G; kb=kabart_(np.dstack([o[...,:3]/np.maximum(o[...,3:]/255,1e-3),o[...,3]]),yuk,Rr,det); A[y:y+G,x:x+G]=tasir(o); y//=2;x//=2; B[y:y+G//2,x:x+G//2]=np.dstack([cv2.resize(kb[...,k].astype(np.float32),(G//2,G//2),interpolation=cv2.INTER_AREA) for k in range(4)])
    for i,l in enumerate(LISTE):
        p=l.split(); v=[float(q) for q in p[1:]]; yerles(i,bulut() if p[0]=='Board/buhar' else oku(p[0]),v[0],v[4] if len(v)>4 else 52.,v[5] if len(v)>5 else .45); ad.append(p[0].split('/')[1]); veri.append(v[:4])
    f=ImageFont.truetype(RES+'Fonts/Sansita-ExtraBold.ttf',190)
    for n in range(10):   # semaver sayaci
        im=Image.new('RGBA',(IC,IC),(0,0,0,0)); d=ImageDraw.Draw(im); d.text((IC/2,IC/2),str(n),font=f,fill=(255,250,238,255),anchor='mm',stroke_width=15,stroke_fill=(110,30,22,255)); Z=np.array(im).astype(np.float32)[...,[2,1,0,3]]; Z[...,:3]*=Z[...,3:]/255; yerles(len(ad),Z,.08,14.,.2); ad.append('rakam'+str(n)); veri.append([.08,.5,0,.6])
    A=np.clip(A+.5,0,255).astype(np.uint8); kay('atlas',A[:,:,:]); kay('kabart',(np.clip(B,0,1)*255+.5).astype(np.uint8)); fl=lambda q:('%.2f'%q).rstrip('0').rstrip('.')+'f'
    open(os.path.join(K,'..','..','LokumUstasi/Assets/LokumUstasi/Scripts/Gor/LUAtlas.cs'),'w').write('''using System.Collections.Generic;
using UnityEngine;

// URETILDI: Araclar/art3/lk_doku.py atlas. Elle duzenleme.
// Tahtadaki resimlerin atlastaki gozu (Resources/Doku/atlas + kabart, 8x8) ve gorunus ayari: yukseklik, parlaklik, jole, golge
public static class LUAtlas
{
    public const float Pay = %s;   // resim gozun ortasinda: cizilen kare bu kadar buyuk olur
    public static readonly string[] Ad = { %s };
    public static readonly Vector4[] Ayar = { %s };
    static Dictionary<string, int> no; static readonly Dictionary<Sprite, int> cep = new Dictionary<Sprite, int>();
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Sifirla() { no = null; cep.Clear(); }
    public static int Goz(string ad) { if (no == null) { no = new Dictionary<string, int>(); for (int i = 0; i < Ad.Length; i++) no[Ad[i]] = i; } return no.TryGetValue(ad, out int k) ? k : -1; }
    public static int Goz(Sprite s) { if (s == null) return -1; if (cep.TryGetValue(s, out int k)) return k; k = s.texture != null ? Goz(s.texture.name) : -1; if (k < 0) Debug.LogWarning("Lokum Ustasi: atlasta yok: " + s.name); return cep[s] = k; }
}
'''%(fl(G/IC+.0001),', '.join('"%s"'%a for a in ad),', '.join('new Vector4(%s)'%', '.join(fl(q) for q in v) for v in veri))); print(len(ad),'goz')
if __name__=='__main__':
    os.makedirs(os.path.join(K,'..','..','LokumUstasi/Assets/LokumUstasi/Scripts/Gor'),exist_ok=True)
    for a in (sys.argv[1:] or ['gurultu','ortam','zemin','dovme','parca','atlas']): globals()[a]()
