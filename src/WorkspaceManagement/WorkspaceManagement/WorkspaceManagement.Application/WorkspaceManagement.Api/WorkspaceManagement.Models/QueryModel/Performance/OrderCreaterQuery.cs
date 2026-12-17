using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WorkspaceManagement.Models.Entities.Application;

namespace WorkspaceManagement.Models.QueryModel.Performance
{
    public class OrderCreaterQuery
    {
        /// <summary>
        /// 订单创建人id
        /// </summary>
        public Guid? UserId { get; set; }
        public DateTime Start { get; set; }
        public DateTime End { get; set; }
        public List<OrderStatusEnum>? OrderStatus { get; set; }
    }

    public class OrderCreaterExportQuery
    {
        public OrderCreaterQuery Query { get; set; }
        public List<string> ExportColumns { get; set; }
    }
}
