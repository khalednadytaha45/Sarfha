using Microsoft.Extensions.Configuration;
using Sarfha.Core.Entities;
using Sarfha.Core.Entities.OrderAggregate;
using Sarfha.Core.Repositories;
using Sarfha.Core.Services;
using Sarfha.Core.Specification;
using Stripe;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Product = Sarfha.Core.Entities.Product;

namespace Sarfha.Service
{
    public class PaymentService : IPaymentService
    {
        private readonly IConfiguration _configuration;
        private readonly IBasketRepo _basketRepo;
        private readonly IUnitOfWork _unitOfWork;

        public PaymentService(IConfiguration configuration, IBasketRepo basketRepo, IUnitOfWork unitOfWork)
        {
           _configuration = configuration;
           _basketRepo = basketRepo;
           _unitOfWork = unitOfWork;
        }
        public async Task<CustomerBasket> CreateOrUpdatePaymentIntent(string basketId)
        {
            StripeConfiguration.ApiKey = _configuration["StripeSetting:SecretKey"];

            var basket = await _basketRepo.GetBasketAsync(basketId);
            if (basket == null) return null;
           
            var ShippingPrice = 0m;

            if (basket.DeliveryMethodId.HasValue)
            {
                var deliveryMethod = await _unitOfWork.Repository<DeliveryMethod>().GetByIdAsync(basket.DeliveryMethodId.Value);
                ShippingPrice = deliveryMethod.Cost;
                basket.ShippingPrice = ShippingPrice;

            }
            foreach (var item in basket.items)
            {
                var product = await _unitOfWork.Repository<Product>().GetByIdAsync(item.Id);
                if (item.Price != product.Price)
                    item.Price = product.Price;
            }
            var service = new PaymentIntentService();
            PaymentIntent intent;
            if (string.IsNullOrEmpty(basket.PaymentIntentId)) // إذا لم يكن هناك PaymentIntentId، قم بإنشاء واحد جديد
            {
                
                var option = new PaymentIntentCreateOptions()
                {
                    Amount = (long)basket.items.Sum(item => item.Quantity * item.Price * 100) + (long)ShippingPrice * 100,
                    Currency = "usd",
                    PaymentMethodTypes = new List<string>() { "card" }
                };
                try
                {

                    intent = await service.CreateAsync(option);
                    basket.PaymentIntentId = intent.Id;
                    basket.ClientSecret = intent.ClientSecret;
                }
                catch (StripeException ex)
                {
                    // طباعة الرسالة من Stripe
                    Console.WriteLine(ex.StripeError.Message);
                    throw;
                }
            }
            else // تحديث PaymentIntent موجود
            {
                var options = new PaymentIntentUpdateOptions()
                {
                    Amount = (long)basket.items.Sum(item => item.Quantity * item.Price * 100) + (long)ShippingPrice * 100
                };
                await service.UpdateAsync(basket.PaymentIntentId, options); // يجب أن يكون معرف الدفع صالحاً هنا
            }
            await _basketRepo.UpdateBasketAsync(basket);
            return basket;

        }

        public async Task<Order> UpdatePaymentIntentToSucceededOrFailed(string paymentIntentId, bool IsSucceeded)
        {
            var spec = new OrderByPaymentIntentIdSpecification(paymentIntentId);
            var order = await _unitOfWork.Repository<Order>().GetByIdWithSpecAsync(spec);
            if(IsSucceeded) 
               order.Status = OrderStatus.PaymentReceived;
            else 
                order.Status = OrderStatus.PaymentFailed;

            _unitOfWork.Repository<Order>().Update(order);
           await _unitOfWork.Complete(); 
           return order;
        }
    }
}
