@echo off
chcp 65001 >nul
title Lokum Ustasi - imza anahtari
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0anahtar.ps1"
echo.
pause
