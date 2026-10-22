@echo off
setlocal
title SETUP IIS WEBSITE - portal.tdt.vn

net session >nul 2>&1
if %errorLevel% neq 0 (
    echo ========================================================
    echo YEU CAU QUYEN QUAN TRI VIEN (ADMINISTRATOR)
    echo Dang mo hop thoai xac nhan UAC de cau hinh IIS...
    echo ========================================================
    powershell -Command "Start-Process cmd -ArgumentList '/c \"\"%~f0\"\"' -Verb RunAs"
    exit /b
)

echo ========================================================
echo DANG THIET LAP WEBSITE portal.tdt.vn TREN FULL IIS...
echo ========================================================
powershell -NoProfile -ExecutionPolicy Bypass -File "D:\MyProject\core_PortalWebsite\scratch\setup_iis_portal.ps1"
echo.
echo ========================================================
echo THIET LAP HOAN TAT!
echo Kiem tra log tai: D:\MyProject\core_PortalWebsite\scratch\setup_iis_log.txt
echo Nhan phim bat ky de thoat...
echo ========================================================
pause >nul
