import numpy as np
from skimage import measure
def elips(p,c,r):
    r=np.array(r,float); q=(p-np.array(c))/r; k0=np.linalg.norm(q,axis=-1); k1=np.linalg.norm(q/r,axis=-1); return k0*(k0-1)/np.maximum(k1,1e-6)
def super_(p,c,r,n=2.5):   # yumusak kutu (superelips)
    r=np.array(r,float); q=np.abs((p-np.array(c))/r); k=(q**n).sum(-1)**(1/n); return (k-1)*r.min()
def koni(p,a,b,ra,rb,yas=1.0):   # yuvarlatilmis konik kapsul; yas: y ekseninde basiklik
    p=p.copy(); a=np.array(a,float); b=np.array(b,float); p[...,1]=a[1]+(p[...,1]-a[1])/yas; b=b.copy(); b[1]=a[1]+(b[1]-a[1])/yas
    ab=b-a; t=np.clip(((p-a)@ab)/(ab@ab),0,1); return np.linalg.norm(p-(a+t[...,None]*ab),axis=-1)-(ra+(rb-ra)*t)
def kutu(p,c,b,r=0.05):
    q=np.abs(p-np.array(c))-np.array(b)+r; return np.linalg.norm(np.maximum(q,0),axis=-1)+np.minimum(q.max(-1),0)-r
def silindir(p,c,r,hh,yu=0.03):
    q=p-np.array(c); d=np.stack([np.linalg.norm(q[...,:2],axis=-1)-r+yu,np.abs(q[...,2])-hh+yu],-1); return np.minimum(d.max(-1),0)+np.linalg.norm(np.maximum(d,0),axis=-1)-yu
def halka(p,c,R,r):
    q=p-np.array(c); d=np.linalg.norm(q[...,:2],axis=-1)-R; return np.sqrt(d*d+q[...,2]**2)-r
def bir(a,b,k=0.05):   # yumusak birlesim
    h=np.clip(0.5+0.5*(b-a)/k,0,1); return b*(1-h)+a*h-k*h*(1-h)
def cik(a,b,k=0.02):   # a - b
    h=np.clip(0.5-0.5*(a+b)/k,0,1); return a*(1-h)+(-b)*h+k*h*(1-h)
def orgu(f,alt,ust,adim):
    alt=np.array(alt,float); ust=np.array(ust,float); n=np.ceil((ust-alt)/adim).astype(int)+1
    g=np.stack(np.meshgrid(*[alt[i]+np.arange(n[i])*adim for i in range(3)],indexing='ij'),-1)
    v=f(g.reshape(-1,3)).reshape(n); V,F,_,_=measure.marching_cubes(v,0,spacing=(adim,)*3); V=V+alt; return V,F
def egim(f,V,e=0.004):
    N=np.stack([f(V+np.eye(3)[i]*e)-f(V-np.eye(3)[i]*e) for i in range(3)],-1); return N/np.maximum(np.linalg.norm(N,axis=-1,keepdims=True),1e-9)
def yum(x,a,b): t=np.clip((x-a)/(b-a),0,1); return t*t*(3-2*t)
