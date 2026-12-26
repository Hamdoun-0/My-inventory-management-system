using System.ComponentModel.DataAnnotations;

namespace IMS.Models
{
    public class ProductImage
    {
        public int Id { get; set; }

        // Foreign Key to Product
        public int ProductId { get; set; }

        // Navigation Property
        public Product? Product { get; set; }

        // Optional Foreign Key to ProductOptionValue
        public int? ProductOptionValueId { get; set; }

        // Navigation Property
        public ProductOptionValue? ProductOptionValue { get; set; }
        
        [Required(ErrorMessage = "Image URL is required.")]
        [StringLength(2048, ErrorMessage = "Image URL cannot exceed 2048 characters.")]
        public string ImageUrl { get; set; } = string.Empty;

        public string? AltText { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Display order cannot be negative.")]
        public int DisplayOrder { get; set; }

        public bool IsPrimary { get; set; }
    }
}