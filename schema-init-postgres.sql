-- =====================================================================
--  Wen.Workspace : FRESH DATABASE SCHEMA INITIALIZATION (PostgreSQL)
--  创建全部表 + 视图，无数据、不恢复备份。
--  幂等：可重复执行（CREATE TABLE IF NOT EXISTS / CREATE OR REPLACE VIEW）。
--
--  Database: Wen.Workspace.multCompany
--  Engine:   PostgreSQL 14+
--  扩展:     pgcrypto (提供 gen_random_uuid())
--  连接/账号由部署脚本创建，本脚本仅负责表与视图。
--  注意：运行本脚本前请确认 psql 已连接到目标库（\c "Wen.Workspace.multCompany"）。
-- =====================================================================

CREATE EXTENSION IF NOT EXISTS pgcrypto;

-- =====================================================================
--  TABLES (20 tables)
-- =====================================================================

-- 1. Tb_app_Company
CREATE TABLE IF NOT EXISTS Tb_app_Company (
    Id          SERIAL PRIMARY KEY,
    CompanyName varchar(200) NOT NULL,
    Remarks     varchar(500) NULL
);

-- 2. Tb_app_Customers
CREATE TABLE IF NOT EXISTS Tb_app_Customers (
    Id            uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    CustomerName  varchar(200) NOT NULL,
    PartnerId     uuid NULL,
    CustomerSource varchar(100) NULL,
    ProjectName   varchar(200) NULL,
    Remarks       varchar(500) NULL,
    Score         integer NULL
);

-- 3. Tb_app_Expenses
CREATE TABLE IF NOT EXISTS Tb_app_Expenses (
    Id               SERIAL PRIMARY KEY,
    ExpensesReason   varchar(200) NULL,
    ExpensesUserId   uuid NOT NULL,
    ExpensesTime     timestamp NULL,
    ExpensesAmount   numeric(18,2) NULL,
    CreateUserId     uuid NOT NULL,
    CreateTime       timestamp NOT NULL,
    Remarks          varchar(500) NULL,
    IncomePeople     varchar(100) NULL,
    ExpensesMatter   varchar(500) NULL,
    InOutTypeId      integer NOT NULL,
    CompanyId        integer NULL
);

-- 4. Tb_app_Files
CREATE TABLE IF NOT EXISTS Tb_app_Files (
    Id         varchar(100) PRIMARY KEY,
    CreateTime timestamp NOT NULL,
    Size       bigint NOT NULL,
    FileName   varchar(200) NULL,
    FileFormat varchar(50) NULL,
    FilePath   varchar(500) NULL
);

-- 5. Tb_app_Income
CREATE TABLE IF NOT EXISTS Tb_app_Income (
    Id            SERIAL PRIMARY KEY,
    IncomeReason  varchar(200) NULL,
    IncomeUserId  uuid NULL,
    IncomeTime    timestamp NULL,
    IncomeAmount  numeric(18,2) NULL,
    IncomeMatter  varchar(500) NULL,
    CreateUserId  uuid NOT NULL,
    CreateTime    timestamp NOT NULL,
    Remarks       varchar(500) NULL,
    PayPeople     varchar(100) NULL,
    InOutTypeId   integer NOT NULL,
    CompanyId     integer NULL
);

-- 6. Tb_app_InOutType
CREATE TABLE IF NOT EXISTS Tb_app_InOutType (
    Id    SERIAL PRIMARY KEY,
    IOName varchar(100) NOT NULL
);

-- 7. Tb_app_OrderDetail
CREATE TABLE IF NOT EXISTS Tb_app_OrderDetail (
    Id         SERIAL PRIMARY KEY,
    OrderId    uuid NOT NULL,
    TotalAmount numeric(18,2) NULL,
    PayAmount   numeric(18,2) NULL
);

-- 8. Tb_app_Orders
CREATE TABLE IF NOT EXISTS Tb_app_Orders (
    Id            uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    CustomerId    uuid NULL,
    OrderName     varchar(200) NOT NULL,
    DepartmentId  integer NOT NULL,
    OrderSrc      uuid NULL,
    Reminder      varchar(500) NULL,
    CreateTime    timestamp NOT NULL,
    Deleted       boolean NOT NULL DEFAULT false,
    Remarks       varchar(500) NULL,
    LastModifyTag varchar(100) NOT NULL,
    OrderNo       varchar(50) NULL,
    OrderStatus   integer NULL,
    CreateUserId  uuid NULL,
    CompanyId     integer NULL
);

-- 9. Tb_app_OrderApprove
CREATE TABLE IF NOT EXISTS Tb_app_OrderApprove (
    Id            SERIAL PRIMARY KEY,
    OrderReportId uuid NOT NULL,
    Suggestion    varchar(500) NULL,
    ApproveUserId uuid NOT NULL,
    ApproveStatus integer NOT NULL,
    FinishedTime  timestamp NULL,
    Finished      boolean NOT NULL DEFAULT false,
    Rejected      boolean NOT NULL DEFAULT false,
    SysRemarks    varchar(500) NULL
);

-- 10. Tb_app_OrderReportApprove
CREATE TABLE IF NOT EXISTS Tb_app_OrderReportApprove (
    Id              SERIAL PRIMARY KEY,
    Suggestion      varchar(500) NULL,
    ApproveUserId   uuid NOT NULL,
    ApproveStatus   integer NOT NULL,
    FinishedTime    timestamp NULL,
    Finished        boolean NOT NULL DEFAULT false,
    Remarks         varchar(500) NULL,
    Rejected        boolean NOT NULL DEFAULT false,
    ReportId        uuid NOT NULL,
    ReportUserId    uuid NOT NULL,
    OrderId         uuid NOT NULL,
    CompleteWork    text NULL,
    TotalCharges    varchar(100) NULL,
    ActualCharges   varchar(100) NULL,
    ReportStatus    varchar(50) NULL,
    ReportRemarks   varchar(500) NULL,
    AttachmentFileIds text NULL,
    ReportCreateTime timestamp NULL,
    ReportSubmitTime timestamp NULL,
    ReportStartTime  timestamp NULL,
    ReportEndTime    timestamp NULL
);

-- 11. Tb_app_OrderReport
CREATE TABLE IF NOT EXISTS Tb_app_OrderReport (
    Id              uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    UserId          uuid NOT NULL,
    OrderId         uuid NOT NULL,
    CompleteWork    text NULL,
    Remarks         varchar(500) NULL,
    ReportStatus    integer NOT NULL,
    SubmitUserIds   text NULL,
    CreateTime      timestamp NOT NULL,
    SubmitTime      timestamp NULL,
    AttachmentFileIds text NULL,
    StartTime       timestamp NULL,
    EndTime         timestamp NULL,
    GameScore       varchar(50) NULL
);

-- 12. Tb_app_OrderReportHistory
CREATE TABLE IF NOT EXISTS Tb_app_OrderReportHistory (
    Id              SERIAL PRIMARY KEY,
    OrderReportId   uuid NOT NULL,
    UserId          uuid NOT NULL,
    OrderId         uuid NOT NULL,
    CompleteWork    text NULL,
    TotalCharges    numeric(18,2) NULL,
    ActualCharges   numeric(18,2) NULL,
    Remarks         varchar(500) NULL,
    ReportStatus    integer NOT NULL,
    SubmitUserIds   text NULL,
    CreateTime      timestamp NOT NULL,
    SubmitTime      timestamp NULL,
    AttachmentFileIds text NULL
);

-- 13. Tb_app_Partner (原 Tb_app.Partner，表名点号在 PostgreSQL 下改为下划线)
CREATE TABLE IF NOT EXISTS Tb_app_Partner (
    Id                uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    Name              varchar(200) NULL,
    PartnerAdmin      varchar(100) NULL,
    PartnerAdminTel   varchar(50) NULL,
    PartnerContact    varchar(100) NULL,
    PartnerContactTel varchar(50) NULL,
    ManagerUserId     uuid NOT NULL,
    CreateTime        timestamp NOT NULL,
    Remarks           varchar(500) NULL,
    CompanyId         integer NULL
);

-- 14. Tb_app_UserDetail
CREATE TABLE IF NOT EXISTS Tb_app_UserDetail (
    Id               SERIAL PRIMARY KEY,
    UserId           uuid NOT NULL,
    StaffNo          varchar(50) NULL,
    IdCard           varchar(20) NULL,
    HomeAddress      varchar(300) NULL,
    Tel              varchar(50) NULL,
    Birthday         timestamp NULL,
    Sex              varchar(10) NULL,
    Deleted          boolean NULL,
    PerformancePercent numeric(9,4) NULL
);

-- 15. Tb_app_UserOrders
CREATE TABLE IF NOT EXISTS Tb_app_UserOrders (
    Id               SERIAL PRIMARY KEY,
    UserId           uuid NOT NULL,
    OrderId          uuid NOT NULL,
    UserOrderStatus  integer NOT NULL,
    CreateTime       timestamp NULL,
    Charges          numeric(18,2) NULL,
    PerformancePercent numeric(9,4) NULL,
    ActualCharges    numeric(18,2) NULL
);

-- 16. Tb_app_Department
CREATE TABLE IF NOT EXISTS Tb_app_Department (
    Id            SERIAL PRIMARY KEY,
    CompanyId     integer NULL,
    DepartmentName varchar(100) NOT NULL,
    MangerUserId  uuid NULL,
    Remarks       varchar(500) NULL
);

-- 17. Tb_sys_Menu
CREATE TABLE IF NOT EXISTS Tb_sys_Menu (
    IdentityId     SERIAL PRIMARY KEY,
    MenuId         integer NOT NULL,
    MenuParentId   integer NOT NULL,
    MenuName       varchar(100) NULL,
    MenuIcon       varchar(100) NULL,
    IsMenu         boolean NOT NULL DEFAULT true,
    RuoyiComponent varchar(100) NULL,
    RuoyiName      varchar(100) NULL,
    RuoyiPath      varchar(200) NULL
);

-- 18. Tb_sys_Role
CREATE TABLE IF NOT EXISTS Tb_sys_Role (
    Id        SERIAL PRIMARY KEY,
    RoleName  varchar(100) NOT NULL,
    Remarks   varchar(500) NULL,
    CompanyId integer NULL
);

-- 19. Tb_sys_RoleMenu
CREATE TABLE IF NOT EXISTS Tb_sys_RoleMenu (
    Id      SERIAL PRIMARY KEY,
    RoleId  integer NOT NULL,
    MenuId  integer NOT NULL,
    IsMenu  boolean NOT NULL DEFAULT true
);

-- 20. Tb_sys_User
CREATE TABLE IF NOT EXISTS Tb_sys_User (
    Id          uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    DepartmentId integer NULL,
    RoleId      integer NOT NULL,
    UserCode    varchar(50) NOT NULL,
    UserName    varchar(100) NOT NULL,
    Pwd         varchar(200) NOT NULL,
    Remarks     varchar(500) NULL,
    Deleted     boolean NOT NULL DEFAULT false,
    CreateTime  timestamp NOT NULL,
    UserStatus  integer NOT NULL,
    CompanyId   integer NULL,
    Locked      boolean NULL,
    TokenVersion integer NOT NULL DEFAULT 0
);

-- 21. Tb_sys_OperLog（操作审计日志，由 OperLogMiddleware 自动写入）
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

-- =====================================================================
--  SCHEMA VERSION（迁移版本记录，见 migrations/ 目录）
-- =====================================================================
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
INSERT INTO schema_migrations (version, description)
VALUES ('0003_align_menus_with_cloud', '菜单树与按钮权限点对齐线上版本（系统配置/客户订单/数据报表/收支管理）')
ON CONFLICT (version) DO NOTHING;

-- =====================================================================
--  VIEWS (10 views)
--  注意：先 DROP 再 CREATE。金额列类型从 double precision 改为 numeric 时，
--  CREATE OR REPLACE VIEW 会报 "cannot change data type of view column"，必须先删后建。
--  视图无外部依赖，每次全量重建是幂等的。
-- =====================================================================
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

CREATE OR REPLACE VIEW Vi_Expenses AS
SELECT e.Id, e.ExpensesReason, e.ExpensesMatter, e.ExpensesUserId, e.ExpensesTime,
       e.ExpensesAmount, e.CreateUserId, e.Remarks, e.IncomePeople, e.InOutTypeId,
       e.CreateTime, e.CompanyId,
       coalesce(cmp.CompanyName, '') as CompanyName,
       coalesce(t.IOName, '') as IOName,
       coalesce(u1.UserName, '') as CreateUserName,
       coalesce(u2.UserName, '') as ExpensesUserName
FROM Tb_app_Expenses AS e
LEFT JOIN Tb_sys_User AS u1 ON e.CreateUserId = u1.Id
LEFT JOIN Tb_sys_User AS u2 ON e.ExpensesUserId = u2.Id
LEFT JOIN Tb_app_InOutType AS t ON e.InOutTypeId = t.Id
LEFT JOIN Tb_app_Company AS cmp ON e.CompanyId = cmp.Id;

CREATE OR REPLACE VIEW Vi_Income AS
SELECT i.Id, i.IncomeReason, i.IncomeMatter, i.IncomeUserId, i.IncomeTime,
       i.IncomeAmount, i.CreateUserId, i.CreateTime, i.Remarks, i.CompanyId,
       i.PayPeople, i.InOutTypeId,
       coalesce(cmp.CompanyName, '') as CompanyName,
       coalesce(t.IOName, '') as IOName,
       coalesce(u1.UserName, '') as CreateUserName,
       coalesce(u2.UserName, '') as IncomeUserName
FROM Tb_app_Income AS i
LEFT JOIN Tb_sys_User AS u1 ON i.CreateUserId = u1.Id
LEFT JOIN Tb_sys_User AS u2 ON i.IncomeUserId = u2.Id
LEFT JOIN Tb_app_InOutType AS t ON i.InOutTypeId = t.Id
LEFT JOIN Tb_app_Company AS cmp ON i.CompanyId = cmp.Id;

CREATE OR REPLACE VIEW Vi_PersonalPerformance AS
SELECT uo.Id,
       uo.OrderId,
       uo.UserId AS ReportUserId,
       coalesce(uo.UserOrderStatus, 0) AS UserOrderStatus,
       uo.Charges,
       coalesce(ord.CreateTime, TIMESTAMP '1900-01-01') AS OrderCreateTime,
       coalesce(ord.OrderName, '') AS OrderName,
       coalesce(ord.OrderNo, '') AS OrderNo,
       report.CompleteWork,
       report.ReportStatus,
       report.SubmitTime,
       coalesce(u.UserName, '') AS ReportUserName,
       coalesce(ord.CompanyId, 0) AS CompanyId
FROM Tb_app_UserOrders AS uo
LEFT JOIN Tb_app_Orders AS ord ON uo.OrderId = ord.Id
LEFT JOIN Tb_app_OrderReport AS report ON uo.OrderId = report.OrderId AND uo.UserId = report.UserId
LEFT JOIN Tb_sys_User AS u ON uo.UserId = u.Id
WHERE ord.Deleted = false AND u.Deleted = false;

CREATE OR REPLACE VIEW Vi_OrderReportApprove AS
SELECT a.*,
       sysUser.UserName AS ApproveUserName,
       orp.UserId AS ReportUserId,
       u.UserName AS ReportUserName,
       orp.CompleteWork,
       orp.Remarks AS ReportRemarks,
       orp.AttachmentFileIds,
       orp.SubmitTime,
       orp.StartTime,
       orp.EndTime,
       orp.OrderId,
       orp.GameScore,
       userorder.Charges,
       userorder.PerformancePercent,
       userorder.ActualCharges,
       detail.PayAmount,
       detail.TotalAmount,
       o.OrderName,
       coalesce(o.CompanyId, 0) AS CompanyId
FROM Tb_app_OrderApprove AS a
LEFT JOIN Tb_app_OrderReport AS orp ON a.OrderReportId = orp.Id
LEFT JOIN Tb_sys_User AS u ON orp.UserId = u.Id
LEFT JOIN Tb_sys_User AS sysUser ON a.ApproveUserId = sysUser.Id
LEFT JOIN Tb_app_Orders AS o ON orp.OrderId = o.Id
LEFT JOIN Tb_app_UserOrders AS userorder ON userorder.OrderId = o.Id AND userorder.UserId = orp.UserId
LEFT JOIN Tb_app_OrderDetail AS detail ON o.Id = detail.OrderId
WHERE o.Deleted = false;

CREATE OR REPLACE VIEW Vi_UserOrders AS
SELECT uo.Id,
       o.Id AS OrderId,
       o.CustomerId,
       o.OrderName,
       o.Reminder,
       o.CreateTime,
       o.Deleted,
       o.Remarks,
       o.LastModifyTag,
       uo.UserId,
       u.UserName,
       uo.UserOrderStatus,
       uo.Charges,
       uo.ActualCharges,
       cus.CustomerName,
       coalesce(o.CompanyId, 0) AS CompanyId
FROM Tb_app_UserOrders AS uo
INNER JOIN Tb_app_Orders AS o ON o.Id = uo.OrderId
INNER JOIN Tb_sys_User AS u ON uo.UserId = u.Id
LEFT JOIN Tb_app_Customers AS cus ON o.CustomerId = cus.Id
WHERE o.Deleted = false;

CREATE OR REPLACE VIEW Vi_Partner AS
SELECT A.Id, A.Name, A.PartnerAdmin, A.PartnerAdminTel, A.PartnerContact,
       A.PartnerContactTel, A.ManagerUserId, A.CreateTime, A.Remarks,
       coalesce(U.UserName, '') AS ManagerUserName,
       coalesce(A.CompanyId, 0) AS CompanyId,
       coalesce(C.CompanyName, '') AS CompanyName
FROM Tb_app_Partner AS A
LEFT JOIN Tb_sys_User AS U ON A.ManagerUserId = U.Id
LEFT JOIN Tb_app_Company AS C ON A.CompanyId = C.Id;

CREATE OR REPLACE VIEW Vi_Customer AS
SELECT a.Id, a.CustomerName, a.CustomerSource, a.Remarks, a.Score,
       a.ProjectName, a.PartnerId,
       coalesce(p.Name, '') AS PartnerName,
       coalesce(p.CompanyId, 0) AS CompanyId,
       coalesce(cmp.CompanyName, '') AS CompanyName
FROM Tb_app_Customers AS a
LEFT JOIN Tb_app_Partner AS p ON a.PartnerId = p.Id
LEFT JOIN Tb_app_Company AS cmp ON p.CompanyId = cmp.Id;

CREATE OR REPLACE VIEW Vi_Department AS
SELECT d.Id, d.CompanyId, d.DepartmentName, d.MangerUserId, d.Remarks,
       coalesce(cmp.CompanyName, '') AS CompanyName,
       coalesce(u.UserName, '') AS MangerUserName
FROM Tb_app_Department AS d
LEFT JOIN Tb_app_Company AS cmp ON d.CompanyId = cmp.Id
LEFT JOIN Tb_sys_User AS u ON d.MangerUserId = u.Id;

CREATE OR REPLACE VIEW Vi_Order AS
SELECT o.Id, o.CustomerId, o.OrderName, o.OrderSrc, o.Reminder,
       o.CreateTime, o.Deleted, o.Remarks, o.LastModifyTag,
       coalesce(cus.CustomerName, '') AS CustomerName,
       coalesce(dep.DepartmentName, '') AS DepartmentName,
       o.DepartmentId,
       o.OrderNo, o.OrderStatus, o.CreateUserId,
       coalesce(u.UserName, '') AS CreateUserName,
       coalesce(p.Name, '') AS PartnerName,
       coalesce(cmp.CompanyName, '') AS CompanyName,
       o.CompanyId
FROM Tb_app_Orders AS o
LEFT JOIN Tb_app_Customers AS cus ON o.CustomerId = cus.Id
LEFT JOIN Tb_app_Department AS dep ON o.DepartmentId = dep.Id
LEFT JOIN Tb_sys_User AS u ON o.CreateUserId = u.Id
LEFT JOIN Tb_app_Partner AS p ON o.OrderSrc = p.Id
LEFT JOIN Tb_app_Company AS cmp ON o.CompanyId = cmp.Id
WHERE o.Deleted = false;

CREATE OR REPLACE VIEW Vi_OrderDetail AS
SELECT o.Id, o.CustomerId, o.OrderName, o.CompanyId, o.OrderSrc,
       o.Reminder, o.CreateTime, o.Deleted, o.Remarks, o.LastModifyTag,
       coalesce(cus.CustomerName, '') AS CustomerName,
       coalesce(dep.DepartmentName, '') AS DepartmentName,
       o.DepartmentId, o.OrderNo, o.OrderStatus, o.CreateUserId,
       coalesce(u.UserName, '') AS CreateUserName,
       d.PayAmount, d.TotalAmount,
       coalesce(p.Name, '') AS PartnerName
FROM Tb_app_Orders AS o
LEFT JOIN Tb_app_Customers AS cus ON o.CustomerId = cus.Id
LEFT JOIN Tb_app_Department AS dep ON o.DepartmentId = dep.Id
LEFT JOIN Tb_sys_User AS u ON o.CreateUserId = u.Id
LEFT JOIN Tb_app_OrderDetail AS d ON o.Id = d.OrderId
LEFT JOIN Tb_app_Partner AS p ON o.OrderSrc = p.Id
WHERE o.Deleted = false;

-- =====================================================================
--  INDEXES
--  此前整库只有主键索引，列表/报表查询全部是全表扫描 + 多表 LEFT JOIN。
--  以下索引覆盖：登录、按公司/时间过滤的列表与报表、按订单/用户关联的子表查询。
-- =====================================================================
-- 系统用户
CREATE INDEX IF NOT EXISTS ix_tb_sys_user_usercode     ON Tb_sys_User (UserCode);
CREATE INDEX IF NOT EXISTS ix_tb_sys_user_roleid       ON Tb_sys_User (RoleId);
CREATE INDEX IF NOT EXISTS ix_tb_sys_user_companyid    ON Tb_sys_User (CompanyId);
CREATE INDEX IF NOT EXISTS ix_tb_sys_user_departmentid ON Tb_sys_User (DepartmentId);
-- 角色菜单
CREATE INDEX IF NOT EXISTS ix_tb_sys_rolemenu_roleid   ON Tb_sys_RoleMenu (RoleId);
CREATE INDEX IF NOT EXISTS ix_tb_sys_rolemenu_menuid   ON Tb_sys_RoleMenu (MenuId);
CREATE INDEX IF NOT EXISTS ix_tb_sys_menu_menuid       ON Tb_sys_Menu (MenuId);
-- 订单主表：按公司 + 创建时间分页/统计是最主要的查询形态
CREATE INDEX IF NOT EXISTS ix_tb_app_orders_company_time ON Tb_app_Orders (CompanyId, CreateTime DESC);
CREATE INDEX IF NOT EXISTS ix_tb_app_orders_department   ON Tb_app_Orders (DepartmentId);
CREATE INDEX IF NOT EXISTS ix_tb_app_orders_customer     ON Tb_app_Orders (CustomerId);
CREATE INDEX IF NOT EXISTS ix_tb_app_orders_creater      ON Tb_app_Orders (CreateUserId);
CREATE INDEX IF NOT EXISTS ix_tb_app_orders_source       ON Tb_app_Orders (OrderSrc);
-- 订单明细 / 人员分配 / 汇报 / 审批
CREATE INDEX IF NOT EXISTS ix_tb_app_orderdetail_orderid   ON Tb_app_OrderDetail (OrderId);
CREATE INDEX IF NOT EXISTS ix_tb_app_userorders_orderid    ON Tb_app_UserOrders (OrderId);
CREATE INDEX IF NOT EXISTS ix_tb_app_userorders_userid     ON Tb_app_UserOrders (UserId);
CREATE INDEX IF NOT EXISTS ix_tb_app_userorders_user_time  ON Tb_app_UserOrders (UserId, CreateTime DESC);
CREATE INDEX IF NOT EXISTS ix_tb_app_orderreport_orderid   ON Tb_app_OrderReport (OrderId);
CREATE INDEX IF NOT EXISTS ix_tb_app_orderreport_userid    ON Tb_app_OrderReport (UserId);
CREATE INDEX IF NOT EXISTS ix_tb_app_orderreport_order_user ON Tb_app_OrderReport (OrderId, UserId);
CREATE INDEX IF NOT EXISTS ix_tb_app_report_approve_report ON Tb_app_OrderReportApprove (ReportId);
CREATE INDEX IF NOT EXISTS ix_tb_app_report_approve_user   ON Tb_app_OrderReportApprove (ApproveUserId);
CREATE INDEX IF NOT EXISTS ix_tb_app_orderapprove_report   ON Tb_app_OrderApprove (OrderReportId);
CREATE INDEX IF NOT EXISTS ix_tb_app_orderapprove_user     ON Tb_app_OrderApprove (ApproveUserId);
CREATE INDEX IF NOT EXISTS ix_tb_app_report_history_report ON Tb_app_OrderReportHistory (OrderReportId);
-- 收支统计
CREATE INDEX IF NOT EXISTS ix_tb_app_expenses_company_time ON Tb_app_Expenses (CompanyId, ExpensesTime DESC);
CREATE INDEX IF NOT EXISTS ix_tb_app_expenses_user         ON Tb_app_Expenses (ExpensesUserId);
CREATE INDEX IF NOT EXISTS ix_tb_app_expenses_creater      ON Tb_app_Expenses (CreateUserId);
CREATE INDEX IF NOT EXISTS ix_tb_app_income_company_time   ON Tb_app_Income (CompanyId, IncomeTime DESC);
CREATE INDEX IF NOT EXISTS ix_tb_app_income_user           ON Tb_app_Income (IncomeUserId);
CREATE INDEX IF NOT EXISTS ix_tb_app_income_creater        ON Tb_app_Income (CreateUserId);
-- 客户 / 合作伙伴 / 部门 / 员工档案
CREATE INDEX IF NOT EXISTS ix_tb_app_customers_partner     ON Tb_app_Customers (PartnerId);
CREATE INDEX IF NOT EXISTS ix_tb_app_partner_company       ON Tb_app_Partner (CompanyId);
CREATE INDEX IF NOT EXISTS ix_tb_app_partner_manager       ON Tb_app_Partner (ManagerUserId);
CREATE INDEX IF NOT EXISTS ix_tb_app_department_company    ON Tb_app_Department (CompanyId);
CREATE INDEX IF NOT EXISTS ix_tb_app_userdetail_userid     ON Tb_app_UserDetail (UserId);
-- 审计日志
CREATE INDEX IF NOT EXISTS ix_tb_sys_operlog_createtime    ON Tb_sys_OperLog (CreateTime DESC);
CREATE INDEX IF NOT EXISTS ix_tb_sys_operlog_usercode      ON Tb_sys_OperLog (UserCode);

-- =====================================================================
--  VERIFICATION
-- =====================================================================
DO $$
DECLARE tbl_count int; view_count int;
BEGIN
    SELECT count(*) INTO tbl_count FROM information_schema.tables
      WHERE table_schema = 'public' AND table_name LIKE 'tb_%';
    SELECT count(*) INTO view_count FROM information_schema.views
      WHERE table_schema = 'public' AND table_name LIKE 'vi_%';
    RAISE NOTICE 'tables: %, views: %', tbl_count, view_count;
END $$;