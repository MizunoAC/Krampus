using Krampus.Domain.Entities;

namespace Krampus.Domain.Repository;

public interface IUserRepository
{
    void Add(User user);
    Task<bool> EmailExistsAsync(string email, CancellationToken ct = default);
}