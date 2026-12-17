@echo off
setlocal enabledelayedexpansion
rem ============================================================
rem  Init local PostgreSQL: role wen_app + database + schema
rem ============================================================

set "PGPASSWORD=123456"
set "PSQL=C:\Program Files\PostgreSQL\16\bin\psql.exe"
set "CREATEDB=C:\Program Files\PostgreSQL\16\bin\createdb.exe"
set "DBNAME=Wen.Workspace.multCompany"
set "SCHEMA=%~dp0schema-init-postgres.sql"

echo.
echo ================================================
echo  Initialize local PostgreSQL database
echo ================================================
echo.

if not exist "%PSQL%" (
    echo [ERROR] psql not found: %PSQL%
    echo Install PostgreSQL 16 to the default path first.
    pause
    exit /b 1
)

echo [1/3] Role wen_app...
"%PSQL%" -U postgres -h localhost -tAc "SELECT 1 FROM pg_roles WHERE rolname='wen_app'" > "%TEMP%\pg_chk.txt" 2>nul
findstr /c:"1" "%TEMP%\pg_chk.txt" >nul 2>&1
if !errorlevel! equ 0 (
    echo   Exists, updating password
    "%PSQL%" -U postgres -h localhost -c "ALTER ROLE wen_app WITH LOGIN PASSWORD '123456';"
) else (
    echo   Creating role
    "%PSQL%" -U postgres -h localhost -c "CREATE ROLE wen_app LOGIN PASSWORD '123456';"
)

echo [2/3] Database %DBNAME%...
"%PSQL%" -U postgres -h localhost -tAc "SELECT 1 FROM pg_database WHERE datname='%DBNAME%'" > "%TEMP%\pg_dbchk.txt" 2>nul
findstr /c:"1" "%TEMP%\pg_dbchk.txt" >nul 2>&1
if !errorlevel! equ 0 (
    echo   Exists
) else (
    "%CREATEDB%" -U postgres -h localhost -O wen_app "%DBNAME%"
    echo   Created
)

echo [3/3] schema-init-postgres.sql...
if not exist "%SCHEMA%" (
    echo [ERROR] Not found: %SCHEMA%
    pause
    exit /b 1
)
"%PSQL%" -U postgres -h localhost -d "%DBNAME%" -v ON_ERROR_STOP=1 -f "%SCHEMA%"
if !errorlevel! neq 0 (
    echo [ERROR] Schema init failed. See output above.
    pause
    exit /b 1
)

echo.
echo [OK] Database ready.
echo Conn: Host=localhost;Port=5432;Database=%DBNAME%;Username=wen_app;Password=123456;Pooling=true
echo.
pause
