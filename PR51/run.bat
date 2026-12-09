@echo off
chcp 65001 >nul
title PR-51
cd /d %~dp0
echo ===== ПР-51 Потоки зі спільними ресурсами =====
echo.
dotnet run
echo.
pause
