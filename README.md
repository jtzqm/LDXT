# LDXT — 录单系统（Wen.Workspace）

> **重要说明：本仓库代码目前仅在 Windows 本地环境完成构建与验证，暂未在 Ubuntu 上实际部署测试。**
> `deploy-ubuntu.sh`、Nginx 配置、systemd 单元等 Ubuntu 部署相关内容均按方案编写并经过静态检查（`bash -n`、CI），
> 但**尚未在真实 Ubuntu 服务器上跑通**，首次上线前请在测试机上完整走一遍 `deploy-ubuntu.sh` 并执行 `scripts/smoke-test.sh`。

## 项目简介

原 Windows + IIS + SQL Server 的录单系统，已迁移为 **.NET 10 Web API + Vue 2 + PostgreSQL 16 + Nginx**，
支持 Windows 本地开发与 Ubuntu 生产部署两套运行方式。

| 层 | 技术 |
|---|---|
| 后端 | .NET 10 (net10.0) Web API、EF Core 10 + Npgsql、Autofac、JWT Bearer、Swashbuckle |
| 前端 | Vue 2.6 + Vue CLI 4（webpack 4，Node 17+ 需 `NODE_OPTIONS=--openssl-legacy-provider`） |
| 数据库 | PostgreSQL 16（`schema-init-postgres.sql` 建表/视图/索引，`migrations/` 增量迁移） |
| 反向代理 | Nginx（静态资源 + `/api`、`/uploadFiles` 反代） |

## 目录结构

```
├─ src/                            后端解决方案与 Vue 前端源码
│  └─ WorkspaceManagement/…/WebClient   前端（Vue 2）
├─ schema-init-postgres.sql        全新建库脚本（21 表 + 10 视图 + 37 索引）
├─ seed-admin-postgres.sql         管理员 / 角色 / 菜单初始化（幂等）
├─ migrations/                     已有库的增量迁移（按编号顺序执行）
├─ deploy-ubuntu.sh                Ubuntu 一键部署脚本（systemd + Nginx + PostgreSQL）
├─ dev-local.bat / stop-local.bat  Windows 本地一键启动 / 停止
├─ serve-dist.js                   本地静态托管前端构建产物
├─ scripts/smoke-test.sh           端到端冒烟测试（健康检查 / 登录 / 鉴权 / 审计 / 备份）
├─ legacy/                         已废弃的 SQL Server 脚本与旧安装脚本（仅存档）
└─ .github/workflows/ci.yml        后端构建 + 前端构建 + 脚本语法检查
```

## 快速开始（Windows 本地）

1. 复制 `.env.local.example` 为 `.env.local`，按需修改数据库端口/密码等。
2. 双击 `dev-local.bat`：自动拉起便携版 PostgreSQL → 建表 → 初始化管理员 → 启动后端（9091）与前端（8080）。
3. 停止服务：`stop-local.bat`。

更详细的步骤（含 Ubuntu 部署、迁移脚本、备份恢复、安全加固说明）见：

- [`README-部署说明.md`](README-部署说明.md) — 部署与运维总说明
- [`本地启动验证指南.md`](本地启动验证指南.md) — 本地启动与验证步骤
- [`运维加固说明-2026-12-17.md`](运维加固说明-2026-12-17.md) — 运维加固记录

## 验证状态

| 项目 | 状态 |
|---|---|
| 后端 `dotnet build`（net10.0） | ✅ 通过（0 错误） |
| 前端 `npm run build` | ✅ 通过 |
| 本地数据库迁移 + 初始化（幂等） | ✅ 通过 |
| `scripts/smoke-test.sh` 端到端冒烟 | ✅ 11/11 通过（Windows 本地 PostgreSQL） |
| **Ubuntu 真实服务器部署（`deploy-ubuntu.sh`）** | ⚠️ **暂未测试** |

## 注意

- 仓库内不包含任何生产凭据；`appsettings.Production.json`、`.env.local`、备份文件、日志均已在 `.gitignore` 中排除。
- 首次部署后请立即修改默认管理员密码，并妥善保管部署脚本生成的 `/root/wen-credentials.txt`。
