using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WorkspaceManagement.Models.Entities.Application;

namespace WorkspaceManagement.Models.Views
{
    [Table("vi_userorders")]
    public class UserOrderDto
    {
        [Key]
        public int Id { get; set; }
        public Guid OrderId { get; set; }
        public Guid? CustomerId { get; set; }
        public string OrderName { get; set; }
        /// <summary>
        /// 特别提醒
        /// </summary>
        public string? Reminder { get; set; }
        public DateTime CreateTime { get; set; }
        public bool Deleted { get; set; }
        public string? Remarks { get; set; }
        public string LastModifyTag { get; set; }
        public Guid? UserId { get; set; }
        public string? UserName { get; set; }
        public decimal Charges { get; set; }

        public ReportStatusEnum UserOrderStatus { get; set; }

        public string? CustomerName { get; set; }
        public decimal ActualCharges { get; set; }
        public int? CompanyId { get; set; }
    }
}
