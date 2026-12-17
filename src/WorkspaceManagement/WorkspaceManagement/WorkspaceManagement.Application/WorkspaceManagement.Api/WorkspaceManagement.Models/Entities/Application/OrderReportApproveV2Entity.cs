using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WorkspaceManagement.Models.Entities.Application
{
    [Table("tb_app_orderreportapprove")]
    public class OrderReportApproveV2Entity
    {
        [Key]
        public int Id { get; set; }
        public string? Suggestion { get; set; }
        public Guid ApproveUserId { get; set; }
        public ApproveStatusEnum ApproveStatus { get; set; }
        public DateTime? FinishedTime { get; set; }
        public bool Finished { get; set; }
        public string? Remarks { get; set; }
        /// <summary>
        /// 拒绝过后，表示无效
        /// </summary>
        public bool Rejected { get; set; }

        public Guid ReportId { get; set; }
        public Guid ReportUserId { get; set; }
        public Guid OrderId { get; set; }
        public string? CompleteWork { get; set; }
        public string? TotalCharges { get; set; }
        public string? ActualCharges { get; set; }
        public string? ReportStatus { get; set; }
        public string? ReportRemarks { get; set; }
        public string? AttachmentFileIds { get; set; }
        public DateTime? ReportCreateTime { get; set; }
        public DateTime? ReportSubmitTime { get; set; }
        public DateTime? ReportStartTime { get; set; }
        public DateTime? ReportEndTime { get; set; }
    }

}
