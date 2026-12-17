
using WorkspaceManagement.Models;
using WorkspaceManagement.Models.Entities.Application;
using WorkspaceManagement.Models.QueryModel;
using WorkspaceManagement.Models.Views;

namespace WorkspaceManagement.Service.Interfaces.Applicaton
{
    public interface ICompanyService : IBaseService<CompanyEntity>
    {
        Task<PageResult<CompanyEntity>> GetPageCompanysAsync(BaseQuery query);
    }
}
