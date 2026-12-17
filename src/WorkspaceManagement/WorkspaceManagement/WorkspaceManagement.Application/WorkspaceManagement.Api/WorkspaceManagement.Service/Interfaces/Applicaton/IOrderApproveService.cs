using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WorkspaceManagement.Models.Dtos;
using WorkspaceManagement.Models;
using WorkspaceManagement.Models.Entities.Application;
using WorkspaceManagement.Models.QueryModel;
using WorkspaceManagement.Models.FrontModels;
using WorkspaceManagement.Models.Views;

namespace WorkspaceManagement.Service.Interfaces.Applicaton
{
    public interface IOrderApproveService:IBaseService<OrderReportApproveEntity>
    {
        /// <summary>
        /// 订单页面点击审批，查询列表用的接口
        /// </summary>
        /// <param name="orderId"></param>
        /// <returns></returns>
        Task<IEnumerable<OrderReportApproveDto>> GetOrderApprovesAsync(Guid orderId);

        Task<PageResult<OrderReportApproveDto>> GetPageAsync(ApproveQuery query);

        Task<OrderReportApproveDto> GetOrderReportApproveDtoById(int id);

        Task<AppreveReturnResult> SubmitApprove(OrderApproveResult approve);

        Task<IEnumerable<OrderApproveStatusDto>> GetOrderApproveStatuses(UserOrderReprot data);


        Task<bool> CancelApproveAsync(int approveId);


        Task    <IEnumerable<OrderReportApproveEntity>> GetOrderApprovesByIdsAsync(int[]  ids);

        /// <summary>
        /// 当前用户一键审批
        /// </summary>
        /// <param name="approveUserId"> 当前用户的id</param>
        /// <param name="result">审批意见</param>
        /// <returns></returns>
        Task<AppreveReturnResult> OneKeyAppreove(Guid approveUserId, OrderOneKeyApproveResult  result);


    }
    
}
