using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WorkspaceManagement.IRepository;

namespace WorkspaceManagement.Service
{
    public class BaseService<TEntity> : IBaseService<TEntity> where TEntity : class
    {
        private readonly IBaseRepository<TEntity> repository;

        public BaseService(IBaseRepository<TEntity> baserepository)
        {
            this.repository = baserepository;
        }

        public virtual TEntity Create(TEntity entity)
        {
           return repository.Create(entity);    
        }

        public virtual TEntity Delete(TEntity entity)
        {
            return repository.Delete(entity);
        }

        public virtual IEnumerable<TEntity> GetAll()
        {
            return repository.GetAll();
        }

        public virtual TEntity GetById(object id)
        {
            return repository.GetById(id);
        }

        public virtual TEntity Update(TEntity entity)
        {
            return repository.Update(entity);
        }
    }
}
