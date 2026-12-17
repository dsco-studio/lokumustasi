# "ad__a", "ad__b" parcalarini tek yamada birlestirir (konum json'u guncellenir)
import json,sys,os
from PIL import Image
O='ArtAI/islenmis/Dukkan/'; kf='ArtAI/'+sys.argv[1]
k=json.load(open(kf)); gr={}
for ad in list(k):
    if '__' in ad: gr.setdefault(ad.split('__')[0],[]).append(ad)
for base,parts in gr.items():
    ims=[(Image.open(O+p+'.png'),k[p][0]*2,k[p][1]*2) for p in parts]
    x0=min(x for _,x,_ in ims); y0=min(y for _,_,y in ims)
    x1=max(x+i.width for i,x,_ in ims); y1=max(y+i.height for i,_,y in ims)
    m=Image.new('RGBA',(int(round(x1-x0)),int(round(y1-y0))),(0,0,0,0))
    for i,x,y in ims: m.alpha_composite(i,(int(round(x-x0)),int(round(y-y0))))
    m.save(O+base+'.png'); k[base]=[round(x0/2,1),round(y0/2,1)]
    for p in parts: del k[p]; os.remove(O+p+'.png')
json.dump(k,open(kf,'w'),indent=1); print(k)
