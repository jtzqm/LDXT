# 改造交付说明：SQL Server → PostgreSQL（含 BaseRepository DI 改造）

> 注：本文记录的是"SQL Server → PostgreSQL"那一轮改造（2026-12-17 之前）。
> 之后的安全/运维加固（含金额改 numeric、审计、令牌吊销、部署脚本修复等）见《运维加固说明-2026-12-17.md》，最新目录结构与脚本以《README-部署说明.md》为准。

本文件记录本次改造内容。所有改动均为就地编辑；唯一新增的源码文件是 `schema-init-postgres.sql`，删除了 2 个模板残留文件。

## 一、后端（C# / .NET 10）

1. **EF Provider**：`WorkspaceManagement.SqlRepository.csproj` 将 `Microsoft.EntityFrameworkCore.SqlServer` 换成 `Npgsql.EntityFrameworkCore.PostgreSQL`（版本 10.0.4，与 EF Core 10 对齐，已在 NuGet 核实存在）。
2. **DbContext**：`WorkspaceDbContext.cs` 的 `UseSqlServer` → `UseNpgsql`；新增带 `DbContextOptions` 的构造函数，保留无参构造做兜底；连接串仍优先读环境变量 `WEN_DB_CONNECTION`。
3. **DI 作用域改造**：`Program.cs` 注册 `AddDbContext<WorkspaceDbContext>(Scoped)`；`BaseRepository` 及 **19 个派生仓储 + OrderDetailViewRepository** 全部改为构造注入共享 `_context`，消除了 40+ 处 `new WorkspaceDbContext()`（同一 HTTP 请求内共享一个 DbContext）。
4. **备份/恢复**：`BackupRepository.cs` 用 `pg_dump -Fc` / `pg_restore --clean --if-exists` 重写，备份文件 `.bak` → `.dump`，密码经 `PGPASSWORD` 传递不入命令行；`BackupScheduler.cs` 的清理 glob 改为 `*.dump`。Controller/Service 接口未变，前端备份页面无需改动。
5. **端口**：移除 appsettings 写死的 Kestrel 端点，改由 `WEN_HTTP_PORT`（默认 9091）控制。
6. **表名**：`PartnerEntity` 的 `[Table("Tb_app.Partner")]` → `Tb_app_Partner`（去掉 PostgreSQL 下敏感的点号）。
7. **清理**：删除 `WeatherForecastController.cs`、`WeatherForecast.cs` 模板残留。

## 二、数据库脚本

- 新增 `schema-init-postgres.sql`：PostgreSQL 14+，20 表 + 10 视图，幂等（`CREATE TABLE IF NOT EXISTS` / `CREATE OR REPLACE VIEW`）。
- 新增 `seed-admin-postgres.sql`：幂等基础数据（管理员 `admin`/`123456`、角色、公司/部门/出入库类型、4 组 23 项菜单），解决空库菜单 `path` 为空导致登录后 vue-router 崩溃的问题；`dev-local.bat` 在建表后自动执行。
- 类型映射：`UNIQUEIDENTIFIER→uuid`、`NVARCHAR→varchar/text`、`BIT→boolean`、`IDENTITY→SERIAL`、`NEWID()→gen_random_uuid()`（依赖 pgcrypto）、`DATETIME→timestamp`、`isnull→coalesce`。
- 视图逐列核对 DTO 字段（含补齐 `Vi_PersonalPerformance.OrderId`）。

## 三、部署与脚本

- `deploy-ubuntu.sh` 重写为 PostgreSQL 版：装 PostgreSQL + client、创建角色/库（凭据从环境变量 `WEN_DB_PASSWORD` 读取，脚本内无明文密码）、执行新脚本建表；后端以专用用户 `wen` 运行（非 root）；Nginx 加 `gzip_static on`；Node 统一为 20 LTS（Node 17+ 构建前端时设置 `--openssl-legacy-provider`）；可选 certbot HTTPS 块；low-memory 调优命令提示。
- `dev-local.bat` 改为本机 PostgreSQL（psql + `WEN_DB_PASSWORD`）。
- `appsettings.Production.sample.json` 连接串改 Npgsql 格式；`.gitignore` 增加 `*.dump`；README 全面更新。

## 四、部署方式（Ubuntu）

```bash
sudo git clone <repo> /opt/wen && cd /opt/wen
WEN_DB_PASSWORD='<强密码>' sudo -E bash deploy-ubuntu.sh
```

服务运行：`systemctl status wen-api`；日志：`journalctl -u wen-api -f`。

## 五、验证情况与注意事项

- 已做静态校验：200 个 .cs 文件无 SqlServer 残留；23 个仓储文件大括号平衡；备份仓储括号/引号平衡；SQL 脚本 20 表 10 视图无重复；JSON 配置可解析。
- **本地实机验证已通过（Windows + 便携版 PostgreSQL 16）**：`dotnet build` 成功；后端 9091 登录接口返回 JWT；前端 8080 编译成功并经 `/api` 代理联通后端；浏览器实测 `admin/123456` 登录 → 首页 → 用户管理页，菜单与数据（走 PostgreSQL）渲染正常。详见 `本地启动验证指南.md`。
- **Ubuntu 部署脚本未在 Ubuntu 实机执行**：已在语法层面复核，部署前请在目标机 `bash -n deploy-ubuntu.sh` 验证。
- **Npgsql 版本**：`Npgsql.EntityFrameworkCore.PostgreSQL 10.0.4` 已还原并可运行；若与其他 `10.0.x` 补丁版冲突，统一到同一补丁版即可。
- **多用户并发**：PostgreSQL 原生支持，无需额外改动；低内存机型建议按部署末尾提示调 `shared_buffers`（256MB）/ `effective_cache_size`（768MB）。
- **未改名 UpoldFile**：接口名被业务页面 `files/UpoldFile` 依赖，改名会破坏上传功能，故保留（属"看起来是拼写错误、实为已固化契约"的情况）。
- **前端 RuoYi 死模块**（miniProgram/monitor/tool/gen 等）未删除：可能被动态路由引用，贸然删除风险高；不影响运行，仅占少量静态体积。