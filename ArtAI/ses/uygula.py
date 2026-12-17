import os
R=os.path.expanduser('~/mnt/LokumUstasi/LokumUstasi/Assets/LokumUstasi/'); H=os.path.dirname(os.path.abspath(__file__))+'/'
class F:
    def __init__(s,p): s.p=R+'Scripts/'+p; b=open(s.p,'rb').read(); s.bom=b[:3]==b'\xef\xbb\xbf'; t=b.decode('utf-8-sig'); s.cr='\r\n' in t; s.t=t.replace('\r\n','\n')
    def r(s,a,b,n=1): assert s.t.count(a)==n,(s.p,a[:70],s.t.count(a)); s.t=s.t.replace(a,b)
    def out(s): return (b'\xef\xbb\xbf' if s.bom else b'')+(s.t.replace('\n','\r\n') if s.cr else s.t).encode()
v=F('LUBoardView.cs')
v.r('''            // gecersiz: gidip geri gel
''','''            // gecersiz: gidip geri gel
            LUAudio.Invalid();
''')
v.r('if (st.effects.Count > 0) { LUAudio.Special(); LUAudio.Vibe();','if (st.effects.Count > 0) { foreach (var fx in st.effects) LUAudio.Effect(fx.sp); LUAudio.Vibe();')
v.r('''LUUI.Hex("C9965A"), 8); UpdateStatic(q.x, q.y); }''','''LUUI.Hex("C9965A"), 8); UpdateStatic(q.x, q.y); LUAudio.Box(); }''')
v.r('new Color(0.85f, 0.95f, 1f), 8); UpdateStatic(q.x, q.y); }','new Color(0.85f, 0.95f, 1f), 8); UpdateStatic(q.x, q.y); LUAudio.Jar(); }')
v.r('LUUI.Hex("F2B233"), 8); UpdateStatic(q.x, q.y); }','LUUI.Hex("F2B233"), 8); UpdateStatic(q.x, q.y); LUAudio.Honey(); }')
v.r('Burst(Pos(o.x, o.y), col, o.gone ? 14 : 7); UpdateStatic(o.x, o.y);','Burst(Pos(o.x, o.y), col, o.gone ? 14 : 7); UpdateStatic(o.x, o.y); LUAudio.Obstacle(o.kind, o.gone);')
v.r('new Color(1, 1, 1, 0.8f), 6); UpdateStatic(q.x, q.y); }','new Color(1, 1, 1, 0.8f), 6); UpdateStatic(q.x, q.y); LUAudio.Steam(); }')
v.r('foreach (var q in st.birdHit) StartCoroutine(Served(Pos(q.x, q.y), LUSprites.BirdFly));','foreach (var q in st.birdHit) { StartCoroutine(Served(Pos(q.x, q.y), LUSprites.BirdFly)); LUAudio.Bird(); }')
v.r('LUUI.Hex("F0A640"), 5); UpdateStatic(q.x, q.y); }','LUUI.Hex("F0A640"), 5); UpdateStatic(q.x, q.y); LUAudio.Syrup(); }')
v.r('''        LUAudio.Oven();
        foreach (var g in got)''','''        LUAudio.Package();
        foreach (var g in got)''')
v.r('if (t.honey.HasValue) yield return HoneyGrow(t.honey.Value);','if (t.honey.HasValue) { LUAudio.Honey(true); yield return HoneyGrow(t.honey.Value); }')
v.r('''        if (t.hops.Count > 0)
        {
''','''        if (t.hops.Count > 0)
        {
            LUAudio.Bird(true);
''')
v.r('LUAudio.Special(); LUAudio.Vibe();\n            foreach (var q in t.boils)','LUAudio.Boil(); LUAudio.Vibe();\n            foreach (var q in t.boils)')
v.r('''        if (t.beans.Count > 0)
        {
''','''        if (t.beans.Count > 0)
        {
            LUAudio.Beans();
''')
v.r('''            LUAudio.Swap();
            const float dur = 0.24f;''','''            LUAudio.Belt();
            const float dur = 0.24f;''')
v.r('''        Changed?.Invoke();
        yield return PlayStep(st);
        yield return Settle();
    }

    public void ArmTool''','''        Changed?.Invoke();
        if (kind == 0) LUAudio.Hammer(); else LUAudio.Ladle();
        yield return PlayStep(st);
        yield return Settle();
    }

    public void ArmTool''')
v.r('''        // kucul - renk degistir - buyu
''','''        LUAudio.Mix();
        // kucul - renk degistir - buyu
''')
v.r('''            Tip?.Invoke(LULoc.T("hud.shuffled"));
''','''            Tip?.Invoke(LULoc.T("hud.shuffled"));
            LUAudio.Mix();
''')
v.r('''        B.Restore(undo.Pop());
        UndosUsed++;''','''        LUAudio.Undo();
        B.Restore(undo.Pop());
        UndosUsed++;''')
a=F('LUApp.cs')
a.r('LUAudio.Music("muzik_oyun");','LUAudio.Music(LUAudio.TrackFor(number));')
a.r('''        MapNext = true; Menu.Show(0); MapNext = false;
''','''        LUAudio.Music("muzik_anasayfa");
        MapNext = true; Menu.Show(0); MapNext = false;
''')
m=F('LUMap.cs')
m.r('''            LUAudio.Coin();
            cheerUntil''','''            LUAudio.Star();
            cheerUntil''')
m.r('''            LUAudio.Swap();
            Dust(b''','''            LUAudio.Hop();
            Dust(b''')
m.r('LUAudio.Unlock(); LUAudio.Vibe();','LUAudio.Obstacle(LUObs.Chest, true); LUAudio.Vibe();')
m.r('''        LUAudio.Special();
        cheerUntil''','''        LUAudio.Clouds();
        cheerUntil''')
m.r('''        LUAudio.Win();
        // "Vitrin"''','''        LUAudio.Region();
        // "Vitrin"''')
g=F('LUGift.cs'); g.r('''        LUAudio.Coin(); LUAudio.Vibe();
        if (LUGiftData.IsBig(d)) LUAudio.Win();''','''        LUAudio.Gift(); LUAudio.Vibe();
        if (LUGiftData.IsBig(d)) LUAudio.Win();''')
d=F('LUDukkan.cs'); d.r('''        LUAudio.Unlock();
        if (areaDone) Celebrate''','''        LUAudio.Repair();
        if (areaDone) LUAudio.Region();
        if (areaDone) Celebrate''')
r=F('LUResult.cs'); r.r('''        StartCoroutine(LUUI.Pop(starTile, 0.4f, 0.3f));
''','''        StartCoroutine(LUUI.Pop(starTile, 0.4f, 0.3f));
        LUAudio.Star();
''')
h=F('LUHud.cs')
h.r('''        goalSlots.Clear();
        var goals = V.B.goals;''','''        goalSlots.Clear();
        goalsMet = -1; movesShown = -1;
        var goals = V.B.goals;''')
h.r('''    public void Refresh()
    {
        if (V == null || V.B == null || goalSlots.Count == 0''','''    int goalsMet = -1, movesShown = -1;   // hedef tamamlaninca ve 5 hamle kalinca ses

    public void Refresh()
    {
        if (V == null || V.B == null || goalSlots.Count == 0''')
h.r('''        movesText.text = b.moves.ToString();
''','''        movesText.text = b.moves.ToString();
        int met = 0;
        foreach (var g in b.goals) if (g.Met) met++;
        if (goalsMet >= 0 && met > goalsMet) LUAudio.Goal();
        if (movesShown > 5 && b.moves == 5 && met < b.goals.Count) LUAudio.FewMoves();
        goalsMet = met; movesShown = b.moves;
''')
L=[v,a,m,g,d,r,h]
for f in L: open(f.p,'wb').write(f.out())
for s,t in (('LUAudio.cs','Scripts/LUAudio.cs'),('LUAudioImporter.cs','Editor/LUAudioImporter.cs')): open(R+t,'wb').write(open(H+s,'rb').read())
A=R+'Resources/Audio/'; os.makedirs(A,exist_ok=True)
for n in sorted(os.listdir(H+'son')): open(A+n,'wb').write(open(H+'son/'+n,'rb').read())
print('tamam',len(os.listdir(A)))
