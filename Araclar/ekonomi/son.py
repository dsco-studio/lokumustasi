import statistics as st, sim
A=sim.ESKI
B=dict(A,cont=[500,700,900],base=[25,40,60],per=5,ad=150)
C=dict(B,cont=[600,800,1000])
for ad,E in (('ESKI',A),('B 500',B),('C 600',C)):
    for nm,sk,att,adv in (('gunde 10, reklamsiz',.88,10,0),('gunde 20, reklam bazen',.88,20,.4),('gunde 40, cok reklam',.88,40,.9),('usta, gunde 25',.78,25,.3)):
        X=[sim.sim(E,sk,att,adv,s) for s in range(12)]
        m={k:round(st.mean(x[k] for x in X),1) for k in X[0]}
        print(ad,'|',nm,'| gun',m['gun'],'gelir/bolum',m['gelir'],'kac bolumde 1 devam %.1f'%(E['cont'][0]/m['gelir']),'altinla devam',m['devam_altin'],'yetmedigi an',m['yetmedi'],'kalan',m['g500'])
print('paketler TL/+5 (ilk):')
for nm,tl,eski,yeni in (('kucuk',59.99,1000,3000),('orta',199.99,3500,12000),('buyuk',399.99,9000,28000)):
    print(nm,'eski %.0f TL'%(tl/eski*900),'yeni %.1f TL'%(tl/yeni*500),'yeni kac hak',yeni//500,'altin/TL %.0f'%(yeni/tl))
