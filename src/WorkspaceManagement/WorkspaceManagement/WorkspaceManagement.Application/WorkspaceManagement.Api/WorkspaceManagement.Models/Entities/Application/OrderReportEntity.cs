using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WorkspaceManagement.Models.Entities.Application
{
    [Table("tb_app_orderreport")]
    public class OrderReportEntity
    {
        [Key]
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public Guid OrderId { get; set; }
        public string? CompleteWork { get; set; }
        public string? Remarks { get; set; }
        public ReportStatusEnum ReportStatus { get; set; }
        public  string? SubmitUserIds { get; set; }
        public DateTime CreateTime { get; set; }
        public DateTime? SubmitTime { get; set; }
        public string? AttachmentFileIds { get; set; }

        public DateTime? StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public string? GameScore { get; set; }
    }
    public enum ReportStatusEnum
    {
        /// <summary>
        /// 编辑中
        /// </summary>
        Edit=0,
        /// <summary>
        /// 已提交
        /// </summary>
        Submitted = 1,
        /// <summary>
        /// 已同意
        /// </summary>
        Approved =2,
        /// <summary>
        /// 已拒绝
        /// </summary>
        Reject=3,
        /// <summary>
        /// 审批中
        /// </summary>
        Approving=4,
    }
}
