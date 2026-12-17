using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WorkspaceManagement.Models.Entities.Application
{
    [Table("tb_app_orderreporthistory")]
    public class OrderReportHistoryEntity
    {
        [Key]
        public int Id { get; set; }
        public Guid OrderReportId { get; set; }
        public Guid UserId { get; set; }
        public Guid OrderId { get; set; }
        public string? CompleteWork { get; set; }
        public decimal? TotalCharges { get; set; }
        public decimal? ActualCharges { get; set; }
        public string? Remarks { get; set; }
        public ReportStatusEnum ReportStatus { get; set; }
        public string? SubmitUserIds { get; set; }
        public DateTime CreateTime { get; set; }
        public DateTime? SubmitTime { get; set; }
        public string? AttachmentFileIds { get; set; }
        public OrderReportHistoryEntity(OrderReportEntity reportEntity)
        {
            OrderReportId = reportEntity.Id;
            UserId = reportEntity.UserId;
            OrderId = reportEntity.OrderId;
            CompleteWork = reportEntity.CompleteWork;
            Remarks = reportEntity.Remarks;
            ReportStatus = reportEntity.ReportStatus;
            SubmitUserIds = reportEntity.SubmitUserIds;
            CreateTime = reportEntity.CreateTime;
            SubmitTime = reportEntity.SubmitTime;
            AttachmentFileIds = reportEntity.AttachmentFileIds;
        }
        public OrderReportHistoryEntity()
        {

        }
    }
}
