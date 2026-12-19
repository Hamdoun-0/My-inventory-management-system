using System;
using System.Collections.Generic;
using System.Text;

namespace IMS.Models
{
    public class ProductOption
    {
        public int Id {  get; set; }
        public string Name { get; set; } = string.Empty;
        public int ProductId {  get; set; }
        public Product? product { get; set; }

        // Controls the order of options on the product page
        public int DispalyOrder {  get; set; }
        public ICollection<ProductOptionValue> Values { get; set; }
         = new List<ProductOptionValue>();



    }
}
