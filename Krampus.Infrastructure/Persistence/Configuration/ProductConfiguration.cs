using Krampus.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Krampus.Infrastructure.Persistence.Configuration;



public sealed class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("Products", "dbo");

        builder.HasKey(p => p.Id).HasName("PK_Products");
        builder.Property(p => p.Id).HasDefaultValueSql("NEWSEQUENTIALID()");

        builder.Property(p => p.Name).HasMaxLength(150).IsRequired();
        builder.Property(p => p.Description).HasMaxLength(2000);

        builder.Property(p => p.Price).HasPrecision(18, 2).IsRequired();

        builder.Property(p => p.CurrencyCode)
               .HasMaxLength(3)
               .IsFixedLength()
               .IsUnicode(false)
               .IsRequired();

        builder.Property(p => p.StockQuantity).IsRequired();

        builder.Property(p => p.Rarity)
               .HasConversion<string>()
               .HasMaxLength(20)
               .IsUnicode(false)
               .IsRequired();

        builder.Property(p => p.Status)
               .HasConversion<string>()
               .HasMaxLength(20)
               .IsUnicode(false)
               .IsRequired();

        builder.Property(p => p.CreatedAt).HasColumnType("datetime2(0)").HasDefaultValueSql("GETDATE()");
        builder.Property(p => p.UpdatedAt).HasColumnType("datetime2(0)");

        builder.Property(p => p.RowVersion).IsRowVersion();

        builder.HasOne(p => p.Seller)
               .WithMany()
               .HasForeignKey(p => p.SellerId)
               .HasConstraintName("FK_Products_Seller")
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(p => p.Category)
               .WithMany()
               .HasForeignKey(p => p.CategoryId)
               .HasConstraintName("FK_Products_Category")
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(p => new { p.SellerId, p.Status }).HasDatabaseName("IX_Products_Seller_Status");
        builder.HasIndex(p => new { p.CategoryId, p.Status, p.CreatedAt }).HasDatabaseName("IX_Products_Category_Status");
    }
}