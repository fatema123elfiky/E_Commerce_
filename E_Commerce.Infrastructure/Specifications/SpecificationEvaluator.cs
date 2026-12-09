using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities.Common;
using Microsoft.EntityFrameworkCore;



namespace E_Commerce.Infrastructure.Specifications
{
    public static class SpecificationEvaluator
    {
        public static IQueryable<TEntity> CreateQuery<TEntity, Tkey>(IQueryable<TEntity> InputQuery , ISpecifications<TEntity,Tkey> spec) where TEntity : BaseEntity<Tkey>, new()
        {
            
            var query = InputQuery;
            if(spec!=null)
            {
                // where before include
                if(spec.Criteria != null)
                {
                    query = query.Where(spec.Criteria);
                }


                if (spec.IncludeExpressions.Any())
                {
                    foreach(var expression in spec.IncludeExpressions)
                    {
                        query = query.Include(expression);
                    }
                    // query = spec.IncludeExpressions.Aggregate(query, (current, include) => current.Include(include));
                }

                if(spec.OrderBy != null)
                {
                    query = query.OrderBy(spec.OrderBy);
                }

                if(spec.OrderByDescending != null)
                {
                    query = query.OrderByDescending(spec.OrderByDescending);
                }


                // after order and filteration then apply pagination
                if (spec.IsPaginated)
                {
                    query = query.Skip(spec.Skip).Take(spec.Take);
                }
            }
            return query;
        }
    }
}
