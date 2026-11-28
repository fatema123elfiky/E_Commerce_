using E_Commerce.Domain.Contracts;

namespace E_Commerce.API.Extensions
{
    public static class WebApplicationExtension
    {
        public static async Task<WebApplication> SeedAndMigrateDataAsync(this WebApplication app)
        {
            // create scope and register scope
            //so wait that means first create scope to access from it the provided services
            //which helps me to deal with services of  DI container to access from it
            //which  helps me to get me the service of IDataSeeder and use it to seed
            using var scope = app.Services.CreateScope();
            var seeder = scope.ServiceProvider.GetRequiredKeyedService<IDataSeeder>("Catalog");

            await seeder.SeedDataAsync();

            return app;
        }
    }
}
