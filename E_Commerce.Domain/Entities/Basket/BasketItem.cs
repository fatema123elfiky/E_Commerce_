using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Domain.Entities.Basket
{

    // that module will be in different database
    // it will be in caching database
    // as the ratio of adding in   --> 20 : 1000 from added carts is buyed

    // so this means dealing with cache which is non relational database is better
    // and many data is stored which is not important as just buyed
    // many requests will be sent to the database which is not important as just buyed

    public class BasketItem
    {
        public int Id { get; set; }

        // to know when we make order 
        // the name of product and also we could add id of product
        public string ProductName { get; set; } = default!;
        public string PictureUrl { get; set; } = default!;
        public int Price{ get; set; } = default!;
        public int Quantity{ get; set; } = default!;



    }
}
