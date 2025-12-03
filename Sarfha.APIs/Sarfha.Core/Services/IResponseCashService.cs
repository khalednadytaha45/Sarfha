using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sarfha.Core.Services
{
    public interface IResponseCashService
    {
        Task CashResponseAsync(string cacheKey, object response, TimeSpan timeToLive);
        Task<string> GetCashResponseAsync(string cacheKey);
    }
}
