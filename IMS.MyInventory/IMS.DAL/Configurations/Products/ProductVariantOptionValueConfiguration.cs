using IMS.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace IMS.DAL.Configurations.Products
{
    public class ProductVariantOptionValueConfiguration
        :IEntityTypeConfiguration<ProductVariantOptionValue>
    {
        public void Configure(EntityTypeBuilder<ProductVariantOptionValue> builder)
        {
            //ProductVariant -> ProductVariantOptionValue
            builder.HasOne(pvov => pvov.ProductVariant )
                .WithMany(pv => pv.OptionValues)
                .HasForeignKey(pvov =>pvov.ProductVariantId)
                .OnDelete(DeleteBehavior.Cascade);

            //ProductOptionValue -> ProductVariantOptionValue
            builder.HasOne(pvov => pvov.ProductOptionValue)
                .WithMany(pov => pov.ProductVariantOptions)
                .HasForeignKey(pvov => pvov.ProductOptionValueId)
                .OnDelete(DeleteBehavior.Cascade);
          
            // Prevent duplicate connections
            builder.HasIndex(pvov => new
            {
                pvov.ProductVariantId,
                pvov.ProductOptionValueId
            }).IsUnique();

        }
    }
}
