using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BackendServiceHub.Models
{
    public class Product : BaseEntity<Product>
    {
        [Required]
        [MaxLength(100)]
        [MinLength(2)]
        public string Name { get; set; } = string.Empty;

        [Required]
        public decimal Price { get; set; }
        
        [MaxLength(500)]
        [MinLength(5)]
        public string Description { get; set; } = string.Empty;
        
        [Required]
        public int Stock { get; set; }

        public Product() { }

        public Product(string name, decimal price, string description, int stock)
        {
            Name = name;
            Price = price;
            Description = description;
            Stock = stock;
        }
    }
}