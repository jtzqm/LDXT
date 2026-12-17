using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WorkspaceManagement.Models.Views
{
    [Table("vi_expenses")]
    public class ExpensesView
    {
        [Key]
        public int Id { get; set; }

        public string? ExpensesReason { get; set; }
        public string? ExpensesMatter { get; set; }

        public Guid? ExpensesUserId { get; set; }

        public DateTime? ExpensesTime { get; set; }

        public decimal? ExpensesAmount { get; set; }

        public Guid CreateUserId { get; set; }

        public string? Remarks { get; set; }

        public string? IncomePeople { get; set; }

        public int InOutTypeId { get; set; }

        public int? CompanyId { get; set; }
        public string CompanyName { get; set; }
        public string IOName { get; set; }
        public DateTime CreateTime { get; set; }
        public string CreateUserName { get; set; }
        public string ExpensesUserName { get; set; }
    }
}
