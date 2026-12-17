using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WorkspaceManagement.Models.Entities.Application
{
    [Table("tb_app_userdetail")]
    public class UserDetailEntity
    {
        [Key]
        public int Id { get; set; }
        public Guid UserId { get; set; }
        public string? StaffNo { get; set; }
        public string? IdCard { get; set; }
        public string? HomeAddress { get; set; }
        public string? Tel { get; set; }
        public DateTime? Birthday { get; set; }
        public string? Sex {  get;set; }
        public bool? Deleted { get; set; }
        public decimal? PerformancePercent
        { get; set; }

    }
}
