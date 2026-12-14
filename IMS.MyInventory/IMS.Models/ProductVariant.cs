using System;
using System.Collections.Generic;
using System.Text;

namespace IMS.Models
{
    public class ProductVariant
    {
        public int Id { get; set; }
        public string SKU {  get; set; } = string.Empty;
        public string? Color {  get; set; }
        public string? Size { get; set; }
        public decimal Price { get; set; }
        public int Qunatity { get; set; }
        public int ProductId {  get; set; }//Foreign Key from product

        // Navigate from ProductVariant To Product
        public Product? Product { get; set; }

        public ICollection<ProductImage> Images { get; set; }
         = new List<ProductImage>();


    }
}
