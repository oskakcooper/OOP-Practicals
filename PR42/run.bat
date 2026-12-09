@echo off
chcp 65001 >nul
title PR-42
cd /d %~dp0
echo ===== ПР-42 Перехоплення винятків =====
echo.
dotnet run
echo.
pause
