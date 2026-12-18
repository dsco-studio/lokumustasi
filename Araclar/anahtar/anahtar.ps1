# Lokum Ustası - Google Play imza anahtarı oluşturur (bir kez çalıştırılır).
# Şifreyi yalnız sen yazarsın. Sonuç: C:\LokumUstasi\gizli\lokumustasi.keystore + keystore.txt (GitHub'a gitmez).
$ErrorActionPreference = 'Stop'
$dir = 'C:\LokumUstasi\gizli'
$ks  = Join-Path $dir 'lokumustasi.keystore'
$txt = Join-Path $dir 'keystore.txt'
Write-Host ''
Write-Host '  LOKUM USTASI - imza anahtarı' -ForegroundColor Yellow
Write-Host ''
if (Test-Path $ks) { Write-Host "  Anahtar zaten var: $ks" -ForegroundColor Green; Write-Host '  Üzerine yazılmadı.'; return }
$kt = Get-ChildItem 'C:\Program Files\Unity\Hub\Editor\*\Editor\Data\PlaybackEngines\AndroidPlayer\OpenJDK\bin\keytool.exe' -ErrorAction SilentlyContinue | Select-Object -Last 1
if (-not $kt) { $kt = Get-ChildItem 'D:\*\Editor\Data\PlaybackEngines\AndroidPlayer\OpenJDK\bin\keytool.exe','D:\*\*\Editor\Data\PlaybackEngines\AndroidPlayer\OpenJDK\bin\keytool.exe' -ErrorAction SilentlyContinue | Select-Object -Last 1 }
if (-not $kt) { Write-Host '  keytool bulunamadı (Unity Android modülü). Claude''a söyle.' -ForegroundColor Red; return }
Write-Host '  Bir şifre belirle (en az 8 karakter, harf ve rakam). Yazarken görünmez.'
Write-Host '  Bu şifreyi güvenli bir yere de not et.'
Write-Host ''
function Plain($s) { [Runtime.InteropServices.Marshal]::PtrToStringUni([Runtime.InteropServices.Marshal]::SecureStringToGlobalAllocUnicode($s)) }
while ($true) {
  $a = Plain (Read-Host '  Şifre' -AsSecureString)
  $b = Plain (Read-Host '  Şifre (tekrar)' -AsSecureString)
  if ($a -cne $b) { Write-Host '  İkisi aynı değil, yeniden dene.' -ForegroundColor Red; continue }
  if ($a -notmatch '^[A-Za-z0-9._!-]{8,}$') { Write-Host '  En az 8 karakter; yalnız İngilizce harf, rakam ve . _ ! - kullan.' -ForegroundColor Red; continue }
  break
}
New-Item -ItemType Directory -Force $dir | Out-Null
$env:LU_PASS = $a
$ErrorActionPreference = 'Continue'
& $kt.FullName -genkeypair -v -keystore $ks -storetype PKCS12 -alias lokumustasi -keyalg RSA -keysize 2048 -validity 10950 -storepass:env LU_PASS -keypass:env LU_PASS -dname 'CN=Serkan Karahan, O=D&S Co., C=TR' 2>&1 | Out-Null
$env:LU_PASS = ''
if (-not (Test-Path $ks)) { Write-Host '  Anahtar oluşturulamadı. Claude''a söyle.' -ForegroundColor Red; return }
[IO.File]::WriteAllLines($txt, @('keystore=C:/LokumUstasi/gizli/lokumustasi.keystore','alias=lokumustasi',"storepass=$a","keypass=$a"))
Write-Host ''
Write-Host '  TAMAM. Anahtar hazır.' -ForegroundColor Green
Write-Host "  $dir klasörünü bir USB belleğe ya da güvenli bir yere yedekle."
