using System.ComponentModel.DataAnnotations;
using FashionHub.Models;

namespace FashionHub.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required]
        public string ProductName { get; set; }

        public string Brand { get; set; }

        public string Description { get; set; }

        public decimal Price { get; set; }

        public int Stock { get; set; }
        public bool IsNewArrival { get; set; } = false;
        public string? ImageUrl { get; set; }

        public int CategoryId { get; set; }

        public Category? Category { get; set; }
        // Models/Product.cs: add
        public string? Sizes { get; set; }   // e.g. "XS,S,M,L,XL"
        public string? Color { get; set; }   // e.g. "White"

        
        
    }
}