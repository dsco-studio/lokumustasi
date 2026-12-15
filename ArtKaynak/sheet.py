import sys, glob
from PIL import Image
files = sys.argv[2:]; out = sys.argv[1]
ims = [Image.open(f).convert("RGBA") for f in files]
cell = 260; cols = min(6, len(ims)); rows = (len(ims) + cols - 1) // cols
bg = Image.new("RGBA", (cols * cell, rows * cell), (92, 46, 68, 255))
for i, im in enumerate(ims):
    im.thumbnail((cell - 4, cell - 4))
    x = (i % cols) * cell + (cell - im.width) // 2; y = (i // cols) * cell + (cell - im.height) // 2
    bg.alpha_composite(im, (x, y))
bg.save(out)
