import statistics as st
from sim import D
for s in (1,.88):
    w0=[];w3=[];w5=[];sv=[]
    for n in range(13,501):
        t,m,r=D[n,0]; u=[x*s for x in r]; v=[x*s for x in D[n,3][2]]
        w0.append(sum(x<=m for x in u)/len(u)); w5.append(sum(x<=m+5 for x in u)/len(u)); w3.append(sum(x<=m for x in v)/len(v))
        sv.append(sorted(u)[50]-sorted(v)[50])
    print(s,'duz %.3f  +5 %.3f  3 tas %.3f  3 tas kac hamle kazandirir %.1f'%(st.mean(w0),st.mean(w5),st.mean(w3),st.mean(sv)))
