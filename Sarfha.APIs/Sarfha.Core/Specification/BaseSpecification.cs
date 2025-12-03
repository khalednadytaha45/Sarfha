using Sarfha.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Sarfha.Core.Specification
{
    public class BaseSpecification<T> : ISpecification<T> where T : BaseEntity
    {
       

        //automatic property : ::[clr]:generate backing field
        public Expression<Func<T, bool>> Criteria { get; set ; }
        public List<Expression<Func<T, object>>> Includes { get ; set; } =  new List<Expression<Func<T, object>>>();
        public Expression<Func<T, object>> OrderBy { get ; set ; }
        public Expression<Func<T, object>> OrderByDescending { get ; set ; }
        public int Skip { get; set; }
        public int Take { get; set; }
        public bool IsPagination { get; set; }


        //constructor any product
        public BaseSpecification()
        {
           
        }

        //constructor only product
        public BaseSpecification(Expression<Func<T,bool>> criteria) 
        {
            Criteria = criteria;
           
        }

        public void AddOrderBy(Expression<Func<T, object>> orderByExpression)
        {
            OrderBy = orderByExpression;
        }

        public void AddOrderByDescending(Expression<Func<T, object>> orderByDescendingExpression)
        {
           OrderByDescending = orderByDescendingExpression;
        }

        public void ApplyPagination(int skip , int take)
        {
            IsPagination = true;
            Skip = skip;
            Take = take;
        }

    }
}
