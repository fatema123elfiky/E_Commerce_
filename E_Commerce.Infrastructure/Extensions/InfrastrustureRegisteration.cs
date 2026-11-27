using E_Commerce.Infrastructure.Data.Contexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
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

            return services;
        }
    }
}
