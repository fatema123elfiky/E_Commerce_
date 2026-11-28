using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Domain.Contracts
{
    // we made it interface as maybe also many classes 
    // implement it so same method for different types of seeding
    public interface IDataSeeder
    {
        Task SeedDataAsync();
    }
}
