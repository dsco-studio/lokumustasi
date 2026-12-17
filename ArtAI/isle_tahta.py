from PIL import Image, ImageFilter, ImageEnhance
import numpy as np
H='ArtAI/ham/'; O='ArtAI/islenmis/'
def crop(im): return im.crop(im.getchannel('A').getbbox())
def place(im, box, S=256, stretch=False):
    if stretch: im=im.resize((box,box),Image.LANCZOS)
    else:
        w,h=im.size; s=box/max(w,h); im=im.resize((max(1,round(w*s)),max(1,round(h*s))),Image.LANCZOS)
    c=Image.new('RGBA',(S,S),(0,0,0,0)); c.alpha_composite(im,((S-im.width)//2,(S-im.height)//2)); return c
out={}
for k,f in [('kutu1','Board/kutu1'),('kutu2','Board/kutu2'),('kutu3','Board/kutu3'),('serbet','Board/serbet'),('ocak','Board/ocak'),('bal','Board/bal')]:
    out[f]=place(crop(Image.open(H+k+'.png').convert('RGBA')),250,stretch=True)
for k,f in [('paket','Pieces/paket'),('hamur','Board/hamur'),('yufka','Board/yufka'),('baklava','Board/baklava'),('surahi','Pieces/surahi')]:
    out[f]=place(crop(Image.open(H+k+'.png').convert('RGBA')),232)
# kavanoz: opak beyaz camı saydamlaştır
im=crop(Image.open(H+'kavanoz.png').convert('RGBA'))
a=np.asarray(im).astype(np.float32)/255
rgb=a[...,:3]; A=a[...,3]
L=rgb.mean(-1); sat=rgb.max(-1)-rgb.min(-1)
blur=np.asarray(Image.fromarray((L*255).astype(np.uint8)).filter(ImageFilter.GaussianBlur(18))).astype(np.float32)/255
detail=np.abs(L-blur)
mask=Image.fromarray((A*255).astype(np.uint8)); 
er=np.asarray(mask.filter(ImageFilter.MinFilter(41))).astype(np.float32)/255
rim=np.clip(A-er,0,1)
solid=((sat>0.16)|(L<0.5)).astype(np.float32)
solid=np.asarray(Image.fromarray((solid*255).astype(np.uint8)).filter(ImageFilter.GaussianBlur(1.5))).astype(np.float32)/255
glassA=np.clip(0.14+detail*5.0+rim*0.75+np.clip(L-0.93,0,1)*6,0,1)
newA=np.maximum(solid,glassA)*A
img=np.dstack([rgb,newA])
out['Board/kavanoz']=place(Image.fromarray((img*255).astype(np.uint8),'RGBA'),246)
# karo: beyaz kenarı at, deseni yumuşat
k=Image.open(H+'karo.png').convert('RGB'); ka=np.asarray(k).astype(np.float32)
white=(ka.min(-1)>200)
yy,xx=np.where(~white); k=k.crop((xx.min(),yy.min(),xx.max()+1,yy.max()+1))
ka=np.asarray(k).astype(np.float32); white=(ka.min(-1)>190)
al=np.where(white,0,255).astype(np.uint8)
kk=k.convert('RGBA'); kk.putalpha(Image.fromarray(al).filter(ImageFilter.GaussianBlur(1)))
soft=Image.blend(kk, kk.filter(ImageFilter.GaussianBlur(3)), 0.55)
soft=ImageEnhance.Brightness(soft).enhance(0.85)
ta=soft.resize((256,256),Image.LANCZOS)
out['Board/karo_a']=ta
out['Board/karo_b']=ImageEnhance.Brightness(ta).enhance(0.9)
import os
for f,im in out.items():
    os.makedirs(O+f.split('/')[0],exist_ok=True); im.save(O+f+'.png')
# önizleme: tahta parçası
cell=150
def comp(*layers):
    c=Image.new('RGBA',(cell,cell),(42,14,30,255))
    for p,s in layers:
        im=Image.open(p).convert('RGBA'); n=int(cell*s); im=im.resize((n,n),Image.LANCZOS); c.alpha_composite(im,((cell-n)//2,(cell-n)//2))
    return c
R='LokumUstasi/Assets/LokumUstasi/Resources/Art/'
I=O
cells=[comp((I+'Board/karo_a.png',1.0),(R+'Pieces/lokum_gul.png',1.1)),
 comp((I+'Board/karo_b.png',1.0),(R+'Pieces/akide_nane.png',1.1),(I+'Board/kavanoz.png',1.0)),
 comp((I+'Board/karo_a.png',1.0),(I+'Board/serbet.png',0.98),(R+'Pieces/akide_limon.png',1.1),(R+'Board/serbet_ust.png',0.98)),
 comp((I+'Board/karo_a.png',1.0),(I+'Board/ocak.png',0.98),(R+'Pieces/lokum_fistik.png',1.1),(R+'Board/ocak_ust.png',0.98),),
 comp((I+'Board/karo_a.png',1.0),(I+'Board/ocak.png',0.98),(R+'Pieces/cezerye.png',1.1)),
 comp((I+'Board/kutu1.png',0.98)),comp((I+'Board/kutu2.png',0.98)),comp((I+'Board/kutu3.png',0.98)),comp((I+'Board/bal.png',0.98)),
 comp((I+'Board/karo_b.png',1.0),(I+'Pieces/paket.png',1.0)),comp((I+'Board/karo_a.png',1.0),(I+'Pieces/surahi.png',1.05))]
W=Image.new('RGB',(cell*6,cell*2),(30,10,20))
for i,c in enumerate(cells): W.paste(c.convert('RGB'),((i%6)*cell,(i//6)*cell))
W.save('ArtAI/onizleme3.jpg',quality=92)
print('ok')
