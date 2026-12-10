using Krampus.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Krampus.Application.Contracts;

public interface IAppDbContext
{  public DbSet<User> Users { get; }
    public DbSet<UserProfile> UserProfiles { get; }
    public DbSet<Product> Products { get; }
    public DbSet<Orders> Orders { get; }
    public DbSet<Category> Categories { get; }
}
