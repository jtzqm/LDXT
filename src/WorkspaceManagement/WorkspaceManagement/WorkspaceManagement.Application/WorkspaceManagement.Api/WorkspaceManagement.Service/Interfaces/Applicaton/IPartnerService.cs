using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WorkspaceManagement.Models.Dtos;
using WorkspaceManagement.Models;
using WorkspaceManagement.Models.Entities.Application;
using WorkspaceManagement.Models.QueryModel;

namespace WorkspaceManagement.Service.Interfaces.Applicaton
{
    public interface IPartnerService :IBaseService<PartnerEntity>
    {
        Task<PageResult<PartnerDto>> GetPagePartnersAsync(PartnerListQuery query);
    }
}
