using System.Collections.Generic;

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
        public string Value { get; set; } = string.Empty;

        // Used when DisplayType is Color
        public string? ColorCode { get; set; }

        // Used when DisplayType is Image
        public string? SelectionImageUrl { get; set; }

        // Controls the order of values
        public int DisplayOrder { get; set; }

        // Variants that use this value
        public ICollection<ProductVariantOptionValue> ProductVariantOptions { get; set; }
            = new List<ProductVariantOptionValue>();

        // Gallery images associated with this option value
        public ICollection<ProductImage> Images { get; set; }
            = new List<ProductImage>();
    }
}