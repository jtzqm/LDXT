using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using System.Linq.Expressions;
using System.Net.Sockets;
using WorkspaceManagement.IRepository.System;
using WorkspaceManagement.Models;
using WorkspaceManagement.Models.Entities.System;
using WorkspaceManagement.Models.FrontModels;
using WorkspaceManagement.Models.QueryModel;

namespace WorkspaceManagement.SqlRepository.System
{
    public class UserRepository : BaseRepository<UserEntity> ,IUserRepository
    {
        private readonly WorkspaceDbContext dbContext;

        public UserRepository(WorkspaceDbContext context) : base(context)
        {
            dbContext = context;
        }

        public async Task<PageResult<UserEntity>> GetPageUsersAsync(UserQuery userQuery,int companyId)
        {
            IQueryable<UserEntity> userQueryable = dbContext.Users.Where(u => u.Deleted == false); 
            if (userQuery.RoleId != null)
            {
                userQueryable= userQueryable.Where(u => u.RoleId == userQuery.RoleId);
            }
            if (companyId != 0)
            {
                userQueryable = userQueryable.Where(u => u.CompanyId == companyId);
            }
            if (userQuery.DepartmentId != null)
            {
                userQueryable = userQueryable.Where(u => u.DepartmentId == userQuery.DepartmentId);
            }
            if ( !string .IsNullOrEmpty( userQuery.UserName))
            {
                userQueryable= userQueryable.Where(user => user.UserName.Contains(userQuery.UserName) || user.UserCode.Contains(userQuery.UserName) );
            }
            var cont=  userQueryable.Count();
            var data = await userQueryable.OrderBy(item => item.CreateTime).Skip(userQuery.PageSize * (userQuery.PageNum - 1)).Take(userQuery.PageSize).ToListAsync();
            var rst = new PageResult<UserEntity>();
            rst.Data = data;
            rst.DataTotal = cont;
            rst.PageNum = userQuery.PageNum;    
            rst.PageTotal= (int)Math.Ceiling(rst.DataTotal * 1.0 / userQuery.PageSize * 1.0);
            return rst;

        }

        public async Task<PageResult<UserEntity>> GetPageUsersStatusAsync(UserStatusQuery userQuery, int companyId)
        {
            IQueryable<UserEntity> userQueryable = dbContext.Users.Where(u => u.Deleted == false);
            if (userQuery.RoleId != null)
            {
                userQueryable = userQueryable.Where(u => u.RoleId == userQuery.RoleId);
            }
            if (companyId != 0)
            {
                userQueryable = userQueryable.Where(u => u.CompanyId == companyId);
            }
            if (userQuery.Status!=0)
            {
                userQueryable = userQueryable.Where(u => u.UserStatus == userQuery.Status);
            }
            if (userQuery.DepartmentId != null)
            {
                userQueryable = userQueryable.Where(u => u.DepartmentId == userQuery.DepartmentId);
            }
            if (!string.IsNullOrEmpty(userQuery.UserName))
            {
                userQueryable = userQueryable.Where(user => user.UserName.Contains(userQuery.UserName) || user.UserCode.Contains(userQuery.UserName));
            }
            var cont = userQueryable.Count();
            var data = await userQueryable.OrderBy(item => item.CreateTime).Skip(userQuery.PageSize * (userQuery.PageNum - 1)).Take(userQuery.PageSize).ToListAsync();
            var rst = new PageResult<UserEntity>();
            rst.Data = data;
            rst.DataTotal = cont;
            rst.PageNum = userQuery.PageNum;
            rst.PageTotal = (int)Math.Ceiling(rst.DataTotal * 1.0 / userQuery.PageSize * 1.0);
            return rst;
        }

        public async Task<UserEntity> GetUserByNamePasswordAsync(string userCode, string password)
        {
            return await dbContext.Users.FirstOrDefaultAsync(item => item.UserCode == userCode && item.Pwd == password && item.Deleted == false);
        }

        public Task<UserEntity> GetUserByUserCodeAsync(string userCode)
        {
             return dbContext.Users.FirstOrDefaultAsync(item => item.UserCode == userCode && item.Deleted==false);
        }

        public async Task<IEnumerable<UserEntity>> GetUsersAsync(Expression<Func<UserEntity, bool>> func)
        {
            {
                return await dbContext.Users.Where(func).ToListAsync();
            }
        }

        public  async Task<IEnumerable<UserEntity>> GetUsersByDeptIdAsync(int deptId)
        {
            if (deptId!=0)
            {
                var users = await dbContext.Users.Where(item => item.DepartmentId == deptId && item.Deleted == false).ToListAsync();
                return users;
            }
            else
            {
                var users = await dbContext.Users.Where(item => (item.DepartmentId == deptId || item.DepartmentId ==null) && item.Deleted == false).ToListAsync();
                return users;
            }
        
        }

        public async Task LockeOrUnLockUsers(Guid[] ids,bool locked)
        {
            var users = await dbContext.Users.Where(item =>  ids.Contains(item.Id) && item.Deleted == false).ToListAsync();
            foreach (var user in users)
            {
                user.Locked = locked; 
            }
            dbContext.SaveChanges();
        }

        public async Task<IEnumerable<UserEntity>> GetUsersByRoleIdAsync(int roleId)
        {
              var users= await dbContext.Users.Where(item => item.RoleId == roleId && item.Deleted==false).ToListAsync();
            return users;
        }

        public async Task IncrementTokenVersionAsync(Guid userId)
        {
            var user = await dbContext.Users.FirstOrDefaultAsync(item => item.Id == userId);
            if (user == null) return;
            user.TokenVersion += 1;
            await dbContext.SaveChangesAsync();
        }

        public async Task IncrementTokenVersionByRoleAsync(int roleId)
        {
            var users = await dbContext.Users.Where(item => item.RoleId == roleId && item.Deleted == false).ToListAsync();
            foreach (var user in users)
            {
                user.TokenVersion += 1;
            }
            await dbContext.SaveChangesAsync();
        }
        
        
    }
}