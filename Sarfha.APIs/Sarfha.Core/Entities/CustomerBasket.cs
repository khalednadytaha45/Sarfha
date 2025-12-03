using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sarfha.Core.Entities
{
    public class CustomerBasket
    {
        public CustomerBasket(string id)
        {
            Id = id;
        }
        public string Id { get; set; }    //      Id => Guid
        public List<BasketItems> items { get; set; } = new List<BasketItems>();
        public int? DeliveryMethodId { get; set; }
        public decimal ShippingPrice { get; set; }

        public string PaymentIntentId { get; set; }
        public string ClientSecret { get; set; }

    }
}
