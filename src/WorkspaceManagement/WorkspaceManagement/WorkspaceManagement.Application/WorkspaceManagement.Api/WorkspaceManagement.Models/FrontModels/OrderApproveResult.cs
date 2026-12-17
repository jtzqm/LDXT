using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WorkspaceManagement.Models.Entities.Application;

namespace WorkspaceManagement.Models.FrontModels
{
    /// <summary>
    /// 管理员页面上审批操作 传到后端的对象
    /// </summary>
    public class OrderApproveResult
    {
        public int Id { get; set; }
        public string? Suggestion { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public Guid ApproveUserId { get; set; }
        public AdminOperateStatus ApproveStatus { get; set; }
    }


    public class OrderOneKeyApproveResult
    {
        public int[] Ids { get; set; }
        public string? Suggestion { get; set; }
        public AdminOperateStatus ApproveStatus { get; set; }
    }
    public enum AdminOperateStatus
    {
        /// <summary>
        /// 已通过
        /// </summary>
        Approved = 1,
        /// <summary>
        /// 已拒绝
        /// </summary>
        Reject = 2,
    }
}
