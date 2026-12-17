using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WorkspaceManagement.IRepository.Application;
using WorkspaceManagement.Models.Entities.Application;

namespace WorkspaceManagement.SqlRepository.Application
{
    public class InOutTypeRepository : BaseRepository<InOutTypeEntity>, IInOutTypeRepository
    {
        public InOutTypeRepository(WorkspaceDbContext context) : base(context) { }


    }
}