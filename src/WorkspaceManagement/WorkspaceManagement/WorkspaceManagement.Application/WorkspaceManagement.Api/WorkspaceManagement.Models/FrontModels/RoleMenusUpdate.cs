using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WorkspaceManagement.Models.FrontModels
{
    public class RoleMenusUpdate
    {
        public int RoleId { get; set; }
        public List<int> MenuIds { get; set; }
    }
}
