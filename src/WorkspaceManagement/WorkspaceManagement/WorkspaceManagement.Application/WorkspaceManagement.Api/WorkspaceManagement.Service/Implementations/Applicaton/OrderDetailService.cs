using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WorkspaceManagement.IRepository.Application;
using WorkspaceManagement.Models.Entities.Application;
using WorkspaceManagement.Service.Interfaces.Applicaton;

namespace WorkspaceManagement.Service.Implementations.Applicaton
{
    public class OrderDetailService : BaseService<OrderDetailEntity>, IOrderDetailService
    {
        private readonly IOrderDetailRepository detailRepository;
        public OrderDetailService(IOrderDetailRepository detailRepository):base(detailRepository)
        {
            this.detailRepository = detailRepository;
        }
    }
}
