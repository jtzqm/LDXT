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
--    顶层目录 component='Layout'，子菜单 component 指向 src/views 下真实存在的视图。
--    注意：「仓库管理」模块（原 menuid 200-206）前端页面存在但后端尚未实现控制器，
--          为避免点开即 404，已从导航菜单中移除，待后端补齐后再加回。
DELETE FROM tb_sys_rolemenu WHERE roleid = 1;
DELETE FROM tb_sys_menu;

INSERT INTO tb_sys_menu
  (menuid, menuparentid, menuname, menuicon, ismenu, ruoyicomponent, ruoyiname, ruoyipath)
VALUES
  (100,   0,   '订单管理',   'shopping',  true, 'Layout',                          'Order',           '/order'),
  (101,   100, '订单列表',   'list',      true, 'orderCustomers/order/index',      'OrderList',       'order'),
  (102,   100, '客户管理',   'peoples',   true, 'orderCustomers/customer/index',   'CustomerManage',  'customer'),
  (103,   100, '合作伙伴',   'peoples',   true, 'orderCustomers/partner/index',    'PartnerManage',   'partner'),
  (104,   100, '订单审批',   'form',      true, 'orderCustomers/orderApprove/index','OrderApprove',   'approve'),
  (105,   100, '我的订单',   'list',      true, 'orderCustomers/userOrders/index', 'MyOrders',        'myorders'),
  (300,   0,   '统计报表',   'chart',     true, 'Layout',                          'Statistics',      '/statistics'),
  (301,   300, '收入统计',   'chart',     true, 'statistics/income/index',         'Income',          'income'),
  (302,   300, '支出统计',   'chart',     true, 'statistics/expenses/index',       'Expenses',        'expenses'),
  (303,   300, '个人业绩',   'chart',     true, 'statistics/personal/index',       'Personal',        'personal'),
  (304,   300, '服务报表',   'chart',     true, 'statistics/servicereport/index',  'ServiceReport',   'servicereport'),
  (305,   300, '合伙人统计', 'chart',     true, 'statistics/partner/index',        'PartnerStat',     'partner'),
  (306,   300, '部门统计',   'chart',     true, 'statistics/dept/index',           'DeptStat',        'dept'),
  (400,   0,   '系统管理',   'gear',      true, 'Layout',                          'System',          '/system'),
  (401,   400, '用户管理',   'user',      true, 'system/user/index',               'UserManage',      'user'),
  (402,   400, '角色管理',   'peoples',   true, 'system/role/index',               'RoleManage',      'role'),
  (403,   400, '菜单管理',   'tree-table',true, 'system/menu/index',               'MenuManage',      'menu'),
  (404,   400, '部门管理',   'tree',      true, 'system/dept/index',               'DeptManage',      'dept'),
  (405,   400, '公司管理',   'office-building', true, 'system/company/index',      'CompanyManage',   'company'),
  (406,   400, '备份管理',   'database',  true, 'system/backup/index',             'BackupManage',    'backup');

-- 6.1 功能权限点（ismenu=false：不出现在左侧导航，仅用于接口数据范围/按钮鉴权）
--   后端与前端按这些 MenuId 判断权限：604=按所属部门筛选、801=分配人员、901=审批人、1904=查看全部数据
INSERT INTO tb_sys_menu
  (menuid, menuparentid, menuname, menuicon, ismenu, ruoyicomponent, ruoyiname, ruoyipath)
VALUES
  (604,  101, '所属部门筛选', '', false, '', '', ''),
  (801,  105, '分配人员',     '', false, '', '', ''),
  (901,  104, '审批人',       '', false, '', '', ''),
  (1904, 400, '查看全部数据', '', false, '', '', '');

-- 7. 将全部菜单关联到系统管理员角色（roleid=1）
INSERT INTO tb_sys_rolemenu (roleid, menuid, ismenu)
SELECT 1, menuid, ismenu FROM tb_sys_menu;

-- 8. 校验输出
SELECT 'company=' || count(*) FROM tb_app_company
UNION ALL SELECT 'role=' || count(*) FROM tb_sys_role
UNION ALL SELECT 'admin=' || count(*) FROM tb_sys_user WHERE usercode = 'admin'
UNION ALL SELECT 'menu=' || count(*) FROM tb_sys_menu
UNION ALL SELECT 'rolemenu=' || count(*) FROM tb_sys_rolemenu WHERE roleid = 1;
