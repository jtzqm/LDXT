using System.Linq.Expressions;
using WorkspaceManagement.Models;
using WorkspaceManagement.Models.Entities.System;
using WorkspaceManagement.Models.QueryModel;
using WorkspaceManagement.Models.Views;

namespace WorkspaceManagement.IRepository.System
{
    public interface IDepartmentRepository : IBaseRepository<DepartmentEntity>
    {
        Task<IEnumerable<DepartmentEntity>> GetDepartments(Expression<Func<DepartmentEntity, bool>> func);
        Task<PageResult<DepartmentDto>> GetPageDepartmentsAsync(BaseQuery query,int companyId);
    }
}
