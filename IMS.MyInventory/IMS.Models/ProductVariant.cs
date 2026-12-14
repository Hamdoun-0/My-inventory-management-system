using System;
using System.Collections.Generic;
using System.Text;

namespace IMS.Models
{
    public class ProductVariant
    {
        public int Id { get; set; }
        public decimal Price { get; set; }
        public int Qunatity { get; set; }
        public int ProductId {  get; set; }
        public Product Product { get; set; }

    }
}
