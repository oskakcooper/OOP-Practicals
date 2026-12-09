@echo off
chcp 65001 >nul
title ООП - демонстрація практичних
cd /d %~dp0
:menu
cls
echo ==========================================
echo   ООП - демонстрація практичних робіт
echo ==========================================
echo   1. ПР-42 Перехоплення винятків
echo   2. ПР-47 Паралельний розрахунок факторіалів
echo   3. ПР-51 Потоки зі спільними ресурсами
echo   4. ПР-53 Текстові файли
echo   5. ПР-54 Бінарні файли
echo   0. Вихід
echo.
set "c="
set /p c=Оберіть номер:
if "%c%"=="1" call "%~dp0PR42\run.bat"
if "%c%"=="2" call "%~dp0PR47\run.bat"
if "%c%"=="3" call "%~dp0PR51\run.bat"
if "%c%"=="4" call "%~dp0PR53\run.bat"
if "%c%"=="5" call "%~dp0PR54\run.bat"
if "%c%"=="0" exit /b
cd /d %~dp0
goto menu
