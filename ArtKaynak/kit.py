import sys; sys.path.insert(0, '/home/claude/art')
from lu_render import *
from PIL import ImageFont, ImageDraw, Image
FONT = "/home/claude/dedemindeposu/Dedemin Deposu/Assets/DedeminDeposu/Resources/Fonts/Baloo2-ExtraBold.ttf"
class C:
    def __init__(s, W, H):
        s.W, s.H = W, H
        s.u, s.v = grid(W, H)
        s.img = np.zeros((H, W, 4), np.float32)
    def M(s): return np.zeros((s.H, s.W), np.float32)
    def poly(s, pts):
        m = s.M(); cv2.fillPoly(m, [np.array(pts, np.int32)], 1.0, cv2.LINE_AA); return m
    def ell(s, cx, cy, rx, ry, a0=0, a1=360):
        m = s.M(); cv2.ellipse(m, (int(cx), int(cy)), (int(rx), int(ry)), 0, a0, a1, 1.0, -1, cv2.LINE_AA); return m
    def rect(s, x0, y0, x1, y1, r=0):
        yy, xx = np.mgrid[0:s.H, 0:s.W].astype(np.float32) + 0.5
        d = sd_box(xx - (x0 + x1) / 2, yy - (y0 + y1) / 2, (x1 - x0) / 2, (y1 - y0) / 2, r)
        return clamp01(0.5 - d)
    def line(s, x0, y0, x1, y1, w):
        m = s.M(); cv2.line(m, (int(x0), int(y0)), (int(x1), int(y1)), 1.0, int(w), cv2.LINE_AA); return m
    def part(s, mask, base, light, dark, bw=18, ol=5, gloss=0.8, strength=1.4, olc="3A1206"):
        d = mask_sdf(mask)
        im = shade(d, 1.0, hexc(base), hexc(light), hexc(dark), bw=bw, strength=strength, gloss=gloss, spec_pow=26, outline=0.0, u=s.u, v=s.v)
        if ol > 0:
            im = over(im, np.dstack([np.broadcast_to(hexc(olc), d.shape + (3,)), cover(d - ol, 1.0)]))
        else:
            im[..., 3] = clamp01(mask)
        return im
    def add(s, im): s.img = over(im, s.img); return s
    def flat(s, mask, col, a=1.0):
        return np.dstack([np.broadcast_to(hexc(col), mask.shape + (3,)), clamp01(mask) * a])
    def text(s, txt, x, y, size, col="FFFFFF"):
        t = Image.new("L", (s.W, s.H), 0); dr = ImageDraw.Draw(t)
        dr.text((x, y), txt, font=ImageFont.truetype(FONT, size), fill=255, anchor="mm")
        return s.flat(np.asarray(t, np.float32) / 255, col)
    def shadow(s, o=0.35, dy=10, blur=16):
        s.img = over(s.img, drop_shadow(s.img[..., 3], 0, dy, blur, o)); return s
    def save(s, path, size): return save(s.img, path, size)
GOLD = ("F5B83D", "FFF1A8", "8A5208")
COPPER = ("D27A3C", "FFC79A", "6A2A08")
WOOD = ("A0582A", "E8A070", "4A1C06")
