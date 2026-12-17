
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using WorkspaceManagement.IRepository.System;
using WorkspaceManagement.Models;
using WorkspaceManagement.Models.Entities.System;
using WorkspaceManagement.Models.QueryModel;
using WorkspaceManagement.Models.Views;

namespace WorkspaceManagement.SqlRepository.System
{
    public class DepartmentRepository : BaseRepository<DepartmentEntity>, IDepartmentRepository
    {
        private readonly WorkspaceDbContext dbContext;

        public DepartmentRepository(WorkspaceDbContext context) : base(context)
        {
            dbContext = context;
        }

        public  async Task<IEnumerable<DepartmentEntity>> GetDepartments(Expression<Func<DepartmentEntity, bool>> func)
        {
            {
                return await dbContext.Departments.Where(func).ToListAsync();
            }
        }

        public async Task<PageResult<DepartmentDto>> GetPageDepartmentsAsync(BaseQuery query, int companyId)
        {

            //var departmentDtos = from dep in dbContext.Departments
            //                     join u in dbContext.Users on
            //                     dep.MangerUserId equals u.Id
            //                     select new DepartmentDto() { Id = dep.Id, DepartmentName = dep.DepartmentName, MangerUserId = dep.MangerUserId, MangerUserName = u.UserName, Remarks = dep.Remarks };
            var dataquery = dbContext.DepartmentViwes.AsQueryable();
            if (companyId!=0)
            {
                dataquery = dataquery.Where(item => item.CompanyId == companyId);
            }
              var cont = dataquery.Count();
            var data = await dataquery.OrderBy(item=>item.Id).Skip(query.PageSize * (query.PageNum - 1)).Take(query.PageSize).ToListAsync();

            var rst = new PageResult<DepartmentDto>();
            rst.Data = data;
            rst.DataTotal = cont;
            rst.PageNum = query.PageNum;
            rst.PageTotal = (int)Math.Ceiling(rst.DataTotal * 1.0 / query.PageSize * 1.0);
            return rst;
        }
    }
}