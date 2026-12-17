using Microsoft.AspNetCore.Mvc;
using WorkspaceManagement.Api.Dtos;
using WorkspaceManagement.Models.Entities.System;
using WorkspaceManagement.Service.Interfaces.System;

namespace WorkspaceManagement.Api.Controllers.System
{
    [ApiController]
    [Route("api/[controller]")]
    public class SysMenusController :ApiBaseController 
    {
        private readonly IRoleMenuService _roleMenuService;
        private readonly IMenuService _menuService;
        private readonly IUserService _userService;
       public SysMenusController(IRoleMenuService roleMenuService, IMenuService menuService, IUserService userService)
        {
            _roleMenuService = roleMenuService;
            _menuService = menuService;
            _userService = userService;
        }
        [HttpGet(nameof(GetRouters))]
        public async Task<IActionResult> GetRouters()
        {
            var userCode = User.Identity.Name;
            var user =  await _userService.GetUserDtoByUserCodeAsync(userCode);
            var menus = await _menuService.GetSysMenusByRoleIdAsync(user.RoleId);
            List<RuoYiMenus> list = new List<RuoYiMenus>();
            GetMenusForRuoyi(list, menus, 0);
            return Success(list);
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
