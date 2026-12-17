# Lokum Ustası — Proje Durumu

> Bir sonraki Claude: önce bu dosyayı oku. Kullanıcıyla her zaman Türkçe konuş.
> Kullanıcı: Serkan Karahan, D&S Co. (bireysel geliştirici, yayıncı yok).
> Stüdyonun ortak kuralları, hesapları ve yayın rehberi: `C:\DSCo\BASLA_BURADAN.md` (önce onu oku).
> Tasarım kararlarını kullanıcı Claude'a bıraktı (14.12.2026). Aşağıdaki "Oyun" bölümü bağlayıcı taslaktır; değişirse burada güncelle.

## Çalışma kuralları
- Ücret, mağazaya gönderim, kredi ya da büyük karar gerektiren adımlarda önce kullanıcıya sor.
- Git commit'lerini Claude hazırlar, push'u kullanıcı yapar (`GONDER.bat`).
- İmzalama anahtarları ve şifreler `gizli\` klasöründe durur, asla GitHub'a gönderilmez.
- Unity'de dosya değiştirmeden önce Play modu kapalı olmalı. Değişiklikten sonra Ctrl+R ve Console'da 0 hata.
- Bilgisayarın sesini açma. Disk az: gereksiz derleme çıktısı biriktirme.
- Her değişiklikten sonra "Değişiklik günlüğü"nün EN ÜSTÜNE tarih-saat, ne yapıldığı ve değişen dosyalar yazılır.

## Klasör yapısı
- `C:\LokumUstasi\`: dış klasör ve **git deposu kökü** (GitHub: `dsco-studio/lokumustasi`, gizli)
- `C:\LokumUstasi\gizli\`: keystore + şifreler + app_store anahtarları (GİT'E GİRMEZ)
- `C:\LokumUstasi\LokumUstasi\`: Unity projesi
- `C:\LokumUstasi\ios-ci\`: ayrı git deposu (`dsco-studio/lokumustasi-ios`)
- `C:\LokumUstasi\magaza\`: mağaza metinleri ve görselleri
- `C:\LokumUstasi\Build\`: derleme çıktıları (git dışında)

## Teknik bilgiler
- Unity 6000.6.12f1, **URP 2D** (şablon: Universal 2D), Input System, uGUI. Unity Cloud proje kimliği "LokumUstasi" (karahanserkannn org.)
- Ürün adı: Lokum Ustası · Sürüm: 1.0.0 · Paket: `com.dsco.lokumustasi` · Kod öneki: `LU`
- Mağaza adı: TR **"Lokum Ustası: Tatlı Patlat"** (26 karakter) · EN **"Delight Master: Sweet Match"** (27 karakter)
- AdMob iOS: … (ödüllü …, ara …) · Android: … (ödüllü …, ara …) — **AdMob uygulamaları henüz açılmadı; `LUAds.cs` şimdilik Google'ın örnek/test kimliklerini kullanıyor (TODO işaretli)**
- IAP kimlikleri: `lu_remove_ads`, `lu_master_pack`, `lu_coins_small/medium/large`
- Define: `LU_ADMOB;LU_IAP` (+ isteğe bağlı `LU_UGS`) — **henüz eklenmedi**; paketler kurulmadan oyun "TEST REKLAMI" penceresi ve editör test satın almasıyla çalışır.
- Kod: `Assets/LokumUstasi/Scripts` (LUApp, LUBoard = kurallar, LUBoardView = çizim/dokunma/animasyon, LULevels, LUHud, LUMenu, LUResult, LUSprites = kodla çizilen geçici görseller, LUUI/LUScreen/LUArt = Dedemin Deposu'ndan, LUAds/LUIAP/LUCloud = Dedemin Deposu'ndan uyarlandı, LUSave, LULoc, LUAudio)
- Editör: `Assets/LokumUstasi/Editor` (LUBuild = istek.txt derleme, LUScreenshot = F12, LUiOSPostBuild, LUTextureImporter) + `EditorLog/LUEditorLog.cs` (ayrı asmdef): **derleme sonucu `LokumUstasi/Build/derleme.txt`, Play'deki hata/uyarılar `LokumUstasi/Build/konsol.txt`** dosyasına yazılır → Console'a bakmadan durum okunur.
- Editör test tuşları (Play'de): F1 +1000 altın · F2 bölümü kazan · F3 Çevir göstergesini doldur · F4 sonraki bölüme atla (menüde)
- Not: İsimde "Candy", "Crush", "Saga" kullanılmaz (King marka hassasiyeti).

## Oyun

### Tema
Oyuncu, çarşıdaki eski tatlıcı dükkânını yeniden açan genç usta. Bölüm geçtikçe kazanılan yıldızlarla dükkân onarılır ve süslenir. Görsel dil: 2D, sıcak ve parlak; bakır, turkuaz, gül pembesi; İznik çini desenli tahta çerçevesi; tatlılar şekerli ve parlak (sağlam okunurluk için her taşın rengi + silueti farklı).

### Taşlar (renk + siluet)
| Taş | Renk | Siluet |
|---|---|---|
| Gül lokumu | pembe | küp |
| Fıstıklı lokum | yeşil | yuvarlatılmış kare |
| Limon akidesi | sarı | elmas |
| Naneli akide | turkuaz | damla |
| Cezerye | turuncu | dikdörtgen çubuk |
| Pişmaniye (6. renk, zor bölümler) | krem | bulut |

Renk körlüğü için siluetler zorunlu.

### Çekirdek
- Klasik yer değiştirme (swap) eşleştirme, 9×9'a kadar değişken şekilli tahta, hamle sınırlı.
- Özel taşlar:
  - 4'lü düz → **Oklava** (satır/sütun temizler, yönü eşleşmeye göre)
  - 2×2 kare → **Kaşık** (hedefe uçar, Royal Match pervanesi benzeri)
  - L/T → **Tepsi Bombası** (3×3, ikinci patlama yok)
  - 5'li düz → **Şerbet Sürahisi** (bir rengin hepsini temizler)
  - Özel + özel birleşimleri (Oklava+Oklava = artı, Bomba+Oklava = 3'lü çizgi, Sürahi+X = o renk X'e dönüşür vb.)
- Bölüm hedefleri (7 tür): tatlı topla · ocakta baklava pişir · kutu kır · şerbet temizle · kavanoz kır · **sipariş paketi indir** · **bal temizle**.
- Engeller: Karton kutu (1–3 kat), Şerbet lekesi (zemin), Kavanoz (taş kilitli; yanında eşleşme ya da darbe kırar), **Bal** (aşağıda).
- **Sipariş paketi (bölüm 15'te açılır):** pembe-beyaz kurdeleli kutu. Eşleşmez, patlamaz, takas edilebilir. Sütununun en alt hücresine inince toplanır. Tepsiyi Çevir ile birlikte çalışır (çevirince paketler yan sütunlara geçer, alt sıranın dökülmesiyle aşağı iner). Tüm paketler bölüm başında üst sıradadır (`p`).
- **Bal (bölüm 25'te açılır):** kutu gibi hücreyi kaplar. Oyuncu bir hamlede hiç bal kırmazsa bir bal komşu bir taşın üstüne yayılır. Tahtanın çoğu kapanmışsa artık yayılmaz (kilitlenme koruması). Karakter `h`.
- Hiç hamle kalmazsa önce karıştırılır; karıştırmaya rağmen hamle yoksa bölüm kaybedilmiş sayılır (kilitlenme koruması).

### Ayırt edici mekanik 1 — Tepsiyi Çevir
- 3. zincirden itibaren her zincirleme patlama ve her yeni özel taş "Çevir" göstergesini 1 doldurur (gösterge 8, 40. bölümden sonra 9; tanıtım bölümlerinde 6 ve dolu başlar). Botla ölçüldü: daha önceki ayar (2. zincir, 5) göstergeyi neredeyse her hamle dolduruyordu. Dolunca oyuncu tepsiyi 90° **sola ya da sağa** çevirir. Hamle harcamaz.
- Tahta verisi (taşlar, kutular, kavanozlar, şerbet, ocaklar, boşluklar) döner; yerçekimi ekrana göre hep aşağıdır.
- **Dökülme kuralı (14.12 eklendi):** Dolu bir tepsiyi çevirmek tek başına hiçbir taşı hareket ettirmez (komşuluklar korunur). Bu yüzden çevirince **her sütunun en alttaki taşı tabağa dökülür**: hedefe sayılır, altındaki şerbet/ocak işlenir, özel taşsa patlar. Ardından taşlar yeni aşağıya düşer, üstten yenileri gelir, zincirler başlar.
- Asimetrik tahtalarda ve engelli bölümlerde hangi yöne çevireceğin stratejik karar olur. Çizgili taşlar tahtayla birlikte döner (yatay → dikey).
- Mağaza ve reklam videosunun ana sahnesi bu.

### Ayırt edici mekanik 2 — Pişir ve Birleştir (Ocak)
- Bazı karelerin altında bakır **Ocak** vardır (zemin). Ocağın üstündeki taş herhangi bir yolla patladıkça (eşleşme, özel taş, dökülme) ocak bir kademe pişer: **Hamur → Yufka → Baklava**. Kademe, ocağın köşesindeki küçük simgeyle görünür.
- 3. kademede baklava servis edilir (hedef sayacı, yukarı uçan baklava animasyonu) ve ocak baştan başlar.
- Tepsiyi çevirmek ocakları da döndürür; dökülme ocakları pişirir (ikisi birlikte strateji yaratır).
- (İlk taslaktaki "taş yok olmaz, dönüşür" fikri yerine bu basit kural seçildi: okunması kolay, engel gibi davranmıyor.)

### Ayırt edici mekanik 3 — Can yok, Geri Al var
- **Can/enerji sistemi yok**, bekleme yok (mağazada öne çıkarılacak).
- **Geri Al:** son hamleyi geri alır. Bölüm başına 1 ücretsiz; sonrası ödüllü reklam (bölüm başına en fazla 3).
- Hamle bitince: +5 hamle (ödüllü reklam veya altın), ya da tekrar dene.

### Meta: Dükkânını onar (yapıldı, `LUDukkan.cs`)
- Bölüm = 1 yıldız. Yıldızlar dükkân görevlerine harcanır.
- 8 bölge × 6 görev, görev bedeli 1-1-2-2-3-3 yıldız (bölge başına 12, toplam 96 ≈ 96 bölüm). Görev +40 altın; bölge bitince +400 altın ve her güçlendiriciden 1.
- Bölgeler: Tezgâh → Vitrin → Mutfak → Avlu → Çatı Katı → Çarşı Kapısı → Sahil Şubesi → Saray Mutfağı. 150 bölüme yetmesi için ileride 4 bölge daha eklenecek.
- Ana sayfada dükkân kartı (bölge adı, ilerleme, yapılabilir görev varsa "!" işareti). Bölge sahnesi şimdilik görev başına yanan bir kutu; gerçek çizimler gelince her görev sahnede bir parçayı onarır.
- Seri ödülü (yapıldı). Günlük hediye: **henüz yok**.

### Çarşı (yapıldı, `LUCarsi.cs`)
- Gerçek para: reklamları kaldır, usta paketi, 3 altın paketi (IAP paketi kurulunca görünür; editörde test satın alma).
- Altınla: her güçlendiriciden 3'lü paket — Merdane 1.500, Kepçe 1.800, Karıştır 900, Oklava 900, Bomba 1.200, Sürahi 1.800. +5 hamle 900 altın.
- Satın almaları geri yükle düğmesi.

### Ayarlar (yapıldı, `LUSettings.cs`, Dedemin Deposu'ndan)
- Müzik ve efekt sesi, titreşim, dil (değişince ekranlar yeniden kurulur), kullanım verisi (yalnız UGS kuruluysa), satın almaları geri yükle, gizlilik politikası (`dsco-studio.github.io/privacy.html`), reklam gizlilik seçenekleri, oyun içinden "Bölümden çık", ilerlemeyi sıfırla (iki dokunuş).
- Oyun ekranındaki dişli düğmesi ayarları açar.

### Güçlendiriciler
- **Bölüm öncesi (yapıldı):** başlangıç penceresinde Oklava (çizgili), Bomba, Sürahi seçilir; her biri tahtaya rastgele bir özel taş olarak konur. Başlangıçta 2'şer tane (`LUSave.boosters[3..5]`).
- Bölüm içi (yapıldı): Merdane (tek kare kırar), Kepçe (satır temizler), Karıştır (tahtayı karıştırır). Başlangıçta 1'er tane (`LUSave.boosters`).
- **Seri ödülü (yapıldı):** art arda kazanılan her bölüm için sonraki bölüme 1 özel taşla başlanır (en fazla 3). Kaybedip "Tekrar dene"ye basınca ya da bölümden çıkınca seri sıfırlanır.
- **Bitiş kutlaması (yapıldı):** kazanınca kalan hamle kadar (en fazla 8) taş özel taşa dönüşüp patlar. Altın = 20 + 3 × kalan hamle.

### Bölümler ve içerik üretimi (yapıldı, `LULevels.cs`)
- **150 bölüm**: 1–20 ve 25 elle (öğretici akış), geri kalanı üretici. 150'den sonrası aynı kurallarla farklı tohumla devam eder (sonsuz).
- Mekaniklerin açılma sırası: 1 renk · 3 şerbet · 4 Tepsiyi Çevir · 5 kutu · 6 ocak · 8 kavanoz · 15 paket · 25 bal. Renk sayısı: 1–5. bölüm 4, sonrası 5.
- Üretici: 9 tane 8×8 ve 7 tane 9×9 tahta şekli (bir kısmı asimetrik, ki çevirme yönü önemli olsun); ana mekanik + yük izin verirse ikinci mekanik; yük azsa renk hedefi eklenir. Ağır birleşimler yasak (paket ikinci hedef olmaz; bal+ocak, bal+paket yok).
- Zorluk: her 10. ve 6. bölüm "zor", 50/100/150 "çok zor".
- **Zorluk botu (`Editor/LUBot.cs`):** her bölümü 50 kez animasyonsuz oynar (yalnızca hamlenin hemen görünen etkisine bakar, insan gibi küçük hata payıyla; düşecek taşları bilmez) ve hedef kazanma oranına göre hamle sayısını önerir. Hedef bot kazanma oranı: 6–10 %95, 11–30 %85, sonrası %72, zor %50, çok zor %35. Sonuç `LULevels.TunedMoves` tablosuna yazıldı (ortalama 24 hamle). Tanıtım bölümleri (1–5, 6, 8, 15, 25) elle ve cömert.
- **Botu çalıştırmak:** Unity açıkken (Play kapalı) `LokumUstasi/Build/bot_istek.txt` dosyasına `1 150 50` yaz (son ek `v` ilk oyunun hamle hamle kaydını `bot_iz.txt`'ye yazar). Sonuç `bot_sonuc.txt`, tablo `bot_tablo.txt`. Menü: Lokum Ustasi > Zorluk Botu. 150 bölüm ≈ 2,5 dk.
- Bölümler değişirse (kural, hedef, üretici) **botu yeniden çalıştırıp `TunedMoves`'u güncelle.**

### Para kazanma
- Ödüllü: +5 hamle, Geri Al (2. ve 3.), günlük hediye ×2, dükkân görevinde çift altın.
- Ara reklam: bölüm 15'ten sonra, **kazanılan** bölüm sonunda, en sık 3 bölümde bir ve en az 90 sn arayla. Reklamları kaldır IAP'si ara reklamı kapatır.
- IAP: `lu_remove_ads`, `lu_master_pack` (reklam kaldır + altın + güçlendirici), `lu_coins_small/medium/large`. **Fiyatlar kullanıcı onayı bekliyor** (varsayılan: Dedemin Deposu ile aynı kademeler).

### Ses / dokunsal
- Yumuşak patlama sesleri, çevirmede bakır tepsi sesi, hafif titreşim (ayarlardan kapanır).

## Mağaza / hesaplar
- Play Console uygulama kimliği: …
- App Store Connect uygulama kimliği: …

## Yapılanlar
- Tasarım taslağı ve isim belirlendi (14.12.2026).
- Unity projesi kuruldu, ilk oynanabilir sürüm (14.12.2026): ana sayfa → bölüm → kazandın/kaybettin → ana sayfa akışı; 8x8/9x9 şekilli tahta; eşleşme (3'lü, 4'lü, L/T, 5'li, 2x2 kare), 5 özel taş + birleşimleri, düşme + çapraz kayma, kutu/kavanoz/şerbet/ocak, Tepsiyi Çevir + dökülme, Geri Al (1 bedava, 2 reklamlı), 3 bölüm içi güçlendirici, ipucu (6 sn bekleyince), hamle kalmayınca karıştırma, seri ödülü, bitiş kutlaması, TR/EN, ilk 10 bölüm elle + sonrası üretici (`LULevels.Generate`).
- Editörde test edildi: Bölüm 1 (eşleşme, özel taş, zincir), Bölüm 4 (Çevir + dökülme), Bölüm 5 (kutular, seri özel taşı), kazandın ekranı. Derleme 0 hata 0 uyarı, Play'de konsol temiz.

## Yarım kalanlar / açık işler

### A. Başlangıç
- [x] Tema, konu, oynanış döngüsü, ilerleme yapısı, görsel dil
- [x] Oyun adı (TR + EN), kod öneki `LU`, paket adı `com.dsco.lokumustasi`
- [ ] Para kazanma: IAP fiyatları (kullanıcı onayı)
- [x] Klasör: `C:\LokumUstasi\` → `gizli\`, `magaza\`, Unity projesi, `ios-ci\`, `PROJE_DURUMU.md`
- [x] Unity 6000.6.12f1 ile yeni proje (**URP 2D**), Input System, uGUI

### B. Ortak sistemler (Dedemin Deposu deposundan uyarla)
- [x] `LUApp` (tek sahne, koddan kurulum), `LULoc` (TR/EN), `LUSave`
- [x] Oyun çekirdeği: `LUBoard` (eşleşme, özel taşlar, düşme, çevirme, ocak, geri al anlık görüntüsü), `LUBoardView`, `LULevels`
- [x] **Zorluk botu** (`Editor/LUBot.cs`) + 150 bölüm hamle tablosu
- [ ] Bölüm editörü (`Editor/LULevelEditor.cs`) — şimdilik bölümler `LULevels.cs` içinde metin olarak (gerek olmayabilir)
- [x] Yeni mekanikler: sipariş paketi, bal; bölüm başlangıç penceresi + bölüm öncesi güçlendiriciler
- [ ] Günlük hediye, "Günün Tepsisi" (paylaşılabilir günlük bölüm) — sonraki sürüm adayı
- [~] `LUAds` uyarlandı (test penceresiyle çalışıyor); AdMob paketi + `LU_ADMOB` + `Editor/LUAdsSetup.cs` + Android eklentileri (`Plugins/Android`) **yapılacak**
- [~] `LUIAP` uyarlandı (editör test satın alma); Unity IAP paketi + `LU_IAP` **yapılacak**. Fiyatlar kullanıcı onayı bekliyor.
- [x] Çarşı ekranı: altın paketleri, reklamsız, güçlendirici satın alma
- [x] Ayarlar ekranı
- [x] Dükkân onarma meta katmanı (8 bölge; 4 bölge daha eklenecek)
- [x] `Editor/LUBuild.cs` (istek.txt), `Editor/LUScreenshot.cs` (F12), `Editor/LUiOSPostBuild.cs`, `Plugins/iOS/LUTracking.mm`
- [x] Yazı tipleri (Baloo 2 + Nunito, OFL) + lisans dosyası
- [ ] Gerçek görseller (taşlar, engeller, paket, bal, arka planlar, dükkân bölge sahneleri, ikon) + sesler. **ElevenLabs kredisi 16.12 ~13:45'te yenilenir; görsel başına ~82–95 kredi (indirimli). Plan: ızgara halinde sayfalar üret, kodla kes.** Higgsfield ücretsiz planda görsel üretmiyor. (`Resources/Art/Pieces/…`, `Resources/Audio/…`; dosya adları `LUSprites.PieceArt` ve `LUAudio` başında)
- [x] Ctrl+R → Console 0 hata

### C. Hesaplar ve kimlikler
- [ ] AdMob: iOS + Android uygulaması, her birinde ödüllü + ara birim → `LUAds`
- [ ] Gizlilik politikası sayfasına oyunu ekle, `app-ads.txt` kontrolü
- [ ] Android keystore: mevcut keystore'a yeni alias mı, yeni keystore mu? (kullanıcı)
- [ ] App Store Connect: yeni uygulama kaydı (`com.dsco.lokumustasi`)
- [ ] Google Play Console: uygulama oluştur

### D. Git
- [ ] `.gitignore`, `README.md`, ilk commit → `dsco-studio/lokumustasi` (gizli) → kullanıcı push
- [ ] `ios-ci\` → `dsco-studio/lokumustasi-ios` (gizli), iş akışı `dedemindeposu-ios`'tan (**runs-on: macos-15-intel**)
- [ ] iOS-CI Secrets → **kullanıcı** girer

### E. Android → Google Play / F. iOS → App Store
- `C:\DSCo\YENI_PROJE_KONTROL_LISTESI.md` E ve F bölümleri, sırası gelince buraya açılır.

## Değişiklik günlüğü

- **17.12.2026 15:08** — Dükkân Bölge 2 (Vitrin) çizildi: 1 boş oda + 1 düzenleme (~188 kredi, indirimli). Eşyalar (vitrin camı, raflar, fenerler, lokum kutuları, çini pano, pencere süsü) birbirine değmiyor (TEMAS: yok). `isle_dukkan_maske.py`ye `pay` (eşyanın gölgesini de yamaya alır) ve `sahne_ad` eklendi; iki fener tek yamada birleştirildi. LUDukkan bölge başına çizim dizilerine (AreaBg/AreaArt/AreaPos/AreaOrder) geçti; arka plan bölgeye göre değişiyor. F7 turuna 04d/04e/04f vitrin çekimleri eklendi. Kontrol: 0 hata, 0 exception.

- **17.12.2026 14:58** — Dükkân Bölge 1 (Tezgâh) yeniden üretildi: eşyalar birbirine değmeyecek şekilde konumlandırıldı (C sürümü, ~212 kredi). Yeni işleme betiği `ArtAI/isle_dukkan_maske.py` (boş/dolu oda farkı + arkadaki eşyanın öndekiyle kapanan kısmı inpaint + ışık farkı tabanı, hayalet yok). Parçalar ve sahne Resources/Art/Dukkan'a kondu, ItemPos güncellendi. LUDukkan.Update ekran kurulmadan null hatası düzeltildi. F7 turuna `04c_dukkan_iki` eklendi. Kontrol: 0 hata, tezgâh+terazi aşamasında rafın parçası görünmüyor.
- **2026-12-17 14:45** — **Dükkân 1. bölge yeni yöntemle yeniden yapıldı (kullanıcı: tezgâh yamuk ve havada).** Sebep: eşyalar ayrı ayrı üretildiği için her biri kendi perspektifindeydi. Yeni yöntem: boş oda görseli referans verilip Seedream 5.5 ile eşyalar odanın İÇİNE eklendi (2 deneme × 106 = 212 kredi; A seçildi). `ArtAI/isle_dukkan_maske.py` boş/dolu farkından her eşyanın yamasını çıkarıyor (eşik 30, delik doldurma, yumuşak kenar; çakışmalarda öndeki kazanır); ayar `ArtAI/dukkan1.json`, konumlar `ArtAI/dukkan1_konum.json`. Sahne 980×553 (tavan ve tabela sığsın diye), ilerleme çubuğu ve görev listesi aşağı kaydı. Yapılmamış eşyalar artık görünmüyor; sıradaki eşya soluk önizleme olarak nefes alıyor. Ayrıca: F7 turu sırasında kayıt dondurulur (`LUSave.Frozen`), tur yarıda kesilirse test ilerlemesi bozulmaz (bozulmuştu, editör ilerlemesi sıfırlandı). **Kalan bölgeler bu yöntemle yapılacak: bölge başına boş oda 1 + dolu oda 1–2 düzenleme.**
- **2026-12-17 14:28** — **Dükkân 1. bölge yerleşimi düzeltildi (kullanıcı: eşyalar havada duruyordu).** Terazi ve kasa artık tezgâhın mermer üstüne oturuyor ve tezgâhın önünde çiziliyor; altlarına temas gölgesi eklendi. Tezgâhın zemine düşen gölgesi var. Tepsi rafı duvara, kepçe askısı üst duvara asıldı, duvara düşen gölgeleri var. Eşyalar 2× çözünürlükte (keskinlik); `LUDukkan.cs`: yeni ItemPos, çizim sırası (duvar → tezgâh → tezgâh üstü), boyut ×0.5. Yerleşim `ArtAI/dukkan1_yerlesim.json` (tür: floor/top/wall/hang). F7 turuna `04b_dukkan_dolu` (5 görev yapılmış hali) eklendi.
- **2026-12-17 14:20** — **Dükkân 1. bölge (Tezgâh) yapay zekâ görselleriyle.** ElevenLabs 7 görsel: boş dükkân sahnesi (2K, 82) + 6 eşya (1K saydam, 6×61) = 448 kredi. İşleme `ArtAI/isle_dukkan.py` + yerleşim `ArtAI/dukkan1_yerlesim.json` (sahne 980×440 düzleminde kutu ve konumlar). `LUDukkan.cs` ItemPos yeni yerleşime göre güncellendi. Bitmemiş eşyalar eskisi gibi koyu gölge olarak görünüyor. Derleme 0 hata 0 uyarı. Toplam ElevenLabs harcaması ~2.240 kredi, indirimli görsel hakkı 15 kaldı. Bölge 2–8 kullanıcı onayı bekliyor.
- **2026-12-17 14:10** — **Paket 1 tamamlandı: arka planlar ve uygulama ikonu.** ElevenLabs (Seedream 5.5, 2K) 4 görsel × 82 = 328 kredi: ana sayfa arka planı (İstanbul lokumcu dükkânı; ortası bulanıklaştırılıp koyulaştırıldı ki logo ve düğmeler okunsun; Çarşı ve Dükkân da bunu kullanıyor), oyun arka planı (mor duvar + alt rafta lokum tepsileri), uygulama ikonu (2 deneme; 2. seçildi, `ArtAI/ham/ikon_1.png` yedekte). İkon `Assets/LokumUstasi/Ikon/ikon.png`, yeni `Editor/LUIcon.cs` varsayılan ikon olarak ayarlıyor (menü: Lokum Ustasi → Uygulama ikonunu ayarla). Paket 1 toplam harcama ~1.790 kredi. F7 turuyla kontrol edildi, derleme 0 hata 0 uyarı. Sıradaki öneri: Paket 2 (Dükkân sahneleri), kullanıcı onayı bekliyor.
- **2026-12-17 14:00** — **Yapay zekâ tahta öğeleri oyunda.** ElevenLabs (Seedream 5.5, 1K) 13 görsel × ~61 = ~793 kredi: kutu 1–3, kavanoz, şerbet, ocak, bal, sipariş paketi, hamur, yufka, baklava, sürahi, hücre karosu. İşleme `ArtAI/isle_tahta.py`: tahta karoları hücreye tam oturtuldu, kavanozun opak beyaz camı saydamlaştırıldı (taş içinden görünüyor), karonun beyaz kenarı atılıp desen yumuşatıldı (karo_b %10 koyu). Şerbet ve ocakta koddaki üst katmanlar (`serbet_ust`, `ocak_ust`) korunuyor. **Hata düzeltmesi:** Editörde "alan yeniden yükleme" kapalı olduğu için görsel önbellekleri Play'ler arasında kalıyordu; içe aktarma bitmeden Play'e basılınca bütün görseller "yok" sayılıp kod çizimine düşüyordu. `LUArt`, `LUSkin`, `LUSprites` önbellekleri her Play başında temizleniyor. Derleme 0 hata 0 uyarı, F7 turunda bölüm 3/5/6/8/15/25 kontrol edildi.
- **2026-12-17 13:45** — **Yapay zekâ tatlıları oyunda.** Kullanıcı onayıyla ElevenLabs'te (Seedream 5.5, 1K, saydam arka plan) 6 tatlı × 2 deneme üretildi: 12 görsel × ~61 kredi = ~732 kredi (limon 1'i sağlayıcı reddetti). Seçilenler (kullanıcı onaylı): gül 2, fıstık 1, limon 2, nane 2, cezerye 2, pişmaniye 1. İndirme: ElevenLabs dosya sunucusu ağ ayarında kapalı olduğu için yerleşik tarayıcıyla İndirilenler'e indirildi. İşleme: kırp, 256×256'ya ortala, gül pembeye kaydırıldı (`ArtAI/islenmis/`, ham dosyalar `ArtAI/ham/` git dışı). `Resources/Art/Pieces/` içindeki 6 tatlı değişti; kod değişmedi. Editörde F7 turuyla kontrol edildi, konsol temiz. Paket 1'in kalanı (13 tahta öğesi, 2 arka plan, ikon) kullanıcı onayı bekliyor.
- **2026-12-15 23:15** — **Görsel düzeltme turu (kullanıcı geri bildirimi: taşmalar, görünmeyen engeller).** Editörde **F7** = bütün ekranları gezip 1080×2340 ekran görüntüsü alır (`Build/ekranlar/`, `Build/pafta.py` ile pafta). Bulunan ve düzeltilenler: şerbet neredeyse görünmüyordu → parlak amber zemin + taşın üstüne binen şerbet halkası (`serbet_ust`); ocak taşın altında kayboluyordu → bakır çerçeve + köşe alevleri taşın üstünde (`ocak_ust`), pişme aşaması rozeti taşın üstünde (boş ocakta soluk hamur); kavanoz camı silikti → kalın cam kenar; kutular → çivili ahşap sandık (2: çelik bant, 3: kilit); çizgili/bomba özel taş işaretleri koyu kenarlı ve büyük; cezerye parlak turuncu. İpucu penceresi baştan: krem kart, "Yeni!" şeridi, anlatılan engelin resmi, "Anladım". HUD: bölüm etiketi alta ortalandı (sağ üstte taşıyordu), hedef sayıları çerçeveye binmiyor, alt düğmeler üst üste binmiyor (çevir yokken eşit dağılım), yazılar büyüdü. Düğme görselleri: parlak bant inceltildi, açık yazılara kontur; gri düğme koyulaştı. Çıkış penceresi küçüldü; bölüm başında açık kalan pencereler kapanıyor. Ayarlar sürüm yazısı çerçeveden kurtarıldı. "1 stars" → "1 star". Derleme 0 hata 0 uyarı, konsol temiz. Dosyalar: `LUBoardView, LUSprites, LUHud, LUApp, LULoc, LUUI, LUMenu, LUDukkan, LUSettings`, Art: `Board/serbet, serbet_ust, ocak, ocak_ust, kavanoz, kutu1-3; Pieces/cezerye, ozel_cizgi, ozel_bomba; UI/btn_*`, `ArtKaynak/board2.py`.
- **2026-12-15 22:55** — **Bütün görseller kodla yeniden yapıldı.** Python ile çizilen 70+ görsel (`Resources/Art/`): 6 tatlı taşı, özel taşlar, kutu/kavanoz/şerbet/ocak/bal engelleri, karolar, 9 dilimli bakır tepsi, düğmeler (yeşil/pembe/altın/bakır/koyu/gri), paneller, şerit, rozetler, 15+ ikon, Çarşı ikonları (kese, sandık, hazine, reklamsız), kazanma yıldızı, ayar topuzu, arka planlar, TR/EN logo, Dükkân sahnesi (bölge 1 Tezgâh: arka plan + görev yaptıkça yerine gelen 6 eşya; diğer bölgelerde yıldız madalyonları). Yeni `LUSkin.cs` renkleri görsellere eşler (9 dilim); `LUUI`, menü, başlangıç penceresi, HUD (ikonlu düğmeler, Geri Al rozeti), sonuç ekranı (dönen yıldız, kalan hedefler ortalı), Çarşı, Dükkân, Ayarlar (şeritli başlık, içeriğe göre yükseklik) bağlandı. Taşlar hücrede %10 büyük. Editörde F5 = bölümü kaybet (test). Betikler `ArtKaynak/` klasöründe (OKUBENI.md). Editörde test edildi: menü, başlangıç, bölüm 4 çevirme, kazanma, kaybetme, Çarşı, Dükkân görevi, Ayarlar. Derleme 0 hata 0 uyarı, konsol temiz. Sırada: bölge 2–8 sahne eşyaları, uygulama ikonu, sesler.
- **2026-12-15 22:30** — **DEVİR:** Görseller dışında oynanış tamamlandı ve botla ayarlandı. Sıradaki iş: (1) kullanıcı GitHub'da `dsco-studio/lokumustasi` gizli deposunu açıp `GONDER.bat` ile push, (2) 16.12'de ElevenLabs ile görseller (taşlar, engeller, arka plan, bölge sahneleri, ikon), (3) sesler, (4) AdMob/IAP paketleri + kimlikler, (5) 4 dükkân bölgesi daha, günlük hediye. Editördeki test ilerlemesi sıfırlandı.
- **2026-12-15 22:25** — Oynanış ve ekranlar. Yeni mekanikler: sipariş paketi, yayılan bal (+ kilitlenme korumaları). Bölüm başlangıç penceresi ve bölüm öncesi güçlendiriciler. Dükkân onarma (8 bölge × 6 görev), Çarşı, Ayarlar, yeni ana sayfa; oyun ekranında dişli ile ayarlar. Bölüm sistemi baştan yazıldı (1–20+25 elle, üretici, zorluk kademeleri). Zorluk botu yazıldı ve 150 bölüm ölçüldü: oyun fazla cömertti (4 renk, gösterge her hamle doluyordu), ekonomi ayarlandı, hamle tablosu bottan. Bölüm 16'daki imkânsız hedef ve bal bölümlerindeki imkânsız hedef düzeltildi. Editörde test edildi: ana sayfa, dükkân görevi, Çarşı, Ayarlar, bölümden çıkış, başlangıç güçlendiricileri, paket + çevirme (bölüm 15), bal (bölüm 25). Derleme 0 hata 0 uyarı, konsol temiz. Dosyalar: `Scripts/LUBoard.cs, LUBoardView.cs, LULevels.cs, LUHud.cs, LUMenu.cs, LUApp.cs, LULoc.cs, LUSprites.cs, LUAudio.cs`, yeni `LUStart.cs, LUDukkan.cs, LUCarsi.cs, LUSettings.cs, Editor/LUBot.cs`.
- **2026-12-14 23:30** — **DEVİR:** İlk oynanabilir sürüm hazır ve editörde test edildi. Sıradaki iş: (1) kullanıcı GitHub'da `dsco-studio/lokumustasi` gizli deposunu açıp `GONDER.bat` ile ilk push'u yapacak, (2) zorluk botu, (3) çarşı + ayarlar ekranları, (4) AdMob/IAP paketleri, (5) gerçek görseller ve sesler. Unity projesi açık bırakıldı.
- **2026-12-14 23:28** — Unity projesi (URP 2D) oluşturuldu, oyunun ilk oynanabilir sürümü yazıldı. Tasarım güncellendi: Tepsiyi Çevir'e "dökülme" kuralı, ocak = zemin kademesi. Git deposu başlatıldı (ilk commit). Dosyalar: `LokumUstasi/Assets/LokumUstasi/**` (Scripts 17, Editor 4, EditorLog 2, Resources/Fonts), `Assets/Plugins/iOS/LUTracking.mm`, `.gitignore`, `README.md`, `GONDER.bat`, `PROJE_DURUMU.md`.
- **2026-12-14 23:02** — `C:\LokumUstasi\` açıldı; `gizli\`, `magaza\`, `ios-ci\`, `Build\` klasörleri oluşturuldu. GitHub bağlantısı doğrulandı (`dsco-studio/dedemindeposu` klonlanabiliyor). Dosya: `PROJE_DURUMU.md`.
- **2026-12-14 23:00** — Proje başlatıldı. Tasarım taslağı yazıldı: tema (Türk tatlıcısı), üç ayırt edici mekanik (Tepsiyi Çevir, Pişir ve Birleştir, Can yok / Geri Al), isim, paket, kod öneki, para kazanma planı. Dosya: `PROJE_DURUMU.md`.
