using System;
using System.Collections.Generic;
using System.Text;

namespace IMS.Models
{
    public class ProductImage
    {
        public int Id {  get; set; }

        // Required: every image belongs to a product
        public int ProductId { get; set; }//ForeignKey
        public Product? Product { get; set; }

        // Optional: image may also belong to a specific variant
        public int? ProductVariantId { get; set; }
        public ProductVariant? ProductVariant { get; set; }

        public string ImageUrl { get; set; } = string.Empty;
        public string? AltText { get; set; }
        public int DispalyOrder {  get; set; }
        public bool IsPrimary {  get; set; }

        
    }
}
