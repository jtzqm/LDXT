using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using WorkspaceManagement.IRepository.Application;
using WorkspaceManagement.Models;
using WorkspaceManagement.Models.Entities.Application;
using WorkspaceManagement.Models.QueryModel;
using WorkspaceManagement.Models.Views;

namespace WorkspaceManagement.SqlRepository.Application
{
    public class OrderApproveRepository : BaseRepository<OrderReportApproveEntity>, IOrderApproveRepository
    {
        public OrderApproveRepository(WorkspaceDbContext context) : base(context) { }

        public async Task<bool> DeleteByOrderReport(OrderReportEntity orderReport)
        {
            var context = _context;
            {
                var currentApprove = context.OrderReportApproves.Where(item => item.OrderReportId == orderReport.Id);
                context.OrderReportApproves.RemoveRange(currentApprove);
                await context.SaveChangesAsync();
                return true;
            }
        }

        public async Task<IEnumerable<OrderReportApproveEntity>> GetOrderApprovesByIdsAsync(int[] ids)
        {
            var context = _context;
            {
                var currentApprove = context.OrderReportApproves.Where(item =>ids.Contains(item.Id)).ToList();
                return currentApprove;
            }
        }

        public async Task<OrderReportApproveDto> GetOrderReportApproveDtoAsync(Expression<Func<OrderReportApproveDto, bool>> expression)
        {
            var context = _context;
            {
                var data = await context.OrderReportApproveViews.FirstOrDefaultAsync(expression);
                return data;
            }
        }

        public  async Task<IEnumerable<OrderReportApproveDto>> GetOrderReportApproveDtosAsync(Expression<Func<OrderReportApproveDto, bool>> expression)
        {
            var context = _context;
            {
                var data = await context.OrderReportApproveViews.Where(expression).ToListAsync();
                return data;
            }
        }

        public async Task<IEnumerable<OrderReportApproveEntity>> GetOrderReportApprovesAsync(Expression<Func<OrderReportApproveEntity, bool>> expression)
        {
            var context = _context;
            {
               var data=  await   context.OrderReportApproves.Where(expression).ToListAsync();
                return data;
            }
        }

        public async Task<PageResult<OrderReportApproveDto>> GetPageAsync(ApproveQuery query, int companyId)
        {
            var context = _context;
            {
                query.Start = UtcTime.ToUtc(query.Start);
                query.End = UtcTime.EndOfDayToUtc(query.End);

                int count = 0;
                IEnumerable<OrderReportApproveDto> data = null;
                var queryable = context.OrderReportApproveViews.Where(u => u.SubmitTime >= query.Start && u.SubmitTime <= query.End);
                if (companyId!=0)
                {
                    queryable = queryable.Where(item => item.CompanyId == companyId);
                }
                if (!string.IsNullOrEmpty(query.OrderName))
                {
                    queryable= queryable.Where(item => item.OrderName.Contains(query.OrderName));
                }
                if (query.Status!=null)
                {
                    queryable = queryable.Where(item => item.ApproveStatus == query.Status);
                }
                if (query.UserId != null)
                {
                    queryable = queryable.Where(item => item.ApproveUserId == query.UserId);
                }
                if (query.SubmitUserId != null)
                {
                    queryable = queryable.Where(item => item.ReportUserId == query.SubmitUserId);
                }
                count = queryable.Count();
                data = await queryable.OrderByDescending(item => item.SubmitTime).Skip(query.PageSize * (query.PageNum - 1)).Take(query.PageSize).ToListAsync();
                var rst = new PageResult<OrderReportApproveDto>();
                rst.Data = data;
                rst.DataTotal = count;
                rst.PageNum = query.PageNum;
                rst.PageTotal = (int)Math.Ceiling(rst.DataTotal * 1.0 / query.PageSize * 1.0);
                return rst;
            }
        }

        public async Task UpdateMany(IEnumerable<OrderReportApproveEntity> entitys)
        {
            var context = _context;
            {
                   context.OrderReportApproves.UpdateRange(entitys);
                   await context.SaveChangesAsync();
            }
        }
    }
}