using Krampus.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Krampus.Infrastructure.Persistence.Configuration;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> b)
    {
        b.ToTable("Users", "dbo");

        b.HasKey(x => x.Id).HasName("PK_Users");

        // The database generates the value; EF omits it from the INSERT and reads it back
        b.Property(x => x.Id)
            .HasDefaultValueSql("NEWSEQUENTIALID()");

        b.Property(x => x.Email)
            .HasMaxLength(256)
            .IsRequired();

        b.Property(x => x.PasswordHash)
            .HasMaxLength(32)
            .IsRequired();

        b.Property(x => x.Salt)
            .HasMaxLength(16)
            .IsRequired();

        b.Property(x => x.DisplayName)
            .HasMaxLength(100)
            .IsRequired();

        // Enum stored as text ('Buyer', 'Seller', 'Admin'), matching the CHECK constraint
        b.Property(x => x.Role)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsUnicode(false)
            .IsRequired();

        b.Property(x => x.CreatedAt)
            .HasColumnType("datetime2(0)")
            .HasDefaultValueSql("SYSUTCDATETIME()");

        b.HasIndex(x => x.Email)
            .IsUnique()
            .HasDatabaseName("UQ_Users_Email");
    }
}