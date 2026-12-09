@echo off
chcp 65001 >nul
title PR-47
cd /d %~dp0
echo ===== ПР-47 Паралельний розрахунок факторіалів =====
echo.
dotnet run
echo.
pause
