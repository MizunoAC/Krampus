using Krampus.Domain.Entities;

namespace Krampus.Domain.Repository;

public interface IUserRepository
{
    void Add(User user);
    Task<bool> EmailExistsAsync(string email, CancellationToken ct = default);
    Task<User?> GetByEmailAsync(string email, CancellationToken ct = default);
    public void AddUserProfileAsync(UserProfile profile, CancellationToken ct = default);
    Task<UserProfile?> GetUserProfileByUserIdAsync(Guid userId, CancellationToken ct = default);
    void UpdateUserProfile(UserProfile profile);
}