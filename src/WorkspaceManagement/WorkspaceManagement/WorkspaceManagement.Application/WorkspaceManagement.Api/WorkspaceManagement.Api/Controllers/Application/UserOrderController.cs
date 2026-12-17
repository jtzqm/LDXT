using Microsoft.AspNetCore.Mvc;
using WorkspaceManagement.Models.FrontModels;
using WorkspaceManagement.Models.QueryModel;
using WorkspaceManagement.Service.Implementations.Applicaton;
using WorkspaceManagement.Service.Implementations.System;
using WorkspaceManagement.Service.Interfaces.Applicaton;
using WorkspaceManagement.Service.Interfaces.System;

namespace WorkspaceManagement.Api.Controllers.Application
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserOrderController : ApiBaseController
    {
        private readonly IUserOrderService _userOrderService;
        private readonly IOrderReportService _orderReport;
        private readonly IUserService _userService;
        private readonly IRoleMenuService _roleMenuService;
        public UserOrderController(IUserOrderService userOrderService, IOrderReportService orderReport, IUserService userService, IRoleMenuService roleMenuService)
        {
            _userOrderService = userOrderService;
            _orderReport = orderReport;
            _userService = userService;
            _roleMenuService = roleMenuService;
        }

        /// <summary>
        /// 用户订单(页面上我的订单接口)
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        [HttpGet(nameof(GetUserOrders))]
        public async Task<IActionResult> GetUserOrders([FromQuery] UserOrderQuery query)
        {
            var funcstr = User.Claims.FirstOrDefault(item => item.Type == "funcs").Value;
            var funcs = funcstr.Split(',');
            var userIdstring = User.Claims.FirstOrDefault(item => item.Type == "userId").Value;
            if (string.IsNullOrEmpty(funcs.FirstOrDefault(a=>a.Equals("801"))))
            {
                query.UserId = Guid.Parse(userIdstring);
            }
            
            var userId = Guid.Parse(userIdstring);
            var users = _userService.GetById(userId);
            var userPermissions = await _roleMenuService.GetSysMenusFuncsByRoleIdAsync(users.RoleId);
            int ? companyId = null;
            if (userPermissions.FirstOrDefault(item => item.MenuId == 1904) != null)
            {
                companyId=null;
            }
            else
            {
                companyId = users.CompanyId;
            }
            var rst = await _userOrderService.GetUserOrdersPageAsync(query, companyId);
            return Success(rst);
        }

        [HttpGet($"{nameof(GetUserOrderReprotByOrderId)}")]
        public async Task<IActionResult> GetUserOrderReprotByOrderId([FromQuery]UserOrderReprot data)
        {
            var userIdstring = User.Claims.FirstOrDefault(item => item.Type == "userId").Value;
            var userId = Guid.Parse(userIdstring);
            var report =await _orderReport.GetOrderReproyByOrderIdUserIdAsync(data.OrderId, data.UserId);

            return Success(report);

        }
        [HttpPost(nameof(SaveReport))]
        public async Task<IActionResult> SaveReport([FromBody] CreateUpdateOrderReport data)
        {
            if (data.SubmitUserIds!=null && data.SubmitUserIds.Count()>1   )
            {
                return Fail("审批人只能选择一个");
            }

            var userIdstring = User.Claims.FirstOrDefault(item => item.Type == "userId").Value;
            var userId = Guid.Parse(userIdstring);
            if (userId!=data.UserId)
            {
                return Fail("无法修改他人订单");
            }
            if (data.Id!= null && data.Id != Guid.Empty)
            {
                var current=  _orderReport.GetById(data.Id);
                if (current.ReportStatus!= Models.Entities.Application.ReportStatusEnum.Edit && current.ReportStatus != Models.Entities.Application.ReportStatusEnum.Reject)
                {
                    return Fail("当前状态不能修改");
                }
            }
      

            var rst = await _orderReport.CreateUpdateOrderReportAsync(data, userId);
            if (rst == null)
            {
                return Fail("报工记录不存在或已被删除");
            }
            return Success(rst);
        }

        [HttpPost(nameof(SubmitReprot))]
        public async Task<IActionResult> SubmitReprot([FromBody]SubmitOrderReport data)
        {
            if (data.SubmitUserIds != null && data.SubmitUserIds.Count() > 1)
            {
                return Fail("审批人只能选择一个");
            }
            var userIdstring = User.Claims.FirstOrDefault(item => item.Type == "userId").Value;
            var userId = Guid.Parse(userIdstring);
            if (userId != data.UserId)
            {
                return Fail("无法修改他人订单");
            }
            if (data.Id != null  && data.Id !=Guid.Empty)
            { 
                 // a==edit || a==reject
                var current = _orderReport.GetById(data.Id);
                if (current.ReportStatus  != Models.Entities.Application.ReportStatusEnum.Edit && current.ReportStatus != Models.Entities.Application.ReportStatusEnum.Reject)
                {
                    return Fail("当前状态不可编辑");
                }
            }
            var rst = await _orderReport.SubmitReportAsync(data, data.UserId);
            if (rst == null)
            {
                return Fail("报工记录不存在或已被删除");
            }
            return Success(rst);
        }

        [HttpPost(nameof(DeleteAttachment))]
        public async Task<IActionResult> DeleteAttachment([FromBody]DeleteOrderAttachment data)
        {
            var userIdstring = User.Claims.FirstOrDefault(item => item.Type == "userId").Value;
            var userId = Guid.Parse(userIdstring);
            if (userId != data.UserId)
            {
                return Fail("权限不足,无法修改他人订单");
            }
            var current = _orderReport.GetById(data.OrderReportId);
            if (current.ReportStatus != Models.Entities.Application.ReportStatusEnum.Edit && current.ReportStatus != Models.Entities.Application.ReportStatusEnum.Reject)
            {
                return Fail("当前状态不能修改");
            }
            await _orderReport.DeleteAttachmentAsync(data);
            return Success();
        }


    }
}
