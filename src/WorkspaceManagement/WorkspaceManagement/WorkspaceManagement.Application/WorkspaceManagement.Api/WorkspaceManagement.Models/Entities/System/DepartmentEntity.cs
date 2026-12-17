using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WorkspaceManagement.Models.Entities.System
{
    [Table("tb_app_department")]
    public class DepartmentEntity
    {
        [Key]
        public int Id { get; set; }
        public int? CompanyId { get; set; }
        public string DepartmentName { get; set; }
        public Guid? MangerUserId { get; set; }
        public string? Remarks { get; set; }
    }
}
