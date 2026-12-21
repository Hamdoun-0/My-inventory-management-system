
using System;
using System.Collections.Generic;
using System.Text;

namespace IMS.Models
{
    public class StockTransaction
    {
        public int Id { get; set; }
        public int Quantity {  get; set; }
        public string TransactionType {  get; set; }
        public DateTime TransactionDate{ get; set; }

    }
}