# Bos oda + dolu oda farkindan her esyanin yamasini cikarir.
import sys, json, os
import numpy as np, cv2
from PIL import Image, ImageDraw
H='ArtAI/ham/'; O='ArtAI/islenmis/Dukkan/'; os.makedirs(O,exist_ok=True)
cfg=json.load(open(sys.argv[1]))
E=np.asarray(Image.open(H+cfg['bos']).convert('RGB')).astype(np.int16)
F=np.asarray(Image.open(H+cfg['dolu']).convert('RGB')).astype(np.int16)
h,w=E.shape[:2]
d=np.abs(F-E).max(-1).astype(np.uint8)
THR=int(cfg.get("esik",16))
m=(cv2.GaussianBlur(d,(5,5),0)>THR).astype(np.uint8)*255
m=cv2.morphologyEx(m,cv2.MORPH_CLOSE,np.ones((25,25),np.uint8))
m=cv2.morphologyEx(m,cv2.MORPH_OPEN,np.ones((5,5),np.uint8))
# delikleri doldur
ff=m.copy(); mask=np.zeros((h+2,w+2),np.uint8); cv2.floodFill(ff,mask,(0,0),255); m=m|cv2.bitwise_not(ff)
m=cv2.dilate(m,np.ones((9,9),np.uint8))
SW,SH=cfg['sahne_px']            # sahne pikseli (2x): 1960 x ...
sx=SW/w
owner=np.full((h,w),-1,np.int16)
items=cfg['esyalar']             # on -> arka oncelik sirasi
for idx,it in enumerate(items):
    x0,y0,x1,y1=it['kutu']
    reg=np.zeros((h,w),bool); reg[y0:y1,x0:x1]=True
    sel=reg&(m>0)&(owner<0); owner[sel]=idx
out={}
full=Image.open(H+cfg['dolu']).convert('RGB')
for idx,it in enumerate(items):
    a=(owner==idx).astype(np.uint8)*255
    a=cv2.GaussianBlur(a,(0,0),3)
    ys,xs=np.where(a>8)
    x0,x1,y0,y1=xs.min(),xs.max()+1,ys.min(),ys.max()+1
    patch=full.crop((x0,y0,x1,y1)).convert('RGBA'); patch.putalpha(Image.fromarray(a[y0:y1,x0:x1]))
    pw,ph=max(1,round((x1-x0)*sx)),max(1,round((y1-y0)*sx))
    patch=patch.resize((pw,ph),Image.LANCZOS); patch.save(O+it['ad']+'.png')
    out[it['ad']]=[round(x0*sx/2,1),round(y0*sx/2,1)]
bos=Image.open(H+cfg['bos']).convert('RGB').resize((SW,SH),Image.LANCZOS).convert('RGBA')
rm=Image.new('L',(SW,SH),0); ImageDraw.Draw(rm).rounded_rectangle((0,0,SW-1,SH-1),radius=80,fill=255); bos.putalpha(rm)
bos.save(O+'sahne.png')
json.dump(out,open('ArtAI/'+cfg['cikti'],'w'),indent=1)
print(out)
# onizleme: bos + tum yamalar, ve bos + golgeler
prev=bos.copy()
for it in reversed(items):
    p=Image.open(O+it['ad']+'.png'); x,y=out[it['ad']]; prev.alpha_composite(p,(int(x*2),int(y*2)))
prev.convert('RGB').resize((980,SH//2)).save('ArtAI/onizleme_dukkan.jpg',quality=90)
Image.fromarray((owner>=0).astype(np.uint8)*255).resize((680,int(680*h/w))).save('ArtAI/maske.png')
