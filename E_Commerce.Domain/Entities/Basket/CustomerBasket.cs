using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Domain.Entities.Basket
{
    public class CustomerBasket
    {
        public string Id { get; set; } // it will be string as it will be guid
        public ICollection<BasketItem> Items { get; set; } = []; // we initialize it to avoid null reference exception when adding items to the basket as no framework will be used to initialize it as in entity framework
    }
}
