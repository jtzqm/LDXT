using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WorkspaceManagement.Models;
using WorkspaceManagement.Models.Entities.Application;
using WorkspaceManagement.Models.Entities.System;
using WorkspaceManagement.Models.QueryModel;
using WorkspaceManagement.Models.Views;

namespace WorkspaceManagement.Service.Interfaces.Applicaton
{
    public interface IUserOrderService :IBaseService<UserOrderEntity>
    {
        Task<IEnumerable<UserOrderEntity>> GetUserOrdersByUser(UserEntity user);
        Task<IEnumerable<UserOrderEntity>> GetUserOrdersByOrder(OrderEntity order);
        Task<PageResult<UserOrderDto>> GetUserOrdersPageAsync(UserOrderQuery query, int? companyId);

    }
}
