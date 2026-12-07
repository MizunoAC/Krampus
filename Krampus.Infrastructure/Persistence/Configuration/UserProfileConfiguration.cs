using Krampus.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Krampus.Infrastructure.Persistence.Configuration;

public sealed class UserProfileConfiguration : IEntityTypeConfiguration<UserProfile>
{
    public void Configure(EntityTypeBuilder<UserProfile> b)
    {
        b.ToTable("UserProfiles", "dbo");
        b.HasKey(p => p.UserId).HasName("PK_UserProfiles");

        b.Property(p => p.FirstName).HasMaxLength(100).IsRequired();
        b.Property(p => p.LastName).HasMaxLength(100).IsRequired();
        b.Property(p => p.PhoneNumber).HasMaxLength(20).IsUnicode(false);
        b.Property(p => p.CountryCode).HasMaxLength(2).IsFixedLength().IsUnicode(false).IsRequired();
        b.Property(p => p.AvatarUrl).HasMaxLength(500);
        b.Property(p => p.Bio).HasMaxLength(500);
        b.Property(p => p.UpdatedAt).HasColumnType("datetime2(0)");

        b.HasOne(p => p.User)
         .WithOne(u => u.Profile)
         .HasForeignKey<UserProfile>(p => p.UserId)
         .HasConstraintName("FK_UserProfiles_Users")
         .OnDelete(DeleteBehavior.Cascade);
    }
}
