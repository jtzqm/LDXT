using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WorkspaceManagement.IRepository;
using WorkspaceManagement.IRepository.System;
using WorkspaceManagement.Models.Entities.System;
using WorkspaceManagement.Service.Interfaces.System;

namespace WorkspaceManagement.Service.Implementations.System
{
    public class MenuService : BaseService<MenuEntity>, IMenuService
    {
        private readonly IMenuRepository _menuRepository;
        private readonly IRoleMenuRepository _roleMenuRepository;
        public MenuService(IMenuRepository baserepository, IRoleMenuRepository roleMenu) : base(baserepository)
        {
            _menuRepository = baserepository;
            this._roleMenuRepository = roleMenu;
        }

        public async Task<IEnumerable<MenuEntity>> GetSysMenusFuncsByIdsAsync(int[] ids)
        {
            return await _menuRepository.GetSysMenusFuncsByIdsAsync(ids);
        }

        public async Task<IEnumerable<MenuEntity>> GetSysMenusByRoleIdAsync(int roleId)
        {
            var roleMenus = await _roleMenuRepository.GetSysMenusByRoleIdAsync(roleId);
            return await _menuRepository.GetSysMenusFuncsByIdsAsync(roleMenus.Select(a=>a.MenuId).ToArray());
        }
    }
}
