using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sarfha.Core.Entities
{
    public class Product :BaseEntity
    {

        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public string PictureUrl { get; set;}
        //[ForeignKey("ProductBrand")]
        public int ProductBrandId { get; set; }   // int ::   not allow null
        public ProductBrand ProductBrand { get; set; } //navigational property [one]
        //[ForeignKey("ProductType")]
        public int ProductTypeId { get; set; }  // int ::   not allow null
        public ProductType ProductType { get; set; } //navigational property  [one]
    }
}
