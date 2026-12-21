using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace IMS.Models
{
    public class ProductOption
    {
        public int Id { get; set; }

        // Owner-defined option name
        [Required(ErrorMessage = "Option name is required.")]
        [StringLength(100, ErrorMessage = "Option name cannot exceed 100 characters.")]
        public string Name { get; set; } = string.Empty;

        // Foreign Key
        public int ProductId { get; set; }

        // Navigation Property
        public Product? Product { get; set; }

        // How this option's values will be displayed
        public OptionDisplayType DisplayType { get; set; }

        // Controls the display order of options
        [Range(0, int.MaxValue, ErrorMessage = "Display order cannot be negative.")]
        public int DisplayOrder { get; set; }

        // Values belonging to this option
        public ICollection<ProductOptionValue> Values { get; set; }
            = new List<ProductOptionValue>();
    }
}