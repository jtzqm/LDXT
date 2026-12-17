
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using WorkspaceManagement.Models.Entities.Application;

namespace WorkspaceManagement.Models.Views
{
    [Table("vi_orderreportapprove")]
    public class OrderReportApproveDto
    {
        [Key]
        public int Id { get; set; }
        public Guid OrderReportId { get; set; }
        public string? Suggestion { get; set; }
        public Guid ApproveUserId { get; set; }
        public ApproveStatusEnum ApproveStatus { get; set; }
        public string? SysRemarks { get; set; }
        public DateTime? FinishedTime { get; set; }
        public bool Finished { get; set; }
        public string ApproveUserName { get; set; }
        public Guid ReportUserId { get; set; }
        public string? ReportUserName { get; set; }
        public int CompanyId  { get; set; }
        public string? CompleteWork { get; set; }
        public decimal? Charges { get; set; }

        public decimal? PerformancePercent { get; set; }
        public decimal?   ActualCharges { get; set; }

        public decimal? PayAmount { get; set; }
        public decimal? TotalAmount { get; set; }

        public string? ReportRemarks { get; set; }
        public string? AttachmentFileIds { get; set; }
        public string OrderName { get; set; }
        public DateTime SubmitTime { get; set; }
        public bool Rejected { get; set; }
        public DateTime? StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public Guid OrderId { get; set; }

        public string? GameScore { get; set; }
        /// <summary>
        /// 此属性不作为映射
        /// </summary>
        [NotMapped]
        public List<FilesEntity>? Attachments { get; set; }

        /// <summary>
        /// 客户名称 没在视图里做，所以没做映射
        /// </summary>
        [NotMapped]
        public string? CustomerName { get; set; }

        /// <summary>
        /// 订单总业绩金额，没在视图里面做，所以没做映射
        /// </summary>
        [NotMapped]
        public decimal? OrderTotalAmount { get; set; }
    }
}
