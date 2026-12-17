using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WorkspaceManagement.Models.Dtos
{
    public class DepartmentUserDto
    {
        public string DeptName { get; set; }
        public int DeptId { get; set; }
        public List<DetpUser> Users { get; set; }
    }
    public class DetpUser
    {
        public Guid UserId { get; set; }
        public string UserCode { get; set; }
        public string UserName { get; set; }
    }
}
