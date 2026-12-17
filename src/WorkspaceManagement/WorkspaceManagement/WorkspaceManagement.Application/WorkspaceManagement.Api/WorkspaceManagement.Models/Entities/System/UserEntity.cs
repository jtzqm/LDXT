using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
 

namespace WorkspaceManagement.Models.Entities.System
{
    [Table("tb_sys_user")]
    public class UserEntity 
    {
        [Key]
        public Guid Id { get; set; }
        public int? DepartmentId { get; set; }
        public int RoleId { get; set; }
        public string UserCode { get; set; }
        public string UserName { get; set; }
        public string Pwd { get; set; }
        public string? Remarks { get; set; }
        public bool Deleted { get; set; }
        public DateTime CreateTime { get; set; }
        public UserStatusEnum UserStatus { get; set; }
        public int? CompanyId { get; set; }
        public bool? Locked { get; set; }

        /// <summary>
        /// 令牌版本号：写入 JWT 的 tv 声明。登出 / 改密 / 角色权限变更时自增，
        /// 使已签发的旧令牌立即失效（无需等 2 小时过期）。
        /// </summary>
        public int TokenVersion { get; set; }

    }
    public enum UserStatusEnum
    {
       Online=1,
       Busy=2,
       Offline=3,
    }
}
