using WorkspaceManagement.Models.Entities.System;

namespace WorkspaceManagement.Models.Dtos
{
    public class UserDto
    {
        public Guid Id { get; set; }
        public int? DepartmentId { get; set; }
        public int RoleId { get; set; }
        public string UserCode { get; set; }
        public string UserName { get; set; }
        public string? Remarks { get; set; }
        public DateTime CreateTime { get; set; }
        public string RoleName { get; set; }
        public string? DepartmentName { get; set; }
        public string UserStatus{ get; set; }
        public int CompanyId { get; set; }
        public string CompanyName { get; set; }

        public bool Locked { get; set; }
    }
}
