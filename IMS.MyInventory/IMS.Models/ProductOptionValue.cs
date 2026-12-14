using System;
using System.Collections.Generic;
using System.Text;

namespace IMS.Models
{
    public class ProductOptionValue
    {
        public int Id {  get; set; }
        public int OptionId {  get; set; }//forign key
        public ProductOption? ProductOption { get; set; }//navigate


        // Actual choice: Black, Red, Small, Large...
        public string Value { get; set; } = string.Empty;

        // Optional color code, for example #171717
        public string? ColorCode {  get; set; }


        // Controls the order of values
        public int DisplayOrder { get; set; }

        
    }
}
