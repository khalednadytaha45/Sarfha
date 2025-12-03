using Microsoft.AspNetCore.Mvc;
using Sarfha.APIs.Errors;
using Sarfha.APIs.Helpers;
using Sarfha.Core.Repositories;
using Sarfha.Core.Services;
using Sarfha.Repository;
using Sarfha.Service;

namespace Sarfha.APIs.Extensions
{
    public static class AppServiceExtensions
    {
        public static IServiceCollection AddAppservices(this IServiceCollection services)
        {
            // Add services to the container.

            services.AddSingleton(typeof(IResponseCashService), typeof(ResponseCacheService));
            services.AddScoped(typeof(IOrderService), typeof(OrderService));
            services.AddScoped(typeof(IUnitOfWork), typeof(UnitOfWork));
            services.AddScoped<IPaymentService, PaymentService>();

            services.AddScoped(typeof(ITokenService), typeof(TokenService));
            services.AddScoped(typeof(IBasketRepo), typeof(BasketRepo));
            services.AddScoped(typeof(IGenericRepo<>), typeof(GenericRepo<>));
            services.AddAutoMapper(typeof(MappingProfile));




            services.Configure<ApiBehaviorOptions>(options =>
            {
                options.InvalidModelStateResponseFactory = (actionContext) =>
                {
                    var errors = actionContext.ModelState.Where(M => M.Value.Errors.Count() > 0)
                                                         .SelectMany(M => M.Value.Errors)
                                                         .Select(E => E.ErrorMessage)
                                                         .ToArray();
                    var validationErrorResponse = new ApiValidationErrorResponse()
                    {
                        Errors = errors
                    };
                    return new BadRequestObjectResult(validationErrorResponse);
                };
            });






            return services;
        }
        


    }
}
