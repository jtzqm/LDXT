using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WorkspaceManagement.Models.Entities.System;

namespace WorkspaceManagement.IRepository.System
{
    public interface IMenuRepository : IBaseRepository<MenuEntity>
    {
        /// <summary>
        /// 通过id获取菜单和权限
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
       Task< IEnumerable<MenuEntity>> GetSysMenusFuncsByIdsAsync(int[] ids);
    }
}
