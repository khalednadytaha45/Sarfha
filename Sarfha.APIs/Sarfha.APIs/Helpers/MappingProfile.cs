using AutoMapper;
using Sarfha.APIs.Dtos;
using Sarfha.Core.Entities;
using Sarfha.Core.Entities.Identitity;
using Sarfha.Core.Entities.OrderAggregate;

namespace Sarfha.APIs.Helpers
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {
            CreateMap<Product, ProductToReturnDto>()
                .ForMember(d => d.ProductBrand, O => O.MapFrom(S => S.ProductBrand.Name))
              .ForMember(d => d.ProductType, O => O.MapFrom(S => S.ProductType.Name))
              .ForMember(d => d.PictureUrl, O => O.MapFrom<ProductPictureResolver>());

            CreateMap<AddressDto,Core.Entities.Identitity. Address>().ReverseMap();
            CreateMap<CustomerBasketDto, CustomerBasket>();
            CreateMap<BasketItemsDto, BasketItems>();
            CreateMap<AddressDto, Core.Entities.OrderAggregate.Address>();

            CreateMap<Order, OrderToReturnDto>()
                .ForMember(d => d.DeliveryMethod , O => O.MapFrom(S => S.DeliveryMethod.ShortName))
                .ForMember(d => d.DeliveryMethodCost , O => O.MapFrom(S => S.DeliveryMethod.Cost));


            CreateMap<OrderItem, OrderItemDto>()
                .ForMember(d => d.ProductId , O => O.MapFrom(S => S.Product.ProductId))
                .ForMember(d => d.ProductName, O => O.MapFrom(S => S.Product.ProductName))
                .ForMember(d => d.PictureUrl, O => O.MapFrom(S => S.Product.PictureUrl))
                .ForMember(d => d.PictureUrl , O => O.MapFrom<OrderItemPictureResolver>());


        }

    }
}
