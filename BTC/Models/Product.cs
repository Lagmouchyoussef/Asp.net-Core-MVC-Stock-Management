using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BTC.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "The name is required")]
        [MaxLength(150)]
        public string Name { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")]
        [Range(0, 1000000, ErrorMessage = "Invalid price")]
        public decimal Price { get; set; }

        [Display(Name = "Quantity in stock")]
        [Range(0, int.MaxValue, ErrorMessage = "Invalid quantity")]
        public int Quantity { get; set; }

        [Display(Name = "Category")]
        [Required(ErrorMessage = "The category is required")]
        public int CategoryId { get; set; }

        [Display(Name = "Category")]
        public Category? Category { get; set; }
    }
}
