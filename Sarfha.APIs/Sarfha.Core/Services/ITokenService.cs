using Microsoft.AspNetCore.Identity;
using Sarfha.Core.Entities.Identitity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sarfha.Core.Services
{
    public interface ITokenService
    {
        Task<string> CreateToken(AppUser user , UserManager<AppUser> userManager);
    }
}
