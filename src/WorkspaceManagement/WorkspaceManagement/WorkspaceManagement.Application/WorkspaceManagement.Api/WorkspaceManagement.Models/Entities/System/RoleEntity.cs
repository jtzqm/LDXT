using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WorkspaceManagement.Models.Entities.System
{
    [Table("tb_sys_role")]
    public class RoleEntity 
    {
        [Key]
        public int Id { get; set; }
        public string RoleName { get; set; }
        public string? Remarks { get; set; }
        public int? CompanyId { get; set; }
    }
}
