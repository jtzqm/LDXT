-- =====================================================================
--  migration 0003 : 菜单树对齐线上（腾讯云）运行版本
--  适用对象：已经用旧版 seed-admin-postgres.sql 初始化过菜单的库
--  内容：
--    1) 一级/二级菜单层级、名称、路由路径、组件以线上版本为基准重建：
--         系统配置（用户管理 / 角色权限 / 部门管理 / 用户状态 / 公司管理 / 备份管理*）
--         客户订单（客户管理 / 订单管理 / 员工订单 / 订单审批 / 合作商管理）
--         数据报表（部门报表 / 个人报表 / 合作商报表 / 客服报表）
--         收支管理（支出记录 / 收入记录）
--       * 备份管理为本地新增功能（线上无），挂在系统配置下。
--    2) 补齐全部按钮 / 数据范围权限点（ismenu=false，201~1904），
--       与前端 v-hasPermi、后端 [WorkspacePermission] 中的 MenuId 一致。
--  执行方式（psql 直连目标库）：
--      psql -h <host> -p 5432 -U wen_app -d Wen.Workspace.multCompany \
--           -v ON_ERROR_STOP=1 -f migrations/0003_align_menus_with_cloud.sql
--  说明：本脚本会重建菜单表并重置角色-菜单关联；系统管理员角色（roleid=1）自动重新
--        关联全部菜单，其他自定义角色需在「角色权限」页面重新勾选保存。
-- =====================================================================

BEGIN;

-- 1) 清空旧菜单与角色关联
DELETE FROM tb_sys_rolemenu;
DELETE FROM tb_sys_menu;

-- 2) 一级 / 二级菜单（ismenu=true）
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

-- 3) 功能权限点（ismenu=false）
INSERT INTO tb_sys_menu
  (menuid, menuparentid, menuname, menuicon, ismenu, ruoyicomponent, ruoyiname, ruoyipath)
VALUES
  (201, 101, '新增用户',     '', false, '', '', ''),
  (202, 101, '修改用户',     '', false, '', '', ''),
  (203, 101, '删除用户',     '', false, '', '', ''),
  (204, 101, '重置密码',     '', false, '', '', ''),
  (205, 101, '查看用户详情', '', false, '', '', ''),
  (301, 102, '新增角色',     '', false, '', '', ''),
  (302, 102, '修改角色',     '', false, '', '', ''),
  (303, 102, '删除角色',     '', false, '', '', ''),
  (304, 102, '分配权限',     '', false, '', '', ''),
  (401, 103, '新增部门',     '', false, '', '', ''),
  (402, 103, '修改部门',     '', false, '', '', ''),
  (403, 103, '删除部门',     '', false, '', '', ''),
  (601, 211, '新增客户',     '', false, '', '', ''),
  (602, 211, '修改客户',     '', false, '', '', ''),
  (603, 211, '删除客户',     '', false, '', '', ''),
  (604, 212, '所属部门筛选', '', false, '', '', ''),
  (701, 212, '新增订单',     '', false, '', '', ''),
  (702, 212, '修改订单',     '', false, '', '', ''),
  (703, 212, '删除订单',     '', false, '', '', ''),
  (704, 212, '查看订单详细', '', false, '', '', ''),
  (705, 212, '订单审批',     '', false, '', '', ''),
  (706, 212, '订单完工',     '', false, '', '', ''),
  (801, 213, '分配人员',     '', false, '', '', ''),
  (901, 214, '审批人',       '', false, '', '', ''),
  (902, 214, '撤销审批',     '', false, '', '', ''),
  (1501, 215, '新增合作商',  '', false, '', '', ''),
  (1502, 215, '修改合作商',  '', false, '', '', ''),
  (1503, 215, '删除合作商',  '', false, '', '', ''),
  (1701, 411, '新增支出',    '', false, '', '', ''),
  (1702, 411, '修改支出',    '', false, '', '', ''),
  (1703, 411, '删除支出',    '', false, '', '', ''),
  (1801, 412, '新增收入',    '', false, '', '', ''),
  (1802, 412, '修改收入',    '', false, '', '', ''),
  (1803, 412, '删除收入',    '', false, '', '', ''),
  (1901, 105, '新增公司',    '', false, '', '', ''),
  (1902, 105, '修改公司',    '', false, '', '', ''),
  (1903, 105, '删除公司',    '', false, '', '', ''),
  (1904, 105, '查看全部数据', '', false, '', '', '');

-- 4) 系统管理员角色（roleid=1）关联全部菜单与权限点
INSERT INTO tb_sys_rolemenu (roleid, menuid, ismenu)
SELECT 1, menuid, ismenu FROM tb_sys_menu;

-- 5) 版本记录
INSERT INTO schema_migrations (version, description)
VALUES ('0003_align_menus_with_cloud', '菜单树与按钮权限点对齐线上版本（系统配置/客户订单/数据报表/收支管理）')
ON CONFLICT (version) DO NOTHING;

COMMIT;
