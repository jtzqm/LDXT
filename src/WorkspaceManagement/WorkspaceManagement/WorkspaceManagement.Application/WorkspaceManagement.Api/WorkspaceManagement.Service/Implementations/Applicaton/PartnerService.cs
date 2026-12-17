using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WorkspaceManagement.IRepository.Application;
using WorkspaceManagement.Models;
using WorkspaceManagement.Models.Dtos;
using WorkspaceManagement.Models.Entities.Application;
using WorkspaceManagement.Models.QueryModel;
using WorkspaceManagement.Service.Interfaces.Applicaton;

namespace WorkspaceManagement.Service.Implementations.Applicaton
{
    public class PartnerService : BaseService<PartnerEntity> ,IPartnerService
    {
        private readonly IPartnerRepository partnerRepository;
        private readonly IHttpContextAccessor httpContextAccessor;

        public PartnerService(IPartnerRepository partnerRepository, IHttpContextAccessor httpContextAccessor) : base(partnerRepository)
        {
            this.partnerRepository = partnerRepository;
            this.httpContextAccessor = httpContextAccessor;
        }

        public async Task<PageResult<PartnerDto>> GetPagePartnersAsync(PartnerListQuery query)
        {
            return await partnerRepository.GetPagePartnersAsync(query);
        }

        public override IEnumerable<PartnerEntity> GetAll()
        {
            if (httpContextAccessor.HttpContext.HasCompanyAllPermission())
            {
                return base.GetAll();
            }
            else
            {
                var companyId = httpContextAccessor.HttpContext.GetCompanyId();
                return partnerRepository.GetAll().Where(a => a.CompanyId == companyId);


            }
        }
    }
}
