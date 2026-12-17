# Hamam buhari karosu: bulut cizimini kareyi TAM kapatacak sekilde doldurur (alttaki tas hic gorunmesin).
# ham/engel/engel_b.png -> verilen klasor/buhar.png      python3 ArtAI/buhar.py <cikti klasoru>
import cv2, numpy as np, sys
im=cv2.imread('ArtAI/ham/engel/engel_b.png',-1).astype(np.float32); h,w=im.shape[:2]; c=im[h//3:2*h//3,w//4:w//2]
a=c[...,3]>200; ys,xs=np.nonzero(a); c=c[ys.min()-20:ys.max()+20,xs.min()-20:xs.max()+20]; c[...,:3]*=c[...,3:]/255
S=320; out=np.zeros((S,S,4),np.float32)
def put(size,cx,cy,rot=0,flip=False):
    s=cv2.resize(c[:,::-1] if flip else c,(size,size),interpolation=cv2.INTER_AREA); s=cv2.warpAffine(s,cv2.getRotationMatrix2D((size/2,size/2),rot,1),(size,size))
    x,y=int(cx-size/2),int(cy-size/2); x0,y0=max(0,x),max(0,y); x1,y1=min(S,x+size),min(S,y+size); s=s[y0-y:y1-y,x0-x:x1-x]
    out[y0:y1,x0:x1]=out[y0:y1,x0:x1]*(1-s[...,3:]/255)+s
# opak taban: yuvarlak koseli kare, bulut rengi
b=np.zeros((S,S),np.float32); cv2.rectangle(b,(42,42),(S-42,S-42),1,-1); b=cv2.GaussianBlur(cv2.dilate(b,cv2.getStructuringElement(cv2.MORPH_ELLIPSE,(41,41))),(0,0),3)
yy=np.linspace(0,1,S)[:,None]; base=np.dstack([np.broadcast_to(v0*(1-yy)+v1*yy,(S,S)) for v0,v1 in ((250,226),(246,216),(243,208))]); out[...,:3]=base*b[...,None]; out[...,3]=b*255
for x,y,r,f in ((92,92,0,0),(228,92,0,1),(92,228,20,0),(228,228,-20,1)): put(176,x,y,r,f)
put(236,160,158,0,False)
al=out[...,3:]; z=out.copy(); z[...,:3]=np.where(al>0,out[...,:3]*255/np.maximum(al,1),0); z=cv2.resize(z,(256,256),interpolation=cv2.INTER_AREA).clip(0,255).astype(np.uint8); cv2.imwrite(sys.argv[1]+'/buhar.png',z)
m=z[...,3]; k=int(256*(1-1/1.25)/2); print('ortadaki karede en dusuk opaklik', m[k:256-k,k:256-k].min())
