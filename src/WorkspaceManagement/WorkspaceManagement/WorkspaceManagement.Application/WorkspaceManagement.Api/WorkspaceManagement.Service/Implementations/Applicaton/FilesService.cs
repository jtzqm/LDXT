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
    public class FilesService : BaseService<FilesEntity>, IFilesService
    {
        private readonly IFilesRepository _filesRepository;

        public FilesService(IFilesRepository filesRepository):base(filesRepository)
        {
            this._filesRepository = filesRepository;
        }

        public async  Task<bool> AddFiles(IEnumerable<FilesEntity> files)
        {
           return  await  _filesRepository.AddFiles(files);
        }
    }
}
