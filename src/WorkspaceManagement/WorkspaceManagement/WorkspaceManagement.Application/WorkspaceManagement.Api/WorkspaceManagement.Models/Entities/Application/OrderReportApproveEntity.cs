using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WorkspaceManagement.Models.Entities.Application
{
    [Table("tb_app_orderapprove")]
    public class OrderReportApproveEntity
    {
        [Key]
        public int Id { get; set; }
        public Guid OrderReportId { get; set; }
        public string? Suggestion { get; set; }
        public Guid ApproveUserId { get; set; }
        public ApproveStatusEnum ApproveStatus { get; set; }
        public DateTime? FinishedTime { get; set; }
        public bool Finished { get; set; }
        /// <summary>
        /// 拒绝过后，表示无效
        /// </summary>
        public bool Rejected { get; set; }

        //系统备注
        public string? SysRemarks { get; set; }

    }
    public enum ApproveStatusEnum
    {
        /// <summary>
        /// 待审批
        /// </summary>
        Waiting=0,
        /// <summary>
        /// 已通过
        /// </summary>
        Approved=1,
        /// <summary>
        /// 已拒绝
        /// </summary>
        Reject=2,

        /// <summary>
        /// 撤销的审批
        /// </summary>
        Canceled=3,
    }
}
