namespace IMS.Models
{
    public class ProductImage
    {
        public int Id { get; set; }

        // Foreign Key to Product
        public int ProductId { get; set; }

        // Navigation Property
        public Product? Product { get; set; }

        // Optional Foreign Key to ProductOptionValue
        public int? ProductOptionValueId { get; set; }

        // Navigation Property
        public ProductOptionValue? ProductOptionValue { get; set; }

        public string ImageUrl { get; set; } = string.Empty;

        public string? AltText { get; set; }

        public int DisplayOrder { get; set; }

        public bool IsPrimary { get; set; }
    }
}