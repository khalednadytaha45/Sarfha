using Sarfha.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Sarfha.Core.Specification
{
    public interface ISpecification< T> where T : BaseEntity
    {
        //                      :: بيتكون من حاجتين  query ال
        //                       1-includes
        //                       2-where condition
        //signiture for property
        public Expression<Func<T, bool>> Criteria { get; set; }  //    ::::بعينة product   لو انا بجيب value  بتبقى ب  Criteria ال 
                                 //                                      product  لو انا بجيب كل ال   null  وبتبقى ب 
        public List<Expression<Func<T ,object>>> Includes { get; set; }//  [ProductBrand] بتاع ال   navigational property   بتبقى شايله ال  Includes  وال
                                                                       //  [ProductType] بتاع ال   navigational property وال
        public Expression<Func<T, object>> OrderBy { get; set; } // p=> p.price
        public Expression<Func<T, object>> OrderByDescending { get; set; }

        public int Skip { get; set; }
        public int Take { get; set; }
        public bool IsPagination { get; set; }
    }
}
