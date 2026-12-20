namespace IMS.Models
{
    public class ProductVariantOptionValue
    {
        public int Id { get; set; }

        // Foreign Key to ProductVariant
        public int ProductVariantId { get; set; }

        // Navigation Property
        public ProductVariant? ProductVariant { get; set; }

        // Foreign Key to ProductOptionValue
        public int ProductOptionValueId { get; set; }

        // Navigation Property
        public ProductOptionValue? ProductOptionValue { get; set; }
    }
}