using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WorkspaceManagement.IRepository.Application;
using WorkspaceManagement.Models;
using WorkspaceManagement.Models.Dtos;
using WorkspaceManagement.Models.Entities.Application;
using WorkspaceManagement.Models.QueryModel;
using WorkspaceManagement.Models.Views;

namespace WorkspaceManagement.SqlRepository.Application
{
    public class CustomerRepository : BaseRepository<CustomerEntity>, ICustomerRepository
    {
        public CustomerRepository(WorkspaceDbContext context) : base(context) { }

        public async Task<CustomerEntity> GetCustomerByNameAsync(string customerName)
        {
            var dbContext = _context;
            {
                return await dbContext.Customers.FirstOrDefaultAsync(item => item.CustomerName == customerName);
            }
        }

        public async Task<PageResult<CustomerDto>> GetPageCustomersAsync(CustomerQuery query, int companyId)
        {
            var dbContext = _context;
            {

                int count = 0;
                IEnumerable<CustomerDto> data = null;
                var quaryable = dbContext.CustomersView.AsQueryable();
                if (companyId>0)
                {
                    quaryable= quaryable.Where(item => item.CompanyId == companyId);
                }
                if (string .IsNullOrEmpty( query.CustomerName))
                {
                    count= quaryable.Count();
                    data= await quaryable.OrderBy(item => item.Id).Skip(query.PageSize * (query.PageNum - 1)).Take(query.PageSize).ToListAsync();
                }
                else
                {
                    count = quaryable.Count( item=>item.CustomerName.Contains(query.CustomerName));
                    data= await quaryable.Where(item => item.CustomerName.Contains(query.CustomerName)).OrderBy(item => item.Id).Skip(query.PageSize * (query.PageNum - 1)).Take(query.PageSize).ToListAsync();
                }
                var rst = new PageResult<CustomerDto>();
                rst.Data = data;
                rst.DataTotal = count;
                rst.PageNum = query.PageNum;
                rst.PageTotal = (int)Math.Ceiling(rst.DataTotal * 1.0 / query.PageSize * 1.0);
                return rst;
            }
        }

       
    }
}