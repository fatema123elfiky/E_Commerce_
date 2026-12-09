using System.ComponentModel.DataAnnotations;

namespace E_Commerce.Application.DTOs.Baskets
{
    public class BasketItemDto
    {

        [Required(ErrorMessage = "Product ID is required")]
        public int Id { get; set; }

        [Required(ErrorMessage = "Product Name is required")]
        public string ProductName { get; set; } = default!;
        public string PictureUrl { get; set; } = default!;

        [Range(1,double.MaxValue)]
        public int Price { get; set; } = default!;
        [Range(1, 50)]
        public int Quantity { get; set; } = default!;
    }
}