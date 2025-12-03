using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Sarfha.Core.Entities.Identitity;
using Sarfha.Repository.Data;
using Sarfha.Repository.Identity;

namespace Sarfha.APIs.Helpers
{
    public class Seed
    {
      public static async void seedData(WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var services = scope.ServiceProvider;
            var loggerFactory = services.GetRequiredService<ILoggerFactory>();
            try
            {
                var context = services.GetRequiredService<StoreContext>();
                await context.Database.MigrateAsync();
                await StoreContextSeed.SeedAsync(context, loggerFactory);
              var identityContext = services.GetRequiredService<AppIdentityDbContext>();
                await identityContext.Database.MigrateAsync();

                var userManger = services.GetRequiredService<UserManager <AppUser>>();
                await AppIdentityDbContextSeed.SeedUserAsync(userManger);


            }
            catch (Exception ex)
            {

                var logger = loggerFactory.CreateLogger<Program>();
                logger.LogError(ex, ex.Message);
            }
        }
    }
}
