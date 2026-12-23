"""Lokum Ustasi ek dilleri: ek1.txt + ek2.txt + ek3.txt (anahtar|de|es|fr|it|pt) -> Scripts/LULocEk.cs (URETILMIS).
Turkce ve Ingilizce LULoc.cs icinde elle durur. python3 Araclar/dil/yap.py   (yer tutucu ve eksik anahtar denetimi yapar)"""
import os,re,sys
K=os.path.dirname(os.path.abspath(__file__))+'/'; S=K+'../../LokumUstasi/Assets/LokumUstasi/Scripts/'
loc=open(S+'LULoc.cs',encoding='utf-8').read(); D={m[0]:(m[1],m[2]) for m in re.findall(r'\{ "([^"]+)", new\[\] \{ "((?:[^"\\]|\\.)*)", "((?:[^"\\]|\\.)*)" \} \}',loc)}
E={}; hata=0
for f in ('ek1','ek2','ek3'):
    for ln in open(K+f+'.txt',encoding='utf-8'):
        p=ln.rstrip('\n').split('|'); assert len(p)==6 and p[0] not in E,ln[:90]; E[p[0]]=p[1:]
for k in D:
    if k not in E: print('EKSIK',k); hata+=1
for k,v in E.items():
    if k not in D and not k.startswith('area.'): print('FAZLA',k); hata+=1
    for t in v:
        for q in ('{0}','{1}','\\n','<color=#FFC94D>'):
            if k in D and (q in D[k][1])!=(q in t): print('YER TUTUCU',k,t); hata+=1
if hata: sys.exit(1)
q=lambda s:'"'+s.replace('"','\\"')+'"'
with open(S+'LULocEk.cs','w',encoding='utf-8') as f:
    f.write('using System.Collections.Generic;\n\n// URETILMIS DOSYA, elle duzenleme: Araclar/dil/yap.py (kaynak ek1.txt, ek2.txt). Sira: de, es, fr, it, pt\npublic static class LULocEk\n{\n    public static readonly Dictionary<string, string[]> M = new Dictionary<string, string[]>\n    {\n')
    for k,v in E.items(): f.write('        { '+q(k)+', new[] { '+', '.join(map(q,v))+' } },\n')
    f.write('    };\n}\n')
print(len(E),'metin x 5 dil')
