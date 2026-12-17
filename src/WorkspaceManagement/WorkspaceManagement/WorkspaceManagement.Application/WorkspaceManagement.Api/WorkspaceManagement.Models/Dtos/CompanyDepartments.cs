using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WorkspaceManagement.Models.Entities.Application;
using WorkspaceManagement.Models.Entities.System;

namespace WorkspaceManagement.Models.Dtos
{
    public class CompanyDepartments
    {
      
        public CompanyEntity Company { get; set; }
        public List<DepartmentEntity> Departments { get; set; }
    }
}
