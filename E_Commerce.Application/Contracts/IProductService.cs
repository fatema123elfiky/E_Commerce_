using E_Commerce.Application.Common;
using E_Commerce.Application.DTOs.Products;


namespace E_Commerce.Application.Contracts
{
    public interface IProductService
    {
        Task<Result<IReadOnlyList<ProductDto>>> GetAllProductsAsync();
        Task<Result<ProductDto>> GetProductByIdAsync(int id);
        Task<Result<IReadOnlyList<BrandDto>>> GetAllBrandsAsync();
        Task<Result<IReadOnlyList<TypeDto>>> GetAllTypesAsync();
    }
}
