using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WorkspaceManagement.Models.Entities.Application
{
    [Table("tb_app_partner")]
    public class PartnerEntity
    {
        [Key]
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public string? PartnerAdmin { get; set; }
        public string? PartnerAdminTel { get; set; }
        public string? PartnerContact { get; set; }
        public string? PartnerContactTel { get; set; }
        public Guid ManagerUserId { get; set; }
        public DateTime CreateTime { get; set; }
        public string? Remarks { get; set; }
        public int? CompanyId { get; set; }
    }
}