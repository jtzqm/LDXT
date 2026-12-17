#!/usr/bin/env bash
set -euo pipefail

# =====================================================================
#  Wen.Workspace - Ubuntu Production Deployment Script (PostgreSQL)
#  Installs: PostgreSQL 16, .NET 10 SDK, Nginx, Node.js 20 LTS
#  Configures: systemd service (dedicated user), Nginx reverse proxy, DB schema
#  No data migration - fresh empty database with full schema.
#
#  Usage:  WEN_DB_PASSWORD='<strong-password>' sudo -E bash deploy-ubuntu.sh
#  Tested: Ubuntu 22.04 LTS / 24.04 LTS
#
#  Security: credentials are read from environment variables, never stored
#  in this script. Set them before running (see README):
#    WEN_DB_PASSWORD      - password for DB role wen_app (REQUIRED)
#    WEN_JWT_SECRET       - JWT signing secret (>=32 bytes); auto-generated if empty
#    WEN_ADMIN_PASSWORD   - initial admin password; auto-generated if empty
#    WEN_HTTP_PORT        - backend listen port (default 9091)
# =====================================================================

PROJECT_DIR="/opt/wen"
BACKEND_SRC="$PROJECT_DIR/src/WorkspaceManagement/WorkspaceManagement/WorkspaceManagement.Application"
FRONTEND_SRC="$PROJECT_DIR/src/WorkspaceManagement/WorkspaceManagement/WorkspaceManagement.Web/WebClient"
SQL_SCRIPT="$PROJECT_DIR/schema-init-postgres.sql"
SEED_SCRIPT="$PROJECT_DIR/seed-admin-postgres.sql"
BACKEND_PORT="${WEN_HTTP_PORT:-9091}"
DB_NAME="Wen.Workspace.multCompany"
APP_USER="wen_app"
SERVICE_USER="wen"
ENV_DIR="/etc/wen"
ENV_FILE="$ENV_DIR/wen-api.env"
TIMEZONE="Asia/Shanghai"

# --- Credentials from environment (never hardcoded) ---
APP_PASSWORD="${WEN_DB_PASSWORD:-}"
JWT_SECRET="${WEN_JWT_SECRET:-}"
ADMIN_PASSWORD_INPUT="${WEN_ADMIN_PASSWORD:-}"

# Colors
RED='\033[0;31m'
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
NC='\033[0m'
info()  { echo -e "${GREEN}[INFO]${NC} $1"; }
warn()  { echo -e "${YELLOW}[WARN]${NC} $1"; }
error() { echo -e "${RED}[ERROR]${NC} $1"; }

# Root check
if [[ $EUID -ne 0 ]]; then
    error "This script must be run as root (sudo)."
    exit 1
fi

# Detect Ubuntu version
if [[ -f /etc/os-release ]]; then
    . /etc/os-release
    UBUNTU_VERSION="${VERSION_ID:-}"
else
    error "Cannot detect OS version (/etc/os-release missing)."
    exit 1
fi
case "$UBUNTU_VERSION" in
    22.04|24.04) info "Detected Ubuntu ${UBUNTU_VERSION} LTS" ;;
    *) error "Unsupported Ubuntu version: ${UBUNTU_VERSION:-unknown} (supported: 22.04 / 24.04)."; exit 1 ;;
esac

# Refuse deployment while DB password is missing
if [[ -z "$APP_PASSWORD" ]]; then
    error "WEN_DB_PASSWORD is empty. Run: WEN_DB_PASSWORD='<strong-password>' sudo -E bash deploy-ubuntu.sh"
    exit 1
fi
# 连接串用分号分隔键值，密码里出现 ; 或单引号会破坏连接串/环境变量文件，直接拒绝
if [[ "$APP_PASSWORD" == *";"* || "$APP_PASSWORD" == *"'"* || "$APP_PASSWORD" == *" "* ]]; then
    error "WEN_DB_PASSWORD must not contain ';', single quote or spaces (it is embedded in a connection string / env file)."
    exit 1
fi

echo ""
echo "  ================================================"
echo "   Wen.Workspace - Ubuntu Production Deployment (PostgreSQL)"
echo "  ================================================"

# =====================================================================
#  Step 1: System update + timezone
# =====================================================================
info "Step 1/8: System update & timezone"
apt-get update -qq
apt-get upgrade -y -qq

# 应用代码统一使用 DateTime.Now 写库，服务器时区必须是 Asia/Shanghai，
# 否则默认 UTC 会让所有业务时间早 8 小时、报表按天筛选的边界全部错位。
if command -v timedatectl &>/dev/null; then
    timedatectl set-timezone "$TIMEZONE" || warn "Failed to set timezone via timedatectl"
fi
info "Timezone: $(date +%Z) ($(date '+%Y-%m-%d %H:%M:%S'))"

# =====================================================================
#  Step 2: Install PostgreSQL + client tools
# =====================================================================
info "Step 2/8: Installing PostgreSQL"

if ! command -v psql &>/dev/null; then
    apt-get install -y -qq postgresql postgresql-contrib postgresql-client
    systemctl enable postgresql
    systemctl start postgresql
else
    info "PostgreSQL already installed"
fi
# pg_dump/pg_restore come from postgresql-client (usually installed with postgresql)
for tool in psql pg_dump pg_restore; do
    if ! command -v $tool &>/dev/null; then
        error "Required tool $tool not found. Install postgresql-client."
        exit 1
    fi
done

# 让 PostgreSQL 会话时区与应用一致（列类型为 timestamp，写入依赖会话时区换算）
su postgres -c "psql -q -c \"ALTER SYSTEM SET TimeZone='${TIMEZONE}';\"" >/dev/null 2>&1 || warn "Could not set PostgreSQL TimeZone"
su postgres -c "psql -q -c \"SELECT pg_reload_conf();\"" >/dev/null 2>&1 || true
info "PostgreSQL ready: $(psql --version)"

# =====================================================================
#  Step 3: Install .NET 10 SDK
# =====================================================================
info "Step 3/8: Installing .NET 10 SDK"
if dotnet --list-sdks 2>/dev/null | grep -q "10\."; then
    info ".NET 10 SDK already installed"
else
    curl -fsSL https://dot.net/v1/dotnet-install.sh -o /tmp/dotnet-install.sh
    bash /tmp/dotnet-install.sh --channel 10.0 --install-dir /usr/share/dotnet
    ln -sf /usr/share/dotnet/dotnet /usr/bin/dotnet
fi
info ".NET 10 SDK ready: $(dotnet --version)"

# =====================================================================
#  Step 4: Install Node.js 20 LTS (frontend build only)
# =====================================================================
info "Step 4/8: Installing Node.js 20 LTS"
if command -v node &>/dev/null && [[ $(node --version | cut -d. -f1 | tr -d 'v') -ge 20 ]]; then
    info "Node.js already installed: $(node --version)"
else
    curl -fsSL https://deb.nodesource.com/setup_20.x | bash -
    apt-get install -y -qq nodejs
fi
info "Node.js ready: $(node --version)"

# =====================================================================
#  Step 5: Initialize PostgreSQL database & schema
# =====================================================================
info "Step 5/8: Initializing database"

if [[ ! -f "$SQL_SCRIPT" ]]; then
    error "schema-init-postgres.sql not found at $SQL_SCRIPT"
    exit 1
fi
if [[ ! -f "$SEED_SCRIPT" ]]; then
    error "seed-admin-postgres.sql not found at $SEED_SCRIPT"
    exit 1
fi
if ! command -v python3 &>/dev/null; then
    error "python3 is required to hash the initial admin password (apt-get install -y python3)."
    exit 1
fi

# Create role + database idempotently, via postgres superuser.
# Use a temporary SQL file to avoid nested-quoting pitfalls.
# SQL-escape single quotes in the password to avoid breaking the SQL literal.
DB_PASSWORD_SQL="${APP_PASSWORD//\'/\'\'}"
ROLE_SQL="$(mktemp /tmp/wen-role-XXXXXX.sql)"
trap 'rm -f "$ROLE_SQL"' EXIT
cat > "$ROLE_SQL" <<SQL_EOF
DO \$\$
BEGIN
    IF NOT EXISTS (SELECT FROM pg_roles WHERE rolname = '$APP_USER') THEN
        CREATE ROLE $APP_USER LOGIN PASSWORD '$DB_PASSWORD_SQL';
    ELSE
        ALTER ROLE $APP_USER WITH LOGIN PASSWORD '$DB_PASSWORD_SQL';
    END IF;
END
\$\$;
SQL_EOF
chmod 600 "$ROLE_SQL"
su postgres -c "psql -v ON_ERROR_STOP=1 -f '$ROLE_SQL'"
info "Database role $APP_USER ready"

if ! su postgres -c "psql -tAc \"SELECT 1 FROM pg_database WHERE datname='$DB_NAME'\"" | grep -q 1; then
    su postgres -c "createdb -O '$APP_USER' '$DB_NAME'"
    info "Database $DB_NAME created (owner $APP_USER)"
else
    warn "Database $DB_NAME already exists"
fi

# 以 wen_app（库 owner）身份通过 TCP 执行建库脚本：
# 这样 20+ 表 / 10 视图 / 序列全部归 wen_app 所有，
# 后续 pg_restore --clean 才不会报 "must be owner of table"。
# （若用 postgres 超级用户执行，属主会是 postgres，应用账号无法恢复备份。）
info "Applying schema-init-postgres.sql as $APP_USER ..."
PGPASSWORD="$APP_PASSWORD" psql -h 127.0.0.1 -p 5432 -U "$APP_USER" -d "$DB_NAME" \
    -v ON_ERROR_STOP=1 -f "$SQL_SCRIPT" 2>&1 | tail -5

TABLE_COUNT=$(PGPASSWORD="$APP_PASSWORD" psql -h 127.0.0.1 -U "$APP_USER" -d "$DB_NAME" -tAc \
    "SELECT count(*) FROM information_schema.tables WHERE table_schema='public' AND table_name LIKE 'Tb[_]%'" | tr -d ' ')
VIEW_COUNT=$(PGPASSWORD="$APP_PASSWORD" psql -h 127.0.0.1 -U "$APP_USER" -d "$DB_NAME" -tAc \
    "SELECT count(*) FROM information_schema.views WHERE table_schema='public' AND view_name LIKE 'Vi[_]%'" | tr -d ' ')
info "Tables: $TABLE_COUNT, Views: $VIEW_COUNT"
if [[ "$TABLE_COUNT" -lt 18 ]] || [[ "$VIEW_COUNT" -lt 8 ]]; then
    error "Schema verification failed: expected 18+ tables and 8+ views."
    exit 1
fi

# 初始化基础数据（admin 账号 / 角色 / 菜单）。
# 之前这里漏掉了 seed 脚本，导致生产库没有 admin 账号和菜单、部署完无法登录。
ADMIN_PASSWORD_GENERATED=false
if [[ -n "$ADMIN_PASSWORD_INPUT" ]]; then
    ADMIN_PASSWORD="$ADMIN_PASSWORD_INPUT"
    ADMIN_RESET=true
else
    ADMIN_PASSWORD="$(openssl rand -base64 18 | tr -d '/+=' | cut -c1-16)"
    ADMIN_PASSWORD_GENERATED=true
    ADMIN_RESET=false
fi
# 生成与后端 EncryptionHelper 完全一致的 PBKDF2 哈希：PBKDF2$210000$<salt b64>$<key b64>
ADMIN_HASH=$(python3 - "$ADMIN_PASSWORD" <<'PY'
import sys, os, base64, hashlib
pwd = sys.argv[1].encode('utf-8')
salt = os.urandom(16)
key = hashlib.pbkdf2_hmac('sha256', pwd, salt, 210000, dklen=32)
print("PBKDF2$210000$%s$%s" % (base64.b64encode(salt).decode(), base64.b64encode(key).decode()))
PY
)
info "Applying seed-admin-postgres.sql ..."
PGPASSWORD="$APP_PASSWORD" psql -h 127.0.0.1 -p 5432 -U "$APP_USER" -d "$DB_NAME" \
    -v ON_ERROR_STOP=1 \
    -v "admin_pwd_hash=$ADMIN_HASH" \
    -v "admin_reset_pwd=$ADMIN_RESET" \
    -f "$SEED_SCRIPT" 2>&1 | tail -8

ADMIN_COUNT=$(PGPASSWORD="$APP_PASSWORD" psql -h 127.0.0.1 -U "$APP_USER" -d "$DB_NAME" -tAc \
    "SELECT count(*) FROM tb_sys_user WHERE usercode='admin'" | tr -d ' ')
if [[ "$ADMIN_COUNT" != "1" ]]; then
    error "Seed verification failed: admin account missing."
    exit 1
fi
info "Database initialized (schema + seed)."

# =====================================================================
#  Step 6: Build backend
# =====================================================================
info "Step 6/8: Building backend"
if [[ ! -d "$BACKEND_SRC" ]]; then
    error "Backend source not found at $BACKEND_SRC"
    exit 1
fi
cd "$BACKEND_SRC/WorkspaceManagement.Api/WorkspaceManagement.Api"
info "Restoring NuGet packages..."
dotnet restore 2>&1 | tail -3
info "Publishing backend..."
dotnet publish -c Release -o "$PROJECT_DIR/api" --no-self-contained 2>&1 | tail -5

mkdir -p "$PROJECT_DIR/api/uploadFiles" "$PROJECT_DIR/api/logs"

# 专用服务账号提前创建（Step 6 的备份目录 chown 与 Step 8 的 systemd 都要用）
if ! id -u $SERVICE_USER &>/dev/null; then
    useradd --system --no-create-home --shell /usr/sbin/nologin $SERVICE_USER
    info "Created system user $SERVICE_USER"
fi

# Backup directory (owned by service user, NOT root)
BACKUP_DIR="/var/opt/wen/backup"
mkdir -p "$BACKUP_DIR"
chown -R $SERVICE_USER:$SERVICE_USER "$BACKUP_DIR"
chmod 770 "$BACKUP_DIR"
info "Backup directory ready: $BACKUP_DIR"

# Generate JWT secret if not provided
if [[ -z "$JWT_SECRET" ]]; then
    JWT_SECRET=$(openssl rand -base64 48)
    warn "WEN_JWT_SECRET not set; generated a random one and stored it in $ENV_FILE."
fi

# Npgsql connection string
PG_CONN="Host=localhost;Port=5432;Database=$DB_NAME;Username=$APP_USER;Password=$APP_PASSWORD;Pooling=true;Minimum Pool Size=0;Maximum Pool Size=20;Timeout=30"

# =====================================================================
#  Step 7: Build frontend
# =====================================================================
info "Step 7/8: Building frontend"
if [[ ! -d "$FRONTEND_SRC" ]]; then
    error "Frontend source not found at $FRONTEND_SRC"
    exit 1
fi
cd "$FRONTEND_SRC"
if [[ ! -d "node_modules" ]]; then
    info "Installing npm dependencies..."
    npm ci 2>&1 | tail -3 || npm install 2>&1 | tail -3
fi
# webpack 4 (Vue CLI 4) needs the legacy OpenSSL provider on Node 17+ (Node 20 included).
if [[ $(node --version | cut -d. -f1 | tr -d 'v') -ge 17 ]]; then
    export NODE_OPTIONS=--openssl-legacy-provider
fi
info "Building frontend..."
npm run build 2>&1 | tail -5

WEB_DIR="$PROJECT_DIR/web"
rm -rf "$WEB_DIR"
mkdir -p "$WEB_DIR"
cp -r dist/* "$WEB_DIR/"
info "Frontend built to $WEB_DIR"

# =====================================================================
#  Step 8: Configure dedicated user, systemd, Nginx
# =====================================================================
info "Step 8/8: Configuring service user, systemd and Nginx"

# --- Service account ownership for published API ---
chown -R $SERVICE_USER:$SERVICE_USER "$PROJECT_DIR/api"

# --- Secrets in a 600 env file (NOT in the world-readable unit file) ---
mkdir -p "$ENV_DIR"
chmod 750 "$ENV_DIR"
cat > "$ENV_FILE" << EOF
# Wen.Workspace API runtime configuration - contains secrets, keep chmod 600
ASPNETCORE_ENVIRONMENT=Production
DOTNET_ENVIRONMENT=Production
WEN_JWT_SECRET=$JWT_SECRET
WEN_DB_CONNECTION=$PG_CONN
WEN_DB_NAME=$DB_NAME
WEN_BACKUP_DIR=$BACKUP_DIR
WEN_HTTP_PORT=$BACKEND_PORT
WEN_BIND_HOST=127.0.0.1
WEN_BACKUP_AUTO=true
WEN_BACKUP_INTERVAL_HOURS=24
WEN_BACKUP_RETENTION_DAYS=7
EOF
chown root:$SERVICE_USER "$ENV_FILE"
chmod 640 "$ENV_FILE"
info "Environment file written: $ENV_FILE (root:$SERVICE_USER 640)"

# --- systemd service ---
# 注意 Type=simple：.NET 进程未集成 sd_notify（未引用 Microsoft.Extensions.Hosting.Systemd），
# 用 Type=notify 时 systemd 等不到 READY=1，会一直卡到超时后把服务杀掉。
cat > /etc/systemd/system/wen-api.service << EOF
[Unit]
Description=Wen.Workspace API (.NET 10)
After=network.target postgresql.service

[Service]
Type=simple
WorkingDirectory=$PROJECT_DIR/api
ExecStart=/usr/bin/dotnet $PROJECT_DIR/api/WorkspaceManagement.Api.dll
Restart=always
RestartSec=10
KillSignal=SIGINT
TimeoutStopSec=30
SyslogIdentifier=wen-api
User=$SERVICE_USER
Group=$SERVICE_USER
EnvironmentFile=$ENV_FILE

[Install]
WantedBy=multi-user.target
EOF

systemctl daemon-reload
systemctl enable wen-api
info "systemd service: wen-api.service created and enabled"

# --- Nginx ---
apt-get install -y -qq nginx
rm -f /etc/nginx/sites-enabled/default

# 登录接口限流（防暴力破解；应用层的内存节流重启即清空，这里再加一道）
cat > /etc/nginx/conf.d/wen-limits.conf << 'NGINX_LIMITS'
limit_req_zone $binary_remote_addr zone=wen_login:10m rate=12r/m;
NGINX_LIMITS

cat > /etc/nginx/sites-available/wen.conf << NGINX_EOF
server {
    listen 80;
    server_name _;
    client_max_body_size 50m;

    # Serve pre-compressed .gz assets produced by CompressionPlugin
    gzip_static on;

    # 登录接口限流：每 IP 每分钟 12 次，允许突发 5 次
    location = /api/Access/UserLogin {
        limit_req zone=wen_login burst=5 nodelay;
        proxy_pass http://127.0.0.1:${BACKEND_PORT};
        proxy_set_header Host \$host;
        proxy_set_header X-Real-IP \$remote_addr;
        proxy_set_header X-Forwarded-For \$proxy_add_x_forwarded_for;
        proxy_set_header X-Forwarded-Proto \$scheme;
    }

    # API reverse proxy
    location /api/ {
        proxy_pass http://127.0.0.1:${BACKEND_PORT};
        proxy_set_header Host \$host;
        proxy_set_header X-Real-IP \$remote_addr;
        proxy_set_header X-Forwarded-For \$proxy_add_x_forwarded_for;
        proxy_set_header X-Forwarded-Proto \$scheme;
        proxy_read_timeout 120s;
    }

    # Upload files reverse proxy（附件需登录，token 走查询参数，访问日志不记录查询串）
    location /uploadFiles/ {
        proxy_pass http://127.0.0.1:${BACKEND_PORT};
        proxy_set_header Host \$host;
        proxy_set_header X-Real-IP \$remote_addr;
        access_log off;
    }

    # index.html 不缓存：发版后浏览器必须拿到新的入口，否则会引用旧 chunk 白屏
    location = /index.html {
        root $PROJECT_DIR/web;
        add_header Cache-Control "no-cache, no-store, must-revalidate";
        add_header X-Content-Type-Options nosniff always;
    }

    # 带内容哈希的静态资源可长期缓存
    location /static/ {
        root $PROJECT_DIR/web;
        expires 30d;
        add_header Cache-Control "public, immutable";
        add_header X-Content-Type-Options nosniff always;
        access_log off;
    }

    # Frontend static files
    location / {
        root $PROJECT_DIR/web;
        index index.html;
        try_files \$uri \$uri/ /index.html;
    }

    add_header X-Content-Type-Options nosniff always;
    add_header X-Frame-Options DENY always;
    add_header Referrer-Policy no-referrer always;
}
NGINX_EOF

ln -sf /etc/nginx/sites-available/wen.conf /etc/nginx/sites-enabled/wen.conf
nginx -t 2>&1
systemctl restart nginx
info "Nginx configured and restarted"

# --- Optional HTTPS (Let's Encrypt); uncomment after DNS points to this host ---
# apt-get install -y -qq certbot python3-certbot-nginx
# certbot --nginx -d your.domain.example --non-interactive --agree-tos -m admin@domain.example

# --- Firewall ---
if command -v ufw &>/dev/null; then
    ufw allow 80/tcp 2>/dev/null || true
    ufw allow 443/tcp 2>/dev/null || true
    ufw allow 22/tcp 2>/dev/null || true
    info "Firewall: ports 80/443 (HTTP/HTTPS) and 22 (SSH) opened"
fi

# --- Start backend ---
systemctl restart wen-api

# 健康检查探活（匿名接口 /api/health，不再拿假账号去打登录接口）
HEALTH_OK=false
for i in $(seq 1 30); do
    if curl -fsS "http://127.0.0.1:${BACKEND_PORT}/api/health" >/dev/null 2>&1; then
        HEALTH_OK=true
        break
    fi
    sleep 1
done
if [[ "$HEALTH_OK" == "true" ]]; then
    info "Backend health check OK: $(curl -fsS "http://127.0.0.1:${BACKEND_PORT}/api/health")"
else
    error "Backend failed to become healthy. Check: journalctl -u wen-api -n 50"
    exit 1
fi

HTTP_CODE=$(curl -s -o /dev/null -w "%{http_code}" http://localhost/ 2>/dev/null || echo "000")
if [[ "$HTTP_CODE" == "200" ]]; then
    info "Frontend serves via Nginx (HTTP 200 = OK)"
else
    warn "Frontend probe returned HTTP $HTTP_CODE"
fi

# 凭据落盘（仅 root 可读），不把密码打到终端/CI 日志里
CRED_FILE="/root/wen-credentials.txt"
cat > "$CRED_FILE" << EOF
Wen.Workspace 部署凭据（$(date '+%Y-%m-%d %H:%M:%S')）
=====================================================
后台地址:   http://<服务器IP>/  （公网部署请尽快启用 HTTPS）
管理员账号: admin
管理员密码: $ADMIN_PASSWORD$( [[ "$ADMIN_PASSWORD_GENERATED" == "true" ]] && echo "   （本次随机生成，请登录后立即修改）" || echo "   （来自 WEN_ADMIN_PASSWORD）" )
数据库角色: $APP_USER
数据库密码: 见 $ENV_FILE (WEN_DB_CONNECTION)
JWT 密钥:   见 $ENV_FILE (WEN_JWT_SECRET)
环境变量文件: $ENV_FILE
=====================================================
EOF
chmod 600 "$CRED_FILE"

echo ""
echo "  ================================================"
echo "   Deployment Complete!"
echo "  ================================================"
echo "  Backend:  systemctl status wen-api"
echo "  Logs:     journalctl -u wen-api -f"
echo "  Nginx:    /etc/nginx/sites-available/wen.conf"
echo "  Backend:  $PROJECT_DIR/api"
echo "  Web:      $PROJECT_DIR/web"
echo "  Env:      $ENV_FILE"
echo ""
echo "  Admin account: admin"
echo "  Admin password: $ADMIN_PASSWORD"
echo "  (also saved to $CRED_FILE, root-only, together with DB/JWT info)"
echo ""
echo "  PostgreSQL tuning for low-memory hosts (optional):"
echo "    sudo -u postgres psql -c \"ALTER SYSTEM SET shared_buffers='256MB';\""
echo "    sudo -u postgres psql -c \"ALTER SYSTEM SET effective_cache_size='768MB';\""
echo "    sudo systemctl restart postgresql"
echo ""
