using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using WorkspaceManagement.IRepository.Application;
using WorkspaceManagement.Models.Entities.Application;
using WorkspaceManagement.Models.QueryModel.Performance;
using WorkspaceManagement.Models.Views;

namespace WorkspaceManagement.SqlRepository.Application
{
    public class OrderReportViewRepository : BaseRepository<PersonalPerformanceView>, IOrderReportViewRepository
    {
        public OrderReportViewRepository(WorkspaceDbContext context) : base(context) { }

        public async Task<IEnumerable<PersonalPerformanceView>> GetPersonalReportAsync(PersonalQuery query)
        {
            query.Start = UtcTime.ToUtc(query.Start);
            query.End = UtcTime.ToUtc(query.End);
            var context = _context;
            {
                var views = context.OrderReportViews.Where(item => item.OrderCreateTime >= query.Start && item.OrderCreateTime <= query.End);

                if (query.ReportStatus!=null && query.ReportStatus.Count()>0)
                {
                    views = views.Where(item => query.ReportStatus.Contains( item.UserOrderStatus) );   
                }
                if (query.UserId!=null &&query.UserId!=Guid.Empty)
                {
                    views = views.Where(item =>item.ReportUserId==query.UserId);
                }
                return await views.OrderByDescending(item=>item.OrderCreateTime).ToListAsync();
            }
        }
    }
}