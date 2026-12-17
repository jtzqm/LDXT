using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WorkspaceManagement.Models.Dtos
{
    public class DepartmentPerformanceChartData
    {
        public DepartmentPerformanceChartData()
        {
        }
        public string DepartmentName { get; set; }
        public float LastMonth { get; set; }
        public float CurrentMonth { get; set; }
    }
}
