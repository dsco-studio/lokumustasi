# Bolum haritasi (ElevenLabs cizimleri): ArtAI/ham/harita/ -> Resources/Art/Harita/
# Proje kokunden: python3 ArtAI/harita.py     Durak noktalarini LUMap.cs icin yazdirir.
from PIL import Image, ImageDraw, ImageFilter
import numpy as np, cv2, os, sys
O='LokumUstasi/Assets/LokumUstasi/Resources/Art/Harita/'; os.makedirs(O,exist_ok=True); S='ArtAI/ham/harita/'
W,H=1080,1912            # arayuz birimi; doku 1156x2047
TW,TH=1156,2047; FADE=70  # bolgelerin ust uste bindigi pay (alt kenar yumusar)
# yol ekseni (1080 genislikte, alttan yukari): ilk ve son nokta kenarlarda
ROAD={1:[(640,1912),(585,1790),(440,1685),(300,1600),(245,1495),(325,1370),(510,1295),(690,1222),(785,1095),(735,970),(590,897),(415,835),(288,712),(362,588),(535,528),(695,462),(792,372),(755,275),(615,195),(490,115),(545,25),(575,0)],
2:[(415,1912),(433,1800),(497,1700),(667,1600),(840,1500),(890,1400),(880,1300),(813,1205),(667,1133),(480,1070),(307,1000),(293,920),(333,853),(453,787),(600,733),(747,680),(807,613),(807,533),(753,467),(613,413),(427,360),(320,307),(296,240),(353,173),(447,120),(533,60),(553,0)],
3:[(504,1912),(496,1800),(540,1700),(667,1600),(760,1500),(790,1400),(773,1300),(700,1213),(533,1133),(420,1067),(340,1000),(333,920),(373,853),(500,787),(653,727),(753,667),(793,587),(753,507),(633,447),(433,387),(313,320),(320,253),(400,187),(513,127),(587,60),(573,0)],
4:[(520,1912),(517,1800),(507,1700),(453,1600),(404,1500),(416,1400),(487,1333),(653,1273),(787,1293),(880,1233),(893,1160),(867,1067),(800,987),(715,915),(600,889),(440,909),(325,893),(245,845),(207,760),(222,680),(307,627),(440,607),(600,637),(747,630),(833,573),(822,505),(747,445),(613,433),(467,441),(320,420),(242,367),(240,307),(300,247),(413,193),(507,133),(553,67),(560,0)],
5:[(593,1912),(587,1800),(540,1700),(440,1600),(317,1500),(290,1400),(347,1307),(500,1240),(693,1173),(800,1107),(827,1027),(793,947),(680,880),(540,827),(424,760),(436,707),(533,653),(673,600),(711,533),(673,467),(587,400),(480,333),(447,267),(480,213),(567,173),(627,150)],
6:[(393,1912),(447,1800),(587,1700),(760,1600),(820,1500),(807,1413),(693,1347),(533,1293),(333,1227),(333,1160),(440,1107),(653,1053),(800,987),(833,907),(813,827),(707,760),(533,700),(307,640),(213,573),(193,493),(227,413),(347,333),(467,267),(527,187),(540,107),(507,0)],
7:[(513,1912),(491,1800),(413,1700),(300,1600),(247,1500),(280,1400),(427,1320),(620,1253),(713,1187),(720,1107),(667,1027),(560,960),(407,893),(371,813),(433,747),(593,680),(707,613),(696,533),(600,467),(453,400),(353,327),(387,253),(513,193),(624,127),(633,60),(607,0)],
8:[(327,1912),(360,1800),(467,1700),(653,1600),(773,1500),(824,1400),(807,1307),(713,1227),(547,1160),(400,1093),(331,1013),(353,933),(467,867),(640,800),(760,733),(780,667),(720,593),(587,533),(400,467),(273,400),(260,320),(333,247),(473,187),(580,120),(597,60),(576,0)]}
# Resmin kullanilan satirlari: yolun DIK gectigi yerden kesilir (egik uc birlesmez)
CUT={1:(100,1912),2:(45,1912),3:(75,1850),4:(65,1830),5:(233,1912),6:(90,1912),7:(70,1912),8:(60,1912)}
# ek_olc.py paftalarindan okunan kaldirim DIS kenarlari: (satir, sol, sag), ham birim
KT={1:[(100,406,562),(150,415,584)],2:[(45,472,617),(100,462,620)],3:[(75,498,676),(130,486,672)],4:[(65,505,650),(120,492,640)],
    5:[(233,394,523),(242,392,520),(288,384,509)],6:[(90,455,626),(150,448,627)],7:[(70,558,711),(120,548,706)],8:[(60,522,680),(120,505,672)]}
KB={1:[(1800,488,742),(1850,502,766),(1900,518,787),(1912,522,792)],2:[(1800,296,588),(1850,272,569),(1900,264,559),(1912,262,557)],
    3:[(1750,352,657),(1800,341,641),(1850,338,644)],4:[(1750,420,630),(1800,413,643),(1830,404,643)],
    5:[(1809,468,704),(1855,476,718),(1901,481,731),(1912,482,734)],6:[(1800,275,568),(1850,255,537),(1900,242,521),(1912,239,517)],
    7:[(1800,387,609),(1850,399,620),(1900,403,626),(1912,404,627)],8:[(1800,218,472),(1850,204,452),(1900,191,440),(1912,188,437)]}
ROADW=200; mid_=lambda k:(k[1]+k[2])/2
JT={n:(mid_(KT[n][0])+mid_(KB[n%8+1][-1]))/2 for n in ROAD}; JT[8]=540   # 8'den sonra tur degisir (resimler aynalanir): tam orta
JB={n%8+1:JT[n] for n in ROAD}
def cr(a,b,c,d,t): return [.5*(2*b[j]+(c[j]-a[j])*t+(2*a[j]-5*b[j]+4*c[j]-d[j])*t*t+(3*b[j]-a[j]-3*c[j]+d[j])*t**3) for j in(0,1)]
def curve(P):
    P=[P[0]]+P+[P[-1]]; return np.array([cr(*P[i:i+4],q/60) for i in range(len(P)-3) for q in range(60)]+[P[-1]])
sm=lambda t:(lambda u:u*u*(3-2*u))(np.clip(t,0,1))
yy=np.arange(TH)*H/TH; X=np.arange(TW)*W/TW; ZONE=FADE+12; BL=int(os.environ.get("BL",105)); TP=int(os.environ.get("TP",300))
pics,maps={},{}
for n,P in ROAD.items():
    im=cv2.imread(S+f'bolge{n}.png'); ih,iw=im.shape[:2]; kx=iw/W; ky=ih/H; t0,t1=CUT[n]; vs=(t1-t0)/H; raw=t0+yy*vs
    C=curve(P)[::-1]; ok=np.r_[True,np.diff(np.maximum.accumulate(C[:,1]))>0]; C=C[ok]          # satira gore yol ortasi (uclarda tek degerli)
    cen=np.interp(raw,C[:,1],C[:,0]); wid=np.full(TH,190.)
    def edge(K,top):
        K=np.array(K,float); z=ZONE*vs; lim=(t0+z) if top else (t1-z); m=(raw<=lim) if top else (raw>=lim)
        c=np.interp(raw,K[:,0],(K[:,1]+K[:,2])/2); w=np.interp(raw,K[:,0],K[:,2]-K[:,1]); k=np.argmin(abs(raw-lim)); d=c[k]-cen[k]
        far=abs(raw-lim)/vs; cc=np.where(m,c,cen+d*(1-sm(far/350))); return m,cc,w,k
    mt,ct,wt,kt=edge(KT[n],True); mb,cb,wb,kb=edge(KB[n],False); top=yy<H/2
    c=np.where(top,ct,cb); w=np.where(top,wt[0]*0+np.interp(yy,[0,ZONE,H],[wt[0],wt[kt],wt[kt]]),np.interp(yy,[0,H-ZONE,H],[wb[kb],wb[kb],wb[-1]])); w=np.where(mt,wt,np.where(mb,wb,w))
    # Yol seridi birebir oturtulur; binalar yalniz cok hafif ve yavas kayar (egrilmesin)
    e=np.where(top,yy,H-yy); J=np.where(top,JT[n],JB[n]); c0=np.where(top,ct[kt],cb[kb]); zr=1/(1+np.abs(c0-J).max()/W)
    G=(c0-(540+(J-540)*zr))*(1-sm((e-100)/850))              # butun satirin hafif kaymasi
    Cd=J+(540+(c-G-540)/zr-J)*sm((e-ZONE)/BL)               # hedefte yol ortasi: uc kisimda dumduz
    f=w/ROADW+(zr-w/ROADW)*sm((e-ZONE)/240)                  # kaynak/hedef genislik
    wl=1-sm((e-420)/300); R0=ROADW/2+6
    B=540+(X[None,:]-540)*zr+G[:,None]; u=X[None,:]-Cd[:,None]; uc=np.clip(u,-R0,R0)
    A=c[:,None]+uc*f[:,None]-(540+(Cd[:,None]+uc-540)*zr+G[:,None])
    gx=B+A*wl[:,None]*(1-sm((np.abs(u)-R0)/TP)); gx=np.maximum.accumulate(gx,1)
    mx=(gx*kx).astype(np.float32); my=np.repeat((raw*ky)[:,None],TW,1).astype(np.float32); cds=Cd
    pics[n]=cv2.remap(cv2.GaussianBlur(im,(0,0),.55),mx,my,cv2.INTER_CUBIC,borderMode=cv2.BORDER_REFLECT_101)
    maps[n]=(gx+np.arange(TW)*1e-6,t0,vs,cds)
# renk/isik: iki komsu yolun ortalama ve kontrasti ek yerinde ayni olsun, iceri dogru sonup gitsin
def stat(im,J,top):
    z=int(ZONE*TH/H); x0,x1=[int((J+q)*TW/W) for q in(-70,70)]; r=im[:z,x0:x1] if top else im[-z:,x0:x1]; r=r.reshape(-1,3).astype(np.float32); return r.mean(0),r.std(0)
for n in ROAD:
    m=n%8+1; (a1,s1),(a2,s2)=stat(pics[n],JT[n],True),stat(pics[m],JB[m],False); A,SD=(a1+a2)/2,(s1+s2)/2
    for q,aa,ss,top in((n,a1,s1,True),(m,a2,s2,False)):
        im=pics[q].astype(np.float32); e=(yy if top else H-yy); u=np.abs(X[None,:]-maps[q][3][:,None])
        k=((1-sm(e/420))[:,None]*(1-sm((u-ROADW/2)/160)))[...,None].astype(np.float32)        # yol seridi: tam esitleme
        k2=((1-sm(e/300))[:,None]*.35)[...,None].astype(np.float32)                           # cevre: yalniz hafif ton
        g=np.clip(SD/ss,.8,1.25).astype(np.float32); tone=im+np.clip(A-aa,-30,30)*k2; pics[q]=np.clip(tone+k*((im-aa)*g+A-tone),0,255).astype(np.uint8)
out=[]
for n,P in ROAD.items():
    gx,t0,vs,_=maps[n]
    def f(p):
        d=(p[1]-t0)/vs; i=int(np.clip(d*TH/H,0,TH-1)); return (float(np.interp(p[0],gx[i],X)),d)
    C=np.array([f(p) for p in curve(P) if CUT[n][0]+40*vs<p[1]<CUT[n][1]-40*vs]); C=np.r_[[(JB[n],H),(JB[n],H-60)],C[C[:,1]<H-75],[(JT[n],0)]]
    C=np.r_[C[(C[:,1]>75)|(np.arange(len(C))==len(C)-1)]]; C=np.r_[C[:-1],[(JT[n],60),(JT[n],0)]]
    a=np.full((TH,TW),255,np.uint8); fh=int(FADE*TW/W); a[-fh:]=(255*(1-sm(np.arange(fh)/fh)))[:,None]
    cv2.imwrite(O+f'bolge{n-1}.png',np.dstack([pics[n],a]))
    d=np.r_[0,np.cumsum(np.hypot(*np.diff(C,axis=0).T))]; L=d[-1]
    at=lambda s:(float(np.interp(s,d,C[:,0])),float(np.interp(s,d,C[:,1])))
    nodes=[at(150+(L-150-190)*i/11) for i in range(12)]; path=[at(L*i/90) for i in range(91)]
    out.append((n,L,nodes,path)); print('bolge',n,'uzunluk',round(L),'uclar',round(JB[n]),round(JT[n]))
open(O+'yol.txt','w').write('\n'.join(' '.join(f'{x:.0f},{y2:.0f}' for x,y2 in o[3]) for o in out))
# ---- aynalanan turlarda "Lokum Ustasi" tabelasi ters okunmasin: yazi, tabelanin icinde kendi ekseninde cevrilir (LUMap.cs SignRect) ----
im=cv2.imread(O+'bolge0.png')[...,:3]; Q=np.float32([(192,505),(640,388),(648,458),(202,588)])/3+np.float32([330,60])
M=cv2.getPerspectiveTransform(Q[[1,0,3,2]],Q); wp=cv2.warpPerspective(im,M,(TW,TH),flags=cv2.INTER_CUBIC,borderMode=cv2.BORDER_REFLECT_101)
m=np.zeros((TH,TW),np.uint8); cv2.fillConvexPoly(m,Q.round().astype(np.int32),255); m=cv2.GaussianBlur(cv2.erode(m,np.ones((3,3),np.uint8)),(0,0),1.6)
x0,y0=(Q.min(0)-5).astype(int); x1,y1=(Q.max(0)+5).astype(int); cv2.imwrite(O+'tabela_ayna.png',np.dstack([wp,m])[y0:y1,x0:x1]); print('tabela_ayna',x0,y0,x1,y1)
z=im.astype(np.float32)*(1-m[...,None]/255.)+wp*(m[...,None]/255.); cv2.imwrite('LokumUstasi/Build/pafta/tabela.jpg',cv2.resize(z[60:360,330:800].astype(np.uint8)[:,::-1],None,fx=2,fy=2))
# ---- durak seti: macenta zemin ----
d=cv2.imread(S+'durak.png'); hsv=cv2.cvtColor(d,cv2.COLOR_BGR2HSV_FULL).astype(np.int32); hh=hsv[...,0]*360//256
bg=((hh>306)&(hh<339)&(hsv[...,1]>120)&(hsv[...,2]>70)).astype(np.uint8)
m=np.zeros((d.shape[0]+2,d.shape[1]+2),np.uint8); fl=bg.copy()
for p in[(2,2),(d.shape[1]-3,2),(2,d.shape[0]-3),(d.shape[1]-3,d.shape[0]-3)]: cv2.floodFill(fl,m,p,2)
obj=(fl!=2).astype(np.uint8)
# kilidin kulpunun ici de zemin
nn,lb,st,_=cv2.connectedComponentsWithStats(((fl==1)).astype(np.uint8)); 
for i in range(1,nn):
    if st[i,4]>6000: obj[lb==i]=0
obj=cv2.morphologyEx(obj,cv2.MORPH_OPEN,np.ones((5,5),np.uint8))
nn,lb,st,ct=cv2.connectedComponentsWithStats(obj); big=sorted(range(1,nn),key=lambda i:-st[i,4])[:6]
cx=lambda i:(st[i,0]+st[i,2]/2,st[i,1]+st[i,3]/2); big.sort(key=lambda i:(cx(i)[1]>d.shape[0]/2,cx(i)[0]))
for i,name,w in zip(big,['durak_gecti','durak_simdi','durak_kilitli','durak_zor','sandik','kilit'],[300,400,300,300,380,300]):
    om=(lb==i).astype(np.uint8)
    if name in('durak_simdi','durak_zor'):     # parlama/alev cevresindeki pembe haleyi at: yalniz altin-mercan govde
        g=((hh<62)&(hh>(18 if name=='durak_simdi' else 14))&(hsv[...,1]>60)&(hsv[...,2]>120)).astype(np.uint8)*om
        c0=cv2.morphologyEx(g,cv2.MORPH_OPEN,cv2.getStructuringElement(cv2.MORPH_ELLIPSE,(7,7)))
        n3,l3,s3,_=cv2.connectedComponentsWithStats(cv2.morphologyEx(c0,cv2.MORPH_CLOSE,np.ones((15,15),np.uint8))); c0=(l3==1+np.argmax(s3[1:,4])).astype(np.uint8)
        yy0,xx0=np.nonzero(c0); rim=c0.copy()
        if name=='durak_simdi':
            hull=cv2.convexHull(np.stack([xx0,yy0],1).astype(np.int32)); rim[:]=0; cv2.fillPoly(rim,[hull],1)
        else: 
            cs,_=cv2.findContours(c0,cv2.RETR_EXTERNAL,cv2.CHAIN_APPROX_NONE); cv2.drawContours(rim,cs,-1,1,-1)
        if name=='durak_zor':                  # govde: ayni boydaki turkuaz duragin kalibi; alevler eklenir
            g0=(lb==big[0]).astype(np.uint8); x0,y0,w0,h0=st[big[0],:4]; x1,y1,w1,h1=st[i,:4]; ys,xs=np.nonzero(g0)
            xs=(xs-x0)*w1/w0+x1; ys=ys-(y0+h0)+(y1+h1); body=np.zeros_like(rim); hu=cv2.convexHull(np.stack([xs,ys],1).astype(np.int32)); cv2.fillPoly(body,[hu],1); rim=((rim|body)>0).astype(np.uint8)
        om=rim
    al=om*255; al=cv2.erode(al,np.ones((5,5),np.uint8)); al=cv2.GaussianBlur(al,(0,0),1.6)
    c=d.astype(np.float32).copy()
    edge=cv2.dilate(255-al,np.ones((13,13),np.uint8))>20   # kenarda macenta yansimasini al
    spill=np.clip(np.minimum(c[...,0],c[...,2])-c[...,1]-12,0,None)*edge; c[...,0]-=spill*.8; c[...,2]-=spill*.45
    x,yy,ww,h2=st[i,:4]; p=6; sl=np.s_[max(0,yy-p):yy+h2+p,max(0,x-p):x+ww+p]
    r=Image.fromarray(np.dstack([c[...,2],c[...,1],c[...,0],al]).clip(0,255).astype(np.uint8)[sl]); r=r.resize((w,round(r.height*w/r.width)),Image.LANCZOS); r.save(O+name+'.png'); print(name,r.size)
# ---- bulutlar ----
b=Image.open(S+'bulut.png'); w2,h2=b.size; q=[(0,0),(1,0),(0,1),(1,1)]
A=np.asarray(b.getchannel('A')); nn,lb,st,_=cv2.connectedComponentsWithStats((A>12).astype(np.uint8)); big=sorted(range(1,nn),key=lambda i:-st[i,4])[:4]; big.sort(key=lambda i:(st[i,1]+st[i,3]/2>h2*.48,st[i,0]))
for j,i in enumerate(big):
    x,yy,ww,hh2=st[i,:4]; k=cv2.dilate((lb==i).astype(np.uint8),np.ones((9,9),np.uint8)); z=np.asarray(b).copy(); z[...,3]=z[...,3]*k
    c=Image.fromarray(z).crop((x,yy,x+ww,yy+hh2)); c=c.resize((900,round(c.height*900/c.width)),Image.LANCZOS); z=np.asarray(c).astype(np.float32).copy(); z[...,:3]=z[...,:3]*.72+np.array([255,247,240])*.28; c=Image.fromarray(z.astype(np.uint8)); c.save(O+f'bulut{j}.png'); print('bulut',j,c.size)
# onizleme: butun harita tek parca + ek yerleri
D=Image.open(O+'durak_gecti.png'); STEP=H-FADE; TOT=STEP*8+FADE; big_=Image.new('RGB',(W,TOT))
for n,L,nodes,path in out:
    r=Image.open(O+f'bolge{n-1}.png').resize((W,H),Image.LANCZOS); y0=TOT-H-(n-1)*STEP; big_.paste(r,(0,y0),r)
    for x,yy2 in nodes: e=D.resize((148,round(148*D.height/D.width))); big_.paste(e,(round(x-74),round(y0+yy2-e.height/2)),e)
s=big_.resize((270,TOT//4),Image.LANCZOS); h4=s.height//4+1; pv=Image.new('RGB',(4*276,h4),'white')
for c in range(4): pv.paste(s.crop((0,s.height-(c+1)*h4,270,s.height-c*h4)),(c*276,0))
pv.save('LokumUstasi/Build/pafta/harita_tum.jpg',quality=90)
pv=Image.new('RGB',(4*460,2*460),'white')
for n in range(1,9):
    if n<8: y=TOT-n*STEP-FADE//2; cx=round(JT[n]); r=big_.crop((cx-280,y-280,cx+280,y+280))
    else:
        u=Image.open(O+'bolge7.png').resize((W,H),Image.LANCZOS); v=Image.open(O+'bolge0.png').resize((W,H),Image.LANCZOS).transpose(Image.FLIP_LEFT_RIGHT); r=Image.new('RGB',(W,H*2)); r.paste(u,(0,H-FADE+0),u); r.paste(v,(0,0),v); r=r.crop((260,H-FADE//2-280,820,H-FADE//2+280))
    pv.paste(r.resize((452,452),Image.LANCZOS),(((n-1)%4)*460,((n-1)//4)*460))
pv.save('LokumUstasi/Build/pafta/harita_ek.jpg',quality=93)
