from PIL import Image, ImageDraw
import sys, json
H='ArtAI/ham/'; O='ArtAI/islenmis/Dukkan/'
import os; os.makedirs(O,exist_ok=True)
y0=int(sys.argv[1]) if len(sys.argv)>1 else 220
sc=Image.open(H+'d1_sahne.png').convert('RGB')
w=sc.width; h=round(w*440/980)
sc=sc.crop((0,y0,w,y0+h)).resize((1960,880),Image.LANCZOS).convert('RGBA')
m=Image.new('L',(1960,880),0); ImageDraw.Draw(m).rounded_rectangle((0,0,1959,879),radius=80,fill=255); sc.putalpha(m)
sc.save(O+'sahne.png')
# esya kutulari (sahne pikseli, 980x440 duzleminde): ad -> (en, boy, x, y) sol-ust
L=json.load(open('ArtAI/dukkan1_yerlesim.json'))
prev=sc.resize((980,440),Image.LANCZOS)
order=['t5_kepceler','t4_tepsiler','t3_kasa','t2_terazi','t1_tezgah','t6_tabela']
src={'t1_tezgah':'d1_tezgah','t2_terazi':'d1_terazi','t3_kasa':'d1_kasa','t4_tepsiler':'d1_tepsiler','t5_kepceler':'d1_kepceler','t6_tabela':'d1_tabela'}
for k in order:
    bw,bh,x,y=L[k]
    im=Image.open(H+src[k]+'.png').convert('RGBA'); im=im.crop(im.getchannel('A').getbbox())
    s=min(bw/im.width,bh/im.height); im=im.resize((round(im.width*s),round(im.height*s)),Image.LANCZOS)
    c=Image.new('RGBA',(bw,bh),(0,0,0,0)); c.alpha_composite(im,((bw-im.width)//2,bh-im.height)); c.save(O+k+'.png')
    prev.alpha_composite(c,(x,y))
prev.convert('RGB').save('ArtAI/onizleme_dukkan.jpg',quality=90)
