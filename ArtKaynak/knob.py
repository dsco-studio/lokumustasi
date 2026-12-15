from kit import *
c = C(256, 256)
c.add(c.part(c.ell(128, 124, 100, 100), "EC4F8C", "FFC0DA", "8A1446", bw=40, ol=7, gloss=1.4))
c.add(c.part(c.ell(128, 124, 46, 46), "FFF0D8", "FFFFFF", "C89870", bw=18, ol=0, gloss=0.8))
c.shadow(0.4, 8, 12)
c.save("UI/topuz", (128, 128))
