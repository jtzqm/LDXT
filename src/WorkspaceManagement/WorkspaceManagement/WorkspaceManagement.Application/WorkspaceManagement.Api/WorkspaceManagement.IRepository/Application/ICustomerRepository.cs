using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WorkspaceManagement.Models;
using WorkspaceManagement.Models.Entities.Application;
using WorkspaceManagement.Models.Entities.System;
using WorkspaceManagement.Models.QueryModel;
using WorkspaceManagement.Models.Views;

namespace WorkspaceManagement.IRepository.Application
{
    public interface ICustomerRepository:IBaseRepository<CustomerEntity>
    {
        Task<PageResult<CustomerDto>> GetPageCustomersAsync(CustomerQuery query,int companyId);

        Task<CustomerEntity> GetCustomerByNameAsync(string customerName);
    }
}
