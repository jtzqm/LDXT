using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using WorkspaceManagement.Models;
using WorkspaceManagement.Models.Entities.Application;
using WorkspaceManagement.Models.Entities.System;
using WorkspaceManagement.Models.QueryModel;
using WorkspaceManagement.Models.Views;

namespace WorkspaceManagement.IRepository.Application
{
    public interface IOrderApproveRepository : IBaseRepository<OrderReportApproveEntity>
    {
        Task<IEnumerable<OrderReportApproveEntity>> GetOrderReportApprovesAsync(Expression<Func<OrderReportApproveEntity, bool>> expression);

        Task<IEnumerable<OrderReportApproveDto>> GetOrderReportApproveDtosAsync(Expression<Func<OrderReportApproveDto, bool>> expression);



        Task<OrderReportApproveDto> GetOrderReportApproveDtoAsync(Expression<Func<OrderReportApproveDto, bool>> expression);

        Task<bool> DeleteByOrderReport(OrderReportEntity orderReport);
        Task<PageResult<OrderReportApproveDto>> GetPageAsync(ApproveQuery query,int companyId);


        Task<IEnumerable<OrderReportApproveEntity>> GetOrderApprovesByIdsAsync(int[] ids);

        Task UpdateMany(IEnumerable<OrderReportApproveEntity> entitys);
    }
}
