using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WorkspaceManagement.IRepository;

namespace WorkspaceManagement.SqlRepository
{
    public class BaseRepository<TEntity> : IBaseRepository<TEntity> where TEntity : class
    {
        protected readonly WorkspaceDbContext _context;

        public BaseRepository(WorkspaceDbContext context)
        {
            _context = context;
        }
        public TEntity Create(TEntity entity)
        {
            var dbContext = _context;
            {
             
                var dbset = dbContext.Set<TEntity>();
                dbset.Add(entity);
                dbContext.SaveChanges();
                return entity;
            }
        }

        public TEntity Delete(TEntity entity)
        {
            var dbContext = _context;
            {
                var dbset = dbContext.Set<TEntity>();
                dbContext.Entry<TEntity>(entity).State = EntityState.Deleted;
                dbContext.SaveChanges();
                return entity;
            }
        }

        public IEnumerable<TEntity> GetAll()
        {
            var dbContext = _context;
            {
                var dbset= dbContext.Set<TEntity>();
                return dbset.ToList();
            }
        }

        public TEntity GetById(object id)
        {
            var dbContext = _context;
            {
                var dbset = dbContext.Set<TEntity>();
                return  dbset.Find(id);
            }
        }

        public TEntity Update(TEntity entity)
        {
            var dbContext = _context;
            {
                var dbset = dbContext.Set<TEntity>();
                dbset.Update(entity);
                dbContext.SaveChanges();
                return entity;
            }
        }
    }
}