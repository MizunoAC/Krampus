using Krampus.Domain.Entities;
using Krampus.Domain.Repository;
using Krampus.Infrastructure.Persistence.AppContext;
using Microsoft.EntityFrameworkCore;

namespace Krampus.Infrastructure.Repository;

public sealed class UserRepository(AppDbContext db) : IUserRepository
{
    public void Add(User user) =>
        db.Users.Add(user);

    public Task<bool> EmailExistsAsync(string email, CancellationToken ct = default)
    => db.Users.AnyAsync(u => u.Email == email, ct);

}