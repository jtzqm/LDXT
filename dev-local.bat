@echo off
chcp 65001 >nul 2>&1
setlocal enabledelayedexpansion

REM =====================================================================
REM  Wen.Workspace - Local Development Launcher (Windows)
REM  Starts PostgreSQL-backed dev environment: init schema, run backend + frontend
REM  Usage: double-click or run from cmd:  dev-local.bat
REM
REM  Optional switches (environment variables, or put them in .env.local):
REM    WEN_SKIP_SCHEMA=true      skip schema-init/seed on every start (faster)
REM    WEN_RUN_MIGRATIONS=true   run migrations\*.sql before schema init
REM    WEN_DB_PASSWORD=...       override local DB password (default 123456)
REM =====================================================================

set "PROJECT_ROOT=%~dp0"
REM Expected layout:
REM   dev-local.bat
REM   schema-init-postgres.sql
REM   seed-admin-postgres.sql
REM   .env.local                  (optional, KEY=VALUE lines)
REM   src\WorkspaceManagement\...    (backend .NET 10 solution)
REM   src\...\WebClient\...          (frontend Vue 2)

set "BACKEND_DIR=%PROJECT_ROOT%src\WorkspaceManagement\WorkspaceManagement\WorkspaceManagement.Application\WorkspaceManagement.Api\WorkspaceManagement.Api"
set "FRONTEND_DIR=%PROJECT_ROOT%src\WorkspaceManagement\WorkspaceManagement\WorkspaceManagement.Web\WebClient"
set "SQL_SCRIPT=%PROJECT_ROOT%schema-init-postgres.sql"
set "SEED_SCRIPT=%PROJECT_ROOT%seed-admin-postgres.sql"
set "MIGRATION_DIR=%PROJECT_ROOT%migrations"
set "BACKEND_PORT=9091"
set "FRONTEND_PORT=8080"

REM ---- Optional local overrides (.env.local: KEY=VALUE per line, # comments) ----
if exist "%PROJECT_ROOT%.env.local" (
    echo   [OK] Loading .env.local
    for /f "usebackq eol=# tokens=1,* delims==" %%A in ("%PROJECT_ROOT%.env.local") do (
        if not "%%A"=="" set "%%A=%%B"
    )
)

REM webpack 4 (Vue CLI 4) needs the legacy OpenSSL provider on Node 17+.
REM Safe to keep for Node 20/22+; it is ignored where unnecessary.
set "NODE_OPTIONS=--openssl-legacy-provider"

echo.
echo  ================================================
echo   Wen.Workspace Local Dev Launcher
echo  ================================================
echo.

REM ---- 0. Check prerequisites ----
echo [0/6] Checking prerequisites...

where dotnet >nul 2>&1
if %errorlevel% neq 0 (
    echo   [ERROR] dotnet not found. Install .NET 10 SDK:
    echo          https://dotnet.microsoft.com/download/dotnet/10.0
    pause
    exit /b 1
)
dotnet --list-sdks | findstr /r "^10\." >nul 2>&1
if !errorlevel! neq 0 (
    echo   [WARN] .NET 10 SDK not found. Found SDKs:
    dotnet --list-sdks
    echo   Install .NET 10 SDK:
    echo          https://dotnet.microsoft.com/download/dotnet/10.0
)
echo   [OK] dotnet found

where npm >nul 2>&1
if %errorlevel% neq 0 (
    echo   [ERROR] npm not found. Install Node.js:
    echo          https://nodejs.org/
    pause
    exit /b 1
)
echo   [OK] npm found

REM ---- 0.5 Port availability (stale processes from a previous run) ----
call :port_in_use %BACKEND_PORT%
if not errorlevel 1 (
    echo   [ERROR] Port %BACKEND_PORT% is already in use ^(backend^).
    echo           Run stop-local.bat first, or close the old Wen.Backend window.
    pause
    exit /b 1
)
call :port_in_use %FRONTEND_PORT%
if not errorlevel 1 (
    echo   [ERROR] Port %FRONTEND_PORT% is already in use ^(frontend^).
    echo           Run stop-local.bat first, or close the old Wen.Frontend window.
    pause
    exit /b 1
)
echo   [OK] Ports %BACKEND_PORT% / %FRONTEND_PORT% are free

REM ---- 1. PostgreSQL ----
echo.
echo [1/6] Checking PostgreSQL client (psql)...

REM Portable PostgreSQL lives outside PATH. Prefer it, fall back to PATH.
set "PG_BIN=C:\Users\Public\pg16\bin"
set "PSQL_EXE=%PG_BIN%\psql.exe"
if not exist "%PSQL_EXE%" (
    for /f "delims=" %%P in ('where psql 2^>nul') do set "PSQL_EXE=%%P"
)
if not exist "%PSQL_EXE%" (
    echo   [ERROR] psql not found.
    echo   Expected portable PostgreSQL at: %PG_BIN%\psql.exe
    echo   Or install PostgreSQL 14+ and put psql on PATH.
    pause
    exit /b 1
)
echo   [OK] psql found: %PSQL_EXE%

REM Local dev DB was initialized with password 123456; allow override.
if "%WEN_DB_PASSWORD%"=="" set "WEN_DB_PASSWORD=123456"
set "PGHOST=127.0.0.1"
set "PGPORT=5432"
set "PGUSER=wen_app"
set "DB_NAME=Wen.Workspace.multCompany"
set "PGPASSWORD=%WEN_DB_PASSWORD%"

REM Portable PostgreSQL is not installed as a Windows service, so it is down after reboot.
REM Start it automatically when port 5432 is not listening.
set "PG_DATA=C:\Users\Public\pg16\data"
set "PG_CTL=%PG_BIN%\pg_ctl.exe"
set "PG_READY=%PG_BIN%\pg_isready.exe"
"%PG_READY%" -h %PGHOST% -p %PGPORT% >nul 2>&1
if !errorlevel! equ 0 (
    echo   [OK] PostgreSQL is running on %PGHOST%:%PGPORT%
    goto :pg_ok
)
if not exist "%PG_CTL%" goto :pg_missing
if not exist "%PG_DATA%\PG_VERSION" goto :pg_missing
echo   PostgreSQL is not running. Starting portable server...
"%PG_CTL%" -D "%PG_DATA%" -l "%PG_BIN%\..\server.log" -o "-p %PGPORT%" start >nul 2>&1
set "PG_WAIT=0"
:wait_pg
"%PG_READY%" -h %PGHOST% -p %PGPORT% >nul 2>&1
if !errorlevel! equ 0 goto :pg_started
set /a PG_WAIT+=1
if !PG_WAIT! geq 20 goto :pg_failed
ping -n 2 127.0.0.1 >nul
goto :wait_pg
:pg_started
echo   [OK] PostgreSQL started on %PGHOST%:%PGPORT%
goto :pg_ok
:pg_missing
echo   [ERROR] PostgreSQL is not running and portable server was not found:
echo           %PG_BIN%
echo           Start PostgreSQL manually, then run this script again.
pause
exit /b 1
:pg_failed
echo   [ERROR] PostgreSQL failed to start. Check %PG_BIN%\..\server.log
pause
exit /b 1
:pg_ok

REM ---- 2. Initialize database schema ----
echo.
REM Connection string is needed by the backend even when schema init is skipped.
set "WEN_DB_CONNECTION=Host=%PGHOST%;Port=%PGPORT%;Database=%DB_NAME%;Username=%PGUSER%;Password=%WEN_DB_PASSWORD%;Pooling=true"

if /i "%WEN_SKIP_SCHEMA%"=="true" (
    echo [2/6] Skipping schema init ^(WEN_SKIP_SCHEMA=true^)
    goto :schema_done
)
echo [2/6] Initializing database schema...

if not exist "%SQL_SCRIPT%" (
    echo   [ERROR] schema-init-postgres.sql not found at: %SQL_SCRIPT%
    pause
    exit /b 1
)

REM Optional: apply migrations\*.sql (for databases created by an older schema)
if /i "%WEN_RUN_MIGRATIONS%"=="true" if exist "%MIGRATION_DIR%" (
    echo   Applying migrations in %MIGRATION_DIR% ...
    for %%F in ("%MIGRATION_DIR%\*.sql") do (
        echo     - %%~nxF
        "%PSQL_EXE%" -h %PGHOST% -p %PGPORT% -U %PGUSER% -d %DB_NAME% -v ON_ERROR_STOP=1 -f "%%F" >nul
        if !errorlevel! neq 0 (
            echo   [ERROR] migration %%~nxF failed
            pause
            exit /b 1
        )
    )
    echo   [OK] migrations applied
)

echo   Applying schema-init-postgres.sql ...
"%PSQL_EXE%" -h %PGHOST% -p %PGPORT% -U %PGUSER% -d %DB_NAME% -v ON_ERROR_STOP=1 -f "%SQL_SCRIPT" 2>&1
if !errorlevel! neq 0 (
    echo   [WARN] schema init failed. Make sure the database exists, PostgreSQL is running,
    echo          and role wen_app has rights. Create DB in pgAdmin if needed.
) else (
    echo   [OK] Schema initialization complete
)

REM Seed minimal base data (admin login + navigation menus), idempotent.
if exist "%SEED_SCRIPT%" (
    echo   Applying seed-admin-postgres.sql ...
    "%PSQL_EXE%" -h %PGHOST% -p %PGPORT% -U %PGUSER% -d %DB_NAME% -v ON_ERROR_STOP=1 -f "%SEED_SCRIPT%" >"%TEMP%\wen_seed.log" 2>&1
    if !errorlevel! neq 0 (
        echo   [WARN] seed data failed. Login may not work until seed-admin-postgres.sql is applied.
        echo          Details: %TEMP%\wen_seed.log
    ) else (
        echo   [OK] Base data ready - login: admin / 123456
    )
) else (
    echo   [WARN] seed-admin-postgres.sql not found; admin login data may be missing.
)
:schema_done

REM ---- 3. Install frontend dependencies ----
echo.
echo [3/6] Installing frontend dependencies...

if not exist "%FRONTEND_DIR%\node_modules" (
    echo   node_modules not found, running npm install...
    pushd "%FRONTEND_DIR%"
    call npm install 2>&1
    if !errorlevel! neq 0 (
        echo   [ERROR] npm install failed
        popd
        pause
        exit /b 1
    )
    popd
    echo   [OK] npm install complete
) else (
    echo   [OK] node_modules already exists
)

REM ---- 4. Start backend ----
echo.
echo [4/6] Starting backend on port %BACKEND_PORT%...

set "WEN_JWT_SECRET=dev-only-key-please-replace-in-production-3f9c1a7e"
set "ASPNETCORE_ENVIRONMENT=Development"
set "WEN_HTTP_PORT=%BACKEND_PORT%"

REM ---- Backup settings (cross-platform: values injected here, code stays identical) ----
REM Backup directory. Backend process user must be able to write here.
set "WEN_BACKUP_DIR=%BACKEND_DIR%\bin\Debug\net10.0\backups"
set "WEN_DB_NAME=Wen.Workspace.multCompany"
REM Scheduled backup: set to true to enable, then adjust interval/retention below.
set "WEN_BACKUP_AUTO=false"
set "WEN_BACKUP_INTERVAL_HOURS=24"
set "WEN_BACKUP_RETENTION_DAYS=7"
REM Backup tools: portable PostgreSQL is not on PATH; derive pg_dump/pg_restore from psql location.
for %%I in ("%PSQL_EXE%") do set "PG_TOOL_DIR=%%~dpI"
if not defined WEN_PG_DUMP_PATH set "WEN_PG_DUMP_PATH=%PG_TOOL_DIR%pg_dump.exe"
if not defined WEN_PG_RESTORE_PATH set "WEN_PG_RESTORE_PATH=%PG_TOOL_DIR%pg_restore.exe"

start "Wen.Backend" /D "%BACKEND_DIR%" cmd /k dotnet run --urls http://*:%BACKEND_PORT%

echo   Backend starting on http://localhost:%BACKEND_PORT%
echo   Waiting for backend to be ready...

REM Poll /api/health (anonymous, checks DB connectivity) up to ~40s
set "BACKEND_READY=false"
for /l %%N in (1,1,20) do (
    if "!BACKEND_READY!"=="false" (
        powershell -NoProfile -Command "try { $r = Invoke-WebRequest -Uri 'http://localhost:%BACKEND_PORT%/api/health' -UseBasicParsing -TimeoutSec 3; if ($r.StatusCode -eq 200) { exit 0 } else { exit 1 } } catch { exit 1 }" >nul 2>&1
        if !errorlevel! equ 0 (
            set "BACKEND_READY=true"
        ) else (
            ping -n 3 127.0.0.1 >nul
        )
    )
)
if "!BACKEND_READY!"=="true" (
    echo   [OK] Backend healthy: http://localhost:%BACKEND_PORT%/api/health
) else (
    echo   [WARN] Backend not healthy after 40s. Check the Wen.Backend window for errors.
)

REM ---- 5. Start frontend ----
echo.
echo [5/6] Starting frontend on port %FRONTEND_PORT%...

start "Wen.Frontend" /D "%FRONTEND_DIR%" cmd /k npm.cmd run dev -- --port %FRONTEND_PORT%

echo.
echo  ================================================
echo   Development environment started!
echo  ================================================
echo.
echo   Backend:  http://localhost:%BACKEND_PORT%
echo   Health:   http://localhost:%BACKEND_PORT%/api/health
echo   Frontend: http://localhost:%FRONTEND_PORT%
echo.
echo   Close the backend/frontend windows to stop, or run stop-local.bat.
echo.
echo  Press any key to close this launcher...
pause >nul
endlocal
exit /b 0

:port_in_use
REM %1 = port; errorlevel 0 when LISTENING found
netstat -ano | findstr /r /c:":%~1 .*LISTENING" >nul 2>&1
exit /b %errorlevel%
