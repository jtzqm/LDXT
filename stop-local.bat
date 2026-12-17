@echo off
chcp 65001 >nul 2>&1
setlocal enabledelayedexpansion

REM =====================================================================
REM  Wen.Workspace - Stop local dev services (backend 9091 + frontend 8080)
REM  PostgreSQL is left running on purpose (shared by other tools).
REM  To stop PostgreSQL too:
REM    "C:\Users\Public\pg16\bin\pg_ctl.exe" stop -D "C:\Users\Public\pg16\data" -m fast
REM =====================================================================

set "BACKEND_PORT=9091"
set "FRONTEND_PORT=8080"

echo.
echo  Stopping Wen.Workspace local services...
echo.

for %%P in (%BACKEND_PORT% %FRONTEND_PORT%) do (
    set "FOUND=false"
    for /f "tokens=5" %%I in ('netstat -ano ^| findstr /r /c:":%%P .*LISTENING"') do (
        if not "%%I"=="0" (
            echo   [KILL] port %%P  PID %%I
            taskkill /PID %%I /T /F >nul 2>&1
            set "FOUND=true"
        )
    )
    if "!FOUND!"=="false" echo   [SKIP] port %%P  not listening
)

echo.
echo  Done. PostgreSQL is still running.
echo  Press any key to close...
pause >nul
endlocal
