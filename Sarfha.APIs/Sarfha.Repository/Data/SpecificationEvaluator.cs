using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using Sarfha.Core.Entities;
using Sarfha.Core.Specification;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sarfha.Repository.Data
{
    public class SpecificationEvaluator<TEntity> where TEntity : BaseEntity
    {
        public static IQueryable<TEntity> GetQuery(IQueryable<TEntity> InputQuery, ISpecification<TEntity> Spec)
        {
            var query = InputQuery;
            if (Spec.Criteria != null)
                query = query.Where(Spec.Criteria);

            if (Spec.IsPagination)
                query = query.Skip(Spec.Skip).Take(Spec.Take);


            if (Spec.OrderBy != null)
                query = query.OrderBy(Spec.OrderBy);

            if (Spec.OrderByDescending != null)
                query = query.OrderByDescending(Spec.OrderByDescending);



            query = Spec.Includes.Aggregate(query, (currentQuery, IncludeExpression) => currentQuery.Include(IncludeExpression));

            return query;
        }
    }
}
