using Microsoft.AspNetCore.Http.HttpResults;
using Sarfha.Core.Entities;
using Sarfha.Core.Entities.OrderAggregate;
using Sarfha.Core.Repositories;
using Sarfha.Core.Services;
using Sarfha.Core.Specification;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sarfha.Service
{
    public class OrderService : IOrderService
    {
        private readonly IBasketRepo _basketRepo;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPaymentService _paymentService;

        //private readonly IGenericRepo<Product> _productRepo;
        //private readonly IGenericRepo<DeliveryMethod> _deliveryMethodRepo;
        //private readonly IGenericRepo<Order> _orderRepo;

        public OrderService(IBasketRepo basketRepo,IUnitOfWork unitOfWork, IPaymentService paymentService)
            //IGenericRepo<Product> productRepo,
            //IGenericRepo<DeliveryMethod> deliveryMethodRepo,
            //IGenericRepo<Order> orderRepo)
        {
            _basketRepo = basketRepo;
           _unitOfWork = unitOfWork;
           _paymentService = paymentService;
            // _productRepo = productRepo;
            //_deliveryMethodRepo = deliveryMethodRepo;
            // _orderRepo = orderRepo;
        }

      

        public async Task<Order> CreateOrderAsync(string buyerEmail, string basketId, int deliveryMethodId, Address ShippingAddress)
        {
            // 1. Get Basket from Baskets Repo

            var basket = await _basketRepo.GetBasketAsync(basketId);

            // 2. Get Selected items at Basket from Products Repo

            var orderItems = new List<OrderItem>();
            foreach (var item in basket.items)
            {
                var product = await _unitOfWork.Repository<Product>().GetByIdAsync(item.Id);
                var productItemOrdered = new ProductItemOrders(product.Id, product.Name, product.PictureUrl);
                var orderItem = new OrderItem(productItemOrdered, product.Price, item.Quantity);
                orderItems.Add(orderItem);
            }
            // 3. calculate SubTotal

            var subTotal = orderItems.Sum(item => item.Price * item.Quantity);


            // 4. Get Delivery Method from DeliveryMethods Repo


            var deliverMethod = await _unitOfWork.Repository<DeliveryMethod>().GetByIdAsync(deliveryMethodId);

            // 5. Create Order 

            var spec = new OrderByPaymentIntentIdSpecification(basket.PaymentIntentId);
            var existingOrder = await _unitOfWork.Repository<Order>().GetByIdWithSpecAsync(spec);

            if (existingOrder != null)
            {
                _unitOfWork.Repository<Order>().Delete(existingOrder);
                await _paymentService.CreateOrUpdatePaymentIntent(basketId);
            }

            var order = new Order(buyerEmail, ShippingAddress, deliverMethod, orderItems, subTotal, basket.PaymentIntentId);
            await _unitOfWork.Repository<Order>().CreateAsync(order);


            //Save DataBase [TODO]
            var result = await _unitOfWork.Complete();
            if (result <= 0) return null;
            return order;
        }



       public async Task<Order> GetOrderByIdForUserAsync(int orderId, string buyerEmail)
        {
            var spec = new OrderWithItemsAndDeliveryMethodSpecification(orderId, buyerEmail);
            var order = await _unitOfWork.Repository<Order>().GetByIdWithSpecAsync(spec);
            return order;

        }

        public async Task<IReadOnlyList<Order>> GetOrderForUserAsync(string buyerEmail)
        {
            var spec = new OrderWithItemsAndDeliveryMethodSpecification(buyerEmail);
            var orders = await _unitOfWork.Repository<Order>().GetAllWithSpecAsync(spec);
            return orders;
        }

        public async Task<IReadOnlyList<DeliveryMethod>> GetDeliveryMethodsAsync()
        {
            var deliverMethod = await _unitOfWork.Repository<DeliveryMethod>().GetAllAsync();
            return deliverMethod;
        }
    }
}









