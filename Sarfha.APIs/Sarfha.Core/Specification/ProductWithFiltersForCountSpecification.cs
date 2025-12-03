using Sarfha.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sarfha.Core.Specification
{
    public class ProductWithFiltersForCountSpecification: BaseSpecification<Product>
    {
        public ProductWithFiltersForCountSpecification(ProductSpecParams ProductParams) 
            : base(p =>
             (string.IsNullOrEmpty(ProductParams.Search) || p.Name.ToLower().Contains(ProductParams.Search)) &&
            (!ProductParams.brandId.HasValue || p.ProductBrandId == ProductParams.brandId.Value) &&
            (!ProductParams.typeId.HasValue || p.ProductTypeId == ProductParams.typeId.Value)
        )
        {

        }
    }
}
