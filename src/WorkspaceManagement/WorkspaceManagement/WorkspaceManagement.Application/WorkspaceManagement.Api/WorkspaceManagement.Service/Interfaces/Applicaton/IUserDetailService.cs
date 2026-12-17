 
using WorkspaceManagement.Models.Entities.Application;

namespace WorkspaceManagement.Service.Interfaces.Applicaton
{
    public interface IUserDetailService : IBaseService<UserDetailEntity>
    {
        Task<UserDetailEntity> GetUserDetail(Guid userId);
        Task<bool> DeleteUserDetail(Guid userId);
    }
}
