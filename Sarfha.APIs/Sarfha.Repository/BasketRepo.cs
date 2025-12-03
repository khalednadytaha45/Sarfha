using Sarfha.Core.Entities;
using Sarfha.Core.Repositories;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Sarfha.Repository
{
    public class BasketRepo : IBasketRepo
    {
        private readonly IDatabase _databaseRedis;

        public BasketRepo(IConnectionMultiplexer redis)
        {
            _databaseRedis = redis.GetDatabase();
        }
        public async Task<bool> DeleteBasketAsync(string basketId)
         => await _databaseRedis.KeyDeleteAsync(basketId);
       
        public async Task<CustomerBasket> GetBasketAsync(string basketId)
        {
           var basket = await _databaseRedis.StringGetAsync(basketId);
            return basket.IsNullOrEmpty ? null : JsonSerializer.Deserialize<CustomerBasket>(basket);
        }

        public async Task<CustomerBasket> UpdateBasketAsync(CustomerBasket basket)
        {
           var CreatedOrUpdated = await _databaseRedis.StringSetAsync(basket.Id , JsonSerializer.Serialize(basket), TimeSpan.FromDays(30));
            if (CreatedOrUpdated == false) return null;
            return await GetBasketAsync(basket.Id);
        }
    }
}
