namespace Krampus.Domain.Entities;

public class UserProfile
{
    public Guid UserId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string CountryCode { get; set; } = string.Empty;
    public DateOnly BirthDate { get; set; }
    public string? AvatarUrl { get; set; }
    public string? Bio { get; set; }
    public DateTime UpdatedAt { get; set; }

    public User User { get; set; } = null!;
}