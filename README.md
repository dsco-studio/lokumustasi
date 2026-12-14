# Lokum Ustası: Tatlı Patlat

D&S Co. (Serkan Karahan) — Unity 6.6 (6000.6.12f1) mobil eşleştirme (match-3) oyunu. **Gizli depo.**

- `LokumUstasi/` — Unity projesi (Unity Hub → Add → bu klasör). Tek sahne, her şey koddan kurulur (`LUApp`).
- `PROJE_DURUMU.md` — projenin güncel durumu, tasarım, kurallar ve değişiklik günlüğü (önce bunu oku)
- iOS derleme deposu: `dsco-studio/lokumustasi-ios` (GitHub Actions ile TestFlight)
- `GONDER.bat` — çift tıkla → `git push`

## Depoda OLMAYANLAR
- `gizli/` — imzalama anahtarı ve şifreler. **Ayrıca yedekle.**
- `Library/`, `Temp/`, `Logs/`, `UserSettings/`, `Build/` — Unity ve derleme yeniden üretir.

## Geri yükleme
1. `git clone https://github.com/dsco-studio/lokumustasi.git "C:\LokumUstasi"`
2. Yedeklenen `gizli/` klasörünü `C:\LokumUstasi\gizli\` olarak geri koy.
3. Unity Hub → Add → `C:\LokumUstasi\LokumUstasi`
