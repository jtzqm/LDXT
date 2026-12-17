using WorkspaceManagement.IRepository.Application;
using WorkspaceManagement.IRepository.System;
using WorkspaceManagement.Models;
using WorkspaceManagement.Models.Entities.Application;
using WorkspaceManagement.Models.Entities.System;
using WorkspaceManagement.Models.FrontModels;
using WorkspaceManagement.Models.QueryModel;
using WorkspaceManagement.Models.Views;
using WorkspaceManagement.Service.Interfaces.Applicaton;

namespace WorkspaceManagement.Service.Implementations.Applicaton
{
    public class UserOrderService : BaseService<UserOrderEntity>, IUserOrderService
    {
 
        private readonly IUserOrderRepository _userOrderRepository;

        public UserOrderService(IUserOrderRepository baserepository) : base(baserepository)
        {
            _userOrderRepository = baserepository;
        }

        public async Task<PageResult<UserOrderDto>> GetUserOrdersPageAsync(UserOrderQuery query,int? companyId)
        {
             return await _userOrderRepository.GetUserOrdersPageAsync(query, companyId);
        }

        public async  Task<IEnumerable<UserOrderEntity>> GetUserOrdersByOrder(OrderEntity order)
        {
            return await _userOrderRepository.GetUserOrdersByOrderIdAsync(order);
        }

        public async  Task<IEnumerable<UserOrderEntity>> GetUserOrdersByUser(UserEntity user)
        {
           return await _userOrderRepository.GetUserOrdersByUserIdAsync(user);
        }
    }
}
