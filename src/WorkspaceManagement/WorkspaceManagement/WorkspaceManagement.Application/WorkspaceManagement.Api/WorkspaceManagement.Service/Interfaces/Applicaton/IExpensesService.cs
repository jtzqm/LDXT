
using WorkspaceManagement.Models.Entities.Application;
using WorkspaceManagement.Models.QueryModel;
using WorkspaceManagement.Models.Views;

namespace WorkspaceManagement.Service.Interfaces.Applicaton
{
    public interface IExpensesService : IBaseService<ExpensesEntity>
    {
        Task<IEnumerable<ExpensesView>> GetExpensesAsync(ExpensesQuery query);
    }
}
