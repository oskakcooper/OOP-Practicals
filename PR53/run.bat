@echo off
chcp 65001 >nul
title PR-53
cd /d %~dp0
echo ===== ПР-53 Текстові файли =====
echo.
dotnet run
echo.
start notepad "bin\Debug\net10.0\numbers.txt"
pause
