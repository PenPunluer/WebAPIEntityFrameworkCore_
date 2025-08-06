using System.ComponentModel.DataAnnotations;

namespace WebAPIEntityFrameworkCore.Models
{
    public class PostProduct
    {
        [Required]
        public string Name { get; set; } = string.Empty;
        [Required]
        public double Price { get; set; }
        [Required]
        [Range(0, int.MaxValue, ErrorMessage = "Qty must be 0 or greater.")]
        public int Qty { get; set; }
        [Required]
        public IFormFile Image { get; set; } = null!;
      
    }
}
