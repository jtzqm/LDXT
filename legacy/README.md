# legacy —— 已废弃的旧方案文件（仅存档，勿执行）

| 文件 | 原用途 | 现状 |
|---|---|---|
| `schema-init.sql` | SQL Server 版建库脚本（旧 Windows + IIS + SQL Server 方案） | 已由根目录 `schema-init-postgres.sql` 取代 |
| `install-pg.bat` / `init-db.bat` | 在本机安装 PostgreSQL 安装版并初始化 | 中文路径下 EDB 安装器有编码缺陷，已改用便携版 `C:/Users/Public/pg16`，`dev-local.bat` 会自动启动 |

当前有效脚本：`dev-local.bat`（启动）、`stop-local.bat`（停止）、`deploy-ubuntu.sh`（生产部署）、`schema-init-postgres.sql` + `seed-admin-postgres.sql`（建库+基础数据）。
