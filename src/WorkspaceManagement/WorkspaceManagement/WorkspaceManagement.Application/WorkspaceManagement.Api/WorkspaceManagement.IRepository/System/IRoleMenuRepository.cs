using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WorkspaceManagement.Models.Entities.System;

namespace WorkspaceManagement.IRepository.System
{
    public interface IRoleMenuRepository : IBaseRepository<RoleMenuEntity>
    {
        Task<  IEnumerable<RoleMenuEntity>> GetSysMenusByRoleIdAsync(int roleId);

        Task<IEnumerable<RoleMenuEntity>> GetSysMenusFuncsByRoleIdAsync(int roleId);

        bool UpdateRoleMenusFuncs(int roleId, List<RoleMenuEntity> menuFuncs);
    }
}
