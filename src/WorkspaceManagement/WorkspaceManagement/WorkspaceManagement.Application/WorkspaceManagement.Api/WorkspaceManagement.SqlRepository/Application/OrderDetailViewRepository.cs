using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WorkspaceManagement.IRepository.Application;
using WorkspaceManagement.Models.QueryModel.Performance;
using WorkspaceManagement.Models.Views;

namespace WorkspaceManagement.SqlRepository.Application
{
    public class OrderDetailViewRepository : IOrderDetailViewRepository
    {
        private readonly WorkspaceDbContext _context;

        public OrderDetailViewRepository(WorkspaceDbContext context)
        {
            _context = context;
        }

        public  async  Task<IEnumerable<OrderDetailView>> GetDepartmentReport(DeptQuery query)
        {
            query.Start = UtcTime.ToUtc(query.Start);
            query.End = UtcTime.ToUtc(query.End);
            var dbContext = _context;
            {
                var orderQuery = dbContext.OrderDetailViews.Where(item => item.CreateTime >= query.Start && item.CreateTime <= query.End );
                if (query.OrderStatus != null)
                {
                    orderQuery = orderQuery.Where(item => item.OrderStatus == query.OrderStatus);
                }
                if (query.DepartmentId!=null && query.DepartmentId!=0)
                {
                    orderQuery = orderQuery.Where(item => item.DepartmentId == query.DepartmentId);
                }
                return await orderQuery.OrderByDescending(data => data.CreateTime).ToListAsync();
            }
        }

        public async Task<IEnumerable<OrderDetailView>> GetPartnerReport(PartnerQuery query,int companyId)
        {
            query.Start = UtcTime.ToUtc(query.Start);
            query.End = UtcTime.ToUtc(query.End);
            var dbContext = _context;
            {

                var queryable = dbContext.OrderDetailViews.AsQueryable();
                if (companyId>0)
                {
                    queryable = queryable.Where(item => item.CompanyId == companyId);
                }
                  queryable = queryable.Where(item => item.CreateTime >= query.Start && item.CreateTime <= query.End);
                if (!string.IsNullOrEmpty(query.PartnerName))
                {
                    queryable = queryable.Where(item => item.PartnerName.Contains(query.PartnerName));
                }
                if (query.OrderStatus != null)
                {
                    queryable = queryable.Where(item => item.OrderStatus == query.OrderStatus);
                }
                return await queryable.OrderByDescending(data => data.CreateTime).ToListAsync();
            }
        }
    }
}