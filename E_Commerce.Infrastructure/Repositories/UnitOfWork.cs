using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities.Common;
using E_Commerce.Infrastructure.Data.Contexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Infrastructure.Repositories
{
    internal class UnitOfWork : IUnitOfWork
    {
        private readonly Dictionary<string, object> repos = [];
        private readonly ECommerceDbContext dbContext;
     
        public UnitOfWork(ECommerceDbContext dbContext,IProductRepository productRepository)
        {
            this.dbContext = dbContext;
            this.productRepository = productRepository;
        }

        public IProductRepository productRepository { get; }

        public IGenericRepository<TEntity, TKey> GetRepository<TEntity, TKey>() where TEntity : BaseEntity<TKey>, new()
        {
            var typeName = typeof(TEntity).Name;

            if (repos.TryGetValue(typeName, out var repo))
                return (IGenericRepository<TEntity, TKey>)repo;

            var newRepo = new GenericRepository<TEntity, TKey>(dbContext);
            repos[typeName] = newRepo;
            return newRepo;
        }

        public async Task<int> SaveChangesAsync()
        {
            return await dbContext.SaveChangesAsync();
        }
    }
}
