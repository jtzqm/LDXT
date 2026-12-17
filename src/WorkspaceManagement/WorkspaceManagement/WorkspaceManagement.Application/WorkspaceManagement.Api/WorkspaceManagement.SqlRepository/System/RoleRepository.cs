using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WorkspaceManagement.IRepository.System;
using WorkspaceManagement.Models.Entities.System;

namespace WorkspaceManagement.SqlRepository.System
{
    public class RoleRepository:BaseRepository<RoleEntity> , IRoleRepository
    {
        public RoleRepository(WorkspaceDbContext context) : base(context) { }


    }
}