using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WorkspaceManagement.IRepository.Application;
using WorkspaceManagement.Models.Entities.Application;
using WorkspaceManagement.Models.QueryModel;
using WorkspaceManagement.Models.Views;
using WorkspaceManagement.Service.Interfaces.Applicaton;

namespace WorkspaceManagement.Service.Implementations.Applicaton
{
    public class ExpensesService : BaseService<ExpensesEntity>, IExpensesService
    {
        private readonly IExpensesRepository _expensesRepository;
        private readonly IInOutTypeRepository _inOutTypeRepository;

        public ExpensesService(IExpensesRepository expensesRepository, IInOutTypeRepository inOutTypeRepository):base(expensesRepository)
        {
            _expensesRepository = expensesRepository;
            _inOutTypeRepository = inOutTypeRepository;
        }

        public async Task<IEnumerable<ExpensesView>> GetExpensesAsync(ExpensesQuery query)
        {
            return await _expensesRepository.GetExpensesAsync(query);
        }
    }
}
