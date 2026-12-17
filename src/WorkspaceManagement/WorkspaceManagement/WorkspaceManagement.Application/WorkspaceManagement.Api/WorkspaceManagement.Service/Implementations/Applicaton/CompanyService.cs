using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WorkspaceManagement.IRepository;
using WorkspaceManagement.IRepository.Application;
using WorkspaceManagement.Models;
using WorkspaceManagement.Models.Entities.Application;
using WorkspaceManagement.Models.QueryModel;
using WorkspaceManagement.Service.Interfaces.Applicaton;

namespace WorkspaceManagement.Service.Implementations.Applicaton
{
    public class CompanyService : BaseService<CompanyEntity>, ICompanyService
    {
        private readonly ICompanyRepository _repository;
        public CompanyService(ICompanyRepository baserepository) : base(baserepository)
        {
            _repository = baserepository;
        }

        public async Task<PageResult<CompanyEntity>> GetPageCompanysAsync(BaseQuery query)
        {
            return await _repository.GetPageCompanysAsync(query);
        }
    }
}
