# Harita karakteri (lokum ciragi): ArtAI/ham/harita/cirak.png (2x2 poz) -> Resources/Art/Harita/cirak_*.png
# Proje kokunden: python3 ArtAI/cirak.py     Butun pozlar ayni tuval ve olcekte; ayak tabani tuvalin altindan BASE px yukarida.
import cv2, numpy as np
im=cv2.imread('ArtAI/ham/harita/cirak.png',cv2.IMREAD_UNCHANGED); H,W=im.shape[:2]
a=(im[...,3]>40).astype(np.uint8); nn,lb,st,_=cv2.connectedComponentsWithStats(a); big=sorted(range(1,nn),key=lambda i:-st[i,4])[:4]
big.sort(key=lambda i:(st[i,1]+st[i,3]/2>H/2,st[i,0]+st[i,2]/2))
CW,CH,BASE=960,900,36; K=.5
for i,name in zip(big,['dur','zipla','in','sevin']):
    x,y,w,h=st[i,:4]; k=cv2.dilate((lb==i).astype(np.uint8),np.ones((7,7),np.uint8)); p=im.astype(np.float32)/255; p[...,3]*=k; p[...,:3]*=p[...,3:]
    ys,xs=np.nonzero(lb==i); body=(ys>y+h*.35)&(ys<y+h*.7); hist=np.bincount(xs[body],minlength=W); r=np.nonzero(hist>h*.28)[0]; cx=(r.min()+r.max())/2   # govdenin ortasi (kollar sayilmaz)
    c=np.zeros((CH,CW,4),np.float32); M=np.float32([[1,0,CW/2-cx],[0,1,CH-BASE-(y+h)]]); c=cv2.warpAffine(p,M,(CW,CH))
    c=cv2.resize(c,None,fx=K,fy=K,interpolation=cv2.INTER_AREA); al=c[...,3:]; c[...,:3]=np.where(al>0,c[...,:3]/np.maximum(al,1e-4),0)
    cv2.imwrite(f'LokumUstasi/Assets/LokumUstasi/Resources/Art/Harita/cirak_{name}.png',(c*255).clip(0,255).round().astype(np.uint8)); print(name,x,y,w,h,'orta',cx, 'tasma' if (cx-x>CW/2 or x+w-cx>CW/2 or h>CH-BASE) else '')
# yumusak ayak golgesi (cizim degil, bulanik leke)
m=np.zeros((120,256),np.float32); cv2.ellipse(m,(128,60),(82,28),0,0,360,1.,-1); m=cv2.GaussianBlur(m,(0,0),13)
cv2.imwrite('LokumUstasi/Assets/LokumUstasi/Resources/Art/Harita/cirak_golge.png',np.dstack([np.full((120,256,3),255,np.uint8),(m*255).astype(np.uint8)]))
