using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WorkspaceManagement.Models.Entities.Application;

namespace WorkspaceManagement.Models.Dtos
{
    public class OrderReprotDto
    {

        public OrderReprotDto()
        {

        }
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public Guid OrderId { get; set; }
        public string? CompleteWork { get; set; }
        public decimal? Charges { get; set; }
        public string? Remarks { get; set; }
        public ReportStatusEnum ReportStatus { get; set; }
        public List<string>? SubmitUserIds { get; set; }
        public string? AttachmentFileIds { get; set; }
        public List<DepartmentUserDto> SubmitUsers { get; set; }
        public List<FilesEntity> Attachments { get; set; }
        public DateTime? StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public string GameScore { get; set; }
        public OrderReprotDto(OrderReportEntity entity)
        {
            if (entity != null)
            {
                Id = entity.Id;
                UserId = entity.UserId;
                OrderId = entity.OrderId;
                CompleteWork = entity.CompleteWork;
                Remarks = entity.Remarks;
                ReportStatus = entity.ReportStatus;
                SubmitUserIds = string.IsNullOrEmpty(entity.SubmitUserIds) ?  null: entity.SubmitUserIds.Split(',').ToList();
                AttachmentFileIds = entity.AttachmentFileIds;
                StartTime = entity.StartTime;
                EndTime = entity.EndTime;
                GameScore = entity.GameScore;
            }
        }
    }
}
