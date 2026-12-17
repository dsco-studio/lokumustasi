from PIL import Image, ImageDraw, ImageFilter
import sys, json, os
H='ArtAI/ham/'; O='ArtAI/islenmis/Dukkan/'; os.makedirs(O,exist_ok=True)
y0=int(sys.argv[1]) if len(sys.argv)>1 else 220
sc=Image.open(H+'d1_sahne.png').convert('RGB')
w=sc.width; h=round(w*440/980)
sc=sc.crop((0,y0,w,y0+h)).resize((1960,880),Image.LANCZOS).convert('RGBA')
m=Image.new('L',(1960,880),0); ImageDraw.Draw(m).rounded_rectangle((0,0,1959,879),radius=80,fill=255); sc.putalpha(m)
sc.save(O+'sahne.png')
L=json.load(open('ArtAI/dukkan1_yerlesim.json'))
src={'t1_tezgah':'d1_tezgah','t2_terazi':'d1_terazi','t3_kasa':'d1_kasa','t4_tepsiler':'d1_tepsiler','t5_kepceler':'d1_kepceler','t6_tabela':'d1_tabela'}
prev=sc.resize((980,440),Image.LANCZOS)
S=2  # esyalar 2x cozunurlukte kaydedilir (keskinlik); kodda boyut /2 alinir
for k in L['order']:
    bw,bh,x,y,kind=L[k]
    BW,BH=bw*S,bh*S
    im=Image.open(H+src[k]+'.png').convert('RGBA'); im=im.crop(im.getchannel('A').getbbox())
    pad = 10*S if kind!='hang' else 4*S
    s=min((BW-2*pad)/im.width,(BH-pad-(14*S if kind in('floor','top') else 6*S))/im.height)
    im=im.resize((round(im.width*s),round(im.height*s)),Image.LANCZOS)
    c=Image.new('RGBA',(BW,BH),(0,0,0,0))
    ox=(BW-im.width)//2; oy=BH-im.height-(8*S if kind in('floor','top') else 4*S)
    if kind=='hang': oy=0
    if kind in ('floor','top'):
        sh=Image.new('L',(BW,BH),0); d=ImageDraw.Draw(sh)
        cx=BW/2; by=oy+im.height; ew=im.width*(0.52 if kind=='top' else 0.56); eh=(7 if kind=='top' else 12)*S
        d.ellipse((cx-ew,by-eh,cx+ew,by+eh*0.9),fill=150 if kind=='top' else 170)
        sh=sh.filter(ImageFilter.GaussianBlur(5*S))
        c.alpha_composite(Image.merge('RGBA',[Image.new('L',(BW,BH),25),Image.new('L',(BW,BH),10),Image.new('L',(BW,BH),5),sh]))
    else:
        a=Image.new('L',(BW,BH),0); a.paste(im.getchannel('A'),(ox+5*S,oy+8*S))
        a=a.filter(ImageFilter.GaussianBlur(6*S)).point(lambda v:int(v*0.42))
        c.alpha_composite(Image.merge('RGBA',[Image.new('L',(BW,BH),30),Image.new('L',(BW,BH),12),Image.new('L',(BW,BH),8),a]))
    c.alpha_composite(im,(ox,oy))
    c.save(O+k+'.png')
    prev.alpha_composite(c.resize((bw,bh),Image.LANCZOS),(x,y))
prev.convert('RGB').save('ArtAI/onizleme_dukkan.jpg',quality=90)
