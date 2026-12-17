using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WorkspaceManagement.Models.Entities.Application;

namespace WorkspaceManagement.Models.Dtos
{
    public class UpdateOrderDetailDto
    {
        public OrderDetailEntity OrderDetail { get; set; }
        public int MyProperty { get; set; }
    }
}
