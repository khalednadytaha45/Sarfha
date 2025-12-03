using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Sarfha.APIs.Dtos;
using Sarfha.Core.Entities;
using Sarfha.Core.Repositories;

namespace Sarfha.APIs.Controllers
{
   
    public class BasketController :BaseApiController
    {
        private readonly IBasketRepo _basketRepo;
        private readonly IMapper _mapper;

        public BasketController(IBasketRepo basketRepo, IMapper mapper)
        {
           _basketRepo = basketRepo;
           _mapper = mapper;
        }
        [HttpGet]
        public async Task<ActionResult<CustomerBasket>> GetBasketById(string id)
        {
            var basket = await _basketRepo.GetBasketAsync(id);
            return Ok(basket ?? new CustomerBasket(id));
        }
        [HttpPost]
        public async Task<ActionResult<CustomerBasket>> UpdateBasket(CustomerBasketDto basket)
        {
            var mappedBasket = _mapper.Map<CustomerBasketDto, CustomerBasket>(basket);
          var updatedOrCreatedBasket = await _basketRepo.UpdateBasketAsync(mappedBasket);
            return Ok(updatedOrCreatedBasket);
        }
        [HttpDelete]
        public async Task DeletBasket(string id)
         => await _basketRepo.DeleteBasketAsync(id);
    }
}
