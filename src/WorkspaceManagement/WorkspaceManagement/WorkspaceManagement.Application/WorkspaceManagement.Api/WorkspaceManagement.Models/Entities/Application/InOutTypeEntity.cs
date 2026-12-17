using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WorkspaceManagement.Models.Entities.Application
{
    [Table("tb_app_inouttype")]
    public class InOutTypeEntity
    {
        public int Id { get; set; }
        public string IOName { get; set; }
    }
}
