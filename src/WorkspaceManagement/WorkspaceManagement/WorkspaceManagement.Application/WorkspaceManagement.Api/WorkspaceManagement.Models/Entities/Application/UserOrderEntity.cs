using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WorkspaceManagement.Models.Entities.Application
{
    [Table("tb_app_userorders")]
    public class UserOrderEntity
    {
        [Key]
        public int Id { get; set; }
        public Guid UserId { get; set; }
        public Guid OrderId { get; set; }
        public ReportStatusEnum  UserOrderStatus { get; set; }

        public DateTime? CreateTime { get; set; }
        public decimal? Charges { get; set; }
        public decimal? PerformancePercent { get; set; }
        public decimal? ActualCharges { get; set; }
    }
}
