using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WorkspaceManagement.Models.FrontModels
{
    public class CreateOrder
    {
        public string? CustomerName { get; set; }
        public string OrderName { get; set; }
        public int DepartmentId { get; set; }
        public int CompanyId { get; set; }
        /// <summary>
        /// 特别提醒
        /// </summary>
        public string? Reminder { get; set; }
        public string? Remarks { get; set; }

        public Guid? OrderSrc { get; set; }

        /// <summary>
        /// 总业绩
        /// </summary>
        public decimal? TotalAmount { get; set; }
        /// <summary>
        /// 发放提成
        /// </summary>
        public decimal? PayAmount { get; set; }

        public IEnumerable<UserOrderCharge>? OrderPostUsers { get; set; }
        public string? OrderNo { get; set; }

        public Guid? CreateUserId { get; set; }
    }
    public class UserOrderCharge
    {
        public Guid UserId { get; set; }
        public decimal Charges { get; set; }
        public decimal PerformancePercent { get; set; }
        public decimal ActualCharges { get; set; }
    }
}
