
using WorkspaceManagement.Models;
using WorkspaceManagement.Models.Entities.Application;
using WorkspaceManagement.Models.QueryModel;

namespace WorkspaceManagement.IRepository.Application
{
    public interface ICompanyRepository : IBaseRepository<CompanyEntity>
    {
        Task<PageResult<CompanyEntity>> GetPageCompanysAsync(BaseQuery query);
    }
}
