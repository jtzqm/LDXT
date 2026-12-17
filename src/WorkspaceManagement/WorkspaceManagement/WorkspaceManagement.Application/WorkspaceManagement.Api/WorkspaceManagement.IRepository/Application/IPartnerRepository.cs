using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WorkspaceManagement.Models;
using WorkspaceManagement.Models.Dtos;
using WorkspaceManagement.Models.Entities.Application;
using WorkspaceManagement.Models.Entities.System;
using WorkspaceManagement.Models.QueryModel;

namespace WorkspaceManagement.IRepository.Application
{
    public interface IPartnerRepository : IBaseRepository<PartnerEntity>
    {
        Task<PageResult<PartnerDto>> GetPagePartnersAsync(PartnerListQuery query);
     
    }
}
