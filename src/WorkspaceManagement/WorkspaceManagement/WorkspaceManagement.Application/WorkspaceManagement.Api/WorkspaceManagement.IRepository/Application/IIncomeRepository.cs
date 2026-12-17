
using WorkspaceManagement.Models.Entities.Application;
using WorkspaceManagement.Models.QueryModel;
using WorkspaceManagement.Models.Views;

namespace WorkspaceManagement.IRepository.Application
{
    public interface IIncomeRepository:IBaseRepository<IncomeEntity>
    {
        Task< IEnumerable<IncomeView>> GetIncomesAsync(IncomeQuery query);
    }
}
