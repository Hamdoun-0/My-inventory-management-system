using IMS.Models.Transactions;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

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
        [StringLength(50, ErrorMessage = "SKU cannot exceed 50 characters.")]
        public string? SKU { get; set; }

        // Price must be zero or greater.
        [Range(typeof(decimal), "0", "9999999999999999.99",
            ErrorMessage = "Price cannot be negative.")]
        [Precision(18, 2)]
        public decimal Price { get; set; }

        // Available stock quantity cannot be negative.
        [Range(0, int.MaxValue,
            ErrorMessage = "Quantity cannot be negative.")]
        public int Quantity { get; set; }

        // Option values belonging to this variant
        public ICollection<ProductVariantOptionValue> OptionValues { get; set; }
            = new List<ProductVariantOptionValue>();

        // Transactions belonging to this variant
        public ICollection<StockTransaction> StockTransactions { get; set; }
            = new List<StockTransaction>();
    }
}