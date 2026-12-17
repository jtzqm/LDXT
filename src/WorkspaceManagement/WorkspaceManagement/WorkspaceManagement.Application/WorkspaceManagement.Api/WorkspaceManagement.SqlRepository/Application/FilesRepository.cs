using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using WorkspaceManagement.IRepository.Application;
using WorkspaceManagement.Models.Entities.Application;

namespace WorkspaceManagement.SqlRepository.Application
{
    public class FilesRepository : BaseRepository<FilesEntity>, IFilesRepository
    {
        public FilesRepository(WorkspaceDbContext context) : base(context) { }

        public async Task<bool> AddFiles(IEnumerable<FilesEntity> files)
        {
            var context = _context;
            {
                await context.Files.AddRangeAsync(files);
                await context.SaveChangesAsync();
                return true;
            }
        }

        public async Task<IEnumerable<FilesEntity>> GetFilesAsync(Expression<Func<FilesEntity, bool>> expression)
        {
            var context = _context;
            {
              return  await context.Files.Where(expression).ToListAsync();
            }
        }
    }
}