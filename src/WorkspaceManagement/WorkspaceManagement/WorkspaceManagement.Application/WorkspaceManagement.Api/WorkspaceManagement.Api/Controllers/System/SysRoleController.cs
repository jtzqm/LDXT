using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WorkspaceManagement.Api.Dtos;
using WorkspaceManagement.Api.WorkspaceFilter;
using WorkspaceManagement.Models.Entities.System;
using WorkspaceManagement.Models.FrontModels;
using WorkspaceManagement.Service;
using WorkspaceManagement.Service.Implementations.System;
using WorkspaceManagement.Service.Interfaces.System;

namespace WorkspaceManagement.Api.Controllers.System
{
    [ApiController]
    [Route("api/[controller]")]
    public class SysRoleController : ApiBaseController
    {
        
        private readonly IRoleService _roleService;
        private readonly IRoleMenuService _roleMenuService;
        private readonly IMenuService _menuService;

        public SysRoleController(IRoleService roleService, IRoleMenuService roleMenuService, IMenuService menuService)
        {
            _roleService = roleService;
            _roleMenuService = roleMenuService;
            _menuService = menuService;
        }

        [HttpGet(nameof(GetAll))]
         public async Task<IActionResult> GetAll()
        {
            if (HttpContext.HasCompanyAllPermission())
            {
                var data = _roleService.GetAll();
                return Success(data);
            }
            else
            {
                var data = _roleService.GetAll();
                data = data.Where(x => x.CompanyId == HttpContext.GetCompanyId());
                return Success(data);
            }
          
        }


        [HttpGet($"{nameof(GetByCompanyId)}/{{companyId}}")]
        public async Task<IActionResult> GetByCompanyId(int companyId)
        {
            var data =await _roleService.GetByCompanyId(companyId);
            return Success(data);
        }


        [WorkspacePermission(303)]
        [HttpPost(nameof(DeleteRole))]
        public async  Task< IActionResult> DeleteRole(int[] ids)
        {
            foreach (var item in ids)
            {
               _roleService.Delete(new RoleEntity() { Id = item });
              await  _roleMenuService.DeleteRoleMenusByRoleIdAsync(item);
            }
            return Success();
        }
        [WorkspacePermission(302)]
        [HttpPost(nameof(UpdateRole))]
        public IActionResult UpdateRole([FromBody] RoleEntity role)
        {
            return Success(_roleService.Update(role));
        }

        [HttpGet($"{nameof(GetRole)}/{{id}}")]
        public IActionResult GetRole(int id)
        {
            return Success(_roleService.GetById(id));
        }
        [WorkspacePermission(301)]
        [HttpPost(nameof(CreateRole))]
        public IActionResult CreateRole([FromBody] CreateRole role)
        {
            _roleService.CreateRole(role);
            return Success();
        }

        [HttpGet($"{nameof(GetRoleMenus)}/{{roleid}}")]
        public async Task< IActionResult> GetRoleMenus(int roleid)
        {
            var menusFuncs = await _roleMenuService.GetSysMenusFuncsByRoleIdAsync(roleid);

            var allMenus = _menuService.GetAll().ToList();
            List<RoleMenuViewModel> menuRoleList = new List<RoleMenuViewModel>();
            List<int> checkIds = new List<int>();
            for (int i = 0; i < allMenus.Count; i++)
            {
                RoleMenuViewModel r = new RoleMenuViewModel();
                r.MenuID = allMenus[i].MenuId;
                r.MenuName = allMenus[i].MenuName;
                r.RoleID = roleid;
                r.MenuParentId = allMenus[i].MenuParentId;
                if (menusFuncs.Count() > 0)
                {
                    var menu = menusFuncs.FirstOrDefault(a => { return a.MenuId == allMenus[i].MenuId; });
                    if (menu != null)
                    {
                        checkIds.Add(allMenus[i].MenuId);
                        r.Chekced = true;
                    }
                    else
                    {
                        r.Chekced = false;
                    }
                }
                else
                {
                    r.Chekced = false;
                }
                menuRoleList.Add(r);
            }

            var rst = GetRoleTreeNodes(allMenus);
            RoleTreeViewModel tree = new RoleTreeViewModel();
            tree.Nodes = rst;
            tree.ChedkedFuncs = checkIds;
            return Success(tree);

        }

        [WorkspacePermission(304)]
        [HttpPost(nameof(UpdateRoleMenus))]
        public async Task< IActionResult> UpdateRoleMenus([FromBody] RoleMenusUpdate update)
        {
            var rst = await _roleMenuService.UpdateRoleMenusFuncs(update.RoleId, update.MenuIds);
            if (rst)
            {
                return Success();
            }
            return Fail("更新权限失败", 500);
        }

        private List<RoleTreeNode> GetRoleTreeNodes(List<MenuEntity> menus)
        {
            var firstLeaveMenus = menus.Where(a => a.MenuParentId == 0).ToList();
            List<RoleTreeNode> roleTrees = new List<RoleTreeNode>();
            for (int i = 0; i < firstLeaveMenus.Count; i++)
            {
                if (firstLeaveMenus[i].MenuIcon == "")
                {
                    firstLeaveMenus[i].MenuIcon = "fa fa-folder-open";
                }

                RoleTreeNode node = new RoleTreeNode() { id = firstLeaveMenus[i].MenuId, label = firstLeaveMenus[i].MenuName, icon = firstLeaveMenus[i].MenuIcon, parentId = firstLeaveMenus[i].MenuParentId };
                GetRoleTreeNode(menus, node);
                roleTrees.Add(node);
            }
            return roleTrees;
        }
        private RoleTreeNode GetRoleTreeNode(List<MenuEntity> menus, RoleTreeNode node)
        {
            var subMenu = menus.FirstOrDefault(a => a.MenuParentId == node.id);

            if (subMenu != null)
            {
                if (subMenu.MenuIcon == "")
                {
                    subMenu.MenuIcon = "fa fa-folder-open";
                }
                if (node.children == null)
                {
                    node.children = new List<RoleTreeNode>();
                }
                var subnode = new RoleTreeNode() { id = subMenu.MenuId, label = subMenu.MenuName, icon = subMenu.MenuIcon, parentId = subMenu.MenuParentId };
                GetRoleTreeNode(menus, subnode);
                node.children.Add(subnode);
                menus.Remove(subMenu);
                GetRoleTreeNode(menus, node);
            }
            return node;
        }
        private List<RuoYiMenus> GetMenusForRuoyi(List<RuoYiMenus> list, IEnumerable<MenuEntity> sysMenus, int menuParentId = 0)
        {
            var childrenMenus = sysMenus.Where(item => item.MenuParentId == menuParentId).ToList();
            foreach (var item in childrenMenus)
            {
                var parentMenu = list.FirstOrDefault(v => v.MenuId == item.MenuParentId);
                if (parentMenu == null)
                {
                    var vm = new RuoYiMenus();
                    vm.MenuId = item.MenuId;
                    vm.Redirect = "noRedirect";
                    vm.Component = item.RuoyiComponent;
                    vm.Path = item.RuoyiPath;
                    vm.Name = item.RuoyiName;
                    vm.Meta = new MetaData()
                    {
                        Title = item.MenuName,
                        Icon = item.MenuIcon,
                        Link = null,
                        NoCache = false,
                    };
                    list.Add(vm);
                    GetMenusForRuoyi(list, sysMenus, item.MenuId);
                }
                else
                {
                    if (parentMenu.Children == null)
                    {
                        parentMenu.Children = new List<RuoYiMenus>();
                    }
                    var childMenu = new RuoYiMenus();
                    childMenu.MenuId = item.MenuId;
                    childMenu.Redirect = "noRedirect";
                    childMenu.Component = item.RuoyiComponent;
                    childMenu.Path = item.RuoyiPath;
                    childMenu.Name = item.RuoyiName;
                    childMenu.Meta = new MetaData()
                    {
                        Title = item.MenuName,
                        Icon = item.MenuIcon,
                        Link = null,
                        NoCache = false,
                    };
                    parentMenu.Children.Add(childMenu);
                    GetMenusForRuoyi(list, sysMenus, item.MenuId);
                }
            }

            return list;
        }
    }
}
