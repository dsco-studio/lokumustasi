# Bolum sonu cirak pozlari: ArtAI/ham/harita/cirak2.png (2x2) -> Resources/Art/Cirak/*.png     python3 ArtAI/cirak2.py
import cv2, numpy as np, os
O='LokumUstasi/Assets/LokumUstasi/Resources/Art/Cirak/'; os.makedirs(O,exist_ok=True)
im=cv2.imread('ArtAI/ham/harita/cirak2.png',cv2.IMREAD_UNCHANGED); H=im.shape[0]
nn,lb,st,_=cv2.connectedComponentsWithStats((im[...,3]>40).astype(np.uint8)); big=sorted(range(1,nn),key=lambda i:-st[i,4])[:4]
big.sort(key=lambda i:(st[i,1]+st[i,3]/2>H/2,st[i,0]+st[i,2]/2)); P=8
for i,name in zip(big,['yildiz','uzgun','azim','sunum']):
    x,y,w,h=st[i,:4]; k=cv2.dilate((lb==i).astype(np.uint8),np.ones((7,7),np.uint8)); p=im.astype(np.float32)/255; p[...,3]*=k; p[...,:3]*=p[...,3:]
    c=p[y-P:y+h+P,x-P:x+w+P]; c=cv2.resize(c,None,fx=.8,fy=.8,interpolation=cv2.INTER_AREA); al=c[...,3:]; c[...,:3]=np.where(al>0,c[...,:3]/np.maximum(al,1e-4),0)
    cv2.imwrite(O+name+'.png',(c*255).clip(0,255).round().astype(np.uint8)); print(name,c.shape)
