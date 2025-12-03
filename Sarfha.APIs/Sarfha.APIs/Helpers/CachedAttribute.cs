using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Sarfha.Core.Services;
using System.Text;

namespace Sarfha.APIs.Helpers
{
    public class CachedAttribute : Attribute, IAsyncActionFilter
    {
        private readonly IResponseCashService _responseCashService;

        public  int _TimeToLiveInSecond { get; }

        public CachedAttribute(int TimeToLiveInSecond)
        {
           _TimeToLiveInSecond = TimeToLiveInSecond;
           
        }

       

        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
           var cacheService = context.HttpContext.RequestServices.GetRequiredService<IResponseCashService>(); 
            var cacheKey = GenerateCacheKeyFromRequest(context.HttpContext.Request);

            var cachedResponse = await cacheService.GetCashResponseAsync(cacheKey);
            if (!string.IsNullOrEmpty(cachedResponse))
            {
                var contentResult = new ContentResult()
                {
                    Content = cachedResponse,
                    ContentType = "application/json",
                   StatusCode = 200

                };
                context.Result= contentResult;
                return;
                
            }

           var executedEndPointContext = await next.Invoke(); ///will Execute the end Point

            if (executedEndPointContext.Result is OkObjectResult okObjectResult ) {
                await cacheService.CashResponseAsync(cacheKey, okObjectResult.Value, TimeSpan.FromSeconds(_TimeToLiveInSecond)) ;
            }
        }

        private string GenerateCacheKeyFromRequest(HttpRequest request)
        {
            var keyBuilder = new StringBuilder();
           keyBuilder.Append(request.Path);
            foreach ( var (key, value) in request.Query.OrderBy(x => x.Key) ) {
                keyBuilder.Append($"| {key}-{value}");
            }
            return keyBuilder.ToString();

        }
    }
}
