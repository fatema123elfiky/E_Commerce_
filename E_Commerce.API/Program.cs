
using E_Commerce.API.Extensions;
using E_Commerce.Application.Extensions;
using E_Commerce.Domain.Contracts;
using E_Commerce.Infrastructure.Extensions;
using Microsoft.Extensions.FileProviders;

namespace E_Commerce.API
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
           

            builder.Services.Configure<Application.Resolvers.PictureUrlResolver.UrlSetting>(builder.Configuration.GetSection("UrlSetting"));
            // DI part before build
            builder.Services.RegisterInfrastructure(builder.Configuration);
            builder.Services.AddApplicationService();


            var app = builder.Build();

            // for less code we extended
            await app.SeedAndMigrateDataAsync();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            { 
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            // we add that middleware to get static files which is by default wwwroot folder, but we can change it by passing options to the UseStaticFiles method

            app.UseStaticFiles(new StaticFileOptions()
            {
                                                        // here means API as root and Files folder
                FileProvider = new PhysicalFileProvider(Path.Combine(builder.Environment.ContentRootPath,"Files")),
                RequestPath = "/Files"
            });

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
