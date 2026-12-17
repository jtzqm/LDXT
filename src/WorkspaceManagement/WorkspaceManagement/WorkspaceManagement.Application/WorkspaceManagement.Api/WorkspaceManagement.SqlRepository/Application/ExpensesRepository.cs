using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WorkspaceManagement.IRepository.Application;
using WorkspaceManagement.Models.Entities.Application;
using WorkspaceManagement.Models.QueryModel;
using WorkspaceManagement.Models.Views;

namespace WorkspaceManagement.SqlRepository.Application
{
    public class ExpensesRepository : BaseRepository<ExpensesEntity>, IExpensesRepository
    {
        public ExpensesRepository(WorkspaceDbContext context) : base(context) { }

        public async Task<IEnumerable<ExpensesView>> GetExpensesAsync(ExpensesQuery query)
        {
            query.ExpensesBeginTime = UtcTime.ToUtc(query.ExpensesBeginTime);
            query.ExpensesEndTime = UtcTime.ToUtc(query.ExpensesEndTime);
            var dbContext = _context;
            {
                var queryable = dbContext.ExpensesViews.AsQueryable();
                queryable = queryable.Where(item => item.ExpensesTime >= query.ExpensesBeginTime && item.ExpensesTime <= query.ExpensesEndTime);
                if (query.CompanyIds!=null)
                {
                    queryable = queryable.Where(item => query.CompanyIds.Contains((int)item.CompanyId));
                }
              return await  queryable.OrderByDescending(it => it.CreateTime).ToListAsync();
               
                //return     await   dbContext.ExpensesViews.OrderByDescending(it => it.CreateTime).Where(item =>item.ExpensesTime>=query.ExpensesBeginTime&&item.ExpensesTime<=query.ExpensesEndTime &&   query.CompanyIds.Contains( (int)item.CompanyId)).ToListAsync();
            }
        }
    }
}