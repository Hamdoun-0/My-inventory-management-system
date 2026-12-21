using IMS.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace IMS.DAL.Configurations.Products
{
    public class ProductOptionValueConfiguration
        :IEntityTypeConfiguration<ProductOptionValue>
    {
        public void Configure(EntityTypeBuilder<ProductOptionValue> builder)
        {
            // ProductOption → ProductOptionValue
            builder.HasOne(pov => pov.ProductOption)
                .WithMany(po => po.Values)
                .HasForeignKey(pov => pov.ProductOptionId)
                .OnDelete(DeleteBehavior.Cascade);

            // Prevent duplicate values within the same option
            builder.HasIndex(pov => new
            {
                pov.ProductOptionId,
                pov.Value
            }).IsUnique();

            // Database-level validation
            builder.Property(pov => pov.Value)
                .IsRequired()
                .HasMaxLength(100);

            builder.ToTable(t =>
            {
                t.HasCheckConstraint(
                    "CK_ProductOptionValues_DisplayOrder",
                    "[DisplayOrder] >= 0");
            });
        }


    }
}
