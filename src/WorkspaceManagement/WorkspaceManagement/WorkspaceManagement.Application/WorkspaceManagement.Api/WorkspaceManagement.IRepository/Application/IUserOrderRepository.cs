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
    public interface IUserOrderRepository:IBaseRepository<UserOrderEntity>
    {
        Task<UserOrderEntity> GetUserOrderEntityAsync(Expression<Func<UserOrderEntity, bool>> expression);
        Task<IEnumerable<UserOrderEntity>> GetUserOrdersByUserIdAsync(UserEntity user);
        Task<IEnumerable<UserOrderEntity>> GetUserOrdersByOrderIdAsync(OrderEntity order);

        Task<PageResult<UserOrderDto>> GetUserOrdersPageAsync(UserOrderQuery query,int? companyId);
    }
}
