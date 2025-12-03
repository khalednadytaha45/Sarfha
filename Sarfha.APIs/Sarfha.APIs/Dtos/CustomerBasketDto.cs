using Sarfha.Core.Entities;
using System.ComponentModel.DataAnnotations;

namespace Sarfha.APIs.Dtos
{
    public class CustomerBasketDto
    {
        [Required]
        public string Id { get; set; }
        public List<BasketItemsDto> Items { get; set; } = new List<BasketItemsDto>();

        public int? DeliveryMethodId { get; set; }
        public decimal ShippingPrice { get; set; }

        public string PaymentIntentId { get; set; }
        public string ClientSecret { get; set; }
    }
}
