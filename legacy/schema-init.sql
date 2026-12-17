-- =====================================================================
--  Wen.Workspace : FRESH DATABASE SCHEMA INITIALIZATION
--  Creates all tables + views from scratch. No data. No backup restore.
--  Idempotent: safe to run multiple times (uses IF EXISTS guards).
--
--  Database: Wen.Workspace.multCompany
--  Engine:   SQL Server 2019+ (Windows or Linux)
--  Collation: Chinese_PRC_CI_AS
-- =====================================================================

USE [master];
GO

-- Create database if not exists
IF NOT EXISTS (SELECT 1 FROM sys.databases WHERE name = N'Wen.Workspace.multCompany')
BEGIN
    CREATE DATABASE [Wen.Workspace.multCompany]
    COLLATE Chinese_PRC_CI_AS;
    PRINT 'Database created';
END
GO

USE [Wen.Workspace.multCompany];
GO

SET NOCOUNT ON;
GO

-- =====================================================================
--  TABLES (20 tables)
-- =====================================================================

-- 1. Tb_app_Company
IF OBJECT_ID('dbo.Tb_app_Company') IS NULL
BEGIN
    CREATE TABLE dbo.Tb_app_Company (
        Id          INT IDENTITY(1,1) NOT NULL,
        CompanyName NVARCHAR(200) NOT NULL,
        Remarks     NVARCHAR(500) NULL,
        CONSTRAINT PK_Tb_app_Company PRIMARY KEY (Id)
    );
    PRINT '  table: Tb_app_Company';
END
GO

-- 2. Tb_app_Customers
IF OBJECT_ID('dbo.Tb_app_Customers') IS NULL
BEGIN
    CREATE TABLE dbo.Tb_app_Customers (
        Id            UNIQUEIDENTIFIER NOT NULL DEFAULT NEWID(),
        CustomerName  NVARCHAR(200) NOT NULL,
        PartnerId     UNIQUEIDENTIFIER NULL,
        CustomerSource NVARCHAR(100) NULL,
        ProjectName   NVARCHAR(200) NULL,
        Remarks       NVARCHAR(500) NULL,
        Score         INT NULL,
        CONSTRAINT PK_Tb_app_Customers PRIMARY KEY (Id)
    );
    PRINT '  table: Tb_app_Customers';
END
GO

-- 3. Tb_app_Expenses
IF OBJECT_ID('dbo.Tb_app_Expenses') IS NULL
BEGIN
    CREATE TABLE dbo.Tb_app_Expenses (
        Id               INT IDENTITY(1,1) NOT NULL,
        ExpensesReason   NVARCHAR(200) NULL,
        ExpensesUserId   UNIQUEIDENTIFIER NOT NULL,
        ExpensesTime     DATETIME NULL,
        ExpensesAmount   DECIMAL(18,2) NULL,
        CreateUserId     UNIQUEIDENTIFIER NOT NULL,
        CreateTime       DATETIME NOT NULL,
        Remarks          NVARCHAR(500) NULL,
        IncomePeople     NVARCHAR(100) NULL,
        ExpensesMatter   NVARCHAR(500) NULL,
        InOutTypeId      INT NOT NULL,
        CompanyId        INT NULL,
        CONSTRAINT PK_Tb_app_Expenses PRIMARY KEY (Id)
    );
    PRINT '  table: Tb_app_Expenses';
END
GO

-- 4. Tb_app_Files
IF OBJECT_ID('dbo.Tb_app_Files') IS NULL
BEGIN
    CREATE TABLE dbo.Tb_app_Files (
        Id         NVARCHAR(100) NOT NULL,
        CreateTime DATETIME NOT NULL,
        Size       BIGINT NOT NULL,
        FileName   NVARCHAR(200) NULL,
        FileFormat NVARCHAR(50) NULL,
        FilePath   NVARCHAR(500) NULL,
        CONSTRAINT PK_Tb_app_Files PRIMARY KEY (Id)
    );
    PRINT '  table: Tb_app_Files';
END
GO

-- 5. Tb_app_Income
IF OBJECT_ID('dbo.Tb_app_Income') IS NULL
BEGIN
    CREATE TABLE dbo.Tb_app_Income (
        Id            INT IDENTITY(1,1) NOT NULL,
        IncomeReason  NVARCHAR(200) NULL,
        IncomeUserId  UNIQUEIDENTIFIER NULL,
        IncomeTime    DATETIME NULL,
        IncomeAmount  DECIMAL(18,2) NULL,
        IncomeMatter  NVARCHAR(500) NULL,
        CreateUserId  UNIQUEIDENTIFIER NOT NULL,
        CreateTime    DATETIME NOT NULL,
        Remarks       NVARCHAR(500) NULL,
        PayPeople     NVARCHAR(100) NULL,
        InOutTypeId   INT NOT NULL,
        CompanyId     INT NULL,
        CONSTRAINT PK_Tb_app_Income PRIMARY KEY (Id)
    );
    PRINT '  table: Tb_app_Income';
END
GO

-- 6. Tb_app_InOutType
IF OBJECT_ID('dbo.Tb_app_InOutType') IS NULL
BEGIN
    CREATE TABLE dbo.Tb_app_InOutType (
        Id    INT IDENTITY(1,1) NOT NULL,
        IOName NVARCHAR(100) NOT NULL,
        CONSTRAINT PK_Tb_app_InOutType PRIMARY KEY (Id)
    );
    PRINT '  table: Tb_app_InOutType';
END
GO

-- 7. Tb_app_OrderDetail
IF OBJECT_ID('dbo.Tb_app_OrderDetail') IS NULL
BEGIN
    CREATE TABLE dbo.Tb_app_OrderDetail (
        Id         INT IDENTITY(1,1) NOT NULL,
        OrderId    UNIQUEIDENTIFIER NOT NULL,
        TotalAmount FLOAT NULL,
        PayAmount   FLOAT NULL,
        CONSTRAINT PK_Tb_app_OrderDetail PRIMARY KEY (Id)
    );
    PRINT '  table: Tb_app_OrderDetail';
END
GO

-- 8. Tb_app_Orders
IF OBJECT_ID('dbo.Tb_app_Orders') IS NULL
BEGIN
    CREATE TABLE dbo.Tb_app_Orders (
        Id            UNIQUEIDENTIFIER NOT NULL DEFAULT NEWID(),
        CustomerId    UNIQUEIDENTIFIER NULL,
        OrderName     NVARCHAR(200) NOT NULL,
        DepartmentId  INT NOT NULL,
        OrderSrc      UNIQUEIDENTIFIER NULL,
        Reminder      NVARCHAR(500) NULL,
        CreateTime    DATETIME NOT NULL,
        Deleted       BIT NOT NULL DEFAULT 0,
        Remarks       NVARCHAR(500) NULL,
        LastModifyTag NVARCHAR(100) NOT NULL,
        OrderNo       NVARCHAR(50) NULL,
        OrderStatus   INT NULL,
        CreateUserId  UNIQUEIDENTIFIER NULL,
        CompanyId     INT NULL,
        CONSTRAINT PK_Tb_app_Orders PRIMARY KEY (Id)
    );
    PRINT '  table: Tb_app_Orders';
END
GO

-- 9. Tb_app_OrderApprove
IF OBJECT_ID('dbo.Tb_app_OrderApprove') IS NULL
BEGIN
    CREATE TABLE dbo.Tb_app_OrderApprove (
        Id            INT IDENTITY(1,1) NOT NULL,
        OrderReportId UNIQUEIDENTIFIER NOT NULL,
        Suggestion    NVARCHAR(500) NULL,
        ApproveUserId UNIQUEIDENTIFIER NOT NULL,
        ApproveStatus INT NOT NULL,
        FinishedTime  DATETIME NULL,
        Finished      BIT NOT NULL DEFAULT 0,
        Rejected      BIT NOT NULL DEFAULT 0,
        SysRemarks    NVARCHAR(500) NULL,
        CONSTRAINT PK_Tb_app_OrderApprove PRIMARY KEY (Id)
    );
    PRINT '  table: Tb_app_OrderApprove';
END
GO

-- 10. Tb_app_OrderReportApprove
IF OBJECT_ID('dbo.Tb_app_OrderReportApprove') IS NULL
BEGIN
    CREATE TABLE dbo.Tb_app_OrderReportApprove (
        Id              INT IDENTITY(1,1) NOT NULL,
        Suggestion      NVARCHAR(500) NULL,
        ApproveUserId   UNIQUEIDENTIFIER NOT NULL,
        ApproveStatus   INT NOT NULL,
        FinishedTime    DATETIME NULL,
        Finished        BIT NOT NULL DEFAULT 0,
        Remarks         NVARCHAR(500) NULL,
        Rejected        BIT NOT NULL DEFAULT 0,
        ReportId        UNIQUEIDENTIFIER NOT NULL,
        ReportUserId    UNIQUEIDENTIFIER NOT NULL,
        OrderId         UNIQUEIDENTIFIER NOT NULL,
        CompleteWork    NVARCHAR(MAX) NULL,
        TotalCharges    NVARCHAR(100) NULL,
        ActualCharges   NVARCHAR(100) NULL,
        ReportStatus    NVARCHAR(50) NULL,
        ReportRemarks   NVARCHAR(500) NULL,
        AttachmentFileIds NVARCHAR(MAX) NULL,
        ReportCreateTime DATETIME NULL,
        ReportSubmitTime DATETIME NULL,
        ReportStartTime  DATETIME NULL,
        ReportEndTime    DATETIME NULL,
        CONSTRAINT PK_Tb_app_OrderReportApprove PRIMARY KEY (Id)
    );
    PRINT '  table: Tb_app_OrderReportApprove';
END
GO

-- 11. Tb_app_OrderReport
IF OBJECT_ID('dbo.Tb_app_OrderReport') IS NULL
BEGIN
    CREATE TABLE dbo.Tb_app_OrderReport (
        Id              UNIQUEIDENTIFIER NOT NULL DEFAULT NEWID(),
        UserId          UNIQUEIDENTIFIER NOT NULL,
        OrderId         UNIQUEIDENTIFIER NOT NULL,
        CompleteWork    NVARCHAR(MAX) NULL,
        Remarks         NVARCHAR(500) NULL,
        ReportStatus    INT NOT NULL,
        SubmitUserIds   NVARCHAR(MAX) NULL,
        CreateTime      DATETIME NOT NULL,
        SubmitTime      DATETIME NULL,
        AttachmentFileIds NVARCHAR(MAX) NULL,
        StartTime       DATETIME NULL,
        EndTime         DATETIME NULL,
        GameScore       NVARCHAR(50) NULL,
        CONSTRAINT PK_Tb_app_OrderReport PRIMARY KEY (Id)
    );
    PRINT '  table: Tb_app_OrderReport';
END
GO

-- 12. Tb_app_OrderReportHistory
IF OBJECT_ID('dbo.Tb_app_OrderReportHistory') IS NULL
BEGIN
    CREATE TABLE dbo.Tb_app_OrderReportHistory (
        Id              INT IDENTITY(1,1) NOT NULL,
        OrderReportId   UNIQUEIDENTIFIER NOT NULL,
        UserId          UNIQUEIDENTIFIER NOT NULL,
        OrderId         UNIQUEIDENTIFIER NOT NULL,
        CompleteWork    NVARCHAR(MAX) NULL,
        TotalCharges    FLOAT NULL,
        ActualCharges   FLOAT NULL,
        Remarks         NVARCHAR(500) NULL,
        ReportStatus    INT NOT NULL,
        SubmitUserIds   NVARCHAR(MAX) NULL,
        CreateTime      DATETIME NOT NULL,
        SubmitTime      DATETIME NULL,
        AttachmentFileIds NVARCHAR(MAX) NULL,
        CONSTRAINT PK_Tb_app_OrderReportHistory PRIMARY KEY (Id)
    );
    PRINT '  table: Tb_app_OrderReportHistory';
END
GO

-- 13. Tb_app.Partner
IF OBJECT_ID('[Tb_app.Partner]') IS NULL
BEGIN
    CREATE TABLE [Tb_app.Partner] (
        Id                UNIQUEIDENTIFIER NOT NULL DEFAULT NEWID(),
        Name              NVARCHAR(200) NULL,
        PartnerAdmin      NVARCHAR(100) NULL,
        PartnerAdminTel   NVARCHAR(50) NULL,
        PartnerContact    NVARCHAR(100) NULL,
        PartnerContactTel NVARCHAR(50) NULL,
        ManagerUserId     UNIQUEIDENTIFIER NOT NULL,
        CreateTime        DATETIME NOT NULL,
        Remarks           NVARCHAR(500) NULL,
        CompanyId         INT NULL,
        CONSTRAINT PK_Tb_app_Partner PRIMARY KEY (Id)
    );
    PRINT '  table: Tb_app.Partner';
END
GO

-- 14. Tb_app_UserDetail
IF OBJECT_ID('dbo.Tb_app_UserDetail') IS NULL
BEGIN
    CREATE TABLE dbo.Tb_app_UserDetail (
        Id               INT IDENTITY(1,1) NOT NULL,
        UserId           UNIQUEIDENTIFIER NOT NULL,
        StaffNo          NVARCHAR(50) NULL,
        IdCard           NVARCHAR(20) NULL,
        HomeAddress      NVARCHAR(300) NULL,
        Tel              NVARCHAR(50) NULL,
        Birthday         DATETIME NULL,
        Sex              NVARCHAR(10) NULL,
        Deleted          BIT NULL,
        PerformancePercent FLOAT NULL,
        CONSTRAINT PK_Tb_app_UserDetail PRIMARY KEY (Id)
    );
    PRINT '  table: Tb_app_UserDetail';
END
GO

-- 15. Tb_app_UserOrders
IF OBJECT_ID('dbo.Tb_app_UserOrders') IS NULL
BEGIN
    CREATE TABLE dbo.Tb_app_UserOrders (
        Id               INT IDENTITY(1,1) NOT NULL,
        UserId           UNIQUEIDENTIFIER NOT NULL,
        OrderId          UNIQUEIDENTIFIER NOT NULL,
        UserOrderStatus  INT NOT NULL,
        CreateTime       DATETIME NULL,
        Charges          FLOAT NULL,
        PerformancePercent FLOAT NULL,
        ActualCharges    FLOAT NULL,
        CONSTRAINT PK_Tb_app_UserOrders PRIMARY KEY (Id)
    );
    PRINT '  table: Tb_app_UserOrders';
END
GO

-- 16. Tb_app_Department
IF OBJECT_ID('dbo.Tb_app_Department') IS NULL
BEGIN
    CREATE TABLE dbo.Tb_app_Department (
        Id            INT IDENTITY(1,1) NOT NULL,
        CompanyId     INT NULL,
        DepartmentName NVARCHAR(100) NOT NULL,
        MangerUserId  UNIQUEIDENTIFIER NULL,
        Remarks       NVARCHAR(500) NULL,
        CONSTRAINT PK_Tb_app_Department PRIMARY KEY (Id)
    );
    PRINT '  table: Tb_app_Department';
END
GO

-- 17. Tb_sys_Menu
IF OBJECT_ID('dbo.Tb_sys_Menu') IS NULL
BEGIN
    CREATE TABLE dbo.Tb_sys_Menu (
        IdentityId     INT IDENTITY(1,1) NOT NULL,
        MenuId         INT NOT NULL,
        MenuParentId   INT NOT NULL,
        MenuName       NVARCHAR(100) NULL,
        MenuIcon       NVARCHAR(100) NULL,
        IsMenu         BIT NOT NULL DEFAULT 1,
        RuoyiComponent NVARCHAR(100) NULL,
        RuoyiName      NVARCHAR(100) NULL,
        RuoyiPath      NVARCHAR(200) NULL,
        CONSTRAINT PK_Tb_sys_Menu PRIMARY KEY (IdentityId)
    );
    PRINT '  table: Tb_sys_Menu';
END
GO

-- 18. Tb_sys_Role
IF OBJECT_ID('dbo.Tb_sys_Role') IS NULL
BEGIN
    CREATE TABLE dbo.Tb_sys_Role (
        Id        INT IDENTITY(1,1) NOT NULL,
        RoleName  NVARCHAR(100) NOT NULL,
        Remarks   NVARCHAR(500) NULL,
        CompanyId INT NULL,
        CONSTRAINT PK_Tb_sys_Role PRIMARY KEY (Id)
    );
    PRINT '  table: Tb_sys_Role';
END
GO

-- 19. Tb_sys_RoleMenu
IF OBJECT_ID('dbo.Tb_sys_RoleMenu') IS NULL
BEGIN
    CREATE TABLE dbo.Tb_sys_RoleMenu (
        Id      INT IDENTITY(1,1) NOT NULL,
        RoleId  INT NOT NULL,
        MenuId  INT NOT NULL,
        IsMenu  BIT NOT NULL DEFAULT 1,
        CONSTRAINT PK_Tb_sys_RoleMenu PRIMARY KEY (Id)
    );
    PRINT '  table: Tb_sys_RoleMenu';
END
GO

-- 20. Tb_sys_User
IF OBJECT_ID('dbo.Tb_sys_User') IS NULL
BEGIN
    CREATE TABLE dbo.Tb_sys_User (
        Id          UNIQUEIDENTIFIER NOT NULL DEFAULT NEWID(),
        DepartmentId INT NULL,
        RoleId      INT NOT NULL,
        UserCode    NVARCHAR(50) NOT NULL,
        UserName    NVARCHAR(100) NOT NULL,
        Pwd         NVARCHAR(200) NOT NULL,
        Remarks     NVARCHAR(500) NULL,
        Deleted     BIT NOT NULL DEFAULT 0,
        CreateTime  DATETIME NOT NULL,
        UserStatus  INT NOT NULL,
        CompanyId   INT NULL,
        Locked      BIT NULL,
        CONSTRAINT PK_Tb_sys_User PRIMARY KEY (Id)
    );
    PRINT '  table: Tb_sys_User (Pwd = NVARCHAR(200) for PBKDF2)';
END
GO

-- =====================================================================
--  VIEWS (10 views)
--  Definitions sourced from post-restore-fix.sql (production-verified).
--  Column order and isnull() wrappers are intentional for EF mapping.
-- =====================================================================

-- Vi_Expenses
IF OBJECT_ID('dbo.Vi_Expenses') IS NOT NULL
    DROP VIEW dbo.Vi_Expenses;
GO
CREATE VIEW dbo.Vi_Expenses
AS
SELECT e.Id, e.ExpensesReason, e.ExpensesMatter, e.ExpensesUserId, e.ExpensesTime,
       e.ExpensesAmount, e.CreateUserId, e.Remarks, e.IncomePeople, e.InOutTypeId,
       e.CreateTime, e.CompanyId,
       isnull(cmp.CompanyName, N'') as CompanyName,
       isnull(t.IOName, N'') as IOName,
       isnull(u1.UserName, N'') as CreateUserName,
       isnull(u2.UserName, N'') as ExpensesUserName
FROM Tb_app_Expenses AS e
LEFT JOIN Tb_sys_User AS u1 ON e.CreateUserId = u1.Id
LEFT JOIN Tb_sys_User AS u2 ON e.ExpensesUserId = u2.Id
LEFT JOIN Tb_app_InOutType AS t ON e.InOutTypeId = t.id
LEFT JOIN Tb_app_Company AS cmp ON e.CompanyId = cmp.Id;
GO
PRINT '  view: Vi_Expenses';

-- Vi_Income
IF OBJECT_ID('dbo.Vi_Income') IS NOT NULL
    DROP VIEW dbo.Vi_Income;
GO
CREATE VIEW dbo.Vi_Income
AS
SELECT i.Id, i.IncomeReason, i.IncomeMatter, i.IncomeUserId, i.IncomeTime,
       i.IncomeAmount, i.CreateUserId, i.CreateTime, i.Remarks, i.CompanyId,
       i.PayPeople, i.InOutTypeId,
       isnull(cmp.CompanyName, N'') as CompanyName,
       isnull(t.IOName, N'') as IOName,
       isnull(u1.UserName, N'') as CreateUserName,
       isnull(u2.UserName, N'') as IncomeUserName
FROM Tb_app_Income AS i
LEFT JOIN Tb_sys_User AS u1 ON i.CreateUserId = u1.Id
LEFT JOIN Tb_sys_User AS u2 ON i.IncomeUserId = u2.Id
LEFT JOIN Tb_app_InOutType AS t ON i.InOutTypeId = t.id
LEFT JOIN Tb_app_Company AS cmp ON i.CompanyId = cmp.Id;
GO
PRINT '  view: Vi_Income';

-- Vi_PersonalPerformance
IF OBJECT_ID('dbo.Vi_PersonalPerformance') IS NOT NULL
    DROP VIEW dbo.Vi_PersonalPerformance;
GO
CREATE VIEW dbo.Vi_PersonalPerformance
AS
SELECT uo.Id,
       uo.OrderId,
       uo.UserId AS ReportUserId,
       isnull(uo.UserOrderStatus, 0) AS UserOrderStatus,
       uo.Charges,
       isnull(ord.CreateTime, '1900-01-01') AS OrderCreateTime,
       isnull(ord.OrderName, N'') AS OrderName,
       isnull(ord.OrderNo, '') AS OrderNo,
       report.CompleteWork,
       report.ReportStatus,
       report.SubmitTime,
       isnull(u.UserName, N'') AS ReportUserName,
       isnull(ord.CompanyId, 0) AS CompanyId
FROM Tb_app_UserOrders AS uo
LEFT JOIN Tb_app_Orders AS ord ON uo.OrderId = ord.Id
LEFT JOIN Tb_app_OrderReport AS report ON uo.OrderId = report.OrderId AND uo.UserId = report.UserId
LEFT JOIN Tb_sys_User AS u ON uo.UserId = u.Id
WHERE ord.Deleted = 0 AND u.Deleted = 0;
GO
PRINT '  view: Vi_PersonalPerformance';

-- Vi_OrderReportApprove
IF OBJECT_ID('dbo.Vi_OrderReportApprove') IS NOT NULL
    DROP VIEW dbo.Vi_OrderReportApprove;
GO
CREATE VIEW dbo.Vi_OrderReportApprove
AS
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
       isnull(o.CompanyId, 0) AS CompanyId
FROM Tb_app_OrderApprove AS a
LEFT JOIN Tb_app_OrderReport AS orp ON a.OrderReportId = orp.Id
LEFT JOIN Tb_sys_User AS u ON orp.UserId = u.Id
LEFT JOIN Tb_sys_User AS sysUser ON a.ApproveUserId = sysUser.Id
LEFT JOIN Tb_app_Orders AS o ON orp.OrderId = o.Id
LEFT JOIN Tb_app_UserOrders AS userorder ON userorder.OrderId = o.Id AND userorder.UserId = orp.UserId
LEFT JOIN Tb_app_OrderDetail AS detail ON o.Id = detail.OrderId
WHERE o.Deleted = 0;
GO
PRINT '  view: Vi_OrderReportApprove';

-- Vi_UserOrders
IF OBJECT_ID('dbo.Vi_UserOrders') IS NOT NULL
    DROP VIEW dbo.Vi_UserOrders;
GO
CREATE VIEW dbo.Vi_UserOrders
AS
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
       isnull(o.CompanyId, 0) AS CompanyId
FROM Tb_app_UserOrders AS uo
INNER JOIN Tb_app_Orders AS o ON o.Id = uo.OrderId
INNER JOIN Tb_sys_User AS u ON uo.UserId = u.Id
LEFT JOIN Tb_app_Customers AS cus ON o.CustomerId = cus.Id
WHERE o.Deleted = 0;
GO
PRINT '  view: Vi_UserOrders';

-- Vi_Partner
IF OBJECT_ID('dbo.Vi_Partner') IS NOT NULL
    DROP VIEW dbo.Vi_Partner;
GO
CREATE VIEW dbo.Vi_Partner
AS
SELECT A.Id, A.Name, A.PartnerAdmin, A.PartnerAdminTel, A.PartnerContact,
       A.PartnerContactTel, A.ManagerUserId, A.CreateTime, A.Remarks,
       isnull(U.UserName, N'') AS ManagerUserName,
       isnull(A.CompanyId, 0) AS CompanyId,
       isnull(C.CompanyName, N'') AS CompanyName
FROM [Tb_app.Partner] AS A
LEFT JOIN Tb_sys_User AS U ON A.ManagerUserId = U.Id
LEFT JOIN Tb_app_Company AS C ON A.CompanyId = C.Id;
GO
PRINT '  view: Vi_Partner';

-- Vi_Customer
IF OBJECT_ID('dbo.Vi_Customer') IS NOT NULL
    DROP VIEW dbo.Vi_Customer;
GO
CREATE VIEW dbo.Vi_Customer
AS
SELECT a.Id, a.CustomerName, a.CustomerSource, a.Remarks, a.Score,
       a.ProjectName, a.PartnerId,
       isnull(p.Name, N'') AS PartnerName,
       isnull(p.CompanyId, 0) AS CompanyId,
       isnull(cmp.CompanyName, N'') AS CompanyName
FROM Tb_app_Customers AS a
LEFT JOIN [Tb_app.Partner] AS p ON a.PartnerId = p.Id
LEFT JOIN Tb_app_Company AS cmp ON p.CompanyId = cmp.Id;
GO
PRINT '  view: Vi_Customer';

-- Vi_Department
IF OBJECT_ID('dbo.Vi_Department') IS NOT NULL
    DROP VIEW dbo.Vi_Department;
GO
CREATE VIEW dbo.Vi_Department
AS
SELECT d.Id, d.CompanyId, d.DepartmentName, d.MangerUserId, d.Remarks,
       isnull(cmp.CompanyName, N'') AS CompanyName,
       isnull(u.UserName, N'') AS MangerUserName
FROM Tb_app_Department AS d
LEFT JOIN Tb_app_Company AS cmp ON d.CompanyId = cmp.Id
LEFT JOIN Tb_sys_User AS u ON d.MangerUserId = u.Id;
GO
PRINT '  view: Vi_Department';

-- Vi_Order
IF OBJECT_ID('dbo.Vi_Order') IS NOT NULL
    DROP VIEW dbo.Vi_Order;
GO
CREATE VIEW dbo.Vi_Order
AS
SELECT o.Id, o.CustomerId, o.OrderName, o.OrderSrc, o.Reminder,
       o.CreateTime, o.Deleted, o.Remarks, o.LastModifyTag,
       isnull(cus.CustomerName, N'') AS CustomerName,
       isnull(dep.DepartmentName, N'') AS DepartmentName,
       o.DepartmentId,
       o.OrderNo, o.OrderStatus, o.CreateUserId,
       isnull(u.UserName, N'') AS CreateUserName,
       isnull(p.Name, N'') AS PartnerName,
       isnull(cmp.CompanyName, N'') AS CompanyName,
       o.CompanyId
FROM Tb_app_Orders AS o
LEFT JOIN Tb_app_Customers AS cus ON o.CustomerId = cus.Id
LEFT JOIN Tb_app_Department AS dep ON o.DepartmentId = dep.Id
LEFT JOIN Tb_sys_User AS u ON o.CreateUserId = u.Id
LEFT JOIN [Tb_app.Partner] AS p ON o.OrderSrc = p.Id
LEFT JOIN Tb_app_Company AS cmp ON o.CompanyId = cmp.Id
WHERE o.Deleted = 0;
GO
PRINT '  view: Vi_Order';

-- Vi_OrderDetail
IF OBJECT_ID('dbo.Vi_OrderDetail') IS NOT NULL
    DROP VIEW dbo.Vi_OrderDetail;
GO
CREATE VIEW dbo.Vi_OrderDetail
AS
SELECT o.Id, o.CustomerId, o.OrderName, o.CompanyId, o.OrderSrc,
       o.Reminder, o.CreateTime, o.Deleted, o.Remarks, o.LastModifyTag,
       isnull(cus.CustomerName, N'') AS CustomerName,
       isnull(dep.DepartmentName, N'') AS DepartmentName,
       o.DepartmentId, o.OrderNo, o.OrderStatus, o.CreateUserId,
       isnull(u.UserName, N'') AS CreateUserName,
       d.PayAmount, d.TotalAmount,
       isnull(p.Name, N'') AS PartnerName
FROM Tb_app_Orders AS o
LEFT JOIN Tb_app_Customers AS cus ON o.CustomerId = cus.Id
LEFT JOIN Tb_app_Department AS dep ON o.DepartmentId = dep.Id
LEFT JOIN Tb_sys_User AS u ON o.CreateUserId = u.Id
LEFT JOIN Tb_app_OrderDetail AS d ON o.Id = d.OrderId
LEFT JOIN [Tb_app.Partner] AS p ON o.OrderSrc = p.Id
WHERE o.Deleted = 0;
GO
PRINT '  view: Vi_OrderDetail';

-- =====================================================================
--  APP LOGIN (minimal privilege, replaces sa for the API)
-- =====================================================================
USE [master];
GO

IF NOT EXISTS (SELECT 1 FROM sys.server_principals WHERE name = 'wen_app')
BEGIN
    CREATE LOGIN [wen_app] WITH PASSWORD = N'CHANGE_ME_STRONG_PASSWORD',
         CHECK_POLICY = OFF, CHECK_EXPIRATION = OFF;
    PRINT '  login: wen_app created (CHANGE password!)';
END
GO

USE [Wen.Workspace.multCompany];
GO

IF NOT EXISTS (SELECT 1 FROM sys.database_principals WHERE name = 'wen_app')
BEGIN
    CREATE USER [wen_app] FOR LOGIN [wen_app];
    ALTER ROLE db_datareader ADD MEMBER [wen_app];
    ALTER ROLE db_datawriter ADD MEMBER [wen_app];
    GRANT EXECUTE TO [wen_app];
    PRINT '  user: wen_app granted db_datareader + db_datawriter + execute';
END
GO

-- =====================================================================
--  VERIFICATION
-- =====================================================================
USE [Wen.Workspace.multCompany];
GO

PRINT '========================================';
PRINT '  Schema initialization complete';
PRINT '========================================';

SELECT 'tables' AS type, COUNT(*) AS cnt
FROM sys.objects WHERE is_ms_shipped = 0 AND type = 'U' AND name LIKE 'Tb[_]%'
UNION ALL
SELECT 'views', COUNT(*)
FROM sys.objects WHERE is_ms_shipped = 0 AND type = 'V' AND name LIKE 'Vi[_]%';
GO

PRINT 'Change wen_app password in the script above before running.';
PRINT 'Set WEN_DB_CONNECTION env var or appsettings.json for the API.';
