using WorkspaceManagement.Models;
using WorkspaceManagement.Models.Entities.System;
using WorkspaceManagement.Models.FrontModels;
using WorkspaceManagement.Models.QueryModel;

namespace WorkspaceManagement.Service.Interfaces.System
{
    public interface IRoleService : IBaseService<RoleEntity>
    {
        Task<IEnumerable<RoleEntity>> GetByCompanyId(int companyId);
        bool CreateRole(CreateRole role);
    }
}
