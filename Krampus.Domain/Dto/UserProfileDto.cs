namespace Krampus.Domain.Dto;

public class UserProfileDto
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string CountryCode { get; set; } = string.Empty;
    public DateOnly BirthDate { get; set; }
    public string? AvatarUrl { get; set; }
    public string? Bio { get; set; }
}