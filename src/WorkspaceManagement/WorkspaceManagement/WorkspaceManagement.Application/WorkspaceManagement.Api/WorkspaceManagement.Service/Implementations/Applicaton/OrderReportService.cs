
using WorkspaceManagement.IRepository.Application;
using WorkspaceManagement.IRepository.System;
using WorkspaceManagement.Models.Dtos;
using WorkspaceManagement.Models.Entities.Application;
using WorkspaceManagement.Models.FrontModels;
using WorkspaceManagement.Service.Interfaces.Applicaton;

namespace WorkspaceManagement.Service.Implementations.Applicaton
{
    public class OrderReportService : BaseService<OrderReportEntity>, IOrderReportService
    {
        private readonly IOrderReprotRepository _orderReproyRepository;
        private readonly IFilesRepository _filesRepository;
        private readonly IDepartmentRepository _departmentRepository;
        private readonly IUserRepository userRepository;
        private readonly IOrderApproveRepository _orderApproveRepository;
        private readonly IUserOrderRepository _userOrdersRepository;
        //  private readonly IOrderReportHistoryRepository reportHistoryRepository;
        public OrderReportService(IOrderReprotRepository orderReproyRepository, IFilesRepository filesRepository, IDepartmentRepository departmentRepository, IUserRepository userRepository, IOrderApproveRepository orderApproveRepository, IUserOrderRepository userOrdersRepository) : base(orderReproyRepository)
        {
            _orderReproyRepository = orderReproyRepository;
            _filesRepository = filesRepository;
            _departmentRepository = departmentRepository;
            this.userRepository = userRepository;
            _orderApproveRepository = orderApproveRepository;
            _userOrdersRepository = userOrdersRepository;
            //  this.reportHistoryRepository = reportHistoryRepository;
        }

        public async Task<OrderReportEntity?> CreateUpdateOrderReportAsync(CreateUpdateOrderReport report,Guid userId)
        {
            if (report.Id==null ||report.Id ==Guid.Empty)
            {
                OrderReportEntity e = new OrderReportEntity()
                {
                    Id = Guid.NewGuid(),
                    CreateTime = DateTime.Now,
                    CompleteWork = report.CompleteWork,
                    OrderId = report.OrderId,
                    Remarks = report.Remarks,
                    UserId = userId,
                    ReportStatus = ReportStatusEnum.Edit,
                    StartTime=report.StartTime,
                    EndTime=report.EndTime,
                    GameScore=report.GameScore
                };
                if (report.SubmitUserIds != null)
                {
                    e.SubmitUserIds = string.Join(",", report.SubmitUserIds);
                }
                if (report.Attachments!=null)
                {
                    e.AttachmentFileIds = string.Join(',', report.Attachments.Select(item => item.Id));
                }
                 var userOrder=await  _userOrdersRepository.GetUserOrderEntityAsync(o => o.OrderId == report.OrderId && o.UserId == report.UserId);
                if (userOrder != null)
                {
                    userOrder.UserOrderStatus = ReportStatusEnum.Edit;
                    _userOrdersRepository.Update(userOrder);
                }
                this.Create(e);
                return e;
            }
            else
            {
                var entity = this.GetById(report.Id);
                if (entity == null)
                {
                    return null;
                }
                entity.CompleteWork = report.CompleteWork;
                entity.OrderId = report.OrderId;
                entity.Remarks = report.Remarks;
                entity.UserId = userId;
                entity.StartTime=report.StartTime;
                entity.EndTime=report.EndTime;
                entity.GameScore = report.GameScore;
                if (report.SubmitUserIds != null)
                {
                    entity.SubmitUserIds = string.Join(",", report.SubmitUserIds);
                }
                else
                {
                    entity.SubmitUserIds = "";
                }
                if (report.Attachments != null)
                {
                    entity.AttachmentFileIds = string.Join(',', report.Attachments.Select(item => item.Id));
                }
                else
                {
                    entity.AttachmentFileIds = "";
                }
                var userOrder = await _userOrdersRepository.GetUserOrderEntityAsync(o => o.OrderId == report.OrderId && o.UserId == report.UserId);
                if (userOrder != null)
                {
                    userOrder.UserOrderStatus = ReportStatusEnum.Edit;
                    _userOrdersRepository.Update(userOrder);
                }
                this.Update(entity);
                return entity;
            }
        }

        public async Task<bool> DeleteAttachmentAsync(DeleteOrderAttachment data)
        {
            if (data.OrderReportId!=null)
            {
                var report=  this.GetById(data.OrderReportId);
                if (report != null && !string.IsNullOrEmpty(report.AttachmentFileIds))
                {
                    var fileIds = report.AttachmentFileIds;
                    var tempIds= fileIds.Split(',');
                    report.AttachmentFileIds = string.Join(',', tempIds.Where(id => !id.Equals(data.FileId)));
                    this.Update(report);
                }
            }
            _filesRepository.Delete(new FilesEntity() { Id = data.FileId });
            return true;
        }

  

        public async Task<OrderReprotDto> GetOrderReproyByOrderIdUserIdAsync(Guid orderId, Guid userId)
        {
          
            var  report=   await _orderReproyRepository.GetOrderReproyByOrderIdUserIdAsync(orderId,    userId);
            if (report==null)
            {
                return null;
            }
            var userOrder = await _userOrdersRepository.GetUserOrderEntityAsync(item => item.OrderId == orderId && item.UserId == userId); OrderReprotDto rst = new OrderReprotDto(report);
            rst.Charges = userOrder == null ? 0 : userOrder.Charges;
            if (!string.IsNullOrEmpty(report.AttachmentFileIds))
            {
               var ids=  report.AttachmentFileIds.Split(',');
               var files= await _filesRepository.GetFilesAsync(f => ids.Contains(f.Id));
               rst.Attachments = files.ToList();
            }
            if (!string.IsNullOrEmpty(report.SubmitUserIds))
            {
                rst.SubmitUsers = new List<DepartmentUserDto>();
                var allDepartment = _departmentRepository.GetAll();
                var userIds = report.SubmitUserIds.Split(',').Select(a => Guid.Parse(a));
                var submitUsers = await userRepository.GetUsersAsync(u => userIds.Contains(u.Id));

                foreach (var u in submitUsers)
                {
                    if (u.DepartmentId == 0 || u.DepartmentId == null)
                    {
                        var nodto = new DepartmentUserDto() 
                        {
                            DeptId = 0, DeptName = "无部门人员清单", Users = new List<DetpUser>() 
                        };
                        rst.SubmitUsers.Add(nodto);
                    }
                    else
                    {
                        var dpt = rst.SubmitUsers.FirstOrDefault(item => item.DeptId == u.DepartmentId);
                        if (dpt == null)
                        {
                            var matchedDept = allDepartment.FirstOrDefault(d=>d.Id==u.DepartmentId);
                            var departmentUser = new DepartmentUserDto()
                            {
                                DeptId = (int)u.DepartmentId,
                                DeptName= matchedDept == null ? "" : matchedDept.DepartmentName,
                                Users = new List<DetpUser>()
                            };
                            departmentUser.Users.Add(new DetpUser() { UserCode = u.UserCode, UserId = u.Id, UserName = u.UserCode });
                            rst.SubmitUsers.Add(departmentUser);
                        }
                        else
                        {
                            dpt.Users.Add(new DetpUser() { UserCode = u.UserCode, UserId = u.Id, UserName = u.UserCode });
                        }
                    }
                   
                   
                }
            }
            return rst;
        }

        public async Task<OrderReportEntity?> SubmitReportAsync(SubmitOrderReport report, Guid userId)
        {
           // 直接提交
            if (report.Id == null || Guid.Empty == report.Id)
            {
                OrderReportEntity e = new OrderReportEntity()
                {
                    Id = Guid.NewGuid(),
                    CreateTime = DateTime.Now,  
                    CompleteWork = report.CompleteWork,
                    OrderId = report.OrderId,
                    Remarks = report.Remarks,
                    UserId = userId,
                    ReportStatus = ReportStatusEnum.Submitted,
                    SubmitTime = DateTime.Now,
                    StartTime=report.StartTime,
                    EndTime=report.EndTime,
                    GameScore=report.GameScore
                };
                if (report.SubmitUserIds != null)
                {
                    e.SubmitUserIds = string.Join(",", report.SubmitUserIds);
                    foreach (var aid in report.SubmitUserIds)
                    {
                        var approve = new OrderReportApproveEntity()
                        {
                            Finished=false,
                            OrderReportId = e.Id,
                            ApproveUserId = aid,
                            ApproveStatus= ApproveStatusEnum.Waiting,
                        };
                        _orderApproveRepository.Create(approve);
                    }
                }
                else
                {
                    e.SubmitUserIds = "";
                }
                if (report.Attachments != null)
                {
                    e.AttachmentFileIds = string.Join(',', report.Attachments.Select(item => item.Id));
                }
                else
                {
                    e.AttachmentFileIds = "";
                }
                var userOrder = await _userOrdersRepository.GetUserOrderEntityAsync(o => o.OrderId == report.OrderId && o.UserId == report.UserId);
                if (userOrder != null)
                {
                    userOrder.UserOrderStatus = ReportStatusEnum.Submitted;
                    _userOrdersRepository.Update(userOrder);
                }
                _orderReproyRepository.Create(e);
             //   reportHistoryRepository.Create(new OrderReportHistoryEntity(e));
                return e;
            }
            else
            {
                //保存后 在提交
                var entity = this.GetById(report.Id);
                if (entity == null)
                {
                    return null;
                }
                entity.CompleteWork = report.CompleteWork;
                entity.OrderId = report.OrderId;
                entity.Remarks = report.Remarks;
                entity.UserId = userId;
                entity.ReportStatus = ReportStatusEnum.Submitted;
                entity.SubmitTime = DateTime.Now;
                entity.StartTime = report.StartTime;
                entity.EndTime = report.EndTime;
                entity.GameScore = report.GameScore;
                if (report.SubmitUserIds != null)
                {
                    entity.SubmitUserIds = string.Join(",", report.SubmitUserIds);
                    await    _orderApproveRepository.DeleteByOrderReport(entity);
                    foreach (var aid in report.SubmitUserIds)
                    {
                        var approve = new OrderReportApproveEntity()
                        {
                            Finished=false,
                            OrderReportId = entity.Id,
                            ApproveUserId = aid,
                            ApproveStatus = ApproveStatusEnum.Waiting,
                        };
                        _orderApproveRepository.Create(approve);
                    }
                }
                else
                {
                    entity.SubmitUserIds = "";
                }
                if (report.Attachments != null)
                {
                    entity.AttachmentFileIds = string.Join(',', report.Attachments.Select(item => item.Id));
                }
                else
                {
                    entity.AttachmentFileIds = "";
                }
                var userOrder = await _userOrdersRepository.GetUserOrderEntityAsync(o => o.OrderId == report.OrderId && o.UserId == report.UserId);
                if (userOrder != null)
                {
                    userOrder.UserOrderStatus = ReportStatusEnum.Submitted;
                    _userOrdersRepository.Update(userOrder);
                }

                this.Update(entity);
             //   reportHistoryRepository.Create(new OrderReportHistoryEntity(entity));
                return entity;
            }
        }
    }
}
