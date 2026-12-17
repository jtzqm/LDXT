using System.Linq.Expressions;
using WorkspaceManagement.Models;
using WorkspaceManagement.Models.Entities.System;
using WorkspaceManagement.Models.FrontModels;
using WorkspaceManagement.Models.QueryModel;

namespace WorkspaceManagement.IRepository.System
{
    public interface IUserRepository : IBaseRepository<UserEntity>
    {
        Task<IEnumerable<UserEntity>> GetUsersAsync(Expression<Func<UserEntity,bool >> func);
        Task<UserEntity> GetUserByUserCodeAsync(string userCode);
        Task<UserEntity> GetUserByNamePasswordAsync(string userCode, string password);
        Task<IEnumerable<UserEntity>> GetUsersByRoleIdAsync(int roleId);
        Task<IEnumerable<UserEntity>> GetUsersByDeptIdAsync(int deptId);
        Task<PageResult<UserEntity>> GetPageUsersAsync(UserQuery userQuery, int companyId);
        Task<PageResult<UserEntity>> GetPageUsersStatusAsync(UserStatusQuery query, int companyId);

        Task LockeOrUnLockUsers(Guid[] ids,bool locked  );

        /// <summary>自增指定用户的令牌版本，使其已签发的 JWT 立即失效</summary>
        Task IncrementTokenVersionAsync(Guid userId);

        /// <summary>自增某角色下全部用户的令牌版本（角色权限变更后强制重新登录）</summary>
        Task IncrementTokenVersionByRoleAsync(int roleId);
    }
}
