using WorkspaceManagement.Common;
using WorkspaceManagement.IRepository.Application;
using WorkspaceManagement.IRepository.System;
using WorkspaceManagement.Models;
using WorkspaceManagement.Models.Dtos;
using WorkspaceManagement.Models.Entities.Application;
using WorkspaceManagement.Models.FrontModels;
using WorkspaceManagement.Models.QueryModel;
using WorkspaceManagement.Models.Views;
using WorkspaceManagement.Service.Interfaces.Applicaton;

namespace WorkspaceManagement.Service.Implementations.Applicaton
{
    public class OrderService : BaseService<OrderEntity>, IOrderService
    {
        private readonly IOrderRepository orderRepository;
        private readonly IOrderDetailRepository orderDetailRepository;
        private readonly IUserOrderRepository _userOrderRepository;
        private readonly IUserRepository _userRepository;
        private readonly IDepartmentRepository _departmentRepository;
        private readonly ICustomerRepository _customerRepository;
        private readonly IUserDetailRepository _userDetailRepository;
        public OrderService(IOrderRepository baserepository, IOrderDetailRepository orderDetailRepository, IUserOrderRepository userOrderRepository, IUserRepository userRepository, IDepartmentRepository departmentRepository, ICustomerRepository customerRepository, IUserDetailRepository userDetailRepository) : base(baserepository)
        {
            orderRepository = baserepository;
            this.orderDetailRepository = orderDetailRepository;
            _userOrderRepository = userOrderRepository;
            _userRepository = userRepository;
            _departmentRepository = departmentRepository;
            _customerRepository = customerRepository;
            _userDetailRepository = userDetailRepository;
        }

        public async Task<bool> AddOrder(CreateOrder orderCreate)
        {
            var e = new OrderEntity();
            e.Remarks = orderCreate.Remarks;
            e.OrderName = orderCreate.OrderName;
            e.Reminder = orderCreate.Reminder;
            e.CreateUserId= orderCreate.CreateUserId;
            if (orderCreate.CustomerName!=null)
            {
                CustomerEntity customer=   await _customerRepository.GetCustomerByNameAsync(orderCreate.CustomerName);
                if (customer!=null)
                {
                    e.CustomerId = customer.Id;
                    if (customer.PartnerId==null || customer.PartnerId==Guid.Empty)
                    {
                        customer.PartnerId = orderCreate.OrderSrc;
                        _customerRepository.Update(customer);
                    }
                  
                }
                else
                {
                    CustomerEntity newCustomer = new CustomerEntity()
                    {
                        Id = Guid.NewGuid(),
                        CustomerName = orderCreate.CustomerName,
                        PartnerId= orderCreate.OrderSrc
                    };
                    _customerRepository.Create(newCustomer);
                    e.CustomerId = newCustomer.Id;
                }
            }
            e.Deleted = false;
            e.NewTag();
            e.Id = Guid.NewGuid();
            e.CreateTime = DateTime.Now;
            e.DepartmentId=orderCreate.DepartmentId;
            e.OrderSrc= orderCreate.OrderSrc;
            e.CompanyId = orderCreate.CompanyId;
            if (string.IsNullOrEmpty( orderCreate.OrderNo))
            {
                e.OrderNo = DateTime.Now.ToString("yyyyMMddHHmmss");
            }
            else
            {
                e.OrderNo= orderCreate.OrderNo;
            }
            e.OrderStatus = OrderStatusEnum.UnFinish;
            OrderDetailEntity orderDetail = new OrderDetailEntity()
            {
                OrderId = e.Id,
                PayAmount = orderCreate.PayAmount,
                TotalAmount = orderCreate.TotalAmount,
            };
            List<UserOrderEntity> userOrders = new List<UserOrderEntity>();
            var now = DateTime.Now;
            if (orderCreate.OrderPostUsers!=null)
            {
                foreach (var item in orderCreate.OrderPostUsers)
                {
                    
                    userOrders.Add(new UserOrderEntity() {
                        UserId = item.UserId,
                        OrderId = e.Id, 
                        UserOrderStatus = ReportStatusEnum.Edit,
                        CreateTime= now,
                        Charges=item.Charges,
                        PerformancePercent=item.PerformancePercent,
                        //ActualCharges= item.Charges * item.PerformancePercent
                        ActualCharges = item.ActualCharges
                    });
                }
            }
            return await orderRepository.CreateOrder(e, orderDetail, userOrders);
        }

        public async Task<PageResult<OrderDto>> GetPageOrdersAsync(OrderQuery query)
        {
            return await orderRepository.GetPageOrdersAsync(query);
        }

        public  bool LogicalDelete(Guid orderId)
        {
            var e = this.GetById(orderId);
            e.Deleted = true;
             this.Update(e);
            return  true;
        }

        public async Task<OrderDetailDto?> OrderDetail(Guid orderId)
        {
            OrderDetailDto dto = new OrderDetailDto();
            var orderDetailInfo = await orderDetailRepository.GetOrderDetailByOrderId (orderId);
            if (orderDetailInfo == null)
            {
                // 订单明细不存在时返回 null，由 Controller 转成友好提示，避免空引用导致 500
                return null;
            }
            dto.Id = orderDetailInfo.Id;
            dto.OrderId = orderDetailInfo.OrderId;
          
            dto.PayAmount = orderDetailInfo.PayAmount;
            dto.TotalAmount = orderDetailInfo.TotalAmount;
            dto.OrderUsers = new List<DepartmentUserDto>();

            var orderUsers= await   _userOrderRepository.GetUserOrdersByOrderIdAsync(new OrderEntity() { Id = orderId });
            var safeOrderUsers = orderUsers ?? new List<UserOrderEntity>();
            dto.OrderPostUsers = safeOrderUsers;
            var userIds= safeOrderUsers.Select(x=> x.UserId).ToList();
            dto.OrderUserIds = userIds;
            var userEnritys = await _userRepository.GetUsersAsync(u => userIds.Contains(u.Id)) ?? new List<WorkspaceManagement.Models.Entities.System.UserEntity>();

            var deptIds = userEnritys.Select(x => x.DepartmentId).ToList();

            var departments = await _departmentRepository.GetDepartments(dpt => deptIds.Contains(dpt.Id)) ?? new List<WorkspaceManagement.Models.Entities.System.DepartmentEntity>();
            foreach (var d in departments)
            {
                var data = new DepartmentUserDto()
                {
                    DeptId = d.Id,
                    DeptName = d.DepartmentName,
                    Users = new List<DetpUser>()
                };
                var dptusers = userEnritys.Where(x => x.DepartmentId == d.Id).Select(a =>  new DetpUser() { UserId = a.Id, UserCode = a.UserCode, UserName = a.UserName });
                data.Users.AddRange(dptusers);
                dto.OrderUsers.Add(data);
            }
            var tempUsers = userEnritys.Where(u => u.DepartmentId == 0 || u.DepartmentId == null);
            if (tempUsers!=null && tempUsers.Count()>0)
            {
                var nodto = new DepartmentUserDto() { DeptId = 0, DeptName = "无部门人员清单", Users = new List<DetpUser>() };
                foreach (var u in tempUsers)
                {
                    nodto.Users.Add(new DetpUser() { UserCode = u.UserCode, UserId = u.Id, UserName = u.UserName });
                }
                dto.OrderUsers.Add(nodto);
            }
            return dto;
        }

        public async Task<bool> UpdateOrderDetail(UpdateOrderDetail detail)
        {
            var detailInfo=  await  orderDetailRepository.GetOrderDetailByOrderId(detail.OrderId);
            detailInfo.PayAmount = detail.PayAmount;
            detailInfo.TotalAmount = detail.TotalAmount;
           
            List<UserOrderEntity> userOrders = new List<UserOrderEntity>();
            var time = DateTime.Now;
            foreach (var item in detail.OrderPostUsers)
            {
                userOrders.Add(new UserOrderEntity() 
                {
                    OrderId = detail.OrderId, UserId = item.UserId, Charges=item.Charges, CreateTime=time 
                    ,ActualCharges=item.ActualCharges,PerformancePercent=item.PerformancePercent
                });
            }
            return await orderRepository.UpdateOrderDetail(detailInfo, userOrders);
        }
    }
}
