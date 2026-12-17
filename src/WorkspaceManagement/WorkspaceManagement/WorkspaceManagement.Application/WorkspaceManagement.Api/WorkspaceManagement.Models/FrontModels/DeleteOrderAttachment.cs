using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WorkspaceManagement.Models.FrontModels
{
    public class DeleteOrderAttachment
    {
        public Guid UserId { get; set; }
        public Guid? OrderReportId { get; set; }
        public string FileId { get; set; }
    }
}
