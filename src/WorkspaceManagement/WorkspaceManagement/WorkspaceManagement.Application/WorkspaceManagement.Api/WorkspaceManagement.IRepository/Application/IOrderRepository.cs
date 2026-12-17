using System.Linq.Expressions;
using WorkspaceManagement.Models;
using WorkspaceManagement.Models.Entities.Application;
using WorkspaceManagement.Models.Entities.System;
using WorkspaceManagement.Models.QueryModel.Performance;
using WorkspaceManagement.Models.QueryModel;
using WorkspaceManagement.Models.Views;

namespace WorkspaceManagement.IRepository.Application
{
    public interface IOrderRepository : IBaseRepository<OrderEntity>
    {
        Task<PageResult<OrderDto>> GetPageOrdersAsync(OrderQuery query);

        Task<bool> CreateOrder(OrderEntity order, OrderDetailEntity orderDetail, IEnumerable<UserOrderEntity> userOrders);

        Task<OrderDto> GetOrderViewAsync(Expression<Func<OrderDto,bool>> expression);
        Task<bool> UpdateOrderDetail(OrderDetailEntity orderDetail, IEnumerable<UserOrderEntity> userOrders);

        ///// <summary>
        ///// 部门报表
        ///// </summary>
        ///// <param name="query"></param>
        ///// <returns></returns>
        //Task<IEnumerable<OrderDetailView>> GetDepartmentReport(DeptQuery query);

        //Task<IEnumerable<OrderDetailView>> GetPartnerReport(PartnerQuery query);
    }
}
