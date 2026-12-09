using E_Commerce.Application.Common;
using E_Commerce.Application.Contracts;
using E_Commerce.Application.DTOs.Products;
using E_Commerce.Application.DTOs.Requests;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.API.Controllers
{
    
    public class ProductsController : ApiBaseController
    {
        private readonly IProductService _productService;
        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }

        // baseurl --> local which differs --> domain of server
        // api/[products] -> api/[controller]
        // Get


        //baseurl/api/Products
        [HttpGet]

        // for documentation of swagger to show the status code and the type of response
        [ProducesResponseType(typeof(ProductDto),StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails),StatusCodes.Status404NotFound)]


        // take brand and type ID as query paramter , body , route parameter
        // query parameter is the best for filtering as allow nullable values
        // while route parameter is must to be assigned 

        // we made it from query as by default from body as complex parameter
        public async Task<ActionResult<PaginatedResult<ProductDto>>> GetAllProducts([FromQuery]ProductQueryParams queryParams)
        {
            var result = await _productService.GetAllProductsAsync(queryParams);
            return ToActionResult(result); // that Ok returns 200 status code with the result in file json
        }


        //baseurl/api/Products/id
        [HttpGet("{id}")] // point of diff
        public async Task<ActionResult<ProductDto>> GetProductById(int id)
        {
            var result = await _productService.GetProductByIdAsync(id);
            return ToActionResult(result);
        }


        //baseurl/api/Products/Types
        [HttpGet("Types")]
        public async Task<ActionResult<IReadOnlyList<TypeDto>>> GetAllTypes()
        {
            var result = await _productService.GetAllTypesAsync();
            return ToActionResult(result);
        }


        //baseurl/api/Products/Brands
        [HttpGet("Brands")]
        public async Task<ActionResult<IReadOnlyList<BrandDto>>> GetAllBrands()
        {
            var result = await _productService.GetAllBrandsAsync();
            return ToActionResult(result);
        }


    }
}
