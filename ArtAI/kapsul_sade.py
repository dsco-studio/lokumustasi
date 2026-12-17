# kapsul.png'nin uclarindaki cicekleri kaldirir (kucuk para/yildiz kutulari icin): UI/kapsul_sade.png
from PIL import Image, ImageDraw, ImageFilter
import numpy as np
U='LokumUstasi/Assets/LokumUstasi/Resources/Art/UI/'
im=Image.open(U+'kapsul.png').convert('RGBA'); a=np.asarray(im).astype(np.float32).copy(); h,w=a.shape[:2]
S=4; m=Image.new('L',(w*S,h*S),0)
ImageDraw.Draw(m).rounded_rectangle([30*S,15*S,(w-31)*S,104*S],radius=43*S,fill=255)
m=np.asarray(m.resize((w,h),Image.LANCZOS).filter(ImageFilter.GaussianBlur(0.8))).astype(np.float32)[...,None]/255
fill=np.repeat(a[:,430:470].mean(1,keepdims=True),w,1)
out=a*(1-m)+fill*m; out[...,3]=a[...,3]
Image.fromarray(out.clip(0,255).astype(np.uint8)).save(U+'kapsul_sade.png')
