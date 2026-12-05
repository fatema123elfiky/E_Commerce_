using AutoMapper;
using E_Commerce.Application.DTOs.Products;
using E_Commerce.Domain.Entities;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Application.Resolvers
{
    public class PictureUrlResolver : IValueResolver<Product, ProductDto, string>
    {
        private readonly UrlSetting options;

        public PictureUrlResolver(IOptions<UrlSetting> options)
        {
            this.options = options.Value;
        }
        public string Resolve(Product source, ProductDto destination, string destMember, ResolutionContext context)
        {
            // source => images/products/ClassicBlackDressPants.png
            // return => baseurl/Files/images/products/ClassicBlackDressPants.png
            var baseUrl = options.BaseUrl.TrimEnd('/');
            var path = source.PictureUrl.TrimStart('/');

            return $"{baseUrl}/Files/{path}";
        }

        public class UrlSetting
        {
            public string BaseUrl { get; set; }
        }


    }
}
