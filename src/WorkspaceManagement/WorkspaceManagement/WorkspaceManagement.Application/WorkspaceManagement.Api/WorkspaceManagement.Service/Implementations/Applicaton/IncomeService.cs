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
    public class IncomeService : BaseService<IncomeEntity>, IIncomeService
    {
        private readonly IIncomeRepository _incomeRepository;
        private readonly IInOutTypeRepository _inOutTypeRepository;
        public IncomeService(IIncomeRepository incomeRepository, IInOutTypeRepository inOutTypeRepository):base(incomeRepository)
        {
            _incomeRepository = incomeRepository;
            _inOutTypeRepository = inOutTypeRepository;
        }

        public async Task<IEnumerable<IncomeView>> GetIncomesAsync(IncomeQuery query)
        {
          return await _incomeRepository.GetIncomesAsync(query); 
        }
    }
}
