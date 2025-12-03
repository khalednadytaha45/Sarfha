using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Sarfha.APIs.Errors;
using Sarfha.Repository.Data;

namespace Sarfha.APIs.Controllers
{
    public class BugyController : BaseApiController
    {
        private readonly StoreContext context;

        public BugyController(StoreContext context)
        {
            this.context = context;
        }
        [HttpGet("notFound")]
        public ActionResult GetNotFoundRequest()
        {
            var product = context.Products.Find(100);
            if (product == null) 
            return NotFound(new ApiResponse(404));
            return Ok(product);

        }
        [HttpGet("serverError")]
        public ActionResult GetServerError() {
            var product = context.Products.Find(100);
            var productToReturn = product.ToString();  //will throw Exception[]

            return Ok(productToReturn);
        }
        [HttpGet("badRequest")]
        public ActionResult GetBadRequest()
        {
            return BadRequest(new ApiResponse(400));
        }
        [HttpGet("badRequest/{id}")]
        public ActionResult GetBadRequestId(int id) //Validation Error
        {
            return Ok();
        }
    }
}
