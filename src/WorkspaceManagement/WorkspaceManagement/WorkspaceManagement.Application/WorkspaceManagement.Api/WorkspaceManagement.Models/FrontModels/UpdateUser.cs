namespace WorkspaceManagement.Models.FrontModels
{
    public class UpdateUser
    {
        public Guid Id { get; set; }
        public string UserName { get; set; }
        public int RoleId { get; set; }
        public string? Remarks { get; set; }
        public int? DepartmentId { get; set; }
        public int CompanyId { get; set; }
    }
}
