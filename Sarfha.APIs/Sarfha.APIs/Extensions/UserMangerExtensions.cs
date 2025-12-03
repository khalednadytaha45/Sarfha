using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Sarfha.Core.Entities.Identitity;
using System.Security.Claims;

namespace Sarfha.APIs.Extensions
{
    public static class UserMangerExtensions
    {
        public static async Task<AppUser> FindUserWithAddressByEmailAsync(this UserManager<AppUser> userManager, ClaimsPrincipal User)
        {
            var email = User.FindFirstValue(ClaimTypes.Email);
            var user = await userManager.Users.Include(x => x.Address).SingleOrDefaultAsync(x => x.Email == email);
            return user;

        }

    }
}
