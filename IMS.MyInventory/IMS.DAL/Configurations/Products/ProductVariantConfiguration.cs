using IMS.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IMS.DAL.Configurations.Products
{
    public class ProductVariantConfiguration
        : IEntityTypeConfiguration<ProductVariant>
    {
        public void Configure(EntityTypeBuilder<ProductVariant> builder)
        {
            // Product -> ProductVariant (One-to-Many)
            builder.HasOne(pv => pv.Product)
                .WithMany(p => p.ProductVariants)
                .HasForeignKey(pv => pv.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            // SKU must be unique within the same product when provided.
            builder.HasIndex(pv => new { pv.ProductId, pv.SKU })
                .IsUnique()
                .HasFilter("[SKU] IS NOT NULL");

            // Database-level validation rules.
            builder.ToTable(t =>
            {
                t.HasCheckConstraint(
                    "CK_ProductVariants_Price",
                    "[Price] >= 0");

                t.HasCheckConstraint(
                    "CK_ProductVariants_Quantity",
                    "[Quantity] >= 0");
            });
        }
    }
}