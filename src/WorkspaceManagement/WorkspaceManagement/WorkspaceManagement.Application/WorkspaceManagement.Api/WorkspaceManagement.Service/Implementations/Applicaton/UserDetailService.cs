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
    public class UserDetailService : BaseService<UserDetailEntity>, IUserDetailService
    {
        private readonly IUserDetailRepository detailRepository;
        public UserDetailService(IUserDetailRepository detailRepository):base(detailRepository)
        {
            this.detailRepository = detailRepository;
        }
        public async Task<bool> DeleteUserDetail(Guid userId)
        {
            return await detailRepository.DeleteUserDetail(userId);
        }

        public async Task<UserDetailEntity> GetUserDetail(Guid userId)
        {
              return await detailRepository.GetUserDetail(userId);
        }
    }
}
