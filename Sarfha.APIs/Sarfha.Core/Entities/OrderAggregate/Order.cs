using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sarfha.Core.Entities.OrderAggregate
{
    public class Order:BaseEntity
    {
        public Order() { }
        public Order(string buyerEmail,  Address shippingAddress, DeliveryMethod deliveryMethod, IReadOnlyList<OrderItem> items, decimal subtotal, string paymentIntentId)
        {
            BuyerEmail = buyerEmail;
            ShippingAddress = shippingAddress;
            DeliveryMethod = deliveryMethod;
            Items = items;
            Subtotal = subtotal;
            PaymentIntentId = paymentIntentId;
        }

        public string BuyerEmail { get; set; }
        public DateTimeOffset OrderDate { get; set; } = DateTimeOffset.Now;
        public OrderStatus Status { get; set; } = OrderStatus.Pending;
        public Address ShippingAddress { get; set; }

        public DeliveryMethod DeliveryMethod { get; set; } //Navigational property [one]
        public IReadOnlyList<OrderItem> Items { get; set; }  //Navigational property [many]
        public decimal Subtotal { get; set; }
        public string PaymentIntentId { get; set; }

        public decimal GetTotal()
            =>Subtotal + DeliveryMethod.Cost;

    }
}
