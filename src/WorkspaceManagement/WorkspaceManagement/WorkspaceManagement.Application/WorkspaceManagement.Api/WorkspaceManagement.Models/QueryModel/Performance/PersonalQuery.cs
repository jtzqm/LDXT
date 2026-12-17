

using WorkspaceManagement.Models.Entities.Application;

namespace WorkspaceManagement.Models.QueryModel.Performance
{
    public class PersonalQuery
    {
        public Guid? UserId { get; set; }
        public DateTime Start { get; set; }
        public DateTime  End { get; set; }
        public List< ReportStatusEnum>? ReportStatus { get; set; }
    }
    public class PersonalExportQuery
    {
        public PersonalQuery Query { get; set; }
        public List<string> ExportColumns { get; set; }
    }
}
