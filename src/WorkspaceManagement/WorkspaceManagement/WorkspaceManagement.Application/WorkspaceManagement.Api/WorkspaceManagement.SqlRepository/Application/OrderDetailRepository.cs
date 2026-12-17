using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WorkspaceManagement.IRepository.Application;
using WorkspaceManagement.Models.Dtos;
using WorkspaceManagement.Models;
using WorkspaceManagement.Models.Entities.Application;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using Microsoft.EntityFrameworkCore;
using WorkspaceManagement.Models.Views;
using WorkspaceManagement.Models.QueryModel.Performance;

namespace WorkspaceManagement.SqlRepository.Application
{
    public class OrderDetailRepository : BaseRepository<OrderDetailEntity>, IOrderDetailRepository
    {
        public OrderDetailRepository(WorkspaceDbContext context) : base(context) { }

        public async Task<OrderDetailEntity> GetOrderDetailByOrderId(Guid orderId)
        {
            var dbContext = _context;
            {
                return await  dbContext.OrderDetails.FirstOrDefaultAsync(item => item.OrderId == orderId);
            }
        }

        public async  Task<IEnumerable<OrderDetailView>> GetUserOwnOrderDetails(OrderCreaterQuery query, int companyId)
        {
            query.Start = UtcTime.ToUtc(query.Start);
            query.End = UtcTime.ToUtc(query.End);
            var dbContext = _context;
            {
                var queryable = dbContext.OrderDetailViews.Where(item => item.CompanyId == companyId);
                queryable = queryable.Where(item => item.CreateTime >= query.Start && item.CreateTime <= query.End);
                if (query.UserId!=null && query.UserId!=Guid.Empty)
                {
                    queryable= queryable.Where(item => item.CreateUserId == query.UserId);
                }
                if (query.OrderStatus!=null && query.OrderStatus.Count()>0)
                {
                    queryable = queryable.Where(item => query.OrderStatus.Contains((OrderStatusEnum)item.OrderStatus));
                }
                return await queryable.ToListAsync();
            }
        }
    }
}