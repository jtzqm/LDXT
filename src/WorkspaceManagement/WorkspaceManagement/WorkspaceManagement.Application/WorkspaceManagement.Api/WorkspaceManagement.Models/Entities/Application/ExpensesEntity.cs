using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WorkspaceManagement.Models.Entities.Application
{

    [Table("tb_app_expenses")]
    public class ExpensesEntity
    {
        [Key]
        public int Id { get; set; }
        /// <summary>
        ///  支出原因
        /// </summary>
        public string? ExpensesReason { get; set; }
        /// <summary>
        ///  支出人员
        /// </summary>
        public Guid ExpensesUserId { get; set; }
        /// <summary>
        /// 支出时间
        /// </summary>
        public DateTime? ExpensesTime { get; set; }
        /// <summary>
        /// 金额
        /// </summary>
        public decimal? ExpensesAmount { get; set; }

        public Guid CreateUserId { get; set; }

        public DateTime CreateTime { get; set; }

        public string? Remarks { get; set; }
        /// <summary>
        /// 款项收入人
        /// </summary>
        public string? IncomePeople { get; set; }

        /// <summary>
        /// 支出事由
        /// </summary>
        public string? ExpensesMatter { get; set; }

        public int InOutTypeId { get; set; }

        public int? CompanyId { get; set; }

    }
}
