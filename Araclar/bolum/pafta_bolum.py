# Elle cizilen tahtalarin toplu resmi: Build/pafta/bolum_XX.jpg
import re,random
from PIL import Image,ImageDraw,ImageFont
import os,sys
R=os.path.expanduser('~/mnt/LokumUstasi/LokumUstasi/Assets/LokumUstasi/'); A=R+'Resources/Art/'; D=os.path.dirname(os.path.abspath(__file__))
C=26; H=34; cache={}
def im(n,s=1.0,rot=0):
    k=(n,s,rot)
    if k not in cache:
        i=Image.open(A+n+'.png').convert('RGBA'); w=int(C*s); i.thumbnail((w,w),Image.LANCZOS); cache[k]=i.rotate(rot)
    return cache[k]
P=['lokum_gul','lokum_fistik','akide_limon','akide_nane','cezerye','pismaniye']
F=R+'Resources/Fonts/'; fn=[f for f in os.listdir(F) if f.endswith('.ttf')][0]; ft=ImageFont.truetype(F+fn,17)
rows=[]
for l in open(D+'/LULevelMaps.cs',encoding='utf-8-sig'):
    m=re.match(r'\s+"(.*);(.*)",\s+// (\d+) (.*)',l)
    if m: rows.append((int(m[3]),m[4],m[2].split('|')))
info={int(l.split('\t')[0]):l.rstrip('\n').split('\t') for l in open(D+'/son.txt') if l[:1].isdigit()}
def board(n,name,r):
    N=len(r); S=9*C; o=Image.new('RGB',(S+12,S+H+8),(28,36,74)); d=ImageDraw.Draw(o); t=info[n]; tier=int(t[1])
    d.text((6,4),'%d %s'%(n,name),font=ft,fill=[(255,255,255),(255,200,90),(255,130,130)][tier]); d.text((S-32,4),t[3]+' h',font=ft,fill=(170,200,255))
    rnd=random.Random(n); off=(S-N*C)//2+6
    def put(i,x,y,dx=0,dy=0): o.paste(i,(x+(C-i.width)//2+dx,y+(C-i.height)//2+dy),i)
    late=[]
    for y in range(N):
        for x in range(N):
            c=r[y][x]; X=off+x*C; Y=H+off-6+y*C
            if c=='_': continue
            put(im('Board/karo_a' if (x+y)%2 else 'Board/karo_b'),X,Y)
            if c in '><^u': put(im('Board/bant',1,{'>':-90,'<':90,'^':0,'u':180}[c]),X,Y)
            if c in 'sqk': put(im('Board/serbet'),X,Y)
            if c in 'oq': put(im('Board/ocak'),X,Y)
            ob={'1':'kutu1','2':'kutu2','3':'kutu3','h':'bal','z':'sandik1','c':'sandik2','m':'semaver','f':'degirmen'}.get(c) or ('kumas%d'%'ABCDE'.index(c) if c in 'ABCDE' else None)
            if ob: put(im('Board/'+ob,1.15 if c not in '123h' else 1),X,Y); continue
            if c=='p': put(im('Pieces/paket',.95),X,Y); continue
            put(im('Pieces/'+P[rnd.randrange(5)],.6 if c in'sq' else .78),X,Y)
            if c in 'jk': put(im('Board/kavanoz'),X,Y)
            if c=='g': put(im('Board/guvercin',.9),X,Y)
            if c=='v': late.append((X,Y))
            if c in 'xy': put(im('Board/kapi_mavi' if c=='x' else 'Board/kapi_turuncu',.95),X,Y)
            if c in '><^u': put(im('Board/bant_ok',.6,{'>':-90,'<':90,'^':0,'u':180}[c]),X,Y)
    for X,Y in late: put(im('Board/buhar',1.2),X,Y)
    return o
out=os.path.expanduser('~/mnt/LokumUstasi/LokumUstasi/Build/pafta/')
for k in range(0,len(rows),48):
    b=[board(*q) for q in rows[k:k+48]]; w,h=b[0].size; s=Image.new('RGB',(8*(w+6),((len(b)+7)//8)*(h+6)),(14,18,40))
    for i,q in enumerate(b): s.paste(q,(i%8*(w+6),i//8*(h+6)))
    s.save(out+'bolum_%02d.jpg'%(k//48+1),quality=88)
