# Yeni engeller ve oynanmayan kare dolgulari: ArtAI/ham/engel/engel_a.png (beyaz zemin), engel_b.png (saydam), 4x3 izgara
# -> Resources/Art/Board/*.png      Proje kokunden: python3 ArtAI/engel.py
import cv2, numpy as np
O='LokumUstasi/Assets/LokumUstasi/Resources/Art/Board/'
def load(n):
    im=cv2.imread(f'ArtAI/ham/engel/engel_{n}.png',cv2.IMREAD_UNCHANGED).astype(np.float32)
    if im.shape[2]==3: im=np.dstack([im,np.full(im.shape[:2],255,np.float32)])
    return im
A=load('a'); B=load('b')
# a: beyaz zemini sil. kenardan ulasilan parlak bolge zemin; parlakliga gore yumusak saydamlik
rgb=A[...,:3]*(A[...,3:]/255)+255*(1-A[...,3:]/255); mn=rgb.min(2); sat=rgb.max(2)-mn
h,w=mn.shape; cand=((mn>232)&(sat<14)).astype(np.uint8); m=np.zeros((h+2,w+2),np.uint8); f=cand.copy()
for x in range(0,w,40):
    for y in (0,h-1):
        if f[y,x]==1: cv2.floodFill(f,m,(x,y),2)
bg=(f==2); soft=(sat<26)&(cv2.dilate(bg.astype(np.uint8),np.ones((61,61),np.uint8))>0)
al=np.ones((h,w),np.float32); al[bg]=0
edge=cv2.dilate(bg.astype(np.uint8),np.ones((5,5),np.uint8))>0; al=np.where(edge&~bg,np.clip((250-mn)/60,0,1),al)
def steam(al,box):   # kizgin semaverin buhari: gri ton -> yari saydam
    y0,y1,x0,x1=box; s=np.zeros_like(al,bool); s[y0:y1,x0:x1]=True; s&=soft; return np.where(s&~bg,np.clip((252-mn)/70,0,1),al)
al=steam(al,(60,600,1720,2230)); al=np.where(bg,0,al)
col=np.where(al[...,None]>.02,(rgb-255*(1-al[...,None]))/np.maximum(al[...,None],.02),255).clip(0,255); A=np.dstack([col,al*255])
RA=[0,610,1116,h]   # a sayfasinda satir sinirlari esit degil
def cell(im,c,r): y0,y1=(RA[r],RA[r+1]) if im is A else (r*h//3,(r+1)*h//3); return im[y0:y1,c*w//4:(c+1)*w//4].copy()
def save(name,p,size=256,pad=.02,stretch=False,keep=None):
    a=p[...,3]>24; n,lb,st,_=cv2.connectedComponentsWithStats(a.astype(np.uint8)); mainc=1+np.argmax(st[1:,4])
    if keep is None: keep=.004
    ok=np.zeros(n,bool); ok[1:]=st[1:,4]>=st[mainc,4]*keep; p[...,3]*=ok[lb]|(p[...,3]<=24)
    ys,xs=np.nonzero(ok[lb]); p=p[ys.min():ys.max()+1,xs.min():xs.max()+1]; q=p.copy(); q[...,:3]*=q[...,3:]/255
    in_=int(size*(1-2*pad)); H,W=q.shape[:2]
    if stretch: nw=nh=in_
    else: k=in_/max(H,W); nw,nh=max(1,round(W*k)),max(1,round(H*k))
    q=cv2.resize(q,(nw,nh),interpolation=cv2.INTER_AREA); c=np.zeros((size,size,4),np.float32); y=(size-nh)//2; x=(size-nw)//2; c[y:y+nh,x:x+nw]=q
    a=c[...,3:]; c[...,:3]=np.where(a>0,c[...,:3]*255/np.maximum(a,1),0); cv2.imwrite(O+name+'.png',c.clip(0,255).round().astype(np.uint8))
for n,c,r in [('sandik2',0,0),('sandik1',1,0),('semaver',2,0),('semaver_kizgin',3,0),('guvercin',0,1),('guvercin_ucan',1,1),('degirmen',2,1),('degirmen_catlak',3,1),('cekirdek',0,2),('kapi_mavi',1,2),('kapi_turuncu',2,2)]: save(n,cell(A,c,r),keep=.002)
for n,c,r in [('kumas0',0,0),('kumas1',1,0),('kumas2',2,0),('kumas3',3,0),('kumas4',0,1)]: save(n,cell(B,c,r))
# buhar karosu ayri: ArtAI/buhar.py
save('bant',cell(B,2,1),pad=0,stretch=True); save('dolgu_mermer1',cell(B,0,2),pad=0,stretch=True); save('dolgu_mermer2',cell(B,1,2),pad=0,stretch=True)
# altin ok: banttan ayikla
b=cell(B,2,1); H,W=b.shape[:2]; hsv=cv2.cvtColor(b[...,:3].astype(np.uint8),cv2.COLOR_BGR2HSV); g=((hsv[...,2]>135)&(hsv[...,0]>12)&(hsv[...,0]<34)&(hsv[...,1]>70)).astype(np.uint8)
g=cv2.morphologyEx(g,cv2.MORPH_CLOSE,np.ones((13,13),np.uint8)); n,lb,st,ct=cv2.connectedComponentsWithStats(g); i=min((k for k in range(1,n) if st[k,4]>1500),key=lambda k:abs(ct[k][0]-W/2)+abs(ct[k][1]-H/2))
k=cv2.morphologyEx((lb==i).astype(np.uint8),cv2.MORPH_CLOSE,np.ones((25,25),np.uint8)); b[...,3]*=cv2.GaussianBlur(k.astype(np.float32),(0,0),1.2); save('bant_ok',b,128)
import glob
names=['sandik2','sandik1','semaver','semaver_kizgin','guvercin','guvercin_ucan','degirmen','degirmen_catlak','cekirdek','kapi_mavi','kapi_turuncu','kumas0','kumas1','kumas2','kumas3','kumas4','buhar','bant','bant_ok','dolgu_mermer1','dolgu_mermer2']
o=np.zeros((4*180,6*180,3),np.float32)+np.array([90,45,40],np.float32)
for j,nn in enumerate(names):
    s=cv2.resize(cv2.imread(O+nn+'.png',-1).astype(np.float32),(170,170),interpolation=cv2.INTER_AREA); y,x=j//6*180+5,j%6*180+5; a=s[...,3:]/255; o[y:y+170,x:x+170]=o[y:y+170,x:x+170]*(1-a)+s[...,:3]*a
cv2.imwrite('LokumUstasi/Build/pafta/engel_hepsi.jpg',o.astype(np.uint8))
