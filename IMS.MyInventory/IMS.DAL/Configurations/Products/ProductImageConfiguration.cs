using IMS.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IMS.DAL.Configurations.Products
{
    public class ProductImageConfiguration
        : IEntityTypeConfiguration<ProductImage>
    {
        public void Configure(EntityTypeBuilder<ProductImage> builder)
        {
            // Product -> ProductImage
            // A product can have zero or many images.
            builder.HasOne(pi => pi.Product)
                .WithMany(p => p.ProductImages)
                .HasForeignKey(pi => pi.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            // ProductOptionValue -> ProductImage
            // An image can optionally belong to an option value.
            builder.HasOne(pi => pi.ProductOptionValue)
                .WithMany(pov => pov.Images)
                .HasForeignKey(pi => pi.ProductOptionValueId)
                .OnDelete(DeleteBehavior.NoAction);

            // DisplayOrder cannot be negative.
            builder.ToTable(t =>
            {
                t.HasCheckConstraint(
                    "CK_ProductImages_DisplayOrder",
                    "[DisplayOrder] >= 0");
                t.HasCheckConstraint(
                    "CK_ProductImages_ImageUrl",
                    "LEN(LTRIM(RTRIM([ImageUrl]))) > 0");
            });

            // At most one primary general image per product.
            // A product is allowed to have zero general images.
            builder.HasIndex(pi => pi.ProductId)
                .IsUnique()
                .HasFilter(
                    "[IsPrimary] = 1 AND [ProductOptionValueId] IS NULL");

            // At most one primary image per option value.
            // An option value is allowed to have zero images.
            builder.HasIndex(pi => pi.ProductOptionValueId)
                .IsUnique()
                .HasFilter(
                    "[IsPrimary] = 1 AND [ProductOptionValueId] IS NOT NULL");
            // ImageUrl is required and has a maximum length of 2048.
            builder.Property(pi => pi.ImageUrl)
                .IsRequired()
                .HasMaxLength(2048);
        }
    }
}