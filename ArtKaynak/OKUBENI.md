# Lokum Ustası: kodla çizilen görseller

Bütün oyun görselleri bu Python betikleriyle üretilir (numpy + opencv + Pillow). Çıktılar
`LokumUstasi/Assets/LokumUstasi/Resources/Art/` altına yazılır; Unity `LUTextureImporter` ile Sprite olarak alır.

- `lu_render.py`: ortak araçlar (SDF şekiller, kabartma ışığı, gölge, kaydetme). `OUT` yolunu kendi makinene göre ayarla.
- `kit.py`: piksel koordinatlı çizim tuvali (Dükkân sahnesi, mağaza ikonları için).
- `pieces.py`: 6 tatlı taşı. `board.py`: özel taşlar, engeller, karolar, bakır tepsi.
- `ui.py`: düğmeler, paneller, şerit, ikonlar, arka planlar, logo. `emblem.py`: kazanma yıldızı.
- `shop.py`: Çarşı ikonları (kese, sandık, hazine, reklamsız). `knob.py`: ayar kaydırıcı topuzu.
- `dukkan.py`: Dükkân sahnesi (bölge 1 Tezgâh: arka plan + 6 eşya).
- `sheet.py`: önizleme paftası.

Yazı tipi: Baloo2-ExtraBold.ttf (Dedemin Deposu projesinden; `FONT` yolunu güncelle).
Çalıştırma: `python3 ui.py`, `python3 pieces.py` … her betik kendi dosyalarını yeniden yazar.
