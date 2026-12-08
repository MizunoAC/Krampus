using Krampus.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Krampus.Infrastructure.Persistence.Configuration;

public class OrderConfiguration : IEntityTypeConfiguration<Orders>
{
    public void Configure(EntityTypeBuilder<Orders> builder)
    {
        builder.ToTable("Orders", "dbo");

        builder.HasKey(o => o.Id).HasName("PK_Orders");
        builder.Property(o => o.Id).HasDefaultValueSql("NEWSEQUENTIALID()");

        builder.Property(o => o.OrderNumber).ValueGeneratedOnAdd();
        builder.Property(o => o.OrderNumber)
               .Metadata.SetAfterSaveBehavior(PropertySaveBehavior.Ignore);
        builder.HasIndex(o => o.OrderNumber).IsUnique().HasDatabaseName("UQ_Orders_OrderNumber");

        builder.Property(o => o.Status)
               .HasConversion<string>()
               .HasMaxLength(30)
               .IsUnicode(false)
               .IsRequired();

        builder.Property(o => o.TotalAmount).HasPrecision(18, 2).IsRequired();

        builder.Property(o => o.CurrencyCode)
               .HasMaxLength(3)
               .IsFixedLength()
               .IsUnicode(false)
               .IsRequired();

        builder.Property(o => o.Notes).HasMaxLength(500);

        builder.Property(o => o.CreatedAt).HasColumnType("datetime2(0)").HasDefaultValueSql("SYSUTCDATETIME()");
        builder.Property(o => o.UpdateAt).HasColumnType("datetime2(0)").HasDefaultValueSql("SYSUTCDATETIME()");
        builder.Property(o => o.PaidAt).HasColumnType("datetime2(0)");

        builder.Property(o => o.RowVersion).IsRowVersion();

        builder.HasOne(o => o.Buyer)
               .WithMany()
               .HasForeignKey(o => o.BuyerId)
               .HasConstraintName("FK_Orders_Buyer")
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(o => o.Seller)
               .WithMany()
               .HasForeignKey(o => o.SellerId)
               .HasConstraintName("FK_Orders_Seller")
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(o => new { o.BuyerId, o.CreatedAt }).HasDatabaseName("IX_Orders_Buyer");
        builder.HasIndex(o => new { o.SellerId, o.Status, o.CreatedAt }).HasDatabaseName("IX_Orders_Seller_Status");
    }
}