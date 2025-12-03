using AutoMapper;
using Sarfha.APIs.Dtos;
using Sarfha.Core.Entities;
using Sarfha.Core.Entities.OrderAggregate;

namespace Sarfha.APIs.Helpers
{
    public class OrderItemPictureResolver : IValueResolver<OrderItem, OrderItemDto, string>
    {
        public IConfiguration Configuration { get; }
        public OrderItemPictureResolver(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public string Resolve(OrderItem source, OrderItemDto destination, string destMember, ResolutionContext context)
        {
            if (!string.IsNullOrEmpty(source.Product.PictureUrl))
                return $"{Configuration["BaseApiUrl"]}{source.Product.PictureUrl}";
            return null;
        }
    }
}
