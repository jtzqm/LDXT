using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WorkspaceManagement.Models.Entities.Application;
using WorkspaceManagement.Models.FrontModels;

namespace WorkspaceManagement.Models.Dtos
{
    public class OrderDetailDto
    {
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
        public List<Guid> OrderUserIds { get; set; }

        public IEnumerable<UserOrderEntity> OrderPostUsers { get; set; }   
        public List<DepartmentUserDto> OrderUsers { get; set; }
    }
}
