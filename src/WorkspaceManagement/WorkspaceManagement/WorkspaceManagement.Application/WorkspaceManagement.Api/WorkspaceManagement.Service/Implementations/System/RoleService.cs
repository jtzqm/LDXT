using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WorkspaceManagement.IRepository;
using WorkspaceManagement.IRepository.System;
using WorkspaceManagement.Models.Entities.System;
using WorkspaceManagement.Models.FrontModels;
using WorkspaceManagement.Service.Interfaces.System;

namespace WorkspaceManagement.Service.Implementations.System
{
    public class RoleService : BaseService<RoleEntity>, IRoleService
    {
        private readonly IHttpContextAccessor httpContextAccessor;
        private readonly IRoleRepository roleRepository;
        public RoleService(IRoleRepository baserepository, IHttpContextAccessor httpContextAccessor, IUserRepository userRepository) : base(baserepository)
        {
            roleRepository = baserepository;
            this.httpContextAccessor = httpContextAccessor;
        }
       

        public bool CreateRole(CreateRole role)
        {
            var companyId = httpContextAccessor.HttpContext.GetCompanyId();
            var roleEntity = new RoleEntity()
            {
                Remarks = role.Remarks,
                RoleName = role.RoleName,
                CompanyId= companyId
            };
              roleRepository.Create(roleEntity);
            return true;
        }

        public async Task<IEnumerable<RoleEntity>> GetByCompanyId(int companyId)
        {
            var datas = (base.GetAll()).Where(item => item.CompanyId == companyId);
            return datas;
        }
    }
}
