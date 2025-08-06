using System.ComponentModel.DataAnnotations;

namespace WebAPIEntityFrameworkCore.Models
{
    public class PutProduct
    {
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Id must be greater than 0.")]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; } = string.Empty;
        [Required]
        public double Price { get; set; }
        [Required]
        [Range(0, int.MaxValue, ErrorMessage = "Qty must be 0 or greater.")]
        public int Qty { get; set; }
        public IFormFile Image { get; set; } = null!;
    }
}
