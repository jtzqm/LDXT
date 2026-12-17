
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WorkspaceManagement.IRepository.System;
using WorkspaceManagement.Models.Entities.System;

namespace WorkspaceManagement.SqlRepository.System
{
    public class MenuRepository : BaseRepository<MenuEntity>, IMenuRepository
    {
        public MenuRepository(WorkspaceDbContext context) : base(context) { }

        public  async Task<IEnumerable<MenuEntity>> GetSysMenusFuncsByIdsAsync(int[] ids)
        {
            var dbContext = _context;
            {
                // 按 MenuId 升序返回，保证左侧导航与菜单树顺序稳定（与菜单配置顺序一致）
                return await dbContext.Menus.Where(item => ids.Contains(item.MenuId)).OrderBy(item => item.MenuId).ToListAsync();
            }
        }
      
    }
}