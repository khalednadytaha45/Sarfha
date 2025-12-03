using Microsoft.Extensions.Logging;
using Sarfha.Core.Entities;
using Sarfha.Core.Entities.OrderAggregate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Sarfha.Repository.Data
{
    public class StoreContextSeed
    {
        public static async Task SeedAsync(StoreContext context, ILoggerFactory loggerFactory)
        {
            try
            {
                if(!context.ProductBrands.Any()) {

                    var brandsData = File.ReadAllText("../Sarfha.Repository/Data/DataSeed/brands.json");
                    var brands = JsonSerializer.Deserialize<List<ProductBrand>>(brandsData);
                    foreach (var brand in brands)
                    
                        context.Set<ProductBrand>().Add(brand);
                    
                }

                if (!context.ProductTypes.Any())
                {

                    var typesData = File.ReadAllText("../Sarfha.Repository/Data/DataSeed/types.json");
                    var types = JsonSerializer.Deserialize<List<ProductType>>(typesData);
                    foreach (var type in types)

                        context.Set<ProductType>().Add(type);

                }

                if (!context.Products.Any())
                {

                    var productsData = File.ReadAllText("../Sarfha.Repository/Data/DataSeed/products.json");
                    var products = JsonSerializer.Deserialize<List<Product>>(productsData);
                    foreach (var product in products)

                        context.Set<Product>().Add(product);

                }

                if (!context.DeliveryMethods.Any())
                {

                    var deliveryMethodData = File.ReadAllText("../Sarfha.Repository/Data/DataSeed/delivery.json");
                    var deliveryMethods = JsonSerializer.Deserialize<List<DeliveryMethod>>(deliveryMethodData);
                    foreach (var deliveryMethod in deliveryMethods)

                        context.Set<DeliveryMethod>().Add(deliveryMethod);

                }


                await context.SaveChangesAsync();

            }
            catch (Exception ex)
            {
                var logger = loggerFactory.CreateLogger<StoreContextSeed>();
                logger.LogError(ex ,ex.Message);
               
            }
           

        }
    }
}
