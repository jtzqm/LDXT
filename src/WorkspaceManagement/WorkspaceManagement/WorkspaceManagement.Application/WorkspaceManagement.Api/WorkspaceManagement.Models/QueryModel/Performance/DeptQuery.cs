

using WorkspaceManagement.Models.Entities.Application;

namespace WorkspaceManagement.Models.QueryModel.Performance
{
    public class DeptQuery
    {
        public DateTime Start { get; set; }
        public DateTime  End { get; set; }
        public OrderStatusEnum? OrderStatus { get; set; }
        public int? DepartmentId { get; set; }
    }
    public class DeptExportQuery
    {
        public DeptQuery Query { get; set; }
        public List<string> ExportColumns { get; set; }
    }
}
