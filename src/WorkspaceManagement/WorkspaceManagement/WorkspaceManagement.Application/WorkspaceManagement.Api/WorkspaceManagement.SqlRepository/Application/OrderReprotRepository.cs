using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using WorkspaceManagement.IRepository.Application;
using WorkspaceManagement.Models.Entities.Application;

namespace WorkspaceManagement.SqlRepository.Application
{
    public class OrderReprotRepository : BaseRepository<OrderReportEntity>, IRepository.Application.IOrderReprotRepository
    {
        public OrderReprotRepository(WorkspaceDbContext context) : base(context) { }

        public async Task<OrderReportEntity> GetOrderReproyByOrderIdUserIdAsync(Guid orderId, Guid userId)
        {
            var context = _context;
            {
                return await context.OrderReports.FirstOrDefaultAsync(item => item.OrderId == orderId && item.UserId == userId);
            }
        }

        public async Task<IEnumerable<OrderReportEntity>> GetOrderReproysAsync(Expression<Func<OrderReportEntity, bool>> expression)
        {
            var context = _context;
            {
                return await context.OrderReports.Where(expression).ToListAsync();
            }
        }

        
    }
}