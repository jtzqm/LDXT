using Microsoft.AspNetCore.Mvc;
using WorkspaceManagement.Models.Entities.Application;
using WorkspaceManagement.Models.FrontModels;
using WorkspaceManagement.Models.QueryModel;
using WorkspaceManagement.Service.Implementations.Applicaton;
using WorkspaceManagement.Service.Interfaces.Applicaton;
using WorkspaceManagement.Service.Interfaces.System;

namespace WorkspaceManagement.Api.Controllers.Application
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrderController : ApiBaseController
    {
        private readonly IOrderService _orderService;
        private readonly IOrderDetailService _orderDetailService;
        private readonly IUserOrderService userOrderService;
        private readonly IOrderApproveService _orderApproveService;
        private readonly IUserService _userService;

        public OrderController(IOrderService orderService, IOrderDetailService orderDetailService, IUserOrderService userOrderService, IOrderApproveService orderApproveService, IUserService userService)
        {
            _orderService = orderService;
            _orderDetailService = orderDetailService;
            this.userOrderService = userOrderService;
            _orderApproveService = orderApproveService;
            _userService = userService;
        }
        [HttpGet(nameof(GetOrders))]
        public async Task<IActionResult> GetOrders([FromQuery] OrderQuery query)
        {
            var funcstr = User.Claims.FirstOrDefault(item => item.Type == "funcs").Value;
            var funcs = funcstr.Split(',');
            if (string.IsNullOrEmpty(funcs.FirstOrDefault(a => a.Equals("604"))))
            {
                query.DepartmentId = Convert.ToInt32(User.Claims.FirstOrDefault(item => item.Type == "departmentId").Value);
            }
            if (string.IsNullOrEmpty(funcs.FirstOrDefault(a => a.Equals("1904"))))
            {
                var userIdstring = User.Claims.FirstOrDefault(item => item.Type == "userId").Value;
                var userId = Guid.Parse(userIdstring);
                var users = _userService.GetById(userId);
                query.CompanyId= users.CompanyId;
            }
          

            var rst = await _orderService.GetPageOrdersAsync(query);
            return Success(rst);
        }

        [HttpPost(nameof(Add))]
        public async Task<IActionResult> Add([FromBody] CreateOrder createOrder)
        {
            var userIdstring = User.Claims.FirstOrDefault(item => item.Type == "userId").Value;
            var userId = Guid.Parse(userIdstring);
            createOrder.CreateUserId = userId;
            var department = await _orderService.AddOrder(createOrder);
            return Success(department);
        }

        [HttpPost(nameof(Delete))]
        public IActionResult Delete([FromBody] Guid[] ids)
        {
            foreach (var item in ids)
            {

                _orderService.LogicalDelete(item);
            }
            return Success();
        }

        [HttpPost(nameof(Update))]
        public async Task<IActionResult> Update([FromBody] OrderEntity data)
        {
            var e = _orderService.GetById(data.Id);
            if (e.LastModifyTag != data.LastModifyTag)
            {
                return Fail("当前数据已经被修改,请刷新后尝试");
            }
            if (e.OrderStatus == OrderStatusEnum.Finished)
            {
                return Fail("已完成的订单不允许修改");
            }


            data.NewTag();
            var department = _orderService.Update(data);
            return Success(department);
        }
        [HttpGet($"{nameof(GetOrder)}/{{id}}")]
        public async Task<IActionResult> GetOrder(Guid id)
        {
            var dep = _orderService.GetById(id);
            if (dep != null)
            {
                return Success(dep);
            }
            return Fail("未获取到数据");
        }

        [HttpGet($"{nameof(GetOrderDetail)}/{{id}}")]
        public async Task<IActionResult> GetOrderDetail(Guid id)
        {
            var datas = await _orderService.OrderDetail(id);
            if (datas == null)
            {
                return Fail("未获取到订单明细");
            }
            return Success(datas);
        }

        /// <summary>
        /// 这个接口可能被启用了
        /// </summary>
        /// <param name="orderDetail"></param>
        /// <returns></returns>
        [HttpPost(nameof(UpdateOrderDetail))]
        public async Task<IActionResult> UpdateOrderDetail(UpdateOrderDetail orderDetail)
        {
            var e = _orderService.GetById(orderDetail.OrderId);
            if (e.OrderStatus == OrderStatusEnum.Finished)
            {
                return Fail("已完成的订单不允许修改");
            }
            // 检查是否有重复的UserId
            var duplicateUserIds = orderDetail.OrderPostUsers
                .GroupBy(uo => uo.UserId)
                .Where(group => group.Count() > 1)
                .Select(group => group.Key)
                .ToList();
            if (duplicateUserIds.Any())
            {
                return Fail($"订单派发中存在重复的用户");
            }
            var rst = await _orderService.UpdateOrderDetail(orderDetail);
            if (rst)
            {
                return Success();
            }
            return Fail("订单详细更新失败");

        }


        [HttpPost(nameof(UpdateOrderAndDetail))]
        public async Task<IActionResult> UpdateOrderAndDetail(UpdateOrderAndDetail orderDetail)
        {
            var e = _orderService.GetById(orderDetail.Order.Id);
            if (e.LastModifyTag != orderDetail.Order.LastModifyTag)
            {
                return Fail("当前数据已经被修改,请刷新后尝试");
            }
            if (e.OrderStatus == OrderStatusEnum.Finished)
            {
                return Fail("已完成的订单不允许修改");
            }
            orderDetail.Order.NewTag();
            _orderService.Update(orderDetail.Order);
            // 检查是否有重复的UserId
            var duplicateUserIds = orderDetail.Detail.OrderPostUsers
                .GroupBy(uo => uo.UserId)
                .Where(group => group.Count() > 1)
                .Select(group => group.Key)
                .ToList();
            if (duplicateUserIds.Any())
            {
                return Fail($"订单派发中存在重复的用户");
            }
            var rst = await _orderService.UpdateOrderDetail(orderDetail.Detail);
            if (rst)
            {
                return Success();
            }
            return Fail("订单详细更新失败");

        }

        [HttpPost(nameof(FinishedOrder))]
        public async Task<IActionResult> FinishedOrder([FromBody] OrderEntity order)
        {
            var e = _orderService.GetById(order.Id);
            if (e.LastModifyTag != order.LastModifyTag)
            {
                return Fail("该订单已经被修改，请刷新后重试");
            }
            if (e.OrderStatus == OrderStatusEnum.Finished)
            {
                return Fail("已完成的订单不允许修改");
            }
            var userOrders = await userOrderService.GetUserOrdersByOrder(e);
            var approves = await _orderApproveService.GetOrderApprovesAsync(e.Id);
            if (userOrders.Count() > approves.Count() )
            {
                return Fail($"分配给{userOrders.Count()}个人,提交了{approves.Count()}个人,订单不能完成");
            }
            if (approves.Count(item => item.ApproveStatus == ApproveStatusEnum.Approved) < userOrders.Count())
            {
                return Fail($"分配给{userOrders.Count()}个人,目前{approves.Count(item => item.ApproveStatus == ApproveStatusEnum.Approved)}人完成,订单不能关闭");
            }
            e.OrderStatus = OrderStatusEnum.Finished;
            var rst = _orderService.Update(e);
            return Success(rst);
        }
    }
}
