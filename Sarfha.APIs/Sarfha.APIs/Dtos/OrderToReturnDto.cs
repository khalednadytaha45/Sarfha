using Sarfha.Core.Entities.OrderAggregate;

namespace Sarfha.APIs.Dtos
{
    public class OrderToReturnDto
    {
        public int Id { get; set; }

        public string BuyerEmail { get; set; }
        public DateTimeOffset OrderDate { get; set; } 
        public string Status { get; set; } 
        public Address ShippingAddress { get; set; }

        // public DeliveryMethod DeliveryMethod { get; set; } //Navigational property [one]
        public string DeliveryMethod { get; set; }
        public decimal DeliveryMethodCost { get; set; }

        public ICollection<OrderItemDto> Items { get; set; }  //Navigational property [many]
        public decimal Subtotal { get; set; }
        public string PaymentIntentId { get; set; }

        public decimal Total { get; set; }
    }
}
