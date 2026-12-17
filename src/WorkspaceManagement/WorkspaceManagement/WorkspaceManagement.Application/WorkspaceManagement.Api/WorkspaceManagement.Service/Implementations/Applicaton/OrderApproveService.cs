using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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
    public class OrderApproveService : BaseService<OrderReportApproveEntity>, IOrderApproveService
    {
        private readonly IHttpContextAccessor httpContextAccessor;
        private readonly IOrderApproveRepository _orderApproveRepository;
        private readonly IFilesRepository _filesRepository;
        private readonly IOrderReprotRepository _orderReportRepository ;
        private  readonly IUserOrderRepository _userOrderRepository ;

        private readonly IOrderRepository _orderRepository ;

        private readonly IUserRepository _userRepository;
        private readonly IOrderDetailRepository _orderDetailRepository;

        public OrderApproveService(IOrderApproveRepository orderApproveRepository, IFilesRepository filesRepository, IOrderReprotRepository orderReportRepository, IUserOrderRepository userOrderRepository, IUserRepository userRepository, IOrderRepository orderRepository, IOrderDetailRepository orderDetailRepository, IHttpContextAccessor httpContextAccessor) : base(orderApproveRepository)
        {
            _orderApproveRepository = orderApproveRepository;
            _filesRepository = filesRepository;
            _orderReportRepository = orderReportRepository;
            _userOrderRepository = userOrderRepository;
            _userRepository = userRepository;
            _orderRepository = orderRepository;
            _orderDetailRepository = orderDetailRepository;
            this.httpContextAccessor = httpContextAccessor;
        }

        public async  Task<AppreveReturnResult> SubmitApprove(OrderApproveResult approve)
        {

            var entity = this.GetById(approve.Id);
            if (entity == null)
            {
                return new AppreveReturnResult() { Data = null, Message = "审批记录不存在", Success = false };
            }
            var report = _orderReportRepository.GetById(entity.OrderReportId);
            if (report == null)
            {
                return new AppreveReturnResult() { Data = entity, Message = "关联的报工记录不存在", Success = false };
            }
            if (report.ReportStatus == ReportStatusEnum.Approved )
            {
                return new AppreveReturnResult() { Data = entity, Message = "已经完成报工的订单不能修改", Success = false };
            }
            if (entity.Rejected)
            {
                return new AppreveReturnResult() { Data = entity, Message = "已经拒绝过的订单无法修改", Success = false };
            }

            if (approve.ApproveStatus== AdminOperateStatus.Reject)
            {
                 var data= await  this.Rejecct(approve);
                 return new AppreveReturnResult() { Data = data, Message = "操作成功", Success = true };
            }
            else
            {
                var data= await this.Approve(approve);
                return new AppreveReturnResult() { Data = data, Message = "操作成功", Success = true };
            }
        }

        public async Task<OrderReportApproveDto> GetOrderReportApproveDtoById(int id)
        {
            var data = await _orderApproveRepository.GetOrderReportApproveDtoAsync(item => item.Id == id);
            if (data!=null)
            {
                var report=  _orderReportRepository.GetById(data.OrderReportId);
                if (report != null)
                {
                    var orderView = await _orderRepository.GetOrderViewAsync(v => v.Id == report.OrderId);
                    if (orderView != null)
                    {
                        data.CustomerName = orderView.CustomerName;
                    }
                    var orderDetail= await _orderDetailRepository.GetOrderDetailByOrderId(report.OrderId);
                    if (orderDetail != null)
                    {
                        data.OrderTotalAmount=orderDetail.TotalAmount;
                    }
                }
                if (!string.IsNullOrEmpty(data.AttachmentFileIds))
                {
                    var fileIds = data.AttachmentFileIds.Split(',');
                    var files = await _filesRepository.GetFilesAsync(f => fileIds.Contains(f.Id));
                    data.Attachments = files.ToList();
                }
            }
            return data;
        }

        public async Task<PageResult<OrderReportApproveDto>> GetPageAsync(ApproveQuery query)
        {
            int companyId = 0;
            if (!httpContextAccessor.HttpContext.HasCompanyAllPermission())
            {
                companyId = httpContextAccessor.HttpContext.GetCompanyId();
            }

            var result = await _orderApproveRepository.GetPageAsync(query,companyId);
            foreach (var item in result.Data)
            {
                if (!string.IsNullOrEmpty(item.AttachmentFileIds))
                {
                    var fileIds = item.AttachmentFileIds.Split(',');
                    var files=  await _filesRepository.GetFilesAsync(f => fileIds.Contains(f.Id));
                    item.Attachments = files.ToList();
                }
            }
            return result;
        }

        private async Task<OrderReportApproveEntity> Rejecct(OrderApproveResult approve)
        {
            var entity = _orderApproveRepository .GetById(approve.Id);
            entity.ApproveStatus = ApproveStatusEnum.Reject;
            entity.Suggestion = approve.Suggestion;
            entity.FinishedTime = DateTime.Now;
            entity.Finished = true;
            entity.Rejected = true;

            var approveList = await _orderApproveRepository.GetOrderReportApprovesAsync(item => item.OrderReportId == entity.OrderReportId && item.Rejected == false);

            foreach (var item in approveList)
            {
                var user=   _userRepository.GetById(entity.ApproveUserId);
                var operatorName = user == null ? "系统" : user.UserName;
                item.SysRemarks = $"该订单已经被{operatorName}拒绝,理由:{entity.Suggestion}。无需再次审批";
                item.Rejected = true;
                item.Finished = true;
                _orderApproveRepository.Update(item);
            }

            _orderApproveRepository.Update(entity);

            var report = _orderReportRepository.GetById(entity.OrderReportId);
            report.ReportStatus = ReportStatusEnum.Reject;
            _orderReportRepository.Update(report);

            var userOrder = await _userOrderRepository.GetUserOrderEntityAsync(o => o.OrderId == report.OrderId && o.UserId == report.UserId);
            if (userOrder != null)
            {
                userOrder.UserOrderStatus = report.ReportStatus;
                _userOrderRepository.Update(userOrder);
            }

            return await Task.FromResult(entity);
        }

        private async Task<OrderReportApproveEntity> Approve(OrderApproveResult approve)
        {
            var entity = _orderApproveRepository.GetById(approve.Id);
            entity.ApproveStatus = ApproveStatusEnum.Approved;
            entity.Suggestion = approve.Suggestion;
            entity.FinishedTime = DateTime.Now;
            entity.Finished = true;
            //var approveList = await _orderApproveRepository.GetOrderReportApprovesAsync(item => item.OrderReportId == entity.OrderReportId && item.Rejected==false);
            //int approveCount = approveList.Count();
            //var report = _orderReportRepository.GetById(entity.OrderReportId);
            //if (approveList!=null  && approveList.Count()>1)
            //{
            //    report.ReportStatus = ReportStatusEnum.Approving;
            //}
            //else
            //{
            //    report.ReportStatus = ReportStatusEnum.Approved;
            //}

            //审批完成
            //if (approveCount== approveList.Count(a=>a.ApproveStatus== ApproveStatusEnum.Approved))
            //{
            //    report.ReportStatus = ReportStatusEnum.Approved;
            //}
            //var userOrder = await _userOrderRepository.GetUserOrderEntityAsync(o => o.OrderId == report.OrderId && o.UserId == report.UserId);
            //userOrder.UserOrderStatus = report.ReportStatus;
            //_userOrderRepository.Update(userOrder);
            _orderApproveRepository.Update(entity);
            //_orderReportRepository.Update(report);

            await UpdateOrderStatus(entity.OrderReportId);

            return await Task.FromResult(entity);
        }


        private async Task<bool> UpdateOrderStatus(Guid reportId)
        {
            var approveList = await _orderApproveRepository.GetOrderReportApprovesAsync(item => item.OrderReportId == reportId );
            if (approveList == null)
            {
                return false;
            }
            var report = _orderReportRepository.GetById(reportId);
            if (report == null)
            {
                return false;
            }
            int approveCount = approveList.Count();
            if (approveList.Count(item=>item.ApproveStatus== ApproveStatusEnum.Reject) > 0)
            {
                //被拒绝
                report.ReportStatus = ReportStatusEnum.Reject;
            }
            if (approveList != null && approveList.Count() > 1)
            {
                //审批中
                report.ReportStatus = ReportStatusEnum.Approving;
            }

            //审批完成
            if (approveCount == approveList.Count(a => a.ApproveStatus == ApproveStatusEnum.Approved))
            {
                report.ReportStatus = ReportStatusEnum.Approved;
            }
             _orderReportRepository.Update(report);//更新用户报单表状态

             var userOrderItem=    await _userOrderRepository.GetUserOrderEntityAsync(item => item.OrderId == report.OrderId && item.UserId == report.UserId);
            if (userOrderItem != null)
            {
                userOrderItem.UserOrderStatus = report.ReportStatus;
                _userOrderRepository.Update(userOrderItem);
            }

            //订单派发的 用户
            var orderUsers = await _userOrderRepository.GetUserOrdersByOrderIdAsync(new OrderEntity() { Id = report.OrderId }) ?? new List<WorkspaceManagement.Models.Entities.Application.UserOrderEntity>();
            int orderUsersCount = orderUsers.Count();
            //订单完成
            if (orderUsersCount > 0 && orderUsersCount == orderUsers.Count(item => item.UserOrderStatus == ReportStatusEnum.Approved))
            {
                var order = _orderRepository.GetById(report.OrderId);
                if (order != null)
                {
                    order.OrderStatus = OrderStatusEnum.Finished;
                    _orderRepository.Update(order);
                }
            }
            return true;
        }

        public async Task<IEnumerable<OrderApproveStatusDto>> GetOrderApproveStatuses(UserOrderReprot data)
        {
            List<OrderApproveStatusDto> result = new List<OrderApproveStatusDto>();
            var report = await _orderReportRepository.GetOrderReproyByOrderIdUserIdAsync(data.OrderId, data.UserId);
            if (report==null)
            {
                return null;
            }
            var approves = (await _orderApproveRepository.GetOrderReportApproveDtosAsync(item => item.OrderReportId == report.Id)).OrderByDescending(a=>a.Finished).ThenBy(a=>a.FinishedTime);
          

            result.Add(new OrderApproveStatusDto() { Content = "提交审批", CreateTime = report.CreateTime });
            foreach (var a in approves)
            {
                string content = "";
                if (a.ApproveStatus == ApproveStatusEnum.Approved )
                {
                    content = $"{a.ApproveUserName}已通过";
                    result.Add(new OrderApproveStatusDto() { Content = content, CreateTime = a.FinishedTime });
                }
                else if(a.ApproveStatus == ApproveStatusEnum.Waiting)
                {
                    content = $"等待{a.ApproveUserName}审批";
                    result.Add(new OrderApproveStatusDto() { Content = content, CreateTime = null });
                }
                else if ( a.ApproveStatus == ApproveStatusEnum.Reject)
                {
                    content = $"{a.ApproveUserName}已拒绝,理由：{a.Suggestion}";
                    result.Add(new OrderApproveStatusDto() { Content = content, CreateTime = a.FinishedTime });
                }
                else if (a.ApproveStatus == ApproveStatusEnum.Canceled)
                {
                    content = $"{a.ApproveUserName}已撤销了你的审批,请重新提交你的订单";
                    result.Add(new OrderApproveStatusDto() { Content = content, CreateTime = a.FinishedTime });
                }
            }

            return result;
        }

        public async Task<IEnumerable<OrderReportApproveDto>> GetOrderApprovesAsync(Guid orderId)
        {
             var reports = await _orderReportRepository.GetOrderReproysAsync(item => item.OrderId == orderId);
             var reportIds = reports.Select(i => i.Id).ToList();
             return  await _orderApproveRepository.GetOrderReportApproveDtosAsync(item=> reportIds.Contains( item.OrderReportId));
        }

        public async Task<bool> CancelApproveAsync(int approveId)
        {
            //审批表修改
            var approve = _orderApproveRepository.GetById(approveId);
            if (approve == null)
            {
                return false;
            }
            approve.ApproveStatus = ApproveStatusEnum.Canceled;
            _orderApproveRepository.Update(approve);

            //员工报单设置成编辑中
            var report=_orderReportRepository.GetById(approve.OrderReportId);
            if (report == null)
            {
                return false;
            }
            report.ReportStatus= ReportStatusEnum.Reject;
            _orderReportRepository.Update(report);

            //员工订单设置成编辑中
            var userOrder =await _userOrderRepository.GetUserOrderEntityAsync(item => item.OrderId == report.OrderId && item.UserId == report.UserId);
            if (userOrder != null)
            {
                userOrder.UserOrderStatus = ReportStatusEnum.Reject;
                _userOrderRepository.Update(userOrder);
            }

            //订单状态如果完成状态 改完未完成
            var order = _orderRepository.GetById(report.OrderId);
            if (order != null && order.OrderStatus== OrderStatusEnum.Finished)
            {
                order.OrderStatus = OrderStatusEnum.UnFinish;
                _orderRepository.Update(order);
            }
            return true;
        }

        public async Task<IEnumerable<OrderReportApproveEntity>> GetOrderApprovesByIdsAsync(int[] ids)
        {
            return await _orderApproveRepository.GetOrderApprovesByIdsAsync(ids);
        }

        public async  Task<AppreveReturnResult> OneKeyAppreove(Guid approveUserId, OrderOneKeyApproveResult result)
        {
            var entitys =await this.GetOrderApprovesByIdsAsync(result.Ids);
          
             var reportEntitys =await _orderReportRepository.GetOrderReproysAsync( item => entitys.Select(item => item.OrderReportId).Contains(item.Id));
            var reported = reportEntitys.FirstOrDefault(item => item.ReportStatus == ReportStatusEnum.Approved);
            if (reported != null)
            {
                return new AppreveReturnResult() { Data = entitys.FirstOrDefault(a=>a.OrderReportId == reported.Id), Message = "已经完成报工的订单不能修改", Success = false };
            }
             var rejectedEntity = entitys.FirstOrDefault(item => item.Rejected);
            if (rejectedEntity!=null)
            {
                return new AppreveReturnResult() { Data = rejectedEntity, Message = "已经拒绝过的订单无法修改", Success = false };
            }

            if (result.ApproveStatus == AdminOperateStatus.Reject)
            {
                 await this.RejecctMany(approveUserId, result, entitys);
                return new AppreveReturnResult() { Data = null, Message = "操作成功", Success = true };
            }
            else
            {
                 await this.ApproveMany(approveUserId, result, entitys);
                return new AppreveReturnResult() { Data = null, Message = "操作成功", Success = true };
            }


        }

        private async Task RejecctMany(Guid approveUserId, OrderOneKeyApproveResult result, IEnumerable<OrderReportApproveEntity> entitys)
        {
            var user = _userRepository.GetById(approveUserId);
            var operatorName = user == null ? "系统" : user.UserName;
            foreach (var entity in entitys)
            {
                entity.ApproveStatus = ApproveStatusEnum.Reject;
                entity.Suggestion = result.Suggestion;
                entity.FinishedTime = DateTime.Now;
                entity.Finished = true;
                entity.Rejected = true;
            }
          
            var approveList = await _orderApproveRepository.GetOrderReportApprovesAsync(item => entitys.Select(a => a.OrderReportId).Contains(item.OrderReportId)   && item.Rejected == false);
            foreach (var item in approveList)
            {
               
                item.SysRemarks = $"该订单已经被{operatorName}拒绝,理由:{result.Suggestion}。无需再次审批";
                item.Rejected = true;
                item.Finished = true;
                _orderApproveRepository.Update(item);
            }

              await   _orderApproveRepository.UpdateMany(entitys);

            foreach (var entity in entitys)
            {
                var report = _orderReportRepository.GetById(entity.OrderReportId);
                if (report == null)
                {
                    continue;
                }
                report.ReportStatus = ReportStatusEnum.Reject;
                _orderReportRepository.Update(report);
                var userOrder = await _userOrderRepository.GetUserOrderEntityAsync(o => o.OrderId == report.OrderId && o.UserId == report.UserId);
                if (userOrder != null)
                {
                    userOrder.UserOrderStatus = report.ReportStatus;
                    _userOrderRepository.Update(userOrder);
                }
            }
            
        }

        private async Task ApproveMany(Guid approveUserId, OrderOneKeyApproveResult result, IEnumerable<OrderReportApproveEntity> entitys)
        {
            foreach (var entity in entitys)
            {
                entity.ApproveStatus = ApproveStatusEnum.Approved;
                entity.Suggestion = result.Suggestion;
                entity.FinishedTime = DateTime.Now;
                entity.Finished = true;
            }
            
            await _orderApproveRepository.UpdateMany(entitys);

            foreach (var entity in entitys)
            {
                await UpdateOrderStatus(entity.OrderReportId);
            }
         

           
        }
    }
    
}
