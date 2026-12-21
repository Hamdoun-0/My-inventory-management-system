using System;
using System.Collections.Generic;
using System.Text;

namespace IMS.Models.Transactions
{
    public class StockTransaction
    {
        public int Id { get; set; }
        //Foreign Key
        public int ProductVariantId { get; set; }
        // Navigation Property
        public ProductVariant? ProductVariant { get; set; }
        public int Quantity {  get; set; }

        public StockTransactionType TransactionType { get; set; }
        public DateTime TransactionDate{ get; set; }

    }
}