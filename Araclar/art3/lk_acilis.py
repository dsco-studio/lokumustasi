# Acilis gorselleri: oyunun kendi 3B ana sayfasindan (mini kosum), onde usta ikram tepsisiyle; altta D&S amblemi. Yazisiz, her dilde ayni.
# python3 lk_acilis.py -> Resources/Art/Acilis/acilis_tam.png (1080x1920) + Marka/acilis_yatay.png (2048x1536)
# D&S ACILIS STANDARDI (butun oyunlarda ayni): kahraman merkezi yukseklik %45-50; amblem merkezi (540,1580), gorunen en 170 px, altinda bulanik koyu golge; y 150-520 sakin (oyun logosu gelir).
# Dikey iPad ortadaki 3:4 alani (y 240-1680), uzun telefon ortadaki 887 pikseli (x 97-983) gosterir.
import os,subprocess
import numpy as np
from PIL import Image,ImageFilter
K=os.path.dirname(os.path.abspath(__file__)); V=os.path.abspath(K+'/../../LokumUstasi/Assets/LokumUstasi'); G='/tmp/lk_acilis_'
def ciz(ad,w,h,kam): subprocess.run(['bash',K+'/mini/dene.sh',G+ad+'_','w=%d'%w,'h=%d'%h,'sakin=1','toh=3','menu; bekle 1.2; arayuz 0; bak; kamera %s; bekle .05; kare a'%kam],check=True); return G+ad+'_a.jpg'
def amblem(kay,cik,W,H,x,y,en,y0):
    I=Image.open(kay).convert('RGB').resize((W,H),Image.LANCZOS); a=np.asarray(I).astype(np.float32); b1=np.asarray(I.filter(ImageFilter.GaussianBlur(W/220))).astype(np.float32); b2=np.asarray(I.filter(ImageFilter.GaussianBlur(W/80))).astype(np.float32)
    yy,xx=np.mgrid[0:H,0:W].astype(np.float32); t=np.clip((yy-y0)/(H*.13),0,1); t=t*t*(3-2*t); a=a*(1-t[...,None])+(b1*(1-t[...,None])+b2*t[...,None])*t[...,None]    # yer one dogru bulaniklasir (amblemin arkasi sade)
    r=np.hypot((xx-x)/(en*1.55),(yy-y)/(en*1.15)); g=np.clip(1-r,0,1)**1.5*.55; a=a*(1-g[...,None])+np.array([255,241,222],np.float32)*g[...,None]; I=Image.fromarray(np.clip(a+.5,0,255).astype(np.uint8)).convert('RGBA')
    m=Image.open(V+'/Marka/dsco_amblem.png').convert('RGBA'); m=m.crop(m.getchannel('A').point(lambda q:255 if q>24 else 0).getbbox()); m=m.resize((en,round(m.height*en/m.width)),Image.LANCZOS); p=(x-m.width//2,y-m.height//2); k=en/170
    s=Image.new('RGBA',I.size); s.paste((60,24,12,170),(p[0],p[1]+round(7*k)),m.getchannel('A')); I.alpha_composite(s.filter(ImageFilter.GaussianBlur(8*k))); I.alpha_composite(m,p); I.convert('RGB').save(cik,optimize=True); print(cik,I.size,os.path.getsize(cik)//1024,'KB',m.size)
if __name__=='__main__':
    amblem(ciz('dik',2160,3840,'15.0 2.92 7.2 0.62'),V+'/Resources/Art/Acilis/acilis_tam.png',1080,1920,540,1580,170,1330)
    amblem(ciz('yan',4096,3072,'14.6 2.95 8.0 0.50'),V+'/Marka/acilis_yatay.png',2048,1536,1024,1264,150,1085)
    for a in ('dik','yan'): os.remove(G+a+'_a.jpg')
