using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WorkspaceManagement.Models.Entities.Application;

namespace WorkspaceManagement.Models.QueryModel
{
    public class ApproveQuery:BaseQuery
    {
        public DateTime Start { get; set; }
        public DateTime End { get; set; }
        public string? OrderName { get; set; }

        public ApproveStatusEnum? Status { get; set; }

        public Guid? UserId { get; set; }

        public Guid? SubmitUserId { get; set; }

    }
}
