

using System.ComponentModel.DataAnnotations.Schema;

namespace WorkspaceManagement.Models.Dtos
{
    [Table("vi_partner")]
    public class PartnerDto
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public string? PartnerAdmin { get; set; }
        public string? PartnerAdminTel { get; set; }
        public string? PartnerContact { get; set; }
        public string? PartnerContactTel { get; set; }
        public Guid? ManagerUserId { get; set; }
        public DateTime CreateTime { get; set; }
        public string? Remarks { get; set; }
        public string? ManagerUserName { get; set; }
        public int CompanyId { get; set; }
        public string CompanyName { get; set; }
    }
}
