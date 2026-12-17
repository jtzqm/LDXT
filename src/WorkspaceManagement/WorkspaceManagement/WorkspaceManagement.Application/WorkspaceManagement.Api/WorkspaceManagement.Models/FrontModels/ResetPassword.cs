using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WorkspaceManagement.Models.FrontModels
{
    public class ResetPassword
    {
        public Guid UserId { get; set; }
        public string Password { get; set; }

    }
}
