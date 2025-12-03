using Sarfha.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sarfha.Core.Specification
{
    public class ProductWithBrandAndTypeSpecification:BaseSpecification<Product>
    {
        //this constructor is used for Get All Products
        public ProductWithBrandAndTypeSpecification(ProductSpecParams productParams)
          : base(p =>
                 (string.IsNullOrEmpty(productParams.Search) || p.Name.ToLower().Contains(productParams.Search))&&
                 (!productParams.brandId.HasValue || p.ProductBrandId ==productParams. brandId.Value )&&
                 (!productParams.typeId.HasValue  || p.ProductTypeId == productParams.typeId.Value)
        )
        {
            Includes.Add(p => p.ProductBrand);
            Includes.Add(p => p.ProductType);

            //totalProducts = 100
            //pageSize      = 10
            //pageIndex     = 2
            ApplyPagination(productParams.PageSize * (productParams.PageIndex - 1), productParams.PageSize);


            if(!string.IsNullOrEmpty(productParams.Sort))
            {
                switch (productParams.Sort)
                {
                    case "priceAsc" :
                        AddOrderBy(P => P.Price);
                        break;
                    case "PriceDisc" :
                        AddOrderByDescending(P => P.Price);
                        break;

                    default:
                        AddOrderBy(P => P.Name);
                        break;
                }
            }



        }
        // this constructor is used for a specific product
        public ProductWithBrandAndTypeSpecification(int id):base(p => p.Id ==id)
        {
            Includes.Add(p => p.ProductBrand);
            Includes.Add(p => p.ProductType);


        }

    }
}
