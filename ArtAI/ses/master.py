# ElevenLabs'tan gelen ham sesleri oyuna hazirlar: bas kirpma, kuyruk, gurultu, seviye, dongu.
import numpy as np, subprocess, os, sys
from scipy.io import wavfile
from scipy.signal import butter, sosfilt, sosfiltfilt, stft
SR=44100; H=os.path.dirname(os.path.abspath(__file__)); O=H+'/son'; os.makedirs(O,exist_ok=True)
def load(n,mono=True):
    r=subprocess.run(['ffmpeg','-v','error','-i',f'{H}/ham/{n}.mp3','-f','f32le','-ac','2','-ar',str(SR),'-'],capture_output=True).stdout
    x=np.frombuffer(r,np.float32).reshape(-1,2).astype(np.float64); return x.mean(1) if mono else x
db=lambda v:20*np.log10(max(v,1e-9))
def kw(x):   # K agirlikli (BS.1770) suzgec
    from scipy.signal import lfilter
    b1=[1.53512485958697,-2.69169618940638,1.19839281085285];a1=[1,-1.69065929318241,0.73248077421585]
    b2=[1,-2,1];a2=[1,-1.99004745483398,0.99007225036621]
    return lfilter(b2,a2,lfilter(b1,a1,x,axis=0),axis=0)
def loud(x,win=.05):   # en yuksek 50 ms'lik algilanan seviye (kisa sesler icin)
    y=kw(x); w=int(win*SR); e=np.convolve(y**2,np.ones(w)/w,'same'); return 10*np.log10(e.max()+1e-12)
def env(x,w=220): 
    n=len(x)//w; return np.sqrt((x[:n*w].reshape(n,w)**2).mean(1))+1e-9
def lim(x,c=.89):   # yumusak tepe sinirlayici
    p=np.abs(x).max()
    if p<=c: return x
    w=int(.002*SR); g=np.minimum(1,c/np.maximum(np.abs(x),1e-9)); from scipy.ndimage import minimum_filter1d,uniform_filter1d
    g=uniform_filter1d(minimum_filter1d(g,w*2+1),w); return np.clip(x*g,-c,c)
def trim(x,maxs,thr=-38,pre=.004,tail=.09,hp=70):
    x=sosfilt(butter(2,hp,'hp',fs=SR,output='sos'),x)
    e=env(x); on=np.where(e>e.max()*10**(thr/20))[0]; a=max(0,int(on[0]*220-pre*SR)); b=min(len(x),int((on[-1]+1)*220+tail*SR)); x=x[a:b][:int(maxs*SR)].copy()
    f=int(.002*SR); x[:f]*=np.linspace(0,1,f); f=min(len(x)//3,int(max(.03,min(.18,len(x)/SR*.3))*SR)); x[-f:]*=np.cos(np.linspace(0,np.pi/2,f))**2; return x
# ad: (kaynak, hedef seviye, en uzun sn)
S={'tik':-22,'kaydir':-23,'gecersiz':-21,'patla':-17,'ozel':-21,'oklava':-17,'bomba':-14,'kasik':-19,'surahi':-18,'cevir':-17,'firin':-19,'kutu':-18,'kavanoz':-19,'bal':-19,'serbet':-20,'sandik':-17,'kumas':-18,'semaver':-16,'guvercin':-19,'degirmen':-20,'buhar':-23,'bant':-21,'paket':-18,'altin':-19,'yildiz':-18,'onarim':-17,'bulut':-19,'hedef':-18,'uyari':-18,'tokmak':-16,'kepce':-18,'karistir':-18,'gerial':-20,'hediye':-16}
LEADX={'oklava':.3,'sandik':.5,'degirmen':.4,'gerial':.3}
V={'patla':3,'kutu':2}; MX={'sandik':1.1,'degirmen':.9,'guvercin':.75,'bulut':2.2,'semaver':1.3,'karistir':.9,'kepce':.9,'cevir':1.1}
LEAD={'oklava':150,'gerial':260,'sandik':260,'bant':50,'degirmen':220,'kumas':70,'guvercin':90,'kepce':140,'cevir':160,'karistir':70}   # asil vurus en gec bu kadar ms sonra
def lead(n,x):
    if n not in LEAD: return x
    p=int(np.argmax(np.abs(x)>np.abs(x).max()*.35)); c=p-int(LEAD[n]*SR/1000)
    if c<=0: return x
    x=x[c:].copy(); f=int(min(.03,LEAD[n]/2500)*SR); x[:f]*=np.sin(np.linspace(0,np.pi/2,f))**2; return x
def put(n,x,ch=1): wavfile.write(f'{O}/{n}.wav',SR,(np.clip(x,-1,1)*32767).round().astype(np.int16))
rep=[]
for n,t in S.items():
    for k in range(1,V.get(n,1)+1):
        if n=='bomba':
            a=trim(load('bomba_a'),.5); b=trim(load('bomba_b'),1.2,hp=200); a/=10**(loud(a)/20); b/=10**(loud(b)/20)
            L=max(len(a),len(b)); x=np.zeros(L); x[:len(a)]+=a; b=b*10**(-9/20); x[:len(b)]+=b
        else: x=trim(load(n+(f'_{k}' if n in V else '')),MX.get(n,1.5)+LEADX.get(n,0),hp=45 if n in('patla','tokmak') else 70)
        x=lead(n,x)
        x=x*10**((t-loud(x))/20); pk=db(np.abs(x).max()); x=lim(x); l2=loud(x)
        if l2<t-.7 and np.abs(x).max()<.88: x*=min(.89/np.abs(x).max(),10**((t-l2)/20))
        put('sfx_'+n+('' if k==1 else f'_{k}'),x); rep.append((n,k,round(len(x)/SR,2),round(loud(x),1),t,round(pk,1)))
for n,src,mx,t in (('kazan','kazan',5,-13),('kaybet','kaybet',4,-15),('bolge','bolge',6,-13)):
    x=load(src,False); m=x.mean(1); e=env(m); on=np.where(e>e.max()*.012)[0]; a=max(0,on[0]*220-200); b=min(len(x),on[-1]*220+int(.25*SR)); x=x[a:b][:int(mx*SR)].copy(); f=int(.35*SR); x[-f:]*=(np.cos(np.linspace(0,np.pi/2,f))**2)[:,None]
    l=10*np.log10((kw(x)**2).mean(0).sum()); x*=10**((t-l)/20); g=lim(np.abs(x).max(1)); s=np.where(np.abs(x).max(1)>1e-9,g/np.maximum(np.abs(x).max(1),1e-9),1); x*=s[:,None]; put('sfx_'+n,x); rep.append((n,1,round(len(x)/SR,2),round(10*np.log10((kw(x)**2).mean(0).sum()),1),t,''))
for r in rep: print(*r)

# ---------- Donen muzikler ----------
from scipy.signal import resample_poly
def feat(m):   # 20 ms adimli, 48 bantli log tayf
    m2=resample_poly(m,1,2); sr=SR//2; hop=int(.02*sr); f,t,Z=stft(m2,sr,nperseg=2048,noverlap=2048-hop,boundary=None); P=np.abs(Z)**2
    ed=np.geomspace(80,9000,49); B=np.array([P[(f>=a)&(f<b)].sum(0) if ((f>=a)&(f<b)).any() else P[np.argmin(abs(f-a))] for a,b in zip(ed[:-1],ed[1:])]); L=np.log10(B+1e-8); return (L-L.mean(1,keepdims=True))/(L.std(1,keepdims=True)+1e-6)
def loop(src,out,t=-18):
    x=load(src,False); m=x.mean(1); F=feat(m); n=F.shape[1]; W=100   # 2 sn pencere
    best=(-9,)
    for s in range(150,600,2):          # 3-12 sn arasi giris
        A=F[:,s-W//2:s+W//2]; 
        for e in range(max(s+3000,n-1000),n-W//2-25,1):
            B=F[:,e-W//2:e+W//2]
            if B.shape[1]<W: continue
            c=(A*B).mean()/np.sqrt((A*A).mean()*(B*B).mean())
            if c>best[0]: best=(c,s,e)
    c,s,e=best; a=int((s*.02+1024/(SR/2))*SR); b=int((e*.02+1024/(SR/2))*SR)
    # ince hizalama: +-12 ms dalga bicimi uyumu
    w=int(.25*SR); r=m[a-w:a+w]; off=max(range(-530,531,2),key=lambda d:np.dot(r,m[b+d-w:b+d+w])/np.sqrt(np.dot(m[b+d-w:b+d+w],m[b+d-w:b+d+w])+1e-9)); b+=off
    y=x[a:b].copy(); f=int(.35*SR); k=np.linspace(0,np.pi/2,f)[:,None]; y[-f:]=y[-f:]*np.cos(k)+x[a-f:a]*np.sin(k)
    cc=np.corrcoef(y[-f:].mean(1),x[a-f:a].mean(1))[0,1]
    l=10*np.log10((kw(y)**2).mean(0).sum())-.691; y*=10**((t-l)/20); pk=np.abs(y).max(); 
    if pk>.89: g=np.abs(y).max(1); y*=(lim(g)/np.maximum(g,1e-9))[:,None]
    wavfile.write(f'{O}/{out}.wav',SR,(np.clip(y,-1,1)*32767).round().astype(np.int16))
    print(out,src,'donus benzerligi',round(c,3),'bas',round(a/SR,2),'son',round(b/SR,2),'uzunluk',round(len(y)/SR,1),'dalga',round(cc,2),'tepe',round(db(pk),1))
if 'muziksiz' not in sys.argv:
    for n in ('muzik_anasayfa','muzik_oyun','muzik_gece'):
        loop(n,n); loop(n+'_b',n+'_b')
