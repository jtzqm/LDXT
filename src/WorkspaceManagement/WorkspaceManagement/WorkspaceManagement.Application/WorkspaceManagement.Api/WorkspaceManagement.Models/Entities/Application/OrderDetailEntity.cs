using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WorkspaceManagement.Models.Entities.Application
{
    [Table("tb_app_orderdetail")]
    public class OrderDetailEntity
    {
        [Key]
        public int Id { get; set; }
        public Guid OrderId { get; set; }
        /// <summary>
        /// 总业绩
        /// </summary>
        public decimal? TotalAmount { get; set; }
        /// <summary>
        /// 发放提成
        /// </summary>
        public decimal? PayAmount { get; set; }
     
    }
}
