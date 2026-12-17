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

namespace WorkspaceManagement.IRepository.Application
{
    public interface IOrderReprotRepository : IBaseRepository<OrderReportEntity>
    {
        Task<IEnumerable<OrderReportEntity>> GetOrderReproysAsync(Expression<Func<OrderReportEntity,bool>> expression) ;

        Task<OrderReportEntity> GetOrderReproyByOrderIdUserIdAsync(Guid orderId,Guid userId);
    }
}
