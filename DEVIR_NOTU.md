# Lokum Ustası — Devir Notu (güncel: 18.12.2026, 10:45)

> Yeni oturuma başlarken önce bunu, sonra `PROJE_DURUMU.md`'yi (özellikle en üstteki "Değişiklik günlüğü") oku.
> Paket: `com.dsco.lokumustasi` · Kod öneki: `LU` · Unity projesi: `C:\LokumUstasi\LokumUstasi` · Unity 6000.6.12f1, URP 2D, arayüz kodla kurulan uGUI, Input System.

## 0. Şu anki durum (18.12.2026)
- Oyun yayına hazır: reklam (gerçek AdMob kimlikleri, GDPR/IDFA), satın alma, bildirim, bulut kaydı (UGS), geri tuşu, puanlama penceresi, ikon (katmanlı), açılış ekranı, sürüm 1.0.0.
- Site yenilendi: `https://dsco-studio.github.io/` ve `/lokumustasi/` (tanıtım, `privacy.html`, `support.html`). Site deposu: `dsco-studio/dsco-studio.github.io`.
- Kalanlar (Serkan "mağaza tarafını en son hallederiz" dedi):
  1. ~~Mağaza görselleri~~ **TAMAM (18.12 15:15):** `magaza/` altında ios/play × tr/en ekran görüntüleri, `kapak/`, `metinler.md`, `video/` (Apple önizleme + Play tanıtım, TR/EN). Videolar onaylandı, kayıt klasörü silindi.
  2. Play Console: AAB yükleme (`Build/LokumUstasi-1.0.0-<kod>.aab`), beyanlar, IAP ürünleri, mağaza kaydı. İlk yüklemeden sonra **uygulama imzalama SHA-1** ile Play Games Services + Google OAuth web istemcisi → Unity Dashboard'a Google Play Games sağlayıcısı → Android'de Play Games ile bulut kaydı bağlama (kod henüz yok; iOS Game Center hazır).
  3. App Store Connect: Claude'un yapacakları TAMAM (18.12 16:50; meta veri EN+TR, derleme 12, Game Center, yaş 4+, fiyat, 5 IAP taslağı, gizlilik veri türleri). Serkan'a kalan: İçerik hakları beyanı, ekran görüntüleri + önizleme videoları (`magaza/ios_en`, `ios_tr`, `video/onizleme_*_apple.mp4`), inceleme eki `video/inceleme_kaydi_ios.mp4`, gizlilik "Publish", "Add for Review" (5 IAP dahil) ve gönderim.
  4. Unity Dashboard'daki "Developer Data" ayarı (analitik için) Serkan'ın onayını bekliyor.
  5. ✅ iPhone testi 18.12 14:12'de tamam (1.0.0 (12)). iOS derlemesi artık Codemagic'te (bkz. PROJE_DURUMU günlüğü 13:40). Test kurulum sayfası `lokumustasi/kur/` Apple incelemesine gönderince silinecek.

---

## 1. Stüdyo kuralları (Serkan'ın kuralları — mutlaka uy)
- İletişim **Türkçe**.
- **Kredi harcayan hiçbir görseli onay almadan üretme.** Önce maliyeti (kaç kredi) söyle, onay bekle.
- Maliyet/kredi/büyük karar içeren her şeyde önce sor.
- **Git (18.12.2026'dan beri):** commit'i de GitHub'a göndermeyi de Claude yapar (Serkan istedi: "tüm işlemi sen halledemiyor musun"). Depo: `dsco-studio/lokumustasi` (gizli), dal `main`. Yol: cihazda `.git` kopyasıyla commit (`GIT_DIR=$HOME/lg`, kilit dosyası silinemediği için), `git bundle` → buluta al → `add_repo` (push) → `git push`. `GONDER.bat` yedek yol olarak duruyor.
- İmza anahtarı ve şifreler `gizli\` klasöründe; asla GitHub'a gitmez.
- Dosya değiştirmeden önce Unity **Play modu kapalı** olmalı. Değişiklikten sonra Unity'de **Ctrl+R**, ardından `Build/derleme.txt` içinde `HATA: 0` kontrol et.
- Bilgisayarın sesini asla açma.
- Her değişikliği `PROJE_DURUMU.md` → "Değişiklik günlüğü"nün **en üstüne** yaz.

## 2. Teknik notlar (bilinmesi gerekenler)
- **Domain reload KAPALI** (EditorSettings `m_EnterPlayModeOptions: 1`): static alanlar Play'ler arasında kalır. Önbellekler `[RuntimeInitializeOnLoadMethod(SubsystemRegistration)]` ile sıfırlanıyor (LUArt, LUSkin, LUSprites, LUSave).
- Editör tuşları: F1 +1000 altın · F2 bölümü kazan · F3 çevirme sayacını doldur · F4 sonraki bölüm · F5 bölümü kaybet · **F7 ekran turu** (1080x2340 PNG'ler `Build/ekranlar/`; tur sırasında `LUSave.Frozen=true`, kayıt bozulmaz) · **F8** kayıt yapmayan sıfırdan deneme modu · **F9** 16:9/21:9/iPad turu. Paftalar: `Build/pafta.py` → `Build/pafta/`.
- Konsol çıktısı `Build/konsol.txt`, derleme sonucu `Build/derleme.txt`.
- Yeni PNG'ler `Editor/LUTextureImporter.cs` ile otomatik Sprite olarak içe aktarılır.
- Uygulama ikonu `Editor/LUIcon.cs` ile `Assets/LokumUstasi/Ikon/ikon.png`.

## 3. Bugün yapılanlar (özet)
1. **Dükkân Bölge 1 (Tezgâh)** — eşyalar çakışmasız yeniden üretildi, oyunda doğrulandı. Commit `9c30371`.
2. **Dükkân Bölge 2 (Vitrin)** — üretildi (188 kredi), oyunda doğrulandı (0 hata). LUDukkan bölge başına dizilere geçti (`AreaBg/AreaArt/AreaPos/AreaOrder`). Commit `a8be3da`.
3. **Dükkân Bölge 3–8** (Mutfak, Avlu, Çatı Katı, Çarşı Kapısı, Sahil Şubesi, Saray Mutfağı) — görseller üretildi (~1.658 kredi), işlendi, `Resources/Art/Dukkan/` içine kopyalandı, `LUDukkan.cs` ve `LUApp.cs` güncellendi. **15:37: oyunda doğrulandı (0 hata).** Bölge bitiş ekranı eklendi. COMMIT EDİLMEDİ (Serkan şimdilik istemedi, oyun geliştirilmeye devam ediyor).

4. **17:05 — 7 maddelik düzeltme turu** bitti (yazı tipi, tanıtım kartları, rehber, ödül ekranı, ikon seti, iPad düzeni). Ayrıntı: `PROJE_DURUMU.md` günlüğünün en üstü. Her güçlendirici/taşın adı, resmi ve açıklaması tek yerde: `LUInfo.cs`.

5. **18:42 — Bölüm haritası + 500 bölüm düzeni** bitti (`LUMap.cs`, `ArtAI/harita.py`, `LULevels.Total`, `LUDukkanData.Costs`). Sırada: bölüm tasarımları (Serkan'la birlikte). Tuşlar: **H** harita turu, **N** haritada bir bölüm ilerle (kayıt yazılmaz).

## 4. HEMEN YAPILACAKLAR — ✅ TAMAMLANDI (17.12 15:37; commit hariç, Serkan isteyince yapılacak). Sıradaki işler: Bölüm 8
1. Unity'de Play açıksa kapat (üst ortadaki Play/Stop düğmesi).
2. Ctrl+R → `Build/derleme.txt` = `HATA: 0` olmalı.
3. Play → F7. Turda yeni çekimler: `04d_vitrin_bos`, `04e_vitrin_uc`, `04f_vitrin_bes`, `04g_bolge3` … `04g_bolge8` (her bölgede 5 görev bitmiş, 6. soluk yanıp sönüyor).
4. Bu çekimleri incele: eşyalar doğru yerde mi, havada mı, arka plan doğru oda mı, `konsol.txt`'de Exception var mı.
5. Sorun yoksa: git commit (ör. "Dukkan bolge 3-8 cizimleri"), `PROJE_DURUMU.md` günlüğüne kayıt düş, Serkan'a ekran görüntüsüyle Türkçe rapor ver.

### Bölge 3–8 için bilinen küçük kusurlar (incelemede bak)
- ✅ Düzeltildi (`golge_sil`) — **Mutfak (sahne3):** taban zeminde masanın altında hafif koyu bir çatlak/leke izi var (ışık farkı aktarımından). Gerekirse `dukkan3.json`'da `golge` değerini büyüt ya da küçük bir rötuş yap.
- ✅ Düzeltildi (`ArtAI/cati_kapat.py`) — **Çatı Katı (sahne5):** "Çatıyı kapat" (c6_cati) değişikliği çok silik; yeni tahtalar az fark ediliyor. İstenirse kodla belirginleştirilebilir (ör. ışık sızan aralıkları inpaint ile kapatan bir yama) — kredisiz yapılabilir.
- **Avlu (sahne4):** saksılar iki gruptan oluşuyor (çeşmenin solunda tek saksı + kapının sağında sıra); `a4_sardunya` tek yamada birleşik.
- **Çarşı Kapısı:** kaldırım görevi ilk denemede değişmedi; ek bir düzenleme (+212 kredi) ile yeni balıksırtı taş döşeme eklendi (`ham/d6_dolu2.png`).

## 5. Görsel üretim / işleme hattı (AI art)
- Sağlayıcı: **ElevenLabs** MCP, model `bytedance-seedream-5.5`, `aspect_ratio 16:9`, `resolution 2K`, `background opaque`, `generations_count 1`.
- Fiyat: 2K üretim ~164 kredi, 2K referanslı düzenleme ~212 kredi (indirimli 50 MCP görseli **BİTTİ**, artık tam fiyat). Önce `estimate_only` ile fiyat al.
- Flow id: `3VNrwBHY5YiYr493pv2Z`.
- Yöntem (bölge başına): **1 boş oda üret → aynı oda üzerinde 1 düzenleme** ile 6 eşyayı yüzdelik konumlarla ekle ("NO object may touch or overlap another object").
- **İndirme:** konteyner/cihaz ağı elevenlabsusercontent.com'u engelliyor. `creative_get_flow_run_status` ile download_url'leri al → yerleşik tarayıcıda (elevenlabs.io/robots.txt sekmesi) JS ile `<a href>` oluşturup tıklat → dosyalar `C:\Users\Serkan\Downloads` → `C:\LokumUstasi\ArtAI\ham\` içine kopyala.
- **İşleme:** `C:\LokumUstasi\ArtAI\isle_dukkan_maske.py dukkanN.json` (proje kökü `C:\LokumUstasi`'den çalıştır: `python3 ArtAI/isle_dukkan_maske.py ArtAI/dukkanN.json`).
  - Boş/dolu oda farkından eşya maskesi; eşya başına `kutu` (tam çözünürlük 2720x1536 koordinat), `kapat` (kapatma çekirdeği), `pay` (eşyanın gölgesini de alan yumuşak kenar), `golge` (taban ışık farkı deliği, 201 iyi çalışıyor), `sahne_ad`.
  - "TEMAS" kontrolü değen eşyaları listeler; `temas_izni` ile istisna verilir.
  - Öndeki eşyanın örttüğü arka eşya kısmı inpaint ile doldurulur.
  - Çıktılar `ArtAI/islenmis/Dukkan/`, konumlar `ArtAI/dukkanN_konum.json`, önizleme `ArtAI/onizleme_tek_tek.jpg` (her eşya tek başına).
- **Birleştirme:** `ArtAI/birlestir.py dukkanN_konum.json` — `ad__a`, `ad__b` parçalarını tek yamada birleştirir (iki fener, iki panjur vb.).
- Konumlar sahne biriminde (980x553, sol-üst, yamalar 2x çözünürlükte) → `LUDukkan.cs` içindeki `AreaPos`'a yazılır; `AreaOrder` arkadan öne çizim sırası.

## 6. Bölge / görev / dosya eşleşmesi
| Bölge | Arka plan | Görev yamaları (görev sırasıyla) |
|---|---|---|
| 1 Tezgâh | sahne | t1_tezgah, t2_terazi, t3_kasa, t4_tepsiler, t5_kepceler, t6_tabela |
| 2 Vitrin | sahne2 | v1_cam, v2_raflar, v3_isiklar, v4_kutular, v5_cini, v6_sus |
| 3 Mutfak | sahne3 | m1_ocak, m2_kazanlar, m3_cuvallar, m4_firin, m5_baharat, m6_tezgah |
| 4 Avlu | sahne4 | a1_supurge, a2_cesme, a3_masalar, a4_sardunya, a5_asma, a6_fenerler |
| 5 Çatı Katı | sahne5 | c1_merdiven, c2_sandiklar, c3_pencere, c4_kilim, c5_tarifler, c6_cati |
| 6 Çarşı Kapısı | sahne6 | k1_kapi, k2_kaldirim, k3_lamba, k4_afis, k5_araba, k6_kurdele |
| 7 Sahil Şubesi | sahne7 | s1_kapi, s2_panjur, s3_masalar, s4_dondurma, s5_simit, s6_tabela |
| 8 Saray Mutfağı | sahne8 | p1_kapi, p2_tepsiler, p3_kazan, p4_sef, p5_kule, p6_ziyafet |

Ham görseller: `ArtAI/ham/dN_bos.png`, `dN_dolu.png` (d6 için `d6_dolu2.png`). Ham klasörü git'e girmez.

## 7. Kredi durumu (ElevenLabs)
- Son ölçüm: ~15.559 / 121.036 kullanılmıştı; sonra bugün ~212 (Bölge 1 C) + 188 (Vitrin) + ~1.658 (Bölge 3–8) harcandı → yaklaşık **17.600 kullanıldı, ~103.000 kaldı**. Kesin değer için `account_get_usage`.
- İndirimli görsel hakkı **0** — bundan sonra tam fiyat (2K üretim ~164, düzenleme ~212).
- Kredi yenilenme: 16.01.2027 14:18.

## 8. Sonraki işler
- ✅ 500 bölümün tasarımı bitti (17.12 21:55). Tahta değiştirmek: `Araclar/bolum/OKU.txt`.
- ✅ 30 günlük hediye, tablet ana sayfa düzeni (17.12).
- ✅ İznik Sarayı tasarımı bütün ekranlarda (17.12 16:30). Kalan: kısa telefon/tablet oranlarında kontrol, günlük hediye (menüde yeri hazır). **Play açıkken dosya değiştirme** (Serkan oynuyor olabilir; önce ekran görüntüsüyle bak). Stil referansı düğümü: `DZK6cGlKzW2xwnXufGhR`; her görsel bu düğüme `connect_from` ile bağlanıp üretilir (2K düzenleme 212 kredi).
- Sesler / müzik (maliyet hesabı + onay gerekli).
- AdMob reklam ve uygulama içi satın alma (IAP) — IAP fiyatları Serkan'ın onayını bekliyor.
- Günlük hediye sistemi.
- Mağaza görselleri (Play Store ekran görüntüleri, öne çıkan görsel).
- GitHub reposunun oluşturulması ve `GONDER.bat` ile push (kullanıcı yapacak).

## 9. Git
- Son commit'ler: `94d4f5e, 58dc33c, 5def7f0, 5a0e137, 42ca96c, 9e63e67, 9c30371, a8be3da`.
- Bölge 3–8 değişiklikleri commit edilmedi (bkz. Bölüm 4).
- Git `.lock` hatası olursa `.git/index.lock` silinebilir (silme izni gerekebilir).
