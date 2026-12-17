using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WorkspaceManagement.Models.Entities.System;

namespace WorkspaceManagement.Models.QueryModel
{
    public class UserQuery:BaseQuery
    {
        public string? UserName { get; set; }
        public int? RoleId { get; set; }
        public int? DepartmentId { get; set; }
    }

    public class UserStatusQuery : BaseQuery
    {
        public string? UserName { get; set; }
        public int? RoleId { get; set; }
        public int? DepartmentId { get; set; }
        public UserStatusEnum    Status { get; set; }
    }
}
