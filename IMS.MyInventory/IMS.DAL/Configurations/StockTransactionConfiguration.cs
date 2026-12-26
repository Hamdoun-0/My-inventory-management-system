using IMS.Models;
using IMS.Models.Transactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IMS.DAL.Configurations.StockTransactions
{
    public class StockTransactionConfiguration
        : IEntityTypeConfiguration<StockTransaction>
    {
        public void Configure(EntityTypeBuilder<StockTransaction> builder)
        {
            // ProductVariant -> StockTransaction (One-to-Many)
            builder.HasOne(st => st.ProductVariant)
                .WithMany(pv => pv.StockTransactions)
                .HasForeignKey(st => st.ProductVariantId)
                .OnDelete(DeleteBehavior.Restrict);

            // TransactionType property
            builder.Property(st => st.TransactionType)
                .HasConversion<int>()
                .IsRequired();



            // Table-level database constraints
            builder.ToTable(t =>
            {
                // Quantity must be positive
                t.HasCheckConstraint(
                    "CK_StockTransactions_Quantity",
                    "[Quantity] >= 0");
                // Prevent invalid TransactionType values in the database
                t.HasCheckConstraint(
                    "CK_StockTransactions_TransactionType",
                    "[TransactionType] IN (1, 2, 3)");
            });

            // Automatically assign the current UTC date and time.
            builder.Property(st => st.TransactionDate)
                .IsRequired()
                .HasDefaultValueSql("SYSUTCDATETIME()");


        }
    }
}