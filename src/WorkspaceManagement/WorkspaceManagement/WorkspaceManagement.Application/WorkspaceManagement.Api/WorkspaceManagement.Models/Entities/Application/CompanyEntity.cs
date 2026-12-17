using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WorkspaceManagement.Models.Entities.Application
{
    [Table("tb_app_company")]
    public class CompanyEntity
    {
        [Key]
        public int Id { get; set; }
        public string CompanyName { get; set; }
        public string? Remarks { get; set; }
    }
}
