using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WorkspaceManagement.Models;
using WorkspaceManagement.Models.Dtos;
using WorkspaceManagement.Models.Entities.Application;
using WorkspaceManagement.Models.FrontModels;
using WorkspaceManagement.Models.QueryModel;
using WorkspaceManagement.Models.Views;

namespace WorkspaceManagement.Service.Interfaces.Applicaton
{
    public interface IOrderService :IBaseService<OrderEntity>
    {

        Task<OrderDetailDto?> OrderDetail(Guid     orderId);
        Task<PageResult<OrderDto>> GetPageOrdersAsync(OrderQuery query);

        Task<bool> AddOrder(CreateOrder order);

        Task<bool> UpdateOrderDetail(UpdateOrderDetail detail);
        
        bool LogicalDelete(Guid orderId);
    }
}
