
using WorkspaceManagement.Models;
using WorkspaceManagement.Models.Entities.Application;
using WorkspaceManagement.Models.QueryModel;
using WorkspaceManagement.Models.Views;

namespace WorkspaceManagement.Service.Interfaces.Applicaton
{
    public interface IIncomeService : IBaseService<IncomeEntity>
    {
        Task<IEnumerable<IncomeView>> GetIncomesAsync(IncomeQuery query);
    }
}
