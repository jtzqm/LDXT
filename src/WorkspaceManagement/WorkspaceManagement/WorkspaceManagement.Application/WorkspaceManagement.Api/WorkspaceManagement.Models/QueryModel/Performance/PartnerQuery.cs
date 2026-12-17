using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WorkspaceManagement.Models.Entities.Application;

namespace WorkspaceManagement.Models.QueryModel.Performance
{
    public class PartnerQuery
    {
        public DateTime Start { get; set; }
        public DateTime End { get; set; }
        public string? PartnerName { get; set; }
        public OrderStatusEnum? OrderStatus { get; set; }
    }

    public class PartnerExportQuery
    {
        public PartnerQuery Query { get; set; }
        public List<string> ExportColumns { get; set; }
    }
}
