using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WorkspaceManagement.Models.Entities.Application
{
    [Table("tb_app_customers")]
    public class CustomerEntity
    {
        [Key]
        public Guid Id { get; set; }
        public string CustomerName { get; set; }
        /// <summary>
        /// 客户来源（自营，合作商） 关联合作商Id
        /// </summary>
        public Guid? PartnerId { get; set; }

        public string? ProjectName { get; set; }
        public string? Remarks { get; set; }
        /// <summary>
        /// 客户等级评级（1-5级）
        /// </summary>
        public int? Score { get; set; }


       
    }

   

}
