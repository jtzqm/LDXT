using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WorkspaceManagement.Models.FrontModels
{
    public class EmpPerformanceChartQuery
    {
        public int Top { get;  set; }
        public EmpPerformanceTopType PerformanceType { get; set; }

    }
    public enum EmpPerformanceTopType
    {
        Day=0,
        Month=1,
    }
}
