using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WorkspaceManagement.Models.QueryModel
{
    public class ExpensesQuery
    {
        public List<int>? CompanyIds { get; set; }
        public DateTime ExpensesBeginTime { get; set; }
        public DateTime ExpensesEndTime { get; set; }
    }
}
