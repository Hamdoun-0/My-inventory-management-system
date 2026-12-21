using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
namespace IMS.Models
{
    public class ProductOptionValue
    {
        public int Id { get; set; }

        // Foreign Key
        public int ProductOptionId { get; set; }

        // Navigation Property
        public ProductOption? ProductOption { get; set; }

        // Owner-defined value title
        [Required(ErrorMessage = "Option value is required.")]
        [StringLength(100, ErrorMessage = "Option value cannot exceed 100 characters.")]
        public string Value { get; set; } = string.Empty;

        // Used when DisplayType is Color
        public string? ColorCode { get; set; }

        // Used when DisplayType is Image
        public string? SelectionImageUrl { get; set; }

        // Controls the order of values
        [Range(0, int.MaxValue, ErrorMessage = "Display order cannot be negative.")]
        public int DisplayOrder { get; set; }

        // Variants that use this value
        public ICollection<ProductVariantOptionValue> ProductVariantOptions { get; set; }
            = new List<ProductVariantOptionValue>();

        // Gallery images associated with this option value
        public ICollection<ProductImage> Images { get; set; }
            = new List<ProductImage>();
    }
}