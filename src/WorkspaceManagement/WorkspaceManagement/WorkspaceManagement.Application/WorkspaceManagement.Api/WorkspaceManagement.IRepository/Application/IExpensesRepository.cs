
using WorkspaceManagement.Models.Entities.Application;
using WorkspaceManagement.Models.QueryModel;
using WorkspaceManagement.Models.Views;

namespace WorkspaceManagement.IRepository.Application
{
    public interface IExpensesRepository : IBaseRepository<ExpensesEntity>
    {
        Task<IEnumerable<ExpensesView>> GetExpensesAsync(ExpensesQuery query);
    }
}
