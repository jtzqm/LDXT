using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WorkspaceManagement.Models.Entities.System
{
    /// <summary>
    /// 操作审计日志（只记录写操作元数据：谁 / 何时 / 哪个接口 / 来源 IP / 状态码 / 耗时）
    /// </summary>
    [Table("tb_sys_operlog")]
    public class OperLogEntity
    {
        [Key]
        public long Id { get; set; }
        public Guid? UserId { get; set; }
        public string? UserCode { get; set; }
        public string Method { get; set; } = "";
        public string Path { get; set; } = "";
        public string? Ip { get; set; }
        public int StatusCode { get; set; }
        public int ElapsedMs { get; set; }
        public DateTime CreateTime { get; set; }
    }
}
