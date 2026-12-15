# Lokum Ustasi - kodla cizim altyapisi (numpy). Her sey 2x cozunurlukte hesaplanir, sonra kucultulur.
import numpy as np, cv2, os
from PIL import Image

OUT = "/mnt/user-data/outputs/lu/Assets/LokumUstasi/Resources/Art"

def hexc(h, a=1.0):
    h = h.lstrip('#')
    return np.array([int(h[0:2], 16), int(h[2:4], 16), int(h[4:6], 16)], np.float32) / 255.0

def grid(W, H=None):
    H = H or W
    xs = (np.arange(W) + 0.5) / W * 2 - 1
    ys = (np.arange(H) + 0.5) / H * 2 - 1
    u = np.tile(xs, (H, 1)).astype(np.float32)
    v = np.tile(-ys[:, None], (1, W)).astype(np.float32)   # v yukari
    return u, v

def clamp01(x): return np.clip(x, 0.0, 1.0)
def smooth(a, b, x):
    t = clamp01((x - a) / (b - a)); return t * t * (3 - 2 * t)
def mix(a, b, t):
    t = t[..., None] if np.ndim(t) == 2 else t
    return a + (b - a) * t

# ---------- SDF ----------
def sd_box(u, v, bx, by, r):
    qx = np.abs(u) - bx + r; qy = np.abs(v) - by + r
    return np.sqrt(np.maximum(qx, 0) ** 2 + np.maximum(qy, 0) ** 2) + np.minimum(np.maximum(qx, qy), 0) - r
def sd_circle(u, v, cx, cy, r): return np.sqrt((u - cx) ** 2 + (v - cy) ** 2) - r
def sd_ellipse(u, v, cx, cy, rx, ry):
    return (np.sqrt(((u - cx) / rx) ** 2 + ((v - cy) / ry) ** 2) - 1) * min(rx, ry)
def smin(a, b, k):
    h = clamp01(0.5 + 0.5 * (b - a) / k); return b + (a - b) * h - k * h * (1 - h)
def sd_hex(u, v, r):
    k = (-0.866025, 0.5, 0.57735)
    x = np.abs(u); y = np.abs(v)
    d = 2 * np.minimum(k[0] * x + k[1] * y, 0)
    x = x - d * k[0]; y = y - d * k[1]
    x = x - np.clip(x, -k[2] * r, k[2] * r); y = y - r
    return np.sqrt(x * x + y * y) * np.sign(y)
def rot(u, v, a):
    c, s = np.cos(a), np.sin(a); return c * u - s * v, s * u + c * v
def sd_seg(u, v, ax, ay, bx, by):
    pax, pay = u - ax, v - ay; bax, bay = bx - ax, by - ay
    h = clamp01((pax * bax + pay * bay) / (bax * bax + bay * bay))
    return np.sqrt((pax - bax * h) ** 2 + (pay - bay * h) ** 2)
def sd_star(u, v, r, rf, n=5):
    a = np.arctan2(u, v); rr = np.sqrt(u * u + v * v)
    an = np.pi / n
    a = np.mod(a, 2 * an) - an
    p = np.stack([np.cos(a) * rr, np.abs(np.sin(a)) * rr], -1)
    k1 = np.array([np.cos(an), np.sin(an)]); m = n + (n - 2) * 0  # placeholder
    # basit yildiz: yariçap aciya gore
    return rr - (r * rf + (r - r * rf) * np.abs(np.cos(n * np.arctan2(u, v) / 2)) ** 2.2)

# ---------- gurultu ----------
def noise(W, H, cells, seed):
    rng = np.random.default_rng(seed)
    g = rng.random((cells + 3, cells + 3)).astype(np.float32)
    return cv2.resize(g, (W, H), interpolation=cv2.INTER_CUBIC)
def fbm(W, H, cells, seed, oct=4):
    t = np.zeros((H, W), np.float32); a = 0.5; tot = 0
    for i in range(oct):
        t += a * noise(W, H, cells * (2 ** i), seed + i * 17); tot += a; a *= 0.5
    return t / tot

def cover(d, px): return clamp01(0.5 - d / px)

# ---------- isik ----------
LIGHT = np.array([-0.45, 0.62, 0.64], np.float32); LIGHT /= np.linalg.norm(LIGHT)
HALF = LIGHT + np.array([0, 0, 1], np.float32); HALF /= np.linalg.norm(HALF)

def normals_from_height(h, strength):
    gy, gx = np.gradient(h)          # satir asagi = v azalir
    nx = -gx * strength; ny = gy * strength; nz = np.ones_like(h)
    l = np.sqrt(nx * nx + ny * ny + nz * nz)
    return nx / l, ny / l, nz / l

def bevel_height(d, bw, dome=0.0, u=None, v=None):
    t = clamp01(-d / bw)
    h = np.sqrt(np.maximum(0, 1 - (1 - t) ** 2))
    if dome and u is not None:
        h = h + dome * clamp01(1 - (u * u + v * v))
    return h

def shade(d, px, base, light, dark, bw=0.22, strength=None, gloss=1.0, spec_pow=38, dome=0.25, u=None, v=None,
          n=None, rim=0.35, outline=0.75, ao=0.25):
    """Govde boyama: dark -> base -> light rampasi, Blinn parlama, kenar cizgisi, alt golge."""
    S = d.shape[0]
    if n is None:
        h = bevel_height(d, bw, dome, u, v)
        nx, ny, nz = normals_from_height(h, strength if strength else S * 0.18)
    else:
        nx, ny, nz = n
    diff = clamp01(nx * LIGHT[0] + ny * LIGHT[1] + nz * LIGHT[2])
    spec = clamp01(nx * HALF[0] + ny * HALF[1] + nz * HALF[2]) ** spec_pow
    col = mix(dark, base, smooth(0.15, 0.75, diff))
    col = mix(col, light, smooth(0.78, 1.0, diff) * 0.85)
    # alt kenarda hafif golge
    if v is not None:
        col = mix(col, dark, ao * smooth(0.2, -1.0, v) * clamp01(-d / 0.3))
    # kenarda yansiyan isik (alt kisim)
    fres = (1 - nz) ** 2
    col = col + rim * (fres * smooth(0.05, -0.5, ny))[..., None] * light[None, None, :] * 0.6
    col = col + gloss * spec[..., None]
    # kenar cizgisi
    edge = smooth(px * 3.5, 0.0, -d) * outline
    col = mix(col, dark * 0.75, edge)
    a = cover(d, px)
    return np.dstack([clamp01(col), a])

def over(top, bot):
    ta = top[..., 3:4]; ba = bot[..., 3:4]
    oa = ta + ba * (1 - ta)
    oc = np.where(oa > 1e-5, (top[..., :3] * ta + bot[..., :3] * ba * (1 - ta)) / np.maximum(oa, 1e-5), 0)
    return np.dstack([oc, oa[..., 0]])

def solid(shape, col, alpha):
    return np.dstack([np.broadcast_to(col, shape + (3,)), alpha])

def drop_shadow(alpha, dx, dy, blur, opacity, color=(0.12, 0.03, 0.08)):
    H, W = alpha.shape
    M = np.float32([[1, 0, dx], [0, 1, dy]])
    sh = cv2.warpAffine(alpha, M, (W, H))
    k = int(blur) | 1
    sh = cv2.GaussianBlur(sh, (k, k), 0) * opacity
    return solid(alpha.shape, np.array(color, np.float32), sh)

def glow(alpha, blur, opacity, color):
    k = int(blur) | 1
    g = cv2.GaussianBlur(alpha, (k, k), 0) * opacity
    return solid(alpha.shape, np.array(color, np.float32), np.clip(g, 0, 1))

def save(img, path, size=None):
    """img: float RGBA (duz alfa). Premultiply ile kucultur, PNG yazar."""
    full = os.path.join(OUT, path + ".png")
    os.makedirs(os.path.dirname(full), exist_ok=True)
    rgb = img[..., :3] * img[..., 3:4]
    pm = np.dstack([rgb, img[..., 3]])
    if size:
        pm = cv2.resize(pm, size, interpolation=cv2.INTER_AREA)
    a = pm[..., 3:4]
    rgb = np.where(a > 1e-4, pm[..., :3] / np.maximum(a, 1e-4), 0)
    out = (np.dstack([clamp01(rgb), clamp01(a[..., 0])]) * 255 + 0.5).astype(np.uint8)
    Image.fromarray(out, "RGBA").save(full)
    return full


def mask_sdf(mask):
    """ikili maskeden yaklasik isaretli uzaklik (piksel): ic negatif."""
    m = (mask > 0.5).astype(np.uint8)
    dout = cv2.distanceTransform(1 - m, cv2.DIST_L2, 5)
    din = cv2.distanceTransform(m, cv2.DIST_L2, 5)
    return (dout - din).astype(np.float32)
