using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WorkspaceManagement.Models.Entities.Application
{
    [Table("tb_app_files")]
    public class FilesEntity
    {
        [Key]
        public string Id { get; set; }
        public DateTime CreateTime { get; set; }
        public long Size { get; set; }
        public string? FileName { get; set; }
        public string? FileFormat { get; set; }
        public string? FilePath { get; set; }
    }
}
