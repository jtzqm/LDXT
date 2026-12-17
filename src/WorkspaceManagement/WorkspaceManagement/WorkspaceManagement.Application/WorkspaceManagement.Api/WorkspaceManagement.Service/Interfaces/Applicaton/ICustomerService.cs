
using WorkspaceManagement.Models;
using WorkspaceManagement.Models.Entities.Application;
using WorkspaceManagement.Models.QueryModel;
using WorkspaceManagement.Models.Views;

namespace WorkspaceManagement.Service.Interfaces.Applicaton
{
    public interface ICustomerService:IBaseService<CustomerEntity>
    {
        Task<CustomerEntity> GetCustomerByNameAsync(string customerName);
        Task<PageResult<CustomerDto>> GetPageCustomersAsync(CustomerQuery query);
    }
}
