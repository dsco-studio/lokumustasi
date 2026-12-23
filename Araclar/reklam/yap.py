"""Lokum Ustasi oynanabilir reklam: sablon.html + oyun varliklari -> cikti/<dil>/<ag>/index.html (+ Google zip). python3 yap.py"""
import base64,io,json,zipfile,pathlib,subprocess
from PIL import Image
K=pathlib.Path(__file__).parent; R=K/'../../LokumUstasi/Assets/LokumUstasi/Resources'; A=R/'Art'; C=K/'cikti'
IOS='https://apps.apple.com/app/id6848848243'; AND='https://play.google.com/store/apps/details?id=com.dsco.lokumustasi'
T={'tr':dict(appName='Lokum Ustası',basla='Kaydır, dörtle!',devam='Süper! Devam et',topla='Gül lokumlarını topla',cevir='Şimdi tepsiyi çevir!',harika='Tepsi döndü!',dugme='Tepsiyi çevir',hamle='hamle',indir='İndir',oyna='Hemen Oyna',kazan='Tam usta işi!',kaybet='Az kaldı, usta!',alt='Yüzlerce tatlı bölüm seni bekliyor'),
   'en':dict(appName='Delight Master',basla='Swipe to match four!',devam='Sweet! Keep going',topla='Collect the rose delights',cevir='Now turn the tray!',harika='Round it goes!',dugme='Turn the tray',hamle='moves',indir='Install',oyna='Play Now',kazan='A true master!',kaybet='So close, master!',alt='Hundreds of sweet levels are waiting')}
TAS=dict(l='akide_limon',n='akide_nane',c='cezerye',f='lokum_fistik',g='lokum_gul',cizgi='ozel_cizgi')
def uri(b,m): return f'data:{m};base64,'+base64.b64encode(b).decode()
def webp(im,n,q=86):
    im=im.convert('RGBA') if not isinstance(im,(str,pathlib.Path)) else Image.open(im).convert('RGBA'); im.thumbnail((n,n),Image.LANCZOS); b=io.BytesIO(); im.save(b,'WEBP',quality=q); return uri(b.getvalue(),'image/webp')
def tabela(yol):   # asili tabelanin uzun zincirini kes
    import numpy as np
    im=Image.open(yol).convert('RGBA'); im=im.crop(im.getbbox()); g=(np.asarray(im.getchannel('A'))>40).sum(1); y=int(np.argmax(g>im.width*.35)); return im.crop((0,max(0,y-int(im.width*.08)),im.width,im.height))
def ses(f,ek=()): return uri(subprocess.run(['ffmpeg','-loglevel','error','-i',str(R/f'Audio/{f}'),*ek,'-ac','1','-ar','32000','-b:a','56k','-f','mp3','-'],capture_output=True).stdout,'audio/mpeg')
im={k:webp(A/f'Pieces/{v}.png',150) for k,v in TAS.items()}; im.update(karo=webp(A/'Board/karo_a.png',120),karo2=webp(A/'Board/karo_b.png',120),tepsi=webp(A/'Board/tepsi.png',900,80),usta=webp(A/'Cirak/azim.png',360),usta2=webp(A/'Cirak/yildiz.png',460))
b=Image.open(A/'Backgrounds/arka_oyun.jpg').convert('RGB'); b.thumbnail((760,1400),Image.LANCZOS); o=io.BytesIO(); b.save(o,'JPEG',quality=74); im['bg']=uri(o.getvalue(),'image/jpeg')
sn=dict(kaydir=ses('sfx_kaydir.wav'),yok=ses('sfx_gecersiz.wav'),patla=ses('sfx_patla.wav'),patla2=ses('sfx_patla_2.wav'),oklava=ses('sfx_oklava.wav'),ozel=ses('sfx_ozel.wav'),cevir=ses('sfx_cevir.wav'),kazan=ses('sfx_kazan.wav',('-t','4','-af','afade=t=out:st=3.2:d=0.8')),kaybet=ses('sfx_kaybet.wav',('-t','3','-af','afade=t=out:st=2.4:d=0.6')),mus=ses('muzik_oyun.ogg',('-t','26','-af','afade=t=out:st=25:d=1')))
hrf=''.join(sorted(set(''.join(v for t in T.values() for v in t.values())+'0123456789'))); subprocess.run(['pyftsubset',str(R/'Fonts/Sansita-ExtraBold.ttf'),'--text='+hrf,'--flavor=woff2','--output-file=/tmp/lu.woff2','--layout-features='],check=True); fnt=uri(open('/tmp/lu.woff2','rb').read(),'font/woff2')
for l in T:
    g=dict(im,logo=webp(tabela(A/f'UI/logo_{l}.png'),720))
    for ag in ('genel','mraid','google','meta'):
        head='<meta name="ad.size" content="width=320,height=480">\n<meta name="ad.orientation" content="portrait">\n<script type="text/javascript" src="https://tpc.googlesyndication.com/pagead/gadgets/html5/api/exitapi.js"></script>' if ag=='google' else '<script src="mraid.js"></script>' if ag=='mraid' else ''
        s=(K/'sablon.html').read_text(encoding='utf-8')
        for a,c in (('__LANG__',l),('__HEAD__',head),('__APPNAME__',T[l]['appName']),('__TEXTS__',json.dumps(T[l],ensure_ascii=False)),('__FONT__',fnt),('__IMAGES__',json.dumps(g)),('__SOUNDS__',json.dumps(sn)),('__IOS_URL__',IOS),('__ANDROID_URL__',AND)): s=s.replace(a,c)
        d=C/l/ag; d.mkdir(parents=True,exist_ok=True); (d/'index.html').write_text(s,encoding='utf-8')
        if ag=='google':
            with zipfile.ZipFile(C/f'lokum_oynanabilir_{l}_google.zip','w',zipfile.ZIP_DEFLATED) as z: z.write(d/'index.html','index.html')
    print(l,round((C/l/'genel/index.html').stat().st_size/1024),'KB')
