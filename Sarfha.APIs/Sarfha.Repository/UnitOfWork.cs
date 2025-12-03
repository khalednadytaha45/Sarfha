using Sarfha.Core.Entities;
using Sarfha.Core.Repositories;
using Sarfha.Repository.Data;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sarfha.Repository
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly StoreContext _context;
        private Hashtable _repositories;
        public UnitOfWork(StoreContext context)
        {
           _context = context;
        }
        public async Task<int> Complete()
          =>await _context.SaveChangesAsync();

        public void Dispose()
        {
           _context.Dispose();
        }

        public IGenericRepo<TEntity> Repository<TEntity>() where TEntity : BaseEntity
        {
           if(_repositories == null)
                _repositories = new Hashtable();
            var type = typeof(TEntity).Name;
            if (!_repositories.ContainsKey(type))
            {
                var repository = new GenericRepo<TEntity>(_context);
                _repositories.Add(type, repository);
            }
            return (IGenericRepo<TEntity>) _repositories[type];
        }
    }
}
