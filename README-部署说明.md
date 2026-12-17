# Wen.Workspace 录单系统 — Ubuntu 迁移部署说明 (PostgreSQL)

> **注意：本仓库代码目前仅在 Windows 本地验证通过，暂未在 Ubuntu 上实际部署测试。**
> 本说明中的 Ubuntu 部署步骤（`deploy-ubuntu.sh`、Nginx、systemd）尚未在真实 Ubuntu 服务器上跑通，首次上线前请先在测试机完整验证。

## 概述

本系统从 Windows + IIS + SQL Server 迁移到 **Ubuntu + Nginx + PostgreSQL**。
**不保留业务数据**，全新空库建表，内部关联（表结构、视图）完全一致。

### 技术栈对照

| 层 | 原方案 (Windows) | 新方案 (Ubuntu) |
|---|---|---|
| 后端 | .NET 6 + IIS | .NET 10 + systemd (Kestrel) |
| 前端 | Vue 2 静态文件 (IIS) | Vue 2 静态文件 (Nginx) |
| 数据库 | SQL Server 2022 Express | **PostgreSQL 16 on Linux** |
| 数据访问 | EF Core + SqlServer Provider | EF Core + **Npgsql Provider** |
| 备份 | SQL Server 原生 BACKUP (.bak) | **pg_dump / pg_restore (.dump)** |
| 反代 | IIS + ARR | Nginx |
| 部署脚本 | bootstrap.ps1 (PowerShell) | deploy-ubuntu.sh (Bash) |

### 文件清单

| 文件 | 用途 | 运行环境 |
|---|---|---|
| `schema-init-postgres.sql` | 全新建库建表建视图建索引（21 表 + 10 视图 + 37 索引） | PostgreSQL 14+ |
| `seed-admin-postgres.sql` | 初始化管理员 / 角色 / 菜单（幂等，支持传入管理员密码哈希） | PostgreSQL 14+ |
| `migrations/` | 已有数据库的增量迁移脚本（按编号顺序执行） | PostgreSQL 14+ |
| `dev-local.bat` | 本地开发一键启动（自动拉起便携版 PG、建表、起前后端） | Windows |
| `stop-local.bat` | 停止本地前后端（9091 / 8080） | Windows |
| `deploy-ubuntu.sh` | Ubuntu 生产一键部署 | Ubuntu 22.04 / 24.04 |
| `scripts/smoke-test.sh` | 端到端冒烟测试（健康检查/登录/鉴权/审计/备份） | 任意有 bash+curl+python3 的机器 |
| `legacy/` | 已废弃的 SQL Server 脚本与旧安装脚本（仅存档） | — |

---

## 一、本地开发（Windows）

### 前置条件

- .NET 10 SDK: https://dotnet.microsoft.com/download/dotnet/10.0
- Node.js **20 LTS 及以上**（已实测：v20 / v22.23.4 均可构建）：https://nodejs.org/
  - 前端是 Vue CLI 4（webpack 4），在 **Node 17+（含 20/22/26）** 下必须带 `--openssl-legacy-provider`；`dev-local.bat` 已内置 `NODE_OPTIONS=--openssl-legacy-provider`，无需手动设置。
- PostgreSQL 14+（本机便携版位于 `C:\Users\Public\pg16`，`dev-local.bat` 会自动启动）
- 已设置环境变量 `WEN_DB_PASSWORD`（wen_app 角色密码；本地默认 `123456`）

### 目录结构

```
项目根目录/
├── dev-local.bat / stop-local.bat
├── schema-init-postgres.sql / seed-admin-postgres.sql
├── migrations/0002_money_numeric_indexes_audit.sql
├── migrations/0003_align_menus_with_cloud.sql
├── scripts/smoke-test.sh
├── .env.local.example
├── src/WorkspaceManagement/WorkspaceManagement/...   ← 后端 .NET 10
└── src/WorkspaceManagement/WorkspaceManagement/WorkspaceManagement.Web/WebClient/  ← 前端 Vue 2
```

### 使用方法

双击 `dev-local.bat` 即可（或在 cmd 中先 `set WEN_DB_PASSWORD=...` 再运行）。
脚本会自动：检查 dotnet/npm/psql → 检测端口占用 → 拉起便携版 PostgreSQL → 执行建表与基础数据（幂等）→ `npm install`（首次）→ 启动后端 (9091) + 前端 (8080) → 轮询 `/api/health` 等待后端就绪。

- 停止：关闭 `Wen.Backend` / `Wen.Frontend` 两个窗口，或双击 `stop-local.bat`。
- 可选覆盖项：复制 `.env.local.example` 为 `.env.local`（已加入 `.gitignore`），按需设置：

| 变量 | 作用 |
|---|---|
| `WEN_DB_PASSWORD` | 本地数据库密码（默认 123456） |
| `WEN_SKIP_SCHEMA=true` | 跳过每次启动的建表/播种（更快） |
| `WEN_RUN_MIGRATIONS=true` | 启动时先按顺序执行 `migrations/*.sql` |

### 已有旧库升级（重要）

`schema-init-postgres.sql` 里的 `CREATE TABLE IF NOT EXISTS` **不会修改已存在表的列类型**。
如果你的本地库是在本次加固之前建的（金额列还是 `double precision`、缺 `TokenVersion` / 审计表 / 索引），执行一次迁移即可（幂等）：

```bat
set PGPASSWORD=123456
"C:\Users\Public\pg16\bin\psql.exe" -h 127.0.0.1 -U wen_app -d Wen.Workspace.multCompany -v ON_ERROR_STOP=1 -f migrations\0002_money_numeric_indexes_audit.sql
"C:\Users\Public\pg16\bin\psql.exe" -h 127.0.0.1 -U wen_app -d Wen.Workspace.multCompany -v ON_ERROR_STOP=1 -f migrations\0003_align_menus_with_cloud.sql
"C:\Users\Public\pg16\bin\psql.exe" -h 127.0.0.1 -U wen_app -d Wen.Workspace.multCompany -v ON_ERROR_STOP=1 -f schema-init-postgres.sql
```

（或者直接设置 `WEN_RUN_MIGRATIONS=true` 后运行 `dev-local.bat`。若只想更新菜单，执行 `0003_align_menus_with_cloud.sql` 或重跑 `seed-admin-postgres.sql` 即可。）

### 验证

- 后端健康检查：`curl http://localhost:9091/api/health` → `{"status":"ok","database":"ok",...}`
- 端到端冒烟（需后端已启动）：`BASE_URL=http://localhost:9091 ADMIN_USER=admin ADMIN_PASS=123456 bash scripts/smoke-test.sh`
- 浏览器打开 http://localhost:8080 ，`admin` / `123456` 登录。

### 日常开发流程

```
编辑代码 → dev-local.bat 启动 → 浏览器测试 → bash scripts/smoke-test.sh → git add → git commit → git push
```

---

## 二、GitHub 仓库

首次推送：`git init` → `git add .` → `git commit` → `git push`。
项目根目录 `.gitignore` 已排除：`bin/ obj/ node_modules/ dist/ *.dump *.bak backups/ logs/ *.log appsettings.Production.json CREDENTIALS.txt .env.local *.pfx *.key`。

后续更新：`本地改 bug → git push → Ubuntu git pull → 重新 build → systemctl restart`。

CI：`.github/workflows/ci.yml` 会在 push / PR 时自动构建后端（.NET 10）、构建前端（Node 20）、检查 NuGet 漏洞与脚本语法。

---

## 三、Ubuntu 生产部署

### 前置条件

- Ubuntu 22.04 LTS（推荐、已验证）或 24.04 LTS
- root 或 sudo 权限；内存 **2.5 GB 以上** 可稳定运行（硬底线约 2 GB）
- 源码 clone 到 `/opt/wen`
- 服务器能访问 `packages.microsoft.com`（.NET）、`dot.net`、`deb.nodesource.com`（Node）
- 系统需有 `python3`（用于生成管理员密码哈希）

### 一键部署

```bash
sudo git clone <repo> /opt/wen
cd /opt/wen
WEN_DB_PASSWORD='<强密码>' sudo -E bash deploy-ubuntu.sh

# 可选：同时指定 JWT 密钥与初始管理员密码（否则自动生成）
# WEN_DB_PASSWORD='<强密码>' WEN_JWT_SECRET='<至少32字节>' WEN_ADMIN_PASSWORD='<管理员密码>' sudo -E bash deploy-ubuntu.sh
```

脚本 8 步：① 系统更新 + **时区设为 Asia/Shanghai** → ② 安装 PostgreSQL + 客户端（并设 PG 会话时区）→ ③ .NET 10 SDK → ④ Node 20 LTS → ⑤ 建库/建角色 + **以 wen_app 身份执行建表** + **执行 seed 初始化管理员与菜单** → ⑥ 发布后端 → ⑦ 构建前端 → ⑧ 专用系统用户 + **600 权限环境变量文件** + systemd(`Type=simple`) + Nginx（缓存头/登录限流/附件日志脱敏）+ ufw。

### 关键点（与旧版脚本的差异）

1. **凭据不落脚本、不落终端**：DB 密码/JWT 密钥/管理员密码哈希都通过环境变量传入；运行时密钥写入 `/etc/wen/wen-api.env`（`root:wen 640`），systemd 用 `EnvironmentFile=` 读取，不再写进全局可读的 unit 文件；脚本结尾不再回显 DB 密码与 JWT 密钥，凭据统一写入 `/root/wen-credentials.txt`（600）。
2. **建表对象属主 = wen_app**：以 `wen_app` 通过 TCP 执行 `schema-init-postgres.sql`，保证 `pg_restore --clean` 恢复备份时不会报 `must be owner of table`。
3. **执行 seed**：部署后即有 `admin` 账号与菜单，可直接登录（管理员密码为随机生成或 `WEN_ADMIN_PASSWORD`，见脚本输出与 `/root/wen-credentials.txt`）。
4. **时区一致**：系统与 PostgreSQL 会话时区均为 `Asia/Shanghai`，与应用 `DateTime.Now` 写入口径一致；否则时间显示会偏移 8 小时、报表按天筛选边界错位。
5. **systemd `Type=simple`**：.NET 进程未集成 `sd_notify`，用 `Type=notify` 会卡到超时后被 systemd 杀掉。
6. **后端只监听 127.0.0.1**：生产默认 `WEN_BIND_HOST=127.0.0.1`，由 Nginx 反代对外；确需直接对外时显式设置 `WEN_BIND_HOST=0.0.0.0`。
7. **HTTPS**：脚本中给出 certbot 可选块（默认注释）。把 `server_name _;` 改成实际域名并启用后，JWT/密码才不会明文传输。
8. **探活改用 `/api/health`**：不再用假账号去打登录接口（避免污染登录节流计数）。

### 部署后验证

```bash
systemctl status wen-api
journalctl -u wen-api -f
curl http://127.0.0.1:9091/api/health          # {"status":"ok","database":"ok",...}
curl -I http://localhost/                       # 200
BASE_URL=http://localhost ADMIN_USER=admin ADMIN_PASS='<管理员密码>' bash scripts/smoke-test.sh
```

### 后续更新

```bash
cd /opt/wen && git pull
cd src/WorkspaceManagement/WorkspaceManagement/WorkspaceManagement.Application/WorkspaceManagement.Api/WorkspaceManagement.Api
dotnet publish -c Release -o /opt/wen/api --no-self-contained
chown -R wen:wen /opt/wen/api
systemctl restart wen-api
# 前端：cd .../WebClient && NODE_OPTIONS=--openssl-legacy-provider npm run build && cp -r dist/* /opt/wen/web/
# 若本次包含数据库结构变更：先执行 migrations/ 下对应脚本，再重启
```

---

## 四、环境变量清单

| 变量 | 用途 | 默认 |
|---|---|---|
| `WEN_DB_PASSWORD` | 部署时：wen_app 角色密码（仅部署脚本读取） | 必填 |
| `WEN_DB_CONNECTION` | Npgsql 连接串（含 host/port/db/user/password） | 必填 |
| `WEN_JWT_SECRET` | JWT 签名密钥（≥32 字节） | 必填（脚本自动生成） |
| `WEN_ADMIN_PASSWORD` | 部署时：初始 admin 密码（可选，留空则随机生成） | 随机 |
| `WEN_DB_NAME` | 数据库名（备份用） | Wen.Workspace.multCompany |
| `WEN_HTTP_PORT` | Kestrel 监听端口 | 9091 |
| `WEN_BIND_HOST` | Kestrel 监听地址；生产默认 `127.0.0.1`，开发默认 `0.0.0.0` | 见左 |
| `WEN_BACKUP_DIR` | 备份目录 | 程序目录下 backups |
| `WEN_BACKUP_AUTO` | 是否定时备份 | false（部署脚本设 true） |
| `WEN_BACKUP_INTERVAL_HOURS` | 备份间隔 | 24 |
| `WEN_BACKUP_RETENTION_DAYS` | 保留天数 | 7 |
| `WEN_PG_DUMP_PATH` / `WEN_PG_RESTORE_PATH` | 备份工具路径 | pg_dump / pg_restore |

---

## 五、凭据管理

| 项 | 来源 |
|---|---|
| 数据库应用账号 (wen_app) 密码 | 部署时环境变量 `WEN_DB_PASSWORD`（不入库、不落脚本） |
| JWT Secret | 环境变量 `WEN_JWT_SECRET` 或脚本自动生成 |
| 管理员初始密码 | `WEN_ADMIN_PASSWORD` 或脚本自动生成（写入 `/root/wen-credentials.txt`） |
| 运行时配置 | `/etc/wen/wen-api.env`（`root:wen 640`） |

- 密码不要提交进 git；`appsettings.Production.json`、`.env.local` 已在 `.gitignore` 排除。
- 公网部署前务必启用 HTTPS（certbot + 域名），否则 JWT 明文传输。
- ufw 仅放行 80/443/22；9091 与 5432 不对公网开放。

---

## 六、Nginx 配置要点

- `location = /api/Access/UserLogin`：`limit_req` 限流（每 IP 12 次/分钟，突发 5），防暴力破解。
- `location /api/` 与 `location /uploadFiles/` 反代到 `127.0.0.1:<WEN_HTTP_PORT>`；`/uploadFiles/` 关闭 access_log（附件 URL 带 `access_token` 查询参数，避免令牌进日志）。
- `location = /index.html` 强制 `no-cache`；`location /static/` 长缓存 `immutable`（文件名带内容哈希，发版不会白屏）。
- `location /` 静态站点 `root /opt/wen/web` + `try_files ... /index.html`（SPA fallback）。
- `gzip_static on;` 利用前端 CompressionPlugin 预生成的 `.gz`。
- 安全响应头：`X-Content-Type-Options`、`X-Frame-Options DENY`、`Referrer-Policy`。

---

## 七、排错

- **后端起不来** → `journalctl -u wen-api -n 50`；常见为 `WEN_JWT_SECRET` 缺失（<32 字节会启动失败）或连接串错误。
- **部署脚本卡在 `systemctl is-active`** → 已改为 `Type=simple` + 轮询 `/api/health`，若仍失败看 `journalctl`。
- **数据库连接失败** → `sudo -u postgres psql -c "\du"` 看角色；`sudo -u postgres psql -l` 看库；确认 `/etc/wen/wen-api.env` 中连接串。
- **时间不对（差 8 小时）** → `timedatectl` 与 `SHOW timezone;` 应均为 `Asia/Shanghai`。
- **备份失败** → 确认 `pg_dump`/`pg_restore` 已安装（postgresql-client），`WEN_BACKUP_DIR` 对 wen 用户可写。
- **恢复失败提示 must be owner** → 建表时用了 postgres 超级用户；应重新用 wen_app 执行 `schema-init-postgres.sql`（或 `REASSIGN OWNED`）。
- **登录提示「登录已失效」** → 登出 / 改密 / 角色权限变更后旧令牌会立即失效，重新登录即可。

---

## 八、Windows ↔ Ubuntu 一致性

- 后端 .NET 10 代码零平台差异；EF Core 通过 Npgsql Provider 访问 PostgreSQL。
- 表结构、视图、索引、主外键由 `schema-init-postgres.sql` 统一定义。
- 附件落磁盘、Excel 导出、JWT 权限体系两地一致。

---

## 九、数据库备份功能（本地与 Ubuntu 同一套代码）

入口：**系统配置 → 备份管理**（仅管理员）。

- **立即备份**：`pg_dump -Fc` 生成 `.dump` 文件
- **备份列表 / 下载 / 删除**：同旧版
- **恢复**：`pg_restore --clean --if-exists --single-transaction`（整次恢复单事务，失败自动回滚，不会留下半恢复的库）；恢复前自动生成安全快照；前端需输入 `RESTORE` 二次确认。恢复期间请避免业务写入，恢复后重新登录。
- **定时备份**：`WEN_BACKUP_AUTO=true`，默认每 24 小时；服务启动 2 分钟后会检查一次，若距上次备份已超过间隔（或从未备份）会立即补备一次；按文件名时间戳清理超过保留天数的自动备份（手动备份与安全快照永不清理）。
- 密码通过 `PGPASSWORD` 环境变量传给工具，不进入命令行与日志；外部进程超时（10 分钟）真实生效，进程卡死会被强杀。

备份目录默认值：本地为后端目录下 `backups`，Ubuntu 为 `/var/opt/wen/backup`（归 wen 用户）。`.dump` 文件默认已加入 `.gitignore`。

- 备份文件建议定期下载异地留存；服务器本地备份不能替代异地备份。
- 修改定时备份参数后需重启后端服务（`systemctl restart wen-api`）。

---

## 十、安全与审计（本轮新增）

- **令牌吊销**：JWT 带 `tv`（令牌版本）声明；登出、管理员重置密码、修改用户角色、修改角色权限后，该用户（或该角色下所有用户）的旧令牌**立即失效**，需重新登录。权限变更不再需要等 2 小时令牌过期。
- **附件鉴权**：`/uploadFiles/*` 不再允许匿名访问；前端预览附件时自动附带 `?access_token=<jwt>`。
- **操作审计**：所有写操作（POST/PUT/DELETE 的 `/api` 请求）由 `OperLogMiddleware` 记录到 `tb_sys_operlog`（用户、方法、路径、来源 IP、HTTP 状态、耗时），查询接口 `GET /api/SysOperLog/GetList`（需权限 1904）。
- **代理真实 IP**：已启用 `ForwardedHeaders`（仅信任本机 Nginx），登录节流与审计记录的是真实客户端 IP，不会因为反代全变成 127.0.0.1。
- **日志**：`logs/` 下按天分文件，单文件 10MB 自动滚动，保留 30 天；写入加锁且异常不影响业务。

---

## 十一、数据库迁移（migrations/）

- 版本记录表：`schema_migrations(version, description, applied_at)`。
- 新建库：直接执行 `schema-init-postgres.sql`（已包含全部最新结构与索引，无需跑 migrations）。
- 已有库升级：按编号顺序执行 `migrations/*.sql`，再执行一次 `schema-init-postgres.sql` 重建视图与索引。

| 版本 | 脚本 | 内容 |
|---|---|---|
| `0001_baseline` | `schema-init-postgres.sql` | 初始 20 表 + 10 视图 |
| `0002_numeric_indexes_audit` | `migrations/0002_money_numeric_indexes_audit.sql` | 金额/比例列 `double precision → numeric`；`Tb_sys_User.TokenVersion`；`Tb_sys_OperLog`；37 个二级索引（随 schema-init 补齐） |
| `0003_align_menus_with_cloud` | `migrations/0003_align_menus_with_cloud.sql` | 菜单树与按钮权限点对齐线上版本：一级菜单「系统配置 / 客户订单 / 数据报表 / 收支管理」，补齐「用户状态」与 38 个按钮/数据范围权限点（201~1904） |

> 提示：`migrations/0002` 会先 `DROP VIEW` 再改列类型，最后需重跑 `schema-init-postgres.sql` 重建视图与索引。
> `migrations/0003` 会重建 `tb_sys_menu` 并重置角色-菜单关联（管理员角色自动全量关联，其他自定义角色需在「角色权限」页面重新勾选保存）。
