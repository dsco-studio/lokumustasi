import random,statistics as st
D={}
for l in open('dag.txt'):
    n,t,m,sp,r=l.split('\t'); D[int(n),int(sp)]=(int(t),int(m),[int(x) if int(x)>0 else 99 for x in r.split(',')])
COST=[[1,2,3,5,6,7],[3,4,5,7,8,9],[5,6,7,9,10,11],[7,8,9,11,12,13],[9,10,11,13,14,15],[11,12,13,15,16,17],[11,12,13,15,16,17],[12,13,14,16,18,19]]
T=[(c,i==5) for a in COST for i,c in enumerate(a)]
# ozet: kazanma, artan hamle, +5 ise yarama
for nm,s in (('bot',1.0),('iyi',0.88),('cok iyi',0.78)):
    for a,b in ((1,60),(61,240),(241,500)):
        W=[];L=[];C=[]
        for n in range(a,b+1):
            t,m,r=D[n,0]; u=[x*s for x in r]
            W.append(sum(x<=m for x in u)/len(u)); L+= [m-x for x in u if x<=m]; C+=[x<=m+5 for x in u if x>m]
        print(nm,a,b,'kazanma %.0f%%'%(100*st.mean(W)),'artan hamle %.1f'%st.mean(L),'+5 kurtarir %.0f%%'%(100*st.mean(C)))
def sim(E,skill,att,ads,seed,spend=True):
    R=random.Random(seed); gold=200; day=0; left=0; streak=0; stars=0; task=0; chest=0; gi=0
    inc=dict(bolum=0,sandik=0,dukkan=0,hediye=0,reklam=0); cont=0; contg=0; boosters=0; tries=0; afford=[]; denied=0; spentg=0; G={}
    n=1
    while n<=500:
        if left<=0:
            day+=1; left=att
            g=E['gift'][gi%30]; gi+=1; gold+=g; inc['hediye']+=g
            if ads: 
                gold+=E['ad']*E['adn']*ads; inc['reklam']+=E['ad']*E['adn']*ads
        left-=1; tries+=1
        sp=3 if R.random()<min(3,streak)/3 else 0
        t,m,r=D[n,sp]; need=R.choice(r)*skill; mv=m; adc=0; gc=0; won=False
        while True:
            if need<=mv: won=True;break
            ex=need-mv
            if ex>9 and R.random()<.8: break      # umutsuz, birakir
            if ads and adc<2 and R.random()<ads: adc+=1; mv+=5; continue
            p=E['cont'][min(gc,len(E['cont'])-1)]
            if gold>=p and spend: gold-=p; spentg+=p; gc+=1; contg+=1; mv+=5; continue
            denied+=1; break
        cont+=adc
        if won:
            lv=0 if (adc or gc) else int(mv-need)
            lv=max(0,int(mv-need)); a=E['base'][t]+E['per']*lv; gold+=a; inc['bolum']+=a
            streak+=1; stars+=1; chest+=1+t
            if chest>=6: chest-=6; gold+=E['chest']; inc['sandik']+=E['chest']; boosters+=1
            while task<48 and stars>=T[task][0]:
                c,e=T[task]; stars-=c; task+=1; a=max(E['tmin'],E['tstar']*c)+(E['area'] if e else 0); gold+=a; inc['dukkan']+=a
            n+=1
            if n in(60,240,500): G[n]=int(gold)
        else: streak=0
    tot=sum(inc.values())
    return dict(gun=day,deneme=tries,gelir=round(tot/500,1),devam_altin=contg,yetmedi=denied,**{k:round(v/500,1) for k,v in inc.items()},**{'g%d'%k:v for k,v in G.items()})
giftO=[100,0,120,0,150,0,500,150,0,180,0,200,0,750,200,0,220,0,250,0,1000,250,0,280,0,300,0,0,350,2000]
ESKI=dict(gift=giftO,ad=100,adn=3,cont=[900],base=[20,20,20],per=3,chest=100,tmin=40,tstar=20,area=400)
giftN=[50,0,60,0,70,0,250,80,0,90,0,100,0,350,100,0,110,0,120,0,450,130,0,140,0,150,0,0,170,800]
YENI=dict(gift=giftN,ad=50,adn=3,cont=[300,450,600],base=[20,30,40],per=2,chest=60,tmin=30,tstar=10,area=200)
if __name__=='__main__':
    for ad,E in (('ESKI',ESKI),('YENI',YENI)):
        for nm,sk,att,adv in (('gunde 10, reklamsiz',.88,10,0),('gunde 20, reklam bazen',.88,20,.4),('gunde 40, cok reklam',.88,40,.9),('usta, gunde 25',.78,25,.3)):
            X=[sim(E,sk,att,adv,s) for s in range(12)]
            print(ad,nm,{k:round(st.mean(x[k] for x in X),1) for k in X[0]})
