using Krampus.Domain.Enums;

namespace Krampus.Domain.Entities;

public class User
{
    public Guid Id { get; set; }                       
    public string Email { get; set; } = null!;    
    public string DisplayName { get; set; } = null!;
    public UserRoles Role { get; set; } = UserRoles.Buyer;
    public DateTime CreatedAt { get; set; }
    public byte[] PasswordHash { get; set; } = null!;
    public byte[] Salt { get; set; } = null!;

    public UserProfile Profile { get; set; } = null!;

}
