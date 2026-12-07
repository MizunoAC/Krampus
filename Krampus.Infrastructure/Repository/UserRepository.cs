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

    public Task<User?> GetByEmailAsync(string email, CancellationToken ct = default)
    {
        return db.Users.FirstOrDefaultAsync(u => u.Email == email, ct);
    }

    public void AddUserProfileAsync(UserProfile profile, CancellationToken ct = default)
    {
        db.UserProfiles.Add(profile);
    }

    public Task<UserProfile?> GetUserProfileByUserIdAsync(Guid userId, CancellationToken ct = default)
    {
        return db.UserProfiles.FirstOrDefaultAsync(p => p.UserId == userId, ct);
    }

    public void UpdateUserProfile(UserProfile profile)
    {
        db.UserProfiles.Update(profile);
    }
}