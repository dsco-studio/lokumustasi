# Cati Kati "Catiyi kapat" yamasi (kredisiz): sahne5'in soldaki saglam catisi aynalanip
# sagdaki acikligin ustune hizalanir, kalan isik huzmesi sondurulur. Cikti: c6_cati.png + konum
import json, numpy as np, cv2
from PIL import Image
O='ArtAI/islenmis/Dukkan/'
S=np.asarray(Image.open(O+'sahne5.png').convert('RGB')).copy(); h,w=S.shape[:2]
g=lambda a: cv2.GaussianBlur(cv2.cvtColor(a,cv2.COLOR_RGB2GRAY),(0,0),3).astype(np.float32)/255
def kenar(a):
    x=g(a); e=np.hypot(cv2.Sobel(x,cv2.CV_32F,1,0),cv2.Sobel(x,cv2.CV_32F,0,1)); return cv2.GaussianBlur(np.minimum(e,0.08)/0.08,(0,0),4)
M=S[:,::-1].copy()
# hizalama: isikli bolge haric kenarlar uzerinden afin
mk=np.zeros((h,w),np.uint8); mk[0:620,1250:]=255
isik=np.array([[1430,90],[1720,290],[1560,470],[1060,820],[1060,420]],np.int32); cv2.fillPoly(mk,[isik],0)
W=np.eye(2,3,dtype=np.float32)
cc,W=cv2.findTransformECC(kenar(S),kenar(M),W,cv2.MOTION_AFFINE,(3,300,1e-6),mk,5)
print('hizalama',round(float(cc),3),W.round(3).tolist())
X,Y=np.meshgrid(np.arange(w,dtype=np.float32),np.arange(h,dtype=np.float32))
mx=W[0,0]*X+W[0,1]*Y+W[0,2]; my=W[1,0]*X+W[1,1]*Y+W[1,2]
tas=np.clip(mx[:,-1:]-(w-2),0,None); mx=mx-tas*np.clip((X-1500)/(w-1-1500),0,1)   # sag kenarda tasmayi yay
A=cv2.remap(M,mx,my,cv2.INTER_LANCZOS4,borderMode=cv2.BORDER_REPLICATE)
# 1) huzmeyi sondur: dusuk frekansli isik, cevresinden tasinan isiga cekilir
f=S.astype(np.float32)
hm=np.zeros((h,w),np.uint8); cv2.fillPoly(hm,[np.array([[1440,90],[1740,300],[1600,470],[1330,845],[1000,845],[1040,480]],np.int32)],255)
sm=cv2.resize(cv2.GaussianBlur(f,(0,0),22),(w//4,h//4)); hs=cv2.resize(hm,(w//4,h//4),interpolation=cv2.INTER_NEAREST)
hed=cv2.inpaint(np.clip(sm,0,255).astype(np.uint8),hs,9,cv2.INPAINT_TELEA).astype(np.float32)
hed=cv2.resize(cv2.GaussianBlur(hed,(0,0),8),(w,h)); cur=cv2.GaussianBlur(f,(0,0),22)
haze=np.clip(cur-hed,0,None); a=cv2.GaussianBlur(hm.astype(np.float32)/255,(0,0),18)[...,None]
den=np.clip(f-haze*a,0,255)
# 2) sag catiyi aynalanmis sol cati ile degistir
r=np.zeros((h,w),np.float32); cv2.fillPoly(r,[np.array([[1330,-60],[w+60,-60],[w+60,600],[1330,600]],np.int32)],1.0)
r=cv2.GaussianBlur(r,(0,0),9)[...,None]
out=np.clip(den*(1-r)+A.astype(np.float32)*r,0,255).astype(np.uint8)
al=np.maximum(a[...,0],r[...,0]); al=np.clip(al*1.02,0,1)
from PIL import ImageDraw
rm=Image.new('L',(w,h),0); ImageDraw.Draw(rm).rounded_rectangle((0,0,w-1,h-1),radius=80,fill=255)
al=(al*np.asarray(rm)).astype(np.uint8)
ys,xs=np.where(al>4); x0,x1,y0,y1=xs.min(),xs.max()+1,ys.min(),ys.max()+1
x0-=x0%2; y0-=y0%2
p=Image.fromarray(out[y0:y1,x0:x1]).convert('RGBA'); p.putalpha(Image.fromarray(al[y0:y1,x0:x1])); p.save(O+'c6_cati.png')
kn=json.load(open('ArtAI/dukkan5_konum.json')); kn['c6_cati']=[x0/2,y0/2]; kn={k:[float(v) for v in q] for k,q in kn.items()}
json.dump(kn,open('ArtAI/dukkan5_konum.json','w'),indent=1); print(p.size,kn['c6_cati'])
t=Image.open(O+'sahne5.png').convert('RGBA'); t.alpha_composite(p,(int(x0),int(y0))); t.convert('RGB').save('LokumUstasi/Build/pafta/cati_son.jpg',quality=92)
