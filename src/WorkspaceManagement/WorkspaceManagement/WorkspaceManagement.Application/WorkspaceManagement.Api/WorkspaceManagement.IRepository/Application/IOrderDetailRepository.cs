using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WorkspaceManagement.Models.Entities.Application;
using WorkspaceManagement.Models.QueryModel.Performance;
using WorkspaceManagement.Models.Views;

namespace WorkspaceManagement.IRepository.Application
{
    public interface IOrderDetailRepository:IBaseRepository<OrderDetailEntity>
    {
        Task<OrderDetailEntity> GetOrderDetailByOrderId(Guid orderId);

        /// <summary>
        /// 获取用户自己的订单明细
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        Task<IEnumerable<OrderDetailView>> GetUserOwnOrderDetails(OrderCreaterQuery query,int companyId );
    }
}
