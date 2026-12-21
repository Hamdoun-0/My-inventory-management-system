using IMS.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IMS.DAL.Configurations.Products
{
    public class ProductVariantOptionValueConfiguration
        : IEntityTypeConfiguration<ProductVariantOptionValue>
    {
        public void Configure(EntityTypeBuilder<ProductVariantOptionValue> builder)
        {
            // ProductVariant -> ProductVariantOptionValue
            // Do not automatically delete join records when deleting a variant.
            // The BLL must delete dependent join records first.
            builder.HasOne(pvov => pvov.ProductVariant)
                .WithMany(pv => pv.OptionValues)
                .HasForeignKey(pvov => pvov.ProductVariantId)
                .OnDelete(DeleteBehavior.NoAction);

            // ProductOptionValue -> ProductVariantOptionValue
            // Do not automatically delete join records when deleting an option value.
            // The BLL must delete dependent join records first.
            builder.HasOne(pvov => pvov.ProductOptionValue)
                .WithMany(pov => pov.ProductVariantOptions)
                .HasForeignKey(pvov => pvov.ProductOptionValueId)
                .OnDelete(DeleteBehavior.NoAction);

            // Prevent duplicate connections between the same variant and option value.
            builder.HasIndex(pvov => new
            {
                pvov.ProductVariantId,
                pvov.ProductOptionValueId
            }).IsUnique();
        }
    }
}