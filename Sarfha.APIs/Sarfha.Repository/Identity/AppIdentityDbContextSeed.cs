using Microsoft.AspNetCore.Identity;
using Sarfha.Core.Entities.Identitity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sarfha.Repository.Identity
{
    public class AppIdentityDbContextSeed
    {
        public static async Task SeedUserAsync(UserManager<AppUser> userManager) {
        if(!userManager.Users.Any()) {
                var user = new AppUser()
                {
                    DisplayName = "Khaled Nady" ,
                    Email = "Khaled.nady@linkdev.com" ,
                    UserName= "Khaled.nady" ,
                    PhoneNumber = "01113848159"

                };
                await userManager.CreateAsync(user , "Pa$$w0rd");
            
            }
        
        }
    }
}
