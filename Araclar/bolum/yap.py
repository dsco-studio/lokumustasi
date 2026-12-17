import glob,sys,re
FROM=dict(z=37,c=37,A=61,B=61,C=61,D=61,E=61,m=97,g=133,f=181,v=229)
FROM.update({'>':289,'<':289,'^':289,'u':289,'x':349,'y':349})
H={'>':'<','<':'>','x':'y','y':'x'}; Vv={'^':'u','u':'^','x':'y','y':'x'}
R={'>':'<','<':'>','^':'u','u':'^','x':'y','y':'x'}
t=lambda s,m:''.join(m.get(c,c) for c in s)
def ex(mode,r):
    n=len(r); w=len(r[0])
    if mode=='F': return r
    def mir(r,n): return [a+t(a[::-1][n%2:],H) for a in r]
    if mode=='M': assert w==(n+1)//2,(w,n); return mir(r,n)
    if mode=='Q':
        N=8 if n==4 else 9; assert w==n; r=mir(r,N); return r+[t(a,Vv) for a in r[::-1][N%2:]]
    if mode=='V':
        assert (n,w) in((4,8),(5,9)); return r+[t(a,Vv) for a in r[::-1][w%2:]]
    if mode=='R':
        assert (n,w) in((4,8),(5,9)); return r+[t(a[::-1],R) for a in r[::-1][w%2:]]
    raise Exception(mode)
L={}; err=0
for f in sorted(glob.glob('d/*.txt')):
    for ln in open(f):
        ln=ln.strip()
        if not ln or ln[0]=='#': continue
        try:
            a,ext,rows=ln.split('|'); p=a.split(' ',2); n=int(p[0]); r=ex(p[1],rows.split())
            N=len(r); assert N in(8,9) and all(len(x)==N for x in r),'boyut %s'%[len(x) for x in r]
            s=''.join(r); bad=set(s)-set('._123jksoqhpzcABCDEmfgv><^uxy'); assert not bad,bad
            assert n not in L,'cift'
            for c in set(s): assert n>=FROM.get(c,0) or n in(0,),c+' erken'
            assert s.count('x')==s.count('y')<=1,'gecit'
            e=ext.split(); g=set()
            K={'s':'s','q':'s','k':'sj','j':'j','1':'b','2':'b','3':'b','h':'h','z':'z','c':'z','m':'m','g':'g','f':'f','v':'v','p':'p'}
            for c in s: g|=set('A' if c in 'ABCDE' else K.get(c,''))
            for x in e:
                if x[0]=='-': assert x[1:] in g,'yok '+x; g.discard(x[1:])
            if 'm' in g: assert 's' in g,'semaver serbetsiz'
            o=any(c in 'oq' for c in s); bb=[x for x in e if x[0]=='b']; assert o or not bb,'ocak yok'
            if o: assert bb,'baklava sayisi yok'
            cc=[x for x in e if x[0]=='c']; cn=len(cc[0][1:].split(',')) if cc else 0
            tot=len(g)+(1 if bb else 0)+cn; assert 1<=tot<=3 or (tot==4 and False),'hedef %d %s'%(tot,g)
            if len([c for c in s if c in '.sopqgv<>^ujk'])<36: print(n,'dar',len([c for c in s if c in '.sopqgv<>^ujk']))
            for yy,row in enumerate(r):
                for m in re.finditer('>+|<+',row):
                    if len(m[0])<3: print(n,'kisa bant')
            # tek basina hucre
            for y in range(N):
                for x in range(N):
                    if r[y][x]!='_' and not any(0<=y+b<N and 0<=x+a<N and r[y+b][x+a]!='_' for a,b in((1,0),(-1,0),(0,1),(0,-1))): print(n,'yalniz hucre',y,x)
            assert not any('|'.join(r)==q[2] for q in L.values()),'ayni tahta'
            L[n]=(p[2],ext,'|'.join(r),tot)
        except Exception as ex_: err+=1; print('HATA',ln[:40],repr(ex_))
print(len(L),'bolum, hata',err)
import collections
miss=[n for n in range(21,501) if n not in L and n!=25]; print('eksik',len(miss),miss[:5])
if __name__=='__main__':
    sb=['// 21-500 arasi bolumlerin elle cizilmis tahtalari (25: LULevels.Hand). Satirlar yukaridan asagi, harfler LULevelDef basinda.',
    '// Bicim: "hedefler; satir|satir|..."  c0,3 = renk hedefi (sayisi LULevelTable.Load) · b6 = 6 baklava · k4/k6 = tas rengi sayisi · -s = tahtada var ama hedef degil',
    '// Tahtada bulunan her engel kendiliginden hedef olur. Tahtayi degistirince zorluk botunu calistir (Araclar/bot/OKU.txt).','public static class LULevelMaps','{','    public const int First = 21;','    public static readonly string[] Rows =','    {']
    for n in range(21,501):
        if n==25: sb.append('        null,'); continue
        if n in L: q=L[n]; sb.append('        "%s;%s",   // %d %s'%(' '.join(q[1].split()),q[2],n,q[0]))
        else: sb.append('        null,   // %d'%n)
    sb+=['    };','}','']; open('LULevelMaps.cs','w').write('\n'.join(sb))
