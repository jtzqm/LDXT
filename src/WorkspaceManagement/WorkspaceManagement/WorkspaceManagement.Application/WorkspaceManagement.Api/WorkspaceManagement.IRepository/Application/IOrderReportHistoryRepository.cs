using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using WorkspaceManagement.Models.Entities.Application;

namespace WorkspaceManagement.IRepository.Application
{
    [Obsolete("暂时不用",true)]
    public interface IOrderReportHistoryRepository : IBaseRepository<OrderReportHistoryEntity>
    {
        Task<IEnumerable<OrderReportHistoryEntity>> GetHistoryListAsync(Expression<Func<OrderReportHistoryEntity, bool>> expression);
        Task<OrderReportHistoryEntity> GetHistoryAsync(Expression<Func<OrderReportHistoryEntity, bool>> expression);
         
    }
}
