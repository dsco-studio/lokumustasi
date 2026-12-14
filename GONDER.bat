@echo off
cd /d "%~dp0"
echo GitHuba gonderiliyor (buyuk dosyalarda birkac dakika surebilir)...
git push -u origin main
echo.
if %errorlevel%==0 (echo TAMAM: gonderildi.) else (echo HATA: push basarisiz, bu pencerenin ekran goruntusunu Claudea at.)
pause
