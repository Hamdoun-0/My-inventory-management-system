using IMS.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IMS.DAL.Configurations.Products
{
    public class ProductOptionConfiguration
        : IEntityTypeConfiguration<ProductOption>
    {
        public void Configure(EntityTypeBuilder<ProductOption> builder)
        {
            //Product → ProductOption
            builder.HasOne(po => po.Product)
                .WithMany(p => p.Options)
                .HasForeignKey(po => po.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            // Database-level validation
            builder.ToTable(t =>
            {
                t.HasCheckConstraint(
                    "CK_ProductOptions_DisplayOrder",
                    "[DisplayOrder] >= 0");
            });
        }


    }
}