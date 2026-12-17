using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WorkspaceManagement.Models;
using WorkspaceManagement.Models.Dtos;
using WorkspaceManagement.Models.Entities.System;
using WorkspaceManagement.Models.QueryModel;
using WorkspaceManagement.Models.Views;

namespace WorkspaceManagement.Service.Interfaces.System
{
    public interface IDepartmentService : IBaseService<DepartmentEntity>
    {
        Task<PageResult<DepartmentDto>> GetPageDepartmentsAsync(BaseQuery query);

        Task<IEnumerable<DepartmentUserDto>> GetDepartmentUserDtos(int companyId);

        Task<IEnumerable<DepartmentUserDto>> GetDepartmentManagers();
    }
}
