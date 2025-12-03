using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Sarfha.APIs.Dtos;
using Sarfha.APIs.Errors;
using Sarfha.Core.Entities.OrderAggregate;
using Sarfha.Core.Services;
using Stripe;

namespace Sarfha.APIs.Controllers
{
    [Authorize]
    public class PaymentController : BaseApiController
    {
        private readonly IPaymentService _paymentService;
        private readonly ILogger<PaymentController> _logger;

        public PaymentController(IPaymentService paymentService, ILogger<PaymentController> logger)
        {
            _paymentService = paymentService;
           _logger = logger;
        }
        [Authorize]
        [HttpPost("{basketId}")]
        public async Task<ActionResult<CustomerBasketDto>> CreateOrUpdatePaymentIntent(string basketId)
        {
            var basket = await _paymentService.CreateOrUpdatePaymentIntent(basketId);
            if (basket == null) return BadRequest(new ApiResponse(400));
            return Ok(basket);
        }


        [HttpPost("webhook")]
        public async Task<ActionResult> StripeWebHook()
        {
            var json = await new StreamReader(HttpContext.Request.Body).ReadToEndAsync();
           
                var stripeEvent = EventUtility.ConstructEvent(json,
                    Request.Headers["Stripe-Signature"], "");

                PaymentIntent intent;
                Order order;

                // Handle the event
                switch (stripeEvent.Type)
                {
                   
                    case Events.PaymentIntentSucceeded:
                        intent = (PaymentIntent)stripeEvent.Data.Object;
                      order =  await _paymentService.UpdatePaymentIntentToSucceededOrFailed(intent.Id, true);
                        _logger.LogInformation("payment intent succeeded ya pasha", order.Id, intent.Id);
                        break;
                    case Events.PaymentIntentPaymentFailed:
                        intent = (PaymentIntent)stripeEvent.Data.Object;
                        order = await _paymentService.UpdatePaymentIntentToSucceededOrFailed(intent.Id, false);
                        _logger.LogInformation("payment intent Failed ya pasha", order.Id, intent.Id);
                        break;
                }


                return new EmptyResult();
            }
          
        }
    }

