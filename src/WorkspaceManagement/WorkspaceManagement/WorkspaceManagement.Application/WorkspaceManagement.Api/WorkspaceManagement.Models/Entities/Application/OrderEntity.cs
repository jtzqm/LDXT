using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WorkspaceManagement.Models.Entities.System;

namespace WorkspaceManagement.Models.Entities.Application
{
    [Table("tb_app_orders")]
    public class OrderEntity
    {
        public string NewTag()
        {
            this.LastModifyTag=Guid.NewGuid().ToString("N");
            return this.LastModifyTag;
        }
        [Key]
        public Guid Id { get; set; }
        public Guid? CustomerId { get; set; }
        public string OrderName { get; set; }
        public int DepartmentId { get; set; }

        /// <summary>
        /// 订单来源(关联合作商表id)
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

        public string? OrderNo { get; set; }
        public OrderStatusEnum? OrderStatus { get; set; }

        public Guid? CreateUserId { get; set; }

        public int? CompanyId { get; set; }
    }
    public enum OrderStatusEnum
    {
        UnFinish=0,
        Finished=1,
    }
}
