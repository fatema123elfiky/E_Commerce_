using E_Commerce.Domain.Entities.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Domain.Contracts
{
    public interface IGenericRepository <TEntity,TKey> where TEntity : BaseEntity<TKey> , new()
    {
        public void Add(TEntity entity);
        public void Update(TEntity entity);
        public void Remove(TEntity entity);
        Task<TEntity?> GetByIdAsync(TKey id);
        Task<TEntity?> GetByIdAsync(ISpecifications<TEntity, TKey> spec);
        Task<IReadOnlyList<TEntity>> GetAllAsync();
        Task<IReadOnlyList<TEntity>> GetAllAsync(ISpecifications<TEntity,TKey> spec);
        Task<int> CountAsync(ISpecifications<TEntity,TKey> spec);
    }
}
