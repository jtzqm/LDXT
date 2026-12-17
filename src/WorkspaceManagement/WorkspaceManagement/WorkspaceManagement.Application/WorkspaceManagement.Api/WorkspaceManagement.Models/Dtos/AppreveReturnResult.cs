using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WorkspaceManagement.Models.Entities.Application;

namespace WorkspaceManagement.Models.Dtos
{
    public class AppreveReturnResult
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public OrderReportApproveEntity Data { get; set; }
    }
}
