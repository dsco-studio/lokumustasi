# yolun uclarini olcmek icin buyutulmus, cetvelli kesitler (kaynak resim, 1080x1912 birim; bolge5 ustten 150 kesik)
from PIL import Image, ImageDraw, ImageFont
F=ImageFont.truetype('LokumUstasi/Assets/LokumUstasi/Resources/Fonts/Sansita-Bold.ttf',15)
top={1:560,2:540,3:560,4:555,5:610,6:510,7:600,8:580}; bot={1:640,2:420,3:500,4:520,5:590,6:400,7:505,8:335}
def crop(n,y0,y1,cx):
    i=Image.open(f'ArtAI/ham/harita/bolge{n}.png').convert('RGB')
    if n==5: i=i.crop((0,round(150*i.height/1912),i.width,i.height))
    kx,ky=i.width/1080,i.height/1912; x0=cx-230; z=1.28
    c=i.crop((round(x0*kx),round(y0*ky),round((x0+460)*kx),round(y1*ky))).resize((round(460*z),round((y1-y0)*z)),Image.LANCZOS); d=ImageDraw.Draw(c)
    for x in range((int(x0)//20+1)*20,int(x0)+460,20):
        X=(x-x0)*z; b=x%100==0; d.line([(X,0),(X,c.height)],fill=(255,0,255) if b else (0,90,255),width=1)
        if x%100==0: d.text((X+2,2),str(x),fill=(255,0,0),font=F)
    for y in range((y0//50+1)*50,y1,50): Y=(y-y0)*z; d.line([(0,Y),(c.width,Y)],fill=(255,255,0),width=1); d.text((2,Y),str(y),fill=(255,0,0),font=F)
    d.rectangle((c.width-40,0,c.width,24),fill='white'); d.text((c.width-30,3),str(n),fill='black',font=F); return c
for nm,fn in(('ust',lambda n:crop(n,0,300,top[n])),('alt',lambda n:crop(n,1612,1912,bot[n]))):
    for h in range(2):
        S=Image.new('RGB',(2*596,2*390),'white')
        for k in range(4): S.paste(fn(h*4+k+1),((k%2)*596,(k//2)*390))
        S.save(f'LokumUstasi/Build/pafta/ek_{nm}{h}.png')
