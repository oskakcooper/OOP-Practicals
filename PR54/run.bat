@echo off
chcp 65001 >nul
title PR-54
cd /d %~dp0
echo ===== ПР-54 Бінарні файли =====
echo.
dotnet run
echo.
start notepad "bin\Debug\net10.0\students.bin"
pause
