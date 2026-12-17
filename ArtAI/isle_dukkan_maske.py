# Bos oda + dolu oda farkindan her esyanin yamasini cikarir.
# - esya maskesi: doku/renk farki, esyaya ozel kapatma (ince esyalarda kucuk -> arkadaki esyayi yutmaz)
# - ondeki esyanin ortttugu kisim arkadaki esyanin yamasinda "inpaint" ile doldurulur
#   (arkadaki esya tek basina cikinca delik gorunmez)
# - taban: dolu odanin isigi, esya alanlarinda bos oda
import sys, json, os
import numpy as np, cv2
from PIL import Image, ImageDraw
H='ArtAI/ham/'; O='ArtAI/islenmis/Dukkan/'; os.makedirs(O,exist_ok=True)
cfg=json.load(open(sys.argv[1]))
E=np.asarray(Image.open(H+cfg['bos']).convert('RGB')).astype(np.int16)
F=np.asarray(Image.open(H+cfg['dolu']).convert('RGB')).astype(np.int16)
h,w=E.shape[:2]
THR=float(cfg.get('esik',30))
def grad(a):
    g=cv2.GaussianBlur(cv2.cvtColor(a.astype(np.uint8),cv2.COLOR_RGB2GRAY).astype(np.float32),(0,0),1.5)
    return np.hypot(cv2.Sobel(g,cv2.CV_32F,1,0),cv2.Sobel(g,cv2.CV_32F,0,1))
dg=np.abs(grad(F)-grad(E))
cE=E/np.maximum(E.sum(-1,keepdims=True),1); cF=F/np.maximum(F.sum(-1,keepdims=True),1)
dc=np.abs(cF-cE).max(-1)*255
dl=np.abs(F-E).max(-1)
d=np.maximum(dg*1.2, dc*4); d=np.where(dl>THR*0.6, d, 0)
m0=(cv2.GaussianBlur(d.astype(np.float32),(0,0),2)>THR).astype(np.uint8)
def fill_holes(x):
    ff=(x*255).astype(np.uint8).copy(); mk=np.zeros((h+2,w+2),np.uint8); cv2.floodFill(ff,mk,(0,0),255)
    return x|(ff==0).astype(np.uint8)
items=cfg['esyalar']              # on -> arka oncelik
owner=np.full((h,w),-1,np.int16)
for idx,it in enumerate(items):
    x0,y0,x1,y1=it['kutu']; k=int(it.get('kapat',25))
    sub=np.zeros((h,w),np.uint8); sub[y0:y1,x0:x1]=m0[y0:y1,x0:x1]
    sub=cv2.morphologyEx(sub,cv2.MORPH_CLOSE,np.ones((k,k),np.uint8))
    sub=cv2.morphologyEx(sub,cv2.MORPH_OPEN,np.ones((3,3),np.uint8))
    sub=fill_holes(sub); sub=cv2.dilate(sub,np.ones((5,5),np.uint8))
    sub[:y0,:]=0; sub[y1:,:]=0; sub[:,:x0]=0; sub[:,x1:]=0
    owner[(sub>0)&(owner<0)]=idx
# temas kontrolu
izin=set(tuple(sorted(p)) for p in cfg.get('temas_izni',[]))
mm=[cv2.dilate((owner==i).astype(np.uint8),np.ones((9,9),np.uint8)) for i in range(len(items))]
tem=[]
for i in range(len(items)):
    for j in range(i+1,len(items)):
        pr=tuple(sorted((items[i]['ad'],items[j]['ad'])))
        if pr not in izin and (mm[i]&mm[j]).sum()>40: tem.append(pr)
print('TEMAS:', tem if tem else 'yok')
SW,SH=cfg['sahne_px']; sx=SW/w
Fu=F.astype(np.uint8)
out={}
for idx,it in enumerate(items):
    own=(owner==idx).astype(np.uint8)
    pay=int(it.get('pay',0))
    if pay>0:   # golgesini de al: esyanin cevresinden yumusak pay (komsu esyaya girmez)
        own=cv2.dilate(own,np.ones((pay,pay),np.uint8))&((owner<0)|(owner==idx)).astype(np.uint8)
    occ=((owner>=0)&(owner<idx)).astype(np.uint8)          # ondeki esyalar
    ys,xs=np.where(own>0); bx0,bx1,by0,by1=xs.min(),xs.max()+1,ys.min(),ys.max()+1
    near=cv2.dilate(own,np.ones((31,31),np.uint8)); box=np.zeros_like(own); box[by0:by1,bx0:bx1]=1
    fill=occ&near&box
    img=Fu.copy()
    if fill.sum()>0:
        img=cv2.inpaint(Fu,(fill*255).astype(np.uint8),9,cv2.INPAINT_TELEA)
    a=cv2.GaussianBlur(((own|fill)*255).astype(np.uint8),(0,0),max(2.5,pay/3))
    ys,xs=np.where(a>8); x0,x1,y0,y1=xs.min(),xs.max()+1,ys.min(),ys.max()+1
    patch=Image.fromarray(img[y0:y1,x0:x1]).convert('RGBA'); patch.putalpha(Image.fromarray(a[y0:y1,x0:x1]))
    pw,ph=max(1,round((x1-x0)*sx)),max(1,round((y1-y0)*sx))
    patch.resize((pw,ph),Image.LANCZOS).save(O+it['ad']+'.png')
    out[it['ad']]=[round(float(x0*sx/2),1),round(float(y0*sx/2),1)]
    if fill.sum()>0: print(it['ad'],'orttulen kisim dolduruldu:',int(fill.sum()),'px')
# taban = bos oda + dolu odanin isik farki (esya alanlari disindan yumusakca tasinir; esya bicimi tasinmaz)
hole=cv2.dilate((owner>=0).astype(np.uint8),np.ones((int(cfg.get('golge',81)),int(cfg.get('golge',81))),np.uint8))
for x0,y0,x1,y1 in cfg.get('golge_sil',[]): hole[y0:y1,x0:x1]=1   # esyanin zemine dusen golgesi tabana tasinmasin
delta=np.clip(F-E+128,0,255).astype(np.uint8)
sm=cv2.resize(delta,(w//4,h//4),interpolation=cv2.INTER_AREA); hm=cv2.resize(hole*255,(w//4,h//4),interpolation=cv2.INTER_NEAREST)
sm=cv2.inpaint(sm,hm,15,cv2.INPAINT_TELEA)
sm=cv2.GaussianBlur(sm.astype(np.float32),(0,0),6)
dsm=cv2.resize(sm,(w,h),interpolation=cv2.INTER_CUBIC)-128
base=np.clip(E+dsm,0,255).astype(np.uint8)
bos=Image.fromarray(base).resize((SW,SH),Image.LANCZOS).convert('RGBA')
rm=Image.new('L',(SW,SH),0); ImageDraw.Draw(rm).rounded_rectangle((0,0,SW-1,SH-1),radius=80,fill=255); bos.putalpha(rm)
bos.save(O+cfg.get('sahne_ad','sahne')+'.png')
json.dump(out,open('ArtAI/'+cfg['cikti'],'w'),indent=1)
print(out)
# onizlemeler: her esya TEK BASINA (arka planda) + hepsi
tiles=[]
order=list(reversed(items))
for only in [None]+[it['ad'] for it in items]:
    prev=bos.copy()
    for it in order:
        if only is None or it['ad']==only:
            p=Image.open(O+it['ad']+'.png'); x,y=out[it['ad']]; prev.alpha_composite(p,(int(x*2),int(y*2)))
    tiles.append(prev.convert('RGB').resize((490,SH//4)))
T=Image.new('RGB',(490*2+10,(SH//4+10)*4),(30,30,30))
for i,t in enumerate(tiles): T.paste(t,((i%2)*500,(i//2)*(SH//4+10)))
T.save('ArtAI/onizleme_tek_tek.jpg',quality=88)
Image.fromarray((owner>=0).astype(np.uint8)*255).resize((680,int(680*h/w))).save('ArtAI/maske.png')
