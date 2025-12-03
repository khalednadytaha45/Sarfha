
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sarfha.APIs.Errors;
using Sarfha.APIs.Extensions;
using Sarfha.APIs.Helpers;
using Sarfha.APIs.Middelwares;
using Sarfha.Core.Repositories;
using Sarfha.Repository;
using Sarfha.Repository.Data;
using Sarfha.Repository.Identity;
using StackExchange.Redis;

namespace Sarfha.APIs
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);


            // Add services to the container.

            builder.Services.AddControllers();

            builder.Services.AddDbContext<StoreContext>(options =>
                 options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));


            builder.Services.AddDbContext<AppIdentityDbContext>(options =>
                  options.UseSqlServer(builder.Configuration.GetConnectionString("IdentityConnection")));
            

            builder.Services.AddSingleton<IConnectionMultiplexer>(S =>
            {
                var connection =ConfigurationOptions.Parse( builder.Configuration.GetConnectionString("Redis"));
                return ConnectionMultiplexer.Connect(connection);


            });
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("CorsPolicy", options =>
                {
                    options.AllowAnyHeader().AllowAnyMethod().WithOrigins(builder.Configuration["FrontBaseUrl"]);
                });
            });

            builder.Services.AddAppservices();
            builder.Services.AddIdentityService(builder.Configuration);

           


            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerDocumentation();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
                app.UseMiddleware<ExceptionMiddleware>();
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }
            Seed.seedData(app);
            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseCors("CorsPolicy");
            app.UseAuthentication();
            app.UseAuthorization();
          


            app.MapControllers();

            app.Run();

           
        }
    }
}
