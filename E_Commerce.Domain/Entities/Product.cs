using E_Commerce.Domain.Entities.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Domain.Entities
{
    public class Product :BaseEntity<int>
    {
        public string Name { get; set; } = default!;
        public string Description { get; set; } = default!;
        public string PictureUrl { get; set; } = default!;
        public decimal Price { get; set; }

        // relationships

        // one to many relationship and mandatory from many side
        public ProductBrand ProductBrand { get; set; } = default!;
        public int ProductBrandId { get; set; }


        // one to many relationship and mandatory from many side
        public ProductType ProductType { get; set; } = default!;
        public int ProductTypeId { get; set; }

        // we should clarify that whether by convention and make i collection there if i need to catch that attribute 
        // or make it by fluent api if i do not need to catch that attribute
        // but we should mention the relation as it would understand it one to many




    }
}
