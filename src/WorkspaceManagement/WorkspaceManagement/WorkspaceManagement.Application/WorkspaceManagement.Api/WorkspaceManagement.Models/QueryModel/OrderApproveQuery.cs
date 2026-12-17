using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WorkspaceManagement.Models.QueryModel
{
    public class OrderApproveQuery : BaseQuery
    {
        public Guid OrderId { get; set; }
    }
}
