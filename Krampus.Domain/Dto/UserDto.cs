using System.Text.Json.Serialization;

namespace Krampus.Domain.Dto;

public class UserDto
{
    public string Email { get; set; }
    public string Password { get; set; }

    public string DisplayName { get; set; }
    [JsonIgnore]
    public byte[]? HashPassword { get; set; }
    [JsonIgnore]
    public byte[]? Salt { get; set; }
}