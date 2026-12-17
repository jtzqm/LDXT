using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WorkspaceManagement.Models.QueryModel
{
    public class UserOrderQuery:BaseQuery
    {
        public DateTime Start { get; set; }
        public DateTime End { get; set; }
        public string? OrderName { get; set; }
        public Guid? UserId { get; set; }
    }
}
