using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WorkspaceManagement.Models.Entities.Application;

namespace WorkspaceManagement.Models.QueryModel
{
    public class OrderQuery:BaseQuery
    {
        public DateTime Start { get; set; }
        public DateTime End { get; set; }
        /// <summary>
        /// 订单号或者订单名字
        /// </summary>
        public string? OrderNameOrNo { get; set; }
        public int? DepartmentId { get; set; }

        public Guid? CustomerId { get; set; }
        public OrderStatusEnum? OrderStatus { get; set; }

        public int? CompanyId { get; set; }
    }
}
