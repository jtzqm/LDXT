using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using WorkspaceManagement.Models.Entities.Application;

namespace WorkspaceManagement.IRepository.Application
{
    public interface IFilesRepository : IBaseRepository<FilesEntity>
    {
        Task<IEnumerable<FilesEntity>> GetFilesAsync(Expression<Func<FilesEntity,bool>> expression);
        Task<bool> AddFiles(IEnumerable<FilesEntity> files);
    }
}
