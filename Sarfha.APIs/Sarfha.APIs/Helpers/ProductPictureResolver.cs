using AutoMapper;
using Sarfha.APIs.Dtos;
using Sarfha.Core.Entities;

namespace Sarfha.APIs.Helpers
{
    public class ProductPictureResolver : IValueResolver<Product, ProductToReturnDto, string>
    {
        public IConfiguration Configuration { get; }
        public ProductPictureResolver(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        

        public string Resolve(Product source, ProductToReturnDto destination, string destMember, ResolutionContext context)
        {
            if (!string.IsNullOrEmpty(source.PictureUrl))
                return $"{Configuration ["BaseApiUrl"]}{source.PictureUrl}";
            return null ;
        }
    }
}
