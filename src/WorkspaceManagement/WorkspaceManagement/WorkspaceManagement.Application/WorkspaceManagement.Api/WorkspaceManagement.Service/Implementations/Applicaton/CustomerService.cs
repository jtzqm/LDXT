using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WorkspaceManagement.IRepository.Application;
using WorkspaceManagement.Models;
using WorkspaceManagement.Models.Entities.Application;
using WorkspaceManagement.Models.QueryModel;
using WorkspaceManagement.Models.Views;
using WorkspaceManagement.Service.Interfaces.Applicaton;

namespace WorkspaceManagement.Service.Implementations.Applicaton
{
    public class CustomerService : BaseService<CustomerEntity>, ICustomerService
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly IHttpContextAccessor httpContextAccessor;

        public CustomerService(ICustomerRepository customerRepository, IHttpContextAccessor httpContextAccessor) : base(customerRepository)
        {
            _customerRepository = customerRepository;
            this.httpContextAccessor = httpContextAccessor;
        }

        public async Task<CustomerEntity> GetCustomerByNameAsync(string customerName)
        {
                  return await _customerRepository.GetCustomerByNameAsync(customerName);    
        }

        public async  Task<PageResult<CustomerDto>> GetPageCustomersAsync(CustomerQuery query)
        {
            if (query.PageNum<=0)
            {
                query.PageNum = 1;
            }
            if (query.PageSize<=0)
            {
                query.PageSize = 10;
            }
            if (httpContextAccessor.HttpContext.HasCompanyAllPermission())
            {
                return await _customerRepository.GetPageCustomersAsync(query, 0);
            }
            else
            {
                int companyId = httpContextAccessor.HttpContext.GetCompanyId();
                return await _customerRepository.GetPageCustomersAsync(query, companyId);
            }
             

         
        }
    }
}
