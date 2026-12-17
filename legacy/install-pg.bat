@echo off
setlocal
rem ============================================================
rem  Open PostgreSQL 16 installer GUI as administrator
rem ============================================================

net session >nul 2>&1
if %errorlevel% neq 0 (
    echo Requesting admin rights. Click YES on UAC popup.
    powershell -Command "Start-Process -FilePath '%~f0' -Verb RunAs"
    exit /b
)

echo Running as administrator.
set "SETUP=%~dp0pg-setup.exe"

if not exist "%SETUP%" (
    echo [ERROR] pg-setup.exe not found next to this script.
    pause
    exit /b 1
)

echo Opening installer: %SETUP%
echo.
echo In the wizard:
echo   1. Password: 123456  (enter twice)
echo   2. Port: 5432
echo   3. Everything else default. Do NOT launch Stack Builder at the end.
echo.
echo If no wizard appears after a few seconds, run pg-setup.exe manually:
echo   right-click pg-setup.exe - Run as administrator
echo.

powershell -NoProfile -Command "Start-Process -FilePath '%SETUP%' -Wait"

echo.
echo Setup window closed. Now run init-db.bat
pause
