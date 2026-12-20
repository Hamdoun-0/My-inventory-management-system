using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace IMS.Models
{
    public class ProductVariant
    {
        public int Id { get; set; }

        // Foreign Key
        public int ProductId { get; set; }

        // Navigation Property
        public Product? Product { get; set; }

        // Stock Keeping Unit
        public string SKU { get; set; } = string.Empty;

        [Precision(18, 2)]
        public decimal Price { get; set; }

        public int Quantity { get; set; }

        // Option values belonging to this variant
        public ICollection<ProductVariantOptionValue> OptionValues { get; set; }
            = new List<ProductVariantOptionValue>();
    }
}