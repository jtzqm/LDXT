using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WorkspaceManagement.Models.Entities.System;

namespace WorkspaceManagement.Models.Views
{
    [Table("vi_department")]
    public class DepartmentDto : DepartmentEntity
    {
        public string? CompanyName { get; set; }
        public string? MangerUserName { get; set; }

    }
}
