using Microsoft.EntityFrameworkCore;
using Sarfha.Core.Entities;
using Sarfha.Core.Repositories;
using Sarfha.Core.Specification;
using Sarfha.Repository.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sarfha.Repository
{
    public class GenericRepo<T> : IGenericRepo<T> where T : BaseEntity
    {
        private readonly StoreContext _context;

        public GenericRepo(StoreContext context)
        {
            _context = context;
        }

        public async Task<IReadOnlyList<T>> GetAllAsync()
              => await _context.Set<T>().ToListAsync();

        public async Task<T> GetByIdAsync(int id)
            // => await context.Set<T>().Where(item => item.Id == id).FirstOrDefaultAsync();
            => await _context.Set<T>().FindAsync(id);


        public async Task<IReadOnlyList<T>> GetAllWithSpecAsync(ISpecification<T> spec)
           => await ApplySpecification(spec).ToListAsync();


        public async Task<T> GetByIdWithSpecAsync(ISpecification<T> spec)
        => await ApplySpecification(spec).FirstOrDefaultAsync();



        public async Task<int> GetCountAsync(ISpecification<T> spec)
        => await ApplySpecification(spec).CountAsync();




        private IQueryable<T> ApplySpecification(ISpecification<T> spec)
        {
            return SpecificationEvaluator<T>.GetQuery(_context.Set<T>(), spec);
        }

        public async Task CreateAsync(T entity)
              => await _context.Set<T>().AddAsync(entity);


        public async void Update(T entity)
       => _context.Set<T>().Update(entity);
        //=> _context.Entry(entity).State = EntityState.Modified;

        public void Delete(T entity)
        => _context.Set<T>().Remove(entity);

    }
}
