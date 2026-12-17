using Microsoft.AspNetCore.Mvc;
using WorkspaceManagement.Api.WorkspaceFilter;
using WorkspaceManagement.Models.Entities.Application;
using WorkspaceManagement.Models.FrontModels;
using WorkspaceManagement.Models.QueryModel;
using WorkspaceManagement.Service.Implementations.Applicaton;
using WorkspaceManagement.Service.Interfaces.Applicaton;

namespace WorkspaceManagement.Api.Controllers.Application
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrderApproveController : ApiBaseController
    {
        private readonly IOrderApproveService _orderApproveService;

        public OrderApproveController(IOrderApproveService orderApproveService)
        {
            _orderApproveService = orderApproveService;
        }

        /// <summary>
        /// 通过订单查询这个订单下面的报单需要审批的记录
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        [HttpGet($"{nameof(GetOrderApproveList)}/{{orderId}}")]
        public async Task<IActionResult> GetOrderApproveList(Guid orderId)
        {
            var datas = await _orderApproveService.GetOrderApprovesAsync(orderId);
            return Success(datas);
        }


        [HttpGet(nameof(GetUserApproveList))]
        public async Task<IActionResult> GetUserApproveList([FromQuery] ApproveQuery query)
        {
            var funcstr = User.Claims.FirstOrDefault(item => item.Type == "funcs").Value;
            var funcs = funcstr.Split(',');
            if (string.IsNullOrEmpty(funcs.FirstOrDefault(a => a.Equals("901"))))
            {
                var userIdstring = User.Claims.FirstOrDefault(item => item.Type == "userId").Value;
                query.UserId = Guid.Parse(userIdstring);
            }
            var data = await _orderApproveService.GetPageAsync(query);
            return Success(data);
        }

        [HttpPost(nameof(SubmitApprove))]
        public async Task<IActionResult> SubmitApprove([FromBody] OrderApproveResult data)
        {
            var userIdstring = User.Claims.FirstOrDefault(item => item.Type == "userId").Value;
            var userId = Guid.Parse(userIdstring);
            if (data.ApproveUserId != userId)
            {
                return Fail("无法修改他人数据");
            }

            var current = _orderApproveService.GetById(data.Id);
            if (current.ApproveStatus == ApproveStatusEnum.Canceled)
            {
                return Fail("已经被撤销的审批无法操作,等待员工重新报单后才能操作");
            }
            if (current.Rejected || current.Finished)
            {
                return Fail("已经完成或者拒绝过的审批,无需操作");
            }

            var rst = await _orderApproveService.SubmitApprove(data);
            if (rst.Success)
            {
                return Success(rst.Data);
            }
            return Fail(rst.Message);

        }

        /// <summary>
        /// 一键审批
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        [HttpPost(nameof(OneKeySubmitApprove))]
        public async Task<IActionResult> OneKeySubmitApprove([FromBody] OrderOneKeyApproveResult data)
        {
            if (data.ApproveStatus==0)
            {
                return Fail("请选择审批结果。");
            }
            var userIdstring = User.Claims.FirstOrDefault(item => item.Type == "userId").Value;
            var userId = Guid.Parse(userIdstring);

            var entitys = await _orderApproveService.GetOrderApprovesByIdsAsync(data.Ids);
            var counts = entitys.Count(item => item.ApproveUserId != userId);
            if (counts > 0)
            {
                return Fail("你选择的数据中,有需要其他用户审批的数据。无法替他人完事审批。");
            }


            if (entitys.FirstOrDefault(item => item.ApproveStatus == ApproveStatusEnum.Canceled) != null)
            {
                return Fail("你选择的数据中,存在被撤销的审批。当前无法无法操作,等待员工重新报单后才能操作");
            }
            if (entitys.FirstOrDefault(item => item.Rejected  || item.Finished) != null)
            {
                return Fail("你选择的数据中,存在已经完成或者拒绝过的审批,无需操作");
            }

            var rst = await _orderApproveService.OneKeyAppreove(userId, data);
            if (rst.Success)
            {
                return Success(rst.Data);
            }
            return Fail(rst.Message);

        }


        [HttpGet($"{nameof(GetOrderApprove)}/{{id}}")]
        public async Task<IActionResult> GetOrderApprove(int id)
        {
            var data =await _orderApproveService.GetOrderReportApproveDtoById(id);
            if (data != null)
            {
                return Success(data);
            }
            return Fail("未获取到数据");
        }

        [HttpGet($"{nameof(GetApproveStatus)}")]
        public async Task<IActionResult> GetApproveStatus([FromQuery] UserOrderReprot data)
        {
            var userIdstring = User.Claims.FirstOrDefault(item => item.Type == "userId").Value;
            var userId = Guid.Parse(userIdstring);
            if (userId != data.UserId)
            {
                return Fail("无法查看他人数据");
            }
            var result = await _orderApproveService.GetOrderApproveStatuses(data);
            return Success(result);
        }

        [WorkspacePermission(902)]
        [HttpGet($"{nameof(CancelApprove)}/{{id}}")]
        public async Task<IActionResult> CancelApprove(int id)
        {
            var current = _orderApproveService.GetById(id);
            if (current.ApproveStatus== ApproveStatusEnum.Canceled)
            {
                return Fail("已经被撤销的审批,无法重复撤销");
            }
            await _orderApproveService.CancelApproveAsync(id);
            return Success();
        }
    }
}
