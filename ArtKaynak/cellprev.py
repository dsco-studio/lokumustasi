from PIL import Image
T=lambda p: Image.open(p).convert('RGBA')
cell=200
def comp(layers):
    out=Image.new('RGBA',(cell,cell),(90,46,68,255)); out.alpha_composite(T('Board/karo_a.png').resize((cell,cell)))
    for p,s in layers:
        im=T(p); n=int(cell*s); im=im.resize((n,n)); out.alpha_composite(im,((cell-n)//2,(cell-n)//2))
    return out
cells=[comp([('Board/serbet.png',0.98),('Pieces/lokum_gul.png',1.1),('Board/serbet_ust.png',0.98)]),
       comp([('Pieces/akide_nane.png',1.1),('Board/kavanoz.png',1.0)]),
       comp([('Board/kutu1.png',0.98)]),comp([('Board/kutu2.png',0.98)]),comp([('Board/kutu3.png',0.98)])]
W=Image.new('RGBA',(cell*5,cell),(60,20,40,255))
for i,c in enumerate(cells): W.alpha_composite(c,(i*cell,0))
W.save('/tmp/cells.png')
