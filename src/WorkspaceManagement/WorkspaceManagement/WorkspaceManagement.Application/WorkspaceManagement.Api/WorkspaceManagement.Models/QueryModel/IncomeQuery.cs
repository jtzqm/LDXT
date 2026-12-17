using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WorkspaceManagement.Models.QueryModel
{
    public class IncomeQuery 
    {
        public List<int>?  CompanyIds  { get; set; }
        public DateTime IncomeBeginTime { get; set; }
        public DateTime IncomeEndTime { get; set; }
    }
}
