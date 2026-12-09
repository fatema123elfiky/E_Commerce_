using E_Commerce.Application.DTOs.Requests;
using E_Commerce.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Application.Specifications
{

    // we made it separate from ProductWithTypeAndBrandSpec as we want to count the total number of products
    // that match the filter criteria without pagination
    // and no include also 
    // but also we could make ctr there but because purpose of that specification for including another data
    // i think ctr is allowed
    public class ProductCountSpecifications : BaseSpecification<Product,int>
    {
        public ProductCountSpecifications(ProductQueryParams queryParams) :
            base(p => (!queryParams.BrandId.HasValue || queryParams.BrandId == p.ProductBrandId)
                  && (!queryParams.TypeId.HasValue || queryParams.TypeId == p.ProductTypeId)
                  && (string.IsNullOrEmpty(queryParams.SearchValue) || p.Name.ToLower().Contains(queryParams.SearchValue.ToLower())) // search for containing letters with that word 
                 )
        {
            
        }
    }
}
