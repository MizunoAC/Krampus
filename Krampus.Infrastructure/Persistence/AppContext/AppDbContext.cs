using Krampus.Domain.Entities;
using Krampus.Domain.Repository;
using Microsoft.EntityFrameworkCore;

namespace Krampus.Infrastructure.Persistence.AppContext;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options), IUnitOfWork
{
    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Picks up every IEntityTypeConfiguration<T> in this assembly,
        // so each new table only needs its own configuration class
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}