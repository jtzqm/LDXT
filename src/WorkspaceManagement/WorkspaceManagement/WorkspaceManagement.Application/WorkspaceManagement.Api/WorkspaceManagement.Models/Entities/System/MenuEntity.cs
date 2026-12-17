using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WorkspaceManagement.Models.Entities.System
{
    [Table("tb_sys_menu")]
    public class MenuEntity  
    {
        [Key]
        public int IdentityId { get; set; }
        public int MenuId { get; set; }
        public int MenuParentId { get; set; }
        public string? MenuName { get; set; }
        public string? MenuIcon { get; set; }
       // public string MenuTarget { get; set; }
        public bool IsMenu { get; set; }
        /// <summary>
        /// 若依的组件名字
        /// </summary>
        public string? RuoyiComponent { get; set; }
        /// <summary>
        /// 暂不清楚?
        /// </summary>
        public string? RuoyiName { get; set; }
        /// <summary>
        ///  前段路径 的 uri(当RuoyiComponent =layout 时， 下面的子菜单 uri 会自动加上 这个path)
        /// </summary>
        public string? RuoyiPath { get; set; }

    }
}
