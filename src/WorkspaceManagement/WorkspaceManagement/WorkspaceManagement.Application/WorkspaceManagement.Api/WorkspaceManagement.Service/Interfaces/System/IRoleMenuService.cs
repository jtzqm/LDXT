using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WorkspaceManagement.Models.Entities.System;

namespace WorkspaceManagement.Service.Interfaces.System
{
    public interface IRoleMenuService : IBaseService<RoleMenuEntity>
    {
        /// <summary>
        /// 只查询菜单
        /// </summary>
        /// <param name="roleId"></param>
        /// <returns></returns>
       Task< IEnumerable<RoleMenuEntity> > GetSysMenusByRoleIdAsync(int roleId);
        
        /// <summary>
        /// 查询菜单和功能(权限按钮)
        /// </summary>
        /// <param name="roleId"></param>
        /// <returns></returns>
        Task<IEnumerable<RoleMenuEntity>> GetSysMenusFuncsByRoleIdAsync(int roleId);

        Task<  bool> UpdateRoleMenusFuncs(int roleId, List<int> menuIds);
        Task<bool>  DeleteRoleMenusByRoleIdAsync(int roleId);
    }
}
