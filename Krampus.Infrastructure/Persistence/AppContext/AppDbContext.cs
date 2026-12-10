using Krampus.Application.Contracts;
using Krampus.Domain.Entities;
using Krampus.Domain.Repository;
using Microsoft.EntityFrameworkCore;

namespace Krampus.Infrastructure.Persistence.AppContext;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options), IUnitOfWork, IAppDbContext
{
    public DbSet<User> Users => Set<User>();
    public DbSet<UserProfile> UserProfiles => Set<UserProfile>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Orders> Orders => Set<Orders>();
    public DbSet<Category> Categories => Set<Category>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Picks up every IEntityTypeConfiguration<T> in this assembly,
        // so each new table only needs its own configuration class
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
    public bool HasChanges() => ChangeTracker.HasChanges();
}