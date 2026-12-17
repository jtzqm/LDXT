using WorkspaceManagement.Models;
using WorkspaceManagement.Models.Dtos;
using WorkspaceManagement.Models.Entities.System;
using WorkspaceManagement.Models.FrontModels;
using WorkspaceManagement.Models.QueryModel;

namespace WorkspaceManagement.Service.Interfaces.System
{
    public interface IUserService:IBaseService<UserEntity>
    {
        Task<bool> LockOrUnLockUsers(Guid[] ids,bool locked);
        Task<bool> LogicalDeleteUser(Guid userId);

      

        Task<UserDto> GetUserDtoByUserCodeAsync(string userCode);
        Task<UserEntity> GetUserByNamePasswordAsync(string userCode, string password);

        /// <summary>
        /// 按工号读取用户实体（包含密码哈希），用于登录校验。
        /// </summary>
        Task<UserEntity> GetUserByUserCodeAsync(string userCode);

        /// <summary>
        /// 直接写入新的密码哈希（已哈希值），用于登录时的哈希升级与密码重置。
        /// </summary>
        Task<bool> ChangePasswordAsync(Guid userId, string newPasswordHash);
        Task<IEnumerable<UserEntity>> GetUsersByRoleIdAsync(int roleId);
        Task<PageResult<UserDto>> GetPageUsersAsync(UserQuery userQuery);

        Task<PageResult<UserDto>> GetPageUsersStatusAsync(UserStatusQuery userQuery);

        Task<UserEntity> UpdateUser(UpdateUser user);
        Task <IEnumerable<UserEntity>> GetUsersByDeptIdAsync(int deptId);
        bool ResetUserPassword(ResetPassword resetPassword);

        /// <summary>使指定用户的已签发令牌立即失效（登出、改密等场景）</summary>
        Task RevokeUserTokens(Guid userId);
    }
}
