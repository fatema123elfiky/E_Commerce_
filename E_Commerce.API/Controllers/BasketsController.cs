using E_Commerce.Application.Contracts;
using E_Commerce.Application.DTOs.Baskets;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.API.Controllers
{
    
    public class BasketsController : ApiBaseController
    {
        private readonly IBasketService basketService;

        public BasketsController(IBasketService basketService)
        {
            this.basketService = basketService;
        }

        // baseurl / api / Baskets / id
        [HttpGet("{id}")]
        // for documentation
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(BasketDto),StatusCodes.Status200OK)]
        public async Task<ActionResult<BasketDto>> GetBasket(string id)
        {
            var result = await basketService.GetBasketAsync(id);
            return ToActionResult(result);
        }

        // baseurl / api / Baskets 
        [HttpPost]
                                                                        // passed in body
        public async Task<ActionResult<BasketDto>> CreateOrUpdateBasket(BasketDto basket)
        {
            var result = await basketService.CreateOrUpdateBasketAsync(basket);
            return ToActionResult(result);
        }

        // baseurl / api / Baskets / id
        [HttpDelete("{id}")]
        // we return bool as we did not apply result pattern
        public async Task<ActionResult<bool>> DeleteBasket(string id)
        {
            var result = await basketService.DeleteBasketAsync(id);
            return ToActionResult(result);
        }


    }
}
