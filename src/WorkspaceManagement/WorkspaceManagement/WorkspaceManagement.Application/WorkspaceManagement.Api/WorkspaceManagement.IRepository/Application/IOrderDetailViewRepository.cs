using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using WorkspaceManagement.Models.Entities.Application;
using WorkspaceManagement.Models.QueryModel.Performance;
using WorkspaceManagement.Models.Views;

namespace WorkspaceManagement.IRepository.Application
{
    public interface IOrderDetailViewRepository
    {

        Task<IEnumerable<OrderDetailView>> GetDepartmentReport(DeptQuery query);

        Task<IEnumerable<OrderDetailView>> GetPartnerReport(PartnerQuery query,int companyId);
    }
}
