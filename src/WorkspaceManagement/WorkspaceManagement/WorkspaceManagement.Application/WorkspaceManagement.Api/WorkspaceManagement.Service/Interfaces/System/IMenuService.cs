using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WorkspaceManagement.Models.Entities.System;

namespace WorkspaceManagement.Service.Interfaces.System
{
    public interface IMenuService : IBaseService<MenuEntity>
    {
        Task< IEnumerable<MenuEntity> >GetSysMenusFuncsByIdsAsync(int[] ids);

       Task<  IEnumerable<MenuEntity>> GetSysMenusByRoleIdAsync(int roleId);
    }
}
