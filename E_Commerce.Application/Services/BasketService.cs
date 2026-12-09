using AutoMapper;
using E_Commerce.Application.Common;
using E_Commerce.Application.Contracts;
using E_Commerce.Application.DTOs.Baskets;
using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities.Basket;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Application.Services
{
    public class BasketService : IBasketService
    {
        private readonly IBasketRepository _basketRepository;
        private readonly IMapper mapper;

        public BasketService(IBasketRepository basketRepository,IMapper mapper)
        {
            _basketRepository = basketRepository;
            this.mapper = mapper;
        }
        public async Task<Result<BasketDto>> CreateOrUpdateBasketAsync(BasketDto basket, TimeSpan? TTL = null)
        {
            var customerBasket = mapper.Map<CustomerBasket>(basket);
            var basketResult = await _basketRepository.CreateOrUpdateBasketAsync(customerBasket, TTL);

            return basketResult == null ? Result<BasketDto>.Fail(Error.Failure("basket create failure", "can not create or update basket"))
                : Result<BasketDto>.Ok(basket);


        }

        public async Task<Result<bool>> DeleteBasketAsync(string basketId)
        {
            var result = await _basketRepository.DeleteBasketAsync(basketId);
            return result ? Result<bool>.Ok(true)
                : Result<bool>.Fail(Error.Failure("basket delete failure", "can not delete or update basket"));
        }

        public async Task<Result<BasketDto>> GetBasketAsync(string basketId)
        {
            var basket = await _basketRepository.GetBasketAsync(basketId);
           
            return basket == null ? Result<BasketDto>.Fail(Error.Failure("basket not found ", "basket not found"))
                : Result<BasketDto>.Ok(mapper.Map<BasketDto>(basket));
        }
    }
}
