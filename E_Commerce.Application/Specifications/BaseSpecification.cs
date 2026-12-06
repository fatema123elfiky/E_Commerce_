using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Application.Specifications
{
    public abstract class BaseSpecification<TEntity, TKey> : ISpecifications<TEntity, TKey> where TEntity : BaseEntity<TKey>, new()
    {
        public ICollection<Expression<Func<TEntity, object>>> IncludeExpressions { get; } = [];

        public Expression<Func<TEntity, bool>> Criteria { get; private set; } 

        protected BaseSpecification(Expression<Func<TEntity, bool>> cond)
        {
            Criteria = cond;
        }

        // not to be seen outside and that operation  done by concerte specifications
        // why ? i think for single responsibility principle and to make the base class more generic and not to be aware of the concerte specifications
        protected void AddInclude(Expression<Func<TEntity, object>> include)
        {
            IncludeExpressions.Add(include);
        }
    }
}
