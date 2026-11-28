

using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities;
using E_Commerce.Domain.Entities.Common;
using E_Commerce.Infrastructure.Data.Contexts;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace E_Commerce.Infrastructure.DataSeeding
{
    internal class CatalogDataSeeder(ECommerceDbContext dbcontext) : IDataSeeder
    {
        public async Task SeedDataAsync()
        {
            try
            {
                // get pending migration to apply them 
                // we will do it here not in program , be flexible
                var PendingMigrations = await dbcontext.Database.GetPendingMigrationsAsync();
                if (PendingMigrations.Any())
                    await dbcontext.Database.MigrateAsync();

                                            // .net08 path   -  dataseed folder path 
                var seedRoot = Path.Combine(AppContext.BaseDirectory, "DataSeed");

                // before seeding products as , products conatin reference keys
                await SeedIfEmpty<ProductBrand, int>(seedRoot, "brands.json");
                await SeedIfEmpty<ProductType, int>(seedRoot, "types.json");

                await SeedIfEmpty<Product, int>(seedRoot, "products.json");

                await dbcontext.SaveChangesAsync();
                return;

            }
            catch(Exception ex)
            {
                return;
            }
        }

        // we would make private method in case no much files we seed it 
        // but if we make much seed from different files , we would make it 
        // in class and static method to be used by all classes

        private async Task SeedIfEmpty<T,Tkey>(string rootPath , string fileName)  where T : BaseEntity<Tkey>
        {

            // DbSet<T> implements IQueryable<T>,
            if (await dbcontext.Set<T>().AnyAsync())
                return;// there should be logger here

            var filePath = Path.Combine(rootPath, fileName);

            // we would read from json and inject it inside db
            // through deserializer
            // last time we took the whole json in string "readalltext"
            // then we deserialized it , but now different
            // we used which takes string , now we will use directly from file
            // through filestream

            using var fileStream = File.OpenRead(filePath);

            var options = new JsonSerializerOptions()
            {
                PropertyNameCaseInsensitive = true
            };
                                                       // to list of T-src of json"filestream"
            // so deserialize from json to list of type
            var items = await JsonSerializer.DeserializeAsync<List<T>>(fileStream,options);

            if (items?.Any() ?? false)
                dbcontext.Set<T>().AddRange(items);


        }

    }
}
