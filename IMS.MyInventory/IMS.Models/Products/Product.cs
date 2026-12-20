using System.Collections.Generic;

namespace IMS.Models
{
    public class Product
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        // Foreign Key
        public int CategoryId { get; set; }

        // Navigation Property
        public Category? Category { get; set; }

        // All variants belonging to this product
        public ICollection<ProductVariant> ProductVariants { get; set; }
            = new List<ProductVariant>();

        // General and option-specific product images
        public ICollection<ProductImage> ProductImages { get; set; }
            = new List<ProductImage>();

        // Options such as Color, Size, Rice Type, etc.
        public ICollection<ProductOption> Options { get; set; }
            = new List<ProductOption>();
    }
}