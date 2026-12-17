-- =====================================================================
--  seed-admin-postgres.sql
--  初始化登录与管理导航所需的最小基础数据（幂等，可重复执行）
--  仅含系统运行必需的组织 / 角色 / 管理员 / 菜单，不含任何业务单据数据。
--  执行方式：psql -h <host> -p 5432 -U wen_app -d Wen.Workspace.multCompany -v ON_ERROR_STOP=1 -f seed-admin-postgres.sql
-- =====================================================================

-- 1. 公司
DO $$
BEGIN
  IF NOT EXISTS (SELECT 1 FROM tb_app_company WHERE id = 1) THEN
    INSERT INTO tb_app_company (id, companyname, remarks) VALUES (1, '默认公司', '本地验证');
  END IF;
END $$;

-- 2. 部门
DO $$
BEGIN
  IF NOT EXISTS (SELECT 1 FROM tb_app_department WHERE id = 1) THEN
    INSERT INTO tb_app_department (id, companyid, departmentname, remarks) VALUES (1, 1, '默认部门', '本地验证');
  END IF;
END $$;

-- 3. 出入库类型
DO $$
BEGIN
  IF NOT EXISTS (SELECT 1 FROM tb_app_inouttype WHERE id = 1) THEN
    INSERT INTO tb_app_inouttype (id, ioname) VALUES (1, '其他');
  END IF;
END $$;

-- 4. 角色
DO $$
BEGIN
  IF NOT EXISTS (SELECT 1 FROM tb_sys_role WHERE id = 1) THEN
    INSERT INTO tb_sys_role (id, rolename, remarks, companyid) VALUES (1, '系统管理员', '本地验证管理员', 1);
  END IF;
END $$;

-- 5. 管理员账号（usercode=admin）
--    默认密码 123456（PBKDF2 哈希，仅限本地开发/测试）。
--    生产部署由 deploy-ubuntu.sh 通过 psql 变量传入随机密码哈希：
--      psql -v admin_pwd_hash='PBKDF2$210000$...' -v admin_reset_pwd=false -f seed-admin-postgres.sql
--    admin_reset_pwd=true 时强制覆盖已存在 admin 的密码（仅当显式指定 WEN_ADMIN_PASSWORD 时使用）。
\if :{?admin_pwd_hash}
\else
\set admin_pwd_hash 'PBKDF2$210000$5/IL9NOTf/3HOhLcDHMAbg==$1hgctZjlVEwHBcPk6YjN3Jwlhg6p5hrmvIRTZbgJSow='
\endif
\if :{?admin_reset_pwd}
\else
\set admin_reset_pwd false
\endif

INSERT INTO tb_sys_user
  (id, departmentid, roleid, usercode, username, pwd, remarks, deleted, createtime, userstatus, companyid, locked, tokenversion)
VALUES
  ('00000000-0000-0000-0000-000000000001'::uuid, 1, 1, 'admin', '管理员',
   :'admin_pwd_hash',
   '系统管理员', false, now(), 1, 1, false, 0)
ON CONFLICT (id) DO NOTHING;

UPDATE tb_sys_user
SET pwd = :'admin_pwd_hash', tokenversion = tokenversion + 1
WHERE id = '00000000-0000-0000-0000-000000000001'::uuid
  AND :'admin_reset_pwd'::boolean = true;

-- 6. 重建菜单树（幂等：先清关联与菜单，再按固定 menuid 插入）
--    一级 / 二级菜单的层级、名称、路由路径与组件均以线上（腾讯云）运行版本为基准：
--      系统配置 / 客户订单 / 数据报表 / 收支管理
--    顶层目录 component='Layout'，子菜单 component 指向 src/views 下真实存在的视图。
--    说明：
--      * 「用户状态」原线上路由为 /system/system/user/statusList（父级 /system + 子路径 system/user/statusList），保持一致；
--      * 「员工订单」线上路由 /orderCustomers/myorder/index（组件 orderCustomers/userOrders/index）；
--      * 「合作商管理」线上路由 /orderCustomers/orderCustomers/partner/index；
--      * 「支出记录 / 收入记录」线上路由 /InExp/statistics/expenses|income/index；
--      * 「备份管理」为本地新增功能（线上无），挂在「系统配置」下；
--      * 原「菜单管理」页面对应的后端接口（/api/system/menu/*）在线上与本地均未实现，线上也没有该菜单，故不再挂出。
DELETE FROM tb_sys_rolemenu WHERE roleid = 1;
DELETE FROM tb_sys_menu;

INSERT INTO tb_sys_menu
  (menuid, menuparentid, menuname, menuicon, ismenu, ruoyicomponent, ruoyiname, ruoyipath)
VALUES
  -- 系统配置
  (100, 0,   '系统配置',   'system',   true, 'Layout',                            'SystemConfig',   '/system'),
  (101, 100, '用户管理',   'user',     true, 'system/user/index',                 'UserManage',     'user/index'),
  (102, 100, '角色权限',   'peoples',  true, 'system/role/index',                 'RoleManage',     'role/index'),
  (103, 100, '部门管理',   'tree',     true, 'system/dept/index',                 'DeptManage',     'dept/index'),
  (104, 100, '用户状态',   'user',     true, 'system/user/statusList',            'UserStatus',     'system/user/statusList'),
  (105, 100, '公司管理',   'tree-table', true, 'system/company/index',            'CompanyManage',  'company/index'),
  (106, 100, '备份管理',   'download', true, 'system/backup/index',               'BackupManage',   'backup/index'),
  -- 客户订单
  (200, 0,   '客户订单',   'list',     true, 'Layout',                            'OrderCustomers', '/orderCustomers'),
  (211, 200, '客户管理',   'peoples',  true, 'orderCustomers/customer/index',     'CustomerManage', 'customer/index'),
  (212, 200, '订单管理',   'list',     true, 'orderCustomers/order/index',        'OrderManage',    'order/index'),
  (213, 200, '员工订单',   'form',     true, 'orderCustomers/userOrders/index',   'MyOrders',       'myorder/index'),
  (214, 200, '订单审批',   'checkbox', true, 'orderCustomers/orderApprove/index', 'OrderApprove',   'approve/index'),
  (215, 200, '合作商管理', 'peoples',  true, 'orderCustomers/partner/index',      'PartnerManage',  'orderCustomers/partner/index'),
  -- 数据报表
  (300, 0,   '数据报表',   'chart',    true, 'Layout',                            'Statistics',     '/statistics'),
  (311, 300, '部门报表',   'chart',    true, 'statistics/dept/index',             'DeptStat',       'dept/index'),
  (312, 300, '个人报表',   'chart',    true, 'statistics/personal/index',         'Personal',       'personal/index'),
  (313, 300, '合作商报表', 'chart',    true, 'statistics/partner/index',          'PartnerStat',    'partner/index'),
  (314, 300, '客服报表',   'chart',    true, 'statistics/servicereport/index',    'ServiceReport',  'servicereport/index'),
  -- 收支管理
  (400, 0,   '收支管理',   'money',    true, 'Layout',                            'InExp',          '/InExp'),
  (411, 400, '支出记录',   'chart',    true, 'statistics/expenses/index',         'Expenses',       'statistics/expenses/index'),
  (412, 400, '收入记录',   'chart',    true, 'statistics/income/index',           'Income',         'statistics/income/index');

-- 6.1 功能权限点（ismenu=false：不出现在左侧导航，仅用于接口数据范围 / 按钮鉴权）
--     编号与前端 v-hasPermi / 后端 [WorkspacePermission] 中的 MenuId 一一对应：
--       2xx 用户管理（201 新增/锁定/解锁、202 修改、203 删除、204 重置密码、205 查看详情）
--       3xx 角色权限（301 新增、302 修改、303 删除、304 分配权限）
--       4xx 部门管理（401 新增、402 修改、403 删除）
--       6xx 客户管理（601 新增、602 修改、603 删除；604 订单管理-所属部门筛选）
--       7xx 订单管理（701 新增、702 修改、703 删除、704 查看详细、705 审批、706 完工）
--       8xx 员工订单（801 分配人员）
--       9xx 订单审批（901 审批人筛选、902 撤销审批）
--       15xx 合作商管理（1501 新增、1502 修改、1503 删除）
--       17xx 支出记录（1701 新增、1702 修改、1703 删除）
--       18xx 收入记录（1801 新增、1802 修改、1803 删除）
--       19xx 公司管理（1901 新增、1902 修改、1903 删除；1904 查看全部数据）
INSERT INTO tb_sys_menu
  (menuid, menuparentid, menuname, menuicon, ismenu, ruoyicomponent, ruoyiname, ruoyipath)
VALUES
  -- 用户管理
  (201, 101, '新增用户',     '', false, '', '', ''),
  (202, 101, '修改用户',     '', false, '', '', ''),
  (203, 101, '删除用户',     '', false, '', '', ''),
  (204, 101, '重置密码',     '', false, '', '', ''),
  (205, 101, '查看用户详情', '', false, '', '', ''),
  -- 角色权限
  (301, 102, '新增角色',     '', false, '', '', ''),
  (302, 102, '修改角色',     '', false, '', '', ''),
  (303, 102, '删除角色',     '', false, '', '', ''),
  (304, 102, '分配权限',     '', false, '', '', ''),
  -- 部门管理
  (401, 103, '新增部门',     '', false, '', '', ''),
  (402, 103, '修改部门',     '', false, '', '', ''),
  (403, 103, '删除部门',     '', false, '', '', ''),
  -- 客户管理
  (601, 211, '新增客户',     '', false, '', '', ''),
  (602, 211, '修改客户',     '', false, '', '', ''),
  (603, 211, '删除客户',     '', false, '', '', ''),
  -- 订单管理
  (604, 212, '所属部门筛选', '', false, '', '', ''),
  (701, 212, '新增订单',     '', false, '', '', ''),
  (702, 212, '修改订单',     '', false, '', '', ''),
  (703, 212, '删除订单',     '', false, '', '', ''),
  (704, 212, '查看订单详细', '', false, '', '', ''),
  (705, 212, '订单审批',     '', false, '', '', ''),
  (706, 212, '订单完工',     '', false, '', '', ''),
  -- 员工订单
  (801, 213, '分配人员',     '', false, '', '', ''),
  -- 订单审批
  (901, 214, '审批人',       '', false, '', '', ''),
  (902, 214, '撤销审批',     '', false, '', '', ''),
  -- 合作商管理
  (1501, 215, '新增合作商',  '', false, '', '', ''),
  (1502, 215, '修改合作商',  '', false, '', '', ''),
  (1503, 215, '删除合作商',  '', false, '', '', ''),
  -- 支出记录
  (1701, 411, '新增支出',    '', false, '', '', ''),
  (1702, 411, '修改支出',    '', false, '', '', ''),
  (1703, 411, '删除支出',    '', false, '', '', ''),
  -- 收入记录
  (1801, 412, '新增收入',    '', false, '', '', ''),
  (1802, 412, '修改收入',    '', false, '', '', ''),
  (1803, 412, '删除收入',    '', false, '', '', ''),
  -- 公司管理
  (1901, 105, '新增公司',    '', false, '', '', ''),
  (1902, 105, '修改公司',    '', false, '', '', ''),
  (1903, 105, '删除公司',    '', false, '', '', ''),
  (1904, 105, '查看全部数据', '', false, '', '', '');

-- 7. 将全部菜单关联到系统管理员角色（roleid=1）
INSERT INTO tb_sys_rolemenu (roleid, menuid, ismenu)
SELECT 1, menuid, ismenu FROM tb_sys_menu;

-- 8. 校验输出
SELECT 'company=' || count(*) FROM tb_app_company
UNION ALL SELECT 'role=' || count(*) FROM tb_sys_role
UNION ALL SELECT 'admin=' || count(*) FROM tb_sys_user WHERE usercode = 'admin'
UNION ALL SELECT 'menu=' || count(*) FROM tb_sys_menu
UNION ALL SELECT 'rolemenu=' || count(*) FROM tb_sys_rolemenu WHERE roleid = 1;
