using Microsoft.EntityFrameworkCore;

using WorkspaceManagement.IRepository.Application;
using WorkspaceManagement.Models.Entities.Application;
using WorkspaceManagement.Models.QueryModel;
using WorkspaceManagement.Models.Views;

namespace WorkspaceManagement.SqlRepository.Application
{
    public class IncomeRepository : BaseRepository<IncomeEntity>, IIncomeRepository
    {
        public IncomeRepository(WorkspaceDbContext context) : base(context) { }

        public async Task<IEnumerable<IncomeView>> GetIncomesAsync(IncomeQuery query)
        {
            query.IncomeBeginTime = UtcTime.ToUtc(query.IncomeBeginTime);
            query.IncomeEndTime = UtcTime.ToUtc(query.IncomeEndTime);
            var dbContext = _context;
            {

                var queryable = dbContext.IncomeViews.AsQueryable();
                queryable = queryable.Where(item => item.IncomeTime >= query.IncomeBeginTime && item.IncomeTime <= query.IncomeEndTime);
                if (query.CompanyIds != null)
                {
                    queryable = queryable.Where(item => query.CompanyIds.Contains((int)item.CompanyId));
                }
                return await queryable.OrderByDescending(it => it.CreateTime).ToListAsync();


                //return await dbContext.IncomeViews.OrderByDescending(it=>it.CreateTime).Where(item => item.IncomeTime>=query.IncomeBeginTime && item.IncomeTime<= query.IncomeEndTime).ToListAsync();
            }
        }
    }
}