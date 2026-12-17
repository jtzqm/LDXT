using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WorkspaceManagement.Models.Dtos;
using WorkspaceManagement.Models.Entities.Application;

namespace WorkspaceManagement.Models.FrontModels
{
    public class UpdateOrderAndDetail
    {
        public UpdateOrderDetail Detail { get; set; }
        public OrderEntity Order { get; set; }
    }
    public class UpdateOrderDetail
    {
        public int Id { get; set; }
        public Guid OrderId { get; set; }
        /// <summary>
        /// 业绩单价
        /// </summary>
        public string? Price { get; set; }
        /// <summary>
        /// 总业绩
        /// </summary>
        public decimal? TotalAmount { get; set; }
        /// <summary>
        /// 发放提成
        /// </summary>
        public decimal? PayAmount { get; set; }
        public List<Guid> OrderUserIds { get; set; }

        public List<UserOrderCharge> OrderPostUsers { get; set; }
    }
}
