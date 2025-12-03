using AutoMapper;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Sarfha.APIs.Dtos;
using Sarfha.APIs.Errors;
using Sarfha.APIs.Helpers;
using Sarfha.Core.Entities;
using Sarfha.Core.Repositories;
using Sarfha.Core.Specification;
using Sarfha.Repository.Data;

namespace Sarfha.APIs.Controllers
{
   
    public class ProductsController : BaseApiController
    {
        private readonly IGenericRepo<Product> _productRepo;
        private readonly IGenericRepo<ProductBrand> _brandsRepo;
        private readonly IGenericRepo<ProductType> _typesRepo;
        private readonly IMapper _mapper;

        public ProductsController(IGenericRepo<Product> productRepo,IGenericRepo<ProductBrand> brandsRepo ,
            IGenericRepo<ProductType> typesRepo , IMapper mapper)
        {
            _productRepo = productRepo;
            _brandsRepo = brandsRepo;
            _typesRepo = typesRepo;
            _mapper = mapper;
        }
        [CachedAttribute(600)]
       
        [HttpGet]
        public async Task <ActionResult<Pagination<ProductToReturnDto>>> GetProduct([FromQuery] ProductSpecParams productParams)
        {
            var spec = new ProductWithBrandAndTypeSpecification(productParams);
            var products = await _productRepo.GetAllWithSpecAsync(spec);
            var countSpec = new ProductWithFiltersForCountSpecification(productParams);
            var count = await _productRepo.GetCountAsync(countSpec);
            var Data = _mapper.Map<IEnumerable<Product>, IReadOnlyList<ProductToReturnDto>>(products);
            return Ok(new Pagination<ProductToReturnDto>(productParams.PageIndex,productParams.PageSize, count, Data));
        }
        [CachedAttribute(600)]
        [HttpGet("{id}")]
        public async Task<ActionResult<ProductToReturnDto>> GetProductById(int id)
        {
            var spec = new ProductWithBrandAndTypeSpecification(id);
            var product = await _productRepo.GetByIdWithSpecAsync(spec);
            if (product == null) return NotFound(new ApiResponse(404));
            return Ok(_mapper.Map<Product, ProductToReturnDto>(product));
        }
        [CachedAttribute(600)]
        [HttpGet("brands")]
        public async Task< ActionResult<IReadOnlyList<ProductBrand>>> GetBrands()
        {
         var brands =  await _brandsRepo.GetAllAsync();
            return Ok(brands);
        }
        [CachedAttribute(600)]
        [HttpGet("types")]
        public async Task<ActionResult<IReadOnlyList<ProductType>>> GetTypes()
        {  
            var types = await _typesRepo.GetAllAsync();
            return Ok(types);
        }

    }
}
