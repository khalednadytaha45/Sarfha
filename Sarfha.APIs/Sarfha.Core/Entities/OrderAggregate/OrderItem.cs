using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sarfha.Core.Entities.OrderAggregate
{
    public class OrderItem: BaseEntity
    {
        public OrderItem() { }
        public OrderItem(ProductItemOrders product, decimal price, int quantity)
        {
            Product = product;
            Price = price;
            Quantity = quantity;
        }

        public ProductItemOrders Product { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
    }
}
