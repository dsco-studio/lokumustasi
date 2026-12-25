"""WebGL index.html'ine dikey (telefon oranli) tam ekran stili ekler. python3 webgl_tam_ekran.py <index.html>"""
import sys
p = sys.argv[1]; s = open(p, encoding="utf-8").read()
CSS = """<style id="co-tam-ekran">
html,body{margin:0;height:100%;background:#f6cdb9;overflow:hidden}
#unity-container{position:fixed!important;top:0!important;left:50%!important;transform:translateX(-50%)!important;
  width:min(100vw,calc(100vh * 0.4615))!important;height:100vh!important}
@supports (height:100dvh){#unity-container{width:min(100vw,calc(100dvh * 0.4615))!important;height:100dvh!important}}
#unity-logo{display:none!important}
#unity-loading-bar{top:auto!important;bottom:12%!important}
#unity-fullscreen-container{width:100%!important;height:100%!important}
#unity-canvas{width:100%!important;height:100%!important;background:#f6cdb9}
#unity-footer{display:none!important}
</style>
"""
if len(sys.argv) > 2 and sys.argv[2] == "--tur":
    # ekran turu: gorunum zaten telefon oraninda, tuvali dogrudan pencereye yay
    CSS = """<style id="co-tam-ekran">
html,body{margin:0;width:100%;height:100%;overflow:hidden;background:#f6cdb9}
#unity-container{position:fixed!important;left:0!important;top:0!important;width:100vw!important;height:100vh!important;transform:none!important}
#unity-fullscreen-container{width:100%!important;height:100%!important}
#unity-canvas{width:100vw!important;height:100vh!important}
#unity-footer{display:none!important}
</style>
"""
if "co-tam-ekran" not in s:
    s = s.replace("</head>", CSS + "</head>", 1)
s = s.replace('<title>Unity Web Player | Lokum Ustasi</title>', '<title>Lokum Ustası</title>')
# onbellek kirici: derleme dosyalari ayni adli, tarayici eskisini getirmesin
import os, time
v = os.environ.get("GITHUB_RUN_NUMBER") or str(int(time.time()))
for f in ("WebGL.loader.js", "WebGL.data", "WebGL.framework.js", "WebGL.wasm"):
    s = s.replace('"/' + f + '"', '"/' + f + '?v=' + v + '"')
open(p, "w", encoding="utf-8").write(s)
print("tam ekran stili eklendi:", p)
