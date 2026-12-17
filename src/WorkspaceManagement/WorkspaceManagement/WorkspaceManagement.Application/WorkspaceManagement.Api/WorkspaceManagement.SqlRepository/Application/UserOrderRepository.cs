using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using WorkspaceManagement.IRepository.Application;
using WorkspaceManagement.Models;
using WorkspaceManagement.Models.Entities.Application;
using WorkspaceManagement.Models.Entities.System;
using WorkspaceManagement.Models.QueryModel;
using WorkspaceManagement.Models.Views;

namespace WorkspaceManagement.SqlRepository.Application
{
    public class UserOrderRepository : BaseRepository<UserOrderEntity>, IUserOrderRepository
    {
        public UserOrderRepository(WorkspaceDbContext context) : base(context) { }

        public async Task<UserOrderEntity> GetUserOrderEntityAsync(Expression<Func<UserOrderEntity, bool>> expression)
        {
            var context = _context;
            {
               return  await context.UserOrders.FirstOrDefaultAsync(expression);
            }
        }

        public async Task<PageResult<UserOrderDto>> GetUserOrdersPageAsync(UserOrderQuery query, int? companyId)
        {
            var context = _context;
            {
                query.Start = UtcTime.ToUtc(query.Start);
                query.End = UtcTime.EndOfDayToUtc(query.End);

                IQueryable<UserOrderDto> orderQuery = context.UserOrderViews.Where(u => u.Deleted == false && u.CreateTime >= query.Start && u.CreateTime <= query.End);
                if (companyId!=null && companyId!=0)
                {
                    orderQuery = orderQuery.Where(item => item.CompanyId == companyId);
                }
                if (query.UserId != null)
                {
                    orderQuery = orderQuery.Where(u => u.UserId == query.UserId);
                }
                if (!string.IsNullOrEmpty(query.OrderName))
                {
                    orderQuery = orderQuery.Where(a => a.OrderName.Contains(query.OrderName));
                }
                var cont = orderQuery.Count();
                var data = await orderQuery.OrderByDescending(item => item.CreateTime).Skip(query.PageSize * (query.PageNum - 1)).Take(query.PageSize).ToListAsync();
                var rst = new PageResult<UserOrderDto>();
                rst.Data = data;
                rst.DataTotal = cont;
                rst.PageNum = query.PageNum;
                rst.PageTotal = (int)Math.Ceiling(rst.DataTotal * 1.0 / query.PageSize * 1.0);
                return rst;
            }
        }

        public async Task<IEnumerable<UserOrderEntity>> GetUserOrdersByOrderIdAsync(OrderEntity order)
        {
            var context = _context;
            {
               return await context.UserOrders.Where(i => i.OrderId == order.Id).ToListAsync();
            }
        }

        public async Task<IEnumerable<UserOrderEntity>> GetUserOrdersByUserIdAsync(UserEntity user)
        {
            var context = _context;
            {
                return await context.UserOrders.Where(i => i.UserId == user.Id).ToListAsync();
            }
        }
    }
}