-- =====================================================================
--  migration 0002 : 金额列 double precision -> numeric + TokenVersion + 审计表
--  适用对象：已经用旧版 schema-init-postgres.sql 初始化过的库（版本 0001_baseline）
--  执行方式（psql 直连目标库）：
--      psql -h <host> -p 5432 -U wen_app -d Wen.Workspace.multCompany \
--           -v ON_ERROR_STOP=1 -f migrations/0002_money_numeric_indexes_audit.sql
--  执行完本脚本后，再执行一次根目录的 schema-init-postgres.sql（幂等），
--  以重建视图（列类型变了）并补齐全部二级索引。
--  全新空库不需要本脚本，直接执行 schema-init-postgres.sql 即是最新结构。
-- =====================================================================

BEGIN;

-- 1) 视图依赖这些列，先删视图再改列类型
DROP VIEW IF EXISTS Vi_OrderDetail;
DROP VIEW IF EXISTS Vi_Order;
DROP VIEW IF EXISTS Vi_Department;
DROP VIEW IF EXISTS Vi_Customer;
DROP VIEW IF EXISTS Vi_Partner;
DROP VIEW IF EXISTS Vi_UserOrders;
DROP VIEW IF EXISTS Vi_OrderReportApprove;
DROP VIEW IF EXISTS Vi_PersonalPerformance;
DROP VIEW IF EXISTS Vi_Income;
DROP VIEW IF EXISTS Vi_Expenses;

-- 2) 金额（元）-> numeric(18,2)；比例 -> numeric(9,4)
ALTER TABLE Tb_app_OrderDetail
    ALTER COLUMN TotalAmount TYPE numeric(18,2) USING round(TotalAmount::numeric, 2);
ALTER TABLE Tb_app_OrderDetail
    ALTER COLUMN PayAmount TYPE numeric(18,2) USING round(PayAmount::numeric, 2);

ALTER TABLE Tb_app_OrderReportHistory
    ALTER COLUMN TotalCharges TYPE numeric(18,2) USING round(TotalCharges::numeric, 2);
ALTER TABLE Tb_app_OrderReportHistory
    ALTER COLUMN ActualCharges TYPE numeric(18,2) USING round(ActualCharges::numeric, 2);

ALTER TABLE Tb_app_UserDetail
    ALTER COLUMN PerformancePercent TYPE numeric(9,4) USING round(PerformancePercent::numeric, 4);

ALTER TABLE Tb_app_UserOrders
    ALTER COLUMN Charges TYPE numeric(18,2) USING round(Charges::numeric, 2);
ALTER TABLE Tb_app_UserOrders
    ALTER COLUMN PerformancePercent TYPE numeric(9,4) USING round(PerformancePercent::numeric, 4);
ALTER TABLE Tb_app_UserOrders
    ALTER COLUMN ActualCharges TYPE numeric(18,2) USING round(ActualCharges::numeric, 2);

-- 3) 令牌版本号（登出 / 改密 / 角色权限变更时自增，旧 JWT 立即失效）
ALTER TABLE Tb_sys_User ADD COLUMN IF NOT EXISTS TokenVersion integer NOT NULL DEFAULT 0;

-- 4) 操作审计表
CREATE TABLE IF NOT EXISTS Tb_sys_OperLog (
    Id          bigserial PRIMARY KEY,
    UserId      uuid NULL,
    UserCode    varchar(100) NULL,
    Method      varchar(10) NOT NULL,
    Path        varchar(300) NOT NULL,
    Ip          varchar(64) NULL,
    StatusCode  integer NOT NULL,
    ElapsedMs   integer NOT NULL,
    CreateTime  timestamp NOT NULL
);

-- 5) 版本记录
CREATE TABLE IF NOT EXISTS schema_migrations (
    version     varchar(100) PRIMARY KEY,
    description varchar(500) NULL,
    applied_at  timestamp NOT NULL DEFAULT now()
);
INSERT INTO schema_migrations (version, description)
VALUES ('0001_baseline', '初始表结构 + 视图')
ON CONFLICT (version) DO NOTHING;
INSERT INTO schema_migrations (version, description)
VALUES ('0002_numeric_indexes_audit', '金额改 numeric、补二级索引、TokenVersion、操作审计表')
ON CONFLICT (version) DO NOTHING;

COMMIT;
