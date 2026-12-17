using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WorkspaceManagement.Models;
using WorkspaceManagement.Models.Entities.Application;
using WorkspaceManagement.Models.Entities.System;
using WorkspaceManagement.Models.QueryModel;

namespace WorkspaceManagement.IRepository.Application
{
    public interface IUserDetailRepository : IBaseRepository<UserDetailEntity>
    {
        Task< UserDetailEntity> GetUserDetail(Guid userId);

        Task<bool> DeleteUserDetail(Guid userId);
    }
}
