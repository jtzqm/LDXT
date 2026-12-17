using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WorkspaceManagement.IRepository;
using WorkspaceManagement.IRepository.System;
using WorkspaceManagement.Models.Entities.System;

namespace WorkspaceManagement.SqlRepository.System
{
    public class RoleMenuRepository : BaseRepository<RoleMenuEntity>, IRoleMenuRepository
    {
        public RoleMenuRepository(WorkspaceDbContext context) : base(context) { }

       

        public async Task<IEnumerable<RoleMenuEntity>> GetSysMenusByRoleIdAsync(int roleId)
        {
            var dbContext = _context;
            {
                return await dbContext.RoleMenus.Where(item => item.RoleId == roleId && item.IsMenu==true).ToListAsync();
            }
        }

        public async Task<IEnumerable<RoleMenuEntity>> GetSysMenusFuncsByRoleIdAsync(int roleId)
        {
            var dbContext = _context;
            {
                return await dbContext.RoleMenus.Where(item => item.RoleId == roleId ).ToListAsync();
            }
        }

        public  bool UpdateRoleMenusFuncs(int roleId, List<RoleMenuEntity> menuFuncs)
        {
            var dbContext = _context;
            {
                var rolemenus =  dbContext.RoleMenus.Where(item => item.RoleId == roleId);
                dbContext.RoleMenus.RemoveRange(rolemenus);
                dbContext.RoleMenus.AddRange(menuFuncs);
                dbContext.SaveChanges();
                return true;
            }
        }
    }
}