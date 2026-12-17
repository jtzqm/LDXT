using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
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
    public class CompanyRepository : BaseRepository<CompanyEntity>, ICompanyRepository
    {
        public CompanyRepository(WorkspaceDbContext context) : base(context) { }

        public async Task<PageResult<CompanyEntity>> GetPageCompanysAsync(BaseQuery query)
        {
            var dbContext = _context;
            {
           
                var data = await dbContext.Companies.OrderBy(item => item.Id).Skip(query.PageSize * (query.PageNum - 1)).Take(query.PageSize).ToListAsync();
                var rst = new PageResult<CompanyEntity>();
                rst.Data = data;
                rst.DataTotal = dbContext.Companies.Count();
                rst.PageNum = query.PageNum;
                rst.PageTotal = (int)Math.Ceiling(rst.DataTotal * 1.0 / query.PageSize * 1.0);
                return rst;
            }
         
        }
    }
}