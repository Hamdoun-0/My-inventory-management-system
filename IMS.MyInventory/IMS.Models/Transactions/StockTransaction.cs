using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace IMS.Models.Transactions
{
    public class StockTransaction
    {
        public int Id { get; set; }
        //Foreign Key
        public int ProductVariantId { get; set; }
        // Navigation Property
        public ProductVariant? ProductVariant { get; set; }
        // Transaction quantity cannot be negative.
        [Range(0, int.MaxValue, ErrorMessage = "Quantity cannot be negative.")]
        public int Quantity { get; set; }

        public StockTransactionType TransactionType { get; set; }

        // Automatically assigned by the database using UTC time.
        [Required]
        public DateTime TransactionDate { get; set; }

    }
}