
using WorkspaceManagement.Models;
using WorkspaceManagement.Models.Entities.Application;
using WorkspaceManagement.Models.QueryModel;

namespace WorkspaceManagement.Service.Interfaces.Applicaton
{
    public interface IFilesService : IBaseService<FilesEntity>
    {
        Task<bool> AddFiles(IEnumerable<FilesEntity> files);
    }
}
