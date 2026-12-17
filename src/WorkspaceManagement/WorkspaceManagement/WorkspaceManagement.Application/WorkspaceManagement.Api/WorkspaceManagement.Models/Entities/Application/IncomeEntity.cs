using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WorkspaceManagement.Models.Entities.Application
{
    [Table("tb_app_income")]
    public class IncomeEntity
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

        /// <summary>
        /// 收入事由
        /// </summary>
        public string? IncomeMatter { get; set; }
        public Guid CreateUserId { get; set; }

        public DateTime CreateTime { get; set; }
        public string? Remarks { get; set; }
        /// <summary>
        /// 款项支付人
        /// </summary>
        public string? PayPeople { get; set; }

        public int InOutTypeId { get; set; }

        public int? CompanyId { get; set; }
    }
}
