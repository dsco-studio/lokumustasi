import sys
R={}
for f in sys.argv[1:]:
    for l in open(f):
        p=l.rstrip('\n').split('\t')
        if p[0].isdigit(): R[int(p[0])]=p
assert len(R)==500
def arr(g): return '        0,'+''.join(('\n        ' if n%12==1 else ' ')+g(R[n])+',' for n in range(1,501))+'\n    };\n'
open('LULevelTable.cs','w').write('// Zorluk botu yazdi (17.12.2026, bolum basina 200 oyun). Elle degistirme: LULevels.TargetRate ya da LULevelMaps degisince botu calistir.\npublic static class LULevelTable\n{\n    public static readonly int[] Moves =\n    {\n'+arr(lambda p:p[3])+'\n    // renk hedefinin tas sayisi (renk hedefi olmayan bolumde kullanilmaz)\n    public static readonly float[] Load =\n    {\n'+arr(lambda p:str(round(float(p[7])))+'f')+'}\n')
open('son.txt','w').write('\n'.join('\t'.join(R[n]) for n in range(1,501))+'\n')
