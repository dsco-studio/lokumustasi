# Bolum sonu gorselleri: ArtAI/ham/sonuc/*.png -> Resources/Art/Sonuc     python3 ArtAI/sonuc.py
import cv2, numpy as np
H='ArtAI/ham/sonuc/'; O='LokumUstasi/Assets/LokumUstasi/Resources/Art/Sonuc/'
def kes(ad,n,adlar,boy):
    im=cv2.imread(H+ad,cv2.IMREAD_UNCHANGED); print(ad,im.shape,'kose alfa',im[5,5,3])
    nn,lb,st,_=cv2.connectedComponentsWithStats((im[...,3]>40).astype(np.uint8))
    return im,nn,lb,st
def yaz(p,ad,boy):
    p=p.astype(np.float32)/255; p[...,:3]*=p[...,3:]; s=boy/max(p.shape[:2]); p=cv2.resize(p,None,fx=s,fy=s,interpolation=cv2.INTER_AREA)
    a=p[...,3:]; p[...,:3]=np.where(a>0,p[...,:3]/np.maximum(a,1e-4),0); cv2.imwrite(O+ad+'.png',(p*255).clip(0,255).round().astype(np.uint8)); print(ad,p.shape)
def kutu(im,y0,y1,x0,x1,P=10):
    s=im[y0:y1,x0:x1]; m=s[...,3]>30; ys,xs=np.where(m); a,b,c,d=max(0,ys.min()-P),min(s.shape[0],ys.max()+P),max(0,xs.min()-P),min(s.shape[1],xs.max()+P); return s[a:b,c:d]
im,*_=kes('s1_nesneler.png',4,0,0); h,w=im.shape[:2]
yaz(kutu(im,0,h//2+40,0,w//2),'sandik_kapali',700)
yaz(kutu(im,0,h//2+40,w//2,w),'sandik_acik',760)
yaz(kutu(im,h//2+60,h,0,w//2),'hamle',420)
im,*_=kes('s2_kartlar.png',2,0,0); h,w=im.shape[:2]
yaz(kutu(im,0,h,0,w//2,4),'kart_altin',760); yaz(kutu(im,0,h,w//2,w,4),'kart_bakir',760)
for ad,x0 in (('s3_aksam',0.10),('s4_sabah',0.06)):
    i=cv2.imread(H+ad+'.png',cv2.IMREAD_COLOR); h,w=i.shape[:2]; cw=int(h*836/430); x=int(w*x0); i=i[:,x:x+cw]
    i=cv2.resize(i,(1260,int(1260*430/836)),interpolation=cv2.INTER_AREA); cv2.imwrite(O+ad[3:]+'.jpg',i,[cv2.IMWRITE_JPEG_QUALITY,93]); print(ad,i.shape)
