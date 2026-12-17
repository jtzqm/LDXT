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
    [Table("vi_order")]
    public class OrderDto
    {
        [Key]
        public Guid Id { get; set; }
        public Guid? CustomerId { get; set; }
        public string OrderName { get; set; }

        /// <summary>
        /// 订单来源
        /// </summary>
        public Guid? OrderSrc { get; set; }
        /// <summary>
        /// 特别提醒
        /// </summary>
        public string? Reminder { get; set; }
        public DateTime CreateTime { get; set; }
        public bool Deleted { get; set; }
        public string? Remarks { get; set; }
        public string LastModifyTag { get; set; }
        public string? CustomerName { get; set; }
        public string DepartmentName { get; set; }
        public int? DepartmentId { get; set; }
        public string? OrderNo { get; set; }
        public OrderStatusEnum? OrderStatus { get; set; }
        public Guid? CreateUserId { get; set; }
        public string? CreateUserName { get; set; }
        public string? PartnerName { get; set; }


        public string? CompanyName { get; set; }
        public int? CompanyId { get; set; }
    }
}
