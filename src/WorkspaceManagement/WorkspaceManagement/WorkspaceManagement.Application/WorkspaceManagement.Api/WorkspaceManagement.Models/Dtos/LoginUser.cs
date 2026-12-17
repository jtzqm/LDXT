namespace WorkspaceManagement.Models.Dtos
{
    /// <summary>
    /// 前段需要的用户信息对象
    /// </summary>
    public class LoginUser
    {
        public List<string> Permissions { get; set; }
        public List<string> Roles { get; set; }
        public RuoyiUser User { get; set; }
    }
    public class RuoyiUser
    {
        public bool Admin { get; set; }
        public string UserName { get; set; }
        public string Avatar { get; set; }
        public string DeptId { get; set; }
        public string UserStatus { get; set; }
    }
}
