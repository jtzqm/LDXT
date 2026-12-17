using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WorkspaceManagement.Models.Views
{
    [Table("vi_income")]
    public class IncomeView
    {
        [Key]
        public int Id { get; set; }
        /// <summary>
        /// 收入原因
        /// </summary>
        public string? IncomeReason { get; set; }
        /// <summary>
        /// 收入人
        /// </summary>
        public Guid? IncomeUserId { get; set; }
        /// <summary>
        /// 收入时间
        /// </summary>
        public DateTime? IncomeTime { get; set; }
        /// <summary>
        /// 收入金额
        /// </summary>
        public decimal? IncomeAmount { get; set; }
        public string? IncomeMatter { get; set; }
        

        public Guid CreateUserId { get; set; }
        public DateTime CreateTime { get; set; }

        public string? Remarks { get; set; }

        public int? CompanyId { get; set; }
        public string CompanyName { get; set; }

        /// <summary>
        /// 款项支付人
        /// </summary>
        public string? PayPeople { get; set; }

        public int InOutTypeId { get; set; }
        public string IOName { get; set; }

        public string      CreateUserName { get; set; }
        public string IncomeUserName { get; set; }
    }
}
