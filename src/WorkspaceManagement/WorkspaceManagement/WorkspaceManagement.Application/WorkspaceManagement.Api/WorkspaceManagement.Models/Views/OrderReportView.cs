using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WorkspaceManagement.Models.Entities.Application;

namespace WorkspaceManagement.Models.Views
{
    [Table("vi_personalperformance")]
    public class PersonalPerformanceView
    {
        [NotMapped]
        public int Seq { get; set; }
        [Key]
        public int Id { get; set; }
        public Guid OrderId { get; set; }
        public Guid ReportUserId { get; set; }
        public string ReportUserName { get; set; }
        public ReportStatusEnum UserOrderStatus { get; set; }
        public DateTime OrderCreateTime { get; set; }
        public string OrderName { get; set; }
        public string OrderNo { get; set; }
        public string? CompleteWork { get; set; }
        public decimal?   Charges { get; set; }
        public DateTime? SubmitTime { get; set; }

        public int? CompanyId { get; set; }
    }
}
