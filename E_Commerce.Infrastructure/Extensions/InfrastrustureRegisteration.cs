using E_Commerce.Domain.Contracts;
using E_Commerce.Infrastructure.Data.Contexts;
using E_Commerce.Infrastructure.DataSeeding;
using E_Commerce.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Infrastructure.Extensions
{
    public static class InfrastrustureRegisteration
    {

        // extension  method to service
        public static IServiceCollection RegisterInfrastructure(this IServiceCollection services , IConfiguration configure )
        {
            services.AddDbContext<ECommerceDbContext>(options =>
            {
                options.UseSqlServer(configure.GetConnectionString("DefaultConnection"));
            });

            // we could not make that  as IDataSeeder has many implements it 
            // so it would be confused , do for that resaon there is another way to 
            // distinguish
            //services.AddScoped<IDataSeeder, CatalogDataSeeder>();
            //services.AddScoped<IDataSeeder, CacheDataSeeder>();


            // distiguish through key
            services.AddKeyedScoped<IDataSeeder, CatalogDataSeeder>("Catalog");
            
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<IProductRepository, ProductRepository>();

            services.AddSingleton<IConnectionMultiplexer>(config =>
                {
                    return ConnectionMultiplexer.Connect(configure.GetConnectionString("RedisConnection")!);
                });
            services.AddScoped<IBasketRepository, BasketRepository>();
            return services;
        }
    }
}
