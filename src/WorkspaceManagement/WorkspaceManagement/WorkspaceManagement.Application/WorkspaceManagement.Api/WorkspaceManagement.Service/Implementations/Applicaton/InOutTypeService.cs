using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WorkspaceManagement.IRepository;
using WorkspaceManagement.IRepository.Application;
using WorkspaceManagement.Models.Entities.Application;
using WorkspaceManagement.Service.Interfaces.Applicaton;

namespace WorkspaceManagement.Service.Implementations.Applicaton
{
    public class InOutTypeService : BaseService<InOutTypeEntity>, IInOutTypeService
    {
        private readonly IInOutTypeRepository inOutTypeRepository;
        public InOutTypeService(IInOutTypeRepository baserepository) : base(baserepository)
        {
            inOutTypeRepository = baserepository;
        }
    }
}
